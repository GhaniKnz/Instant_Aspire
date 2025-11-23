// wwwroot/js/interactiveGlobe.js

window.interactiveGlobe = (function () {
    let scene, camera, renderer, earth, controls, animationId;

    async function init(canvasId, badgeLabels) {
        try {
            const canvas = document.getElementById(canvasId);
            if (!canvas) {
                console.warn("interactiveGlobe: canvas introuvable:", canvasId);
                return;
            }

        // Taille initiale
        const width = canvas.clientWidth || canvas.parentElement.clientWidth || 400;
        const height = canvas.clientHeight || width;

        // Import Three.js as ES module (resolved via importmap)
        const THREE = await import('three');

        // Scène
        scene = new THREE.Scene();

        // Caméra (un peu plus dézoomée par défaut)
        camera = new THREE.PerspectiveCamera(45, width / height, 0.1, 1000);
        camera.position.set(0, 0, 7);

        // Renderer
        renderer = new THREE.WebGLRenderer({
            canvas: canvas,
            antialias: true,
            alpha: true
        });
        renderer.setPixelRatio(window.devicePixelRatio || 1);
        renderer.setSize(width, height);

        // Ensure canvas receives pointer/touch events
        try {
            canvas.style.touchAction = canvas.style.touchAction || 'none';
            canvas.tabIndex = canvas.tabIndex || 0; // make focusable
            renderer.domElement.style.touchAction = 'none';
            renderer.domElement.style.pointerEvents = 'auto';
        } catch (e) {
            console.debug('interactiveGlobe: could not set pointer/touch styles', e);
        }

        // Lumières
        const dirLight = new THREE.DirectionalLight(0xffffff, 1);
        dirLight.position.set(5, 3, 5);
        scene.add(dirLight);

        const ambientLight = new THREE.AmbientLight(0x404040, 0.8);
        scene.add(ambientLight);

        // Géométrie de la Terre
        const geometry = new THREE.SphereGeometry(2, 64, 64);

        const textureLoader = new THREE.TextureLoader();
        const texture = textureLoader.load(
            "/images/textures/earth-map.jpg",
            () => {
                renderer.render(scene, camera);
            },
            undefined,
            (err) => console.error("Erreur de chargement texture Terre:", err)
        );

        const material = new THREE.MeshPhongMaterial({
            map: texture
        });

        earth = new THREE.Mesh(geometry, material);
        scene.add(earth);

        // --- Holographic atmosphere / glow ---
        const atmosphereGeo = new THREE.SphereGeometry(2.06, 64, 64);
        const atmosphereMat = new THREE.MeshBasicMaterial({
            color: 0x5ee6ff,
            transparent: true,
            opacity: 0.06,
            blending: THREE.AdditiveBlending,
            side: THREE.FrontSide
        });
        const atmosphere = new THREE.Mesh(atmosphereGeo, atmosphereMat);
        scene.add(atmosphere);

        // --- Scanline overlay (holographic) using canvas texture ---
        const scanCanvas = document.createElement('canvas');
        scanCanvas.width = 1024; scanCanvas.height = 512;
        const sctx = scanCanvas.getContext('2d');
        sctx.fillStyle = 'rgba(0,0,0,0)'; sctx.fillRect(0,0,scanCanvas.width,scanCanvas.height);
        // draw subtle horizontal lines
        sctx.strokeStyle = 'rgba(180,200,255,0.06)';
        for (let y=0; y<scanCanvas.height; y+=6) {
            sctx.beginPath(); sctx.moveTo(0,y+0.5); sctx.lineTo(scanCanvas.width,y+0.5); sctx.stroke();
        }
        const scanTex = new THREE.CanvasTexture(scanCanvas);
        scanTex.wrapS = scanTex.wrapT = THREE.RepeatWrapping;
        const scanMat = new THREE.MeshBasicMaterial({ map: scanTex, transparent: true, opacity: 0.15, blending: THREE.AdditiveBlending, depthWrite: false });
        const scanMesh = new THREE.Mesh(new THREE.SphereGeometry(2.04,64,64), scanMat);
        scene.add(scanMesh);

        // --- Stars background (points) ---
        // We'll create two layers of stars:
        // 1) a dense main cloud surrounding the scene
        // 2) a wider, horizontally-stretched layer that fills the left/right areas

        // Helper to create a points cloud
        function createStarLayer(count, baseRadius, depth, spreadX, size, opacity) {
            const geo = new THREE.BufferGeometry();
            const arr = new Float32Array(count * 3);
            for (let i = 0; i < count; i++) {
                const r = baseRadius + Math.random() * depth;
                const theta = Math.random() * Math.PI * 2;
                const phi = Math.acos((Math.random() * 2) - 1);
                let x = r * Math.sin(phi) * Math.cos(theta);
                const y = r * Math.sin(phi) * Math.sin(theta);
                const z = r * Math.cos(phi);
                // apply horizontal stretch
                x *= spreadX;
                arr[i * 3 + 0] = x; arr[i * 3 + 1] = y; arr[i * 3 + 2] = z;
            }
            geo.setAttribute('position', new THREE.BufferAttribute(arr, 3));
            const mat = new THREE.PointsMaterial({ color: 0xffffff, size: size, sizeAttenuation: true, opacity: opacity, transparent: true });
            return new THREE.Points(geo, mat);
        }


        // Main (denser) star cloud close-ish to the globe
        const mainStars = createStarLayer(2500, 110, 36, 1.8, 1.6, 0.95);
        scene.add(mainStars);

        // Wide layer stretched horizontally to reach page sides (fills red-circled areas)
        // fewer points but spread very wide on X axis
        const wideStars = createStarLayer(1800, 120, 80, 5.5, 1.2, 0.85);
        scene.add(wideStars);

        // --- Orbiting small objects: either badge sprites (if provided) or fallback rockets ---
        const satellites = [];
        // helper: create a badge sprite from a label using an offscreen canvas
        // supports passing an emoji to render instead of an initial
        function createCanvasBadgeSprite(label, emoji) {
            const size = 256;
            const c = document.createElement('canvas');
            c.width = size; c.height = size;
            const ctx = c.getContext('2d');
            if (!ctx) return null;

            // no background: keep canvas transparent so only the emoji/icon is visible
            const iconCx = size * 0.5;
            const iconCy = size * 0.5;

            // emoji or initial inside icon
            ctx.fillStyle = '#ffffff';
            const iconChar = emoji || ((label && label.length > 0) ? label[0].toUpperCase() : '?');
            // use a large font for emoji to render crisply
            ctx.font = 'bold 92px serif';
            ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
            ctx.fillText(iconChar, iconCx, iconCy + 4);

            // no label text: only draw the emoji/icon to keep the sprite clean

            // create texture
            const tex = new THREE.CanvasTexture(c);
            tex.needsUpdate = true;
            const mat = new THREE.SpriteMaterial({ map: tex, transparent: true });
            const sprite = new THREE.Sprite(mat);
            // scale up sprites so icons are larger
            sprite.scale.set(1.1, 1.1, 1);
            return sprite;
        }

        // Try to load an actual badge image from /images/badges/<slug>.(png|jpg|svg), fallback to canvas sprite
        async function createBadgeSprite(label) {
            // emoji mapping (slug -> emoji)
            const emojiMap = {
                'explorateur': '🪐',
                'bienfaiteur': '🎖️',
                'vitesse_lumiere': '🚀',
                'collectionneur': '⭐'
            };
            const sl = (label || '').toLowerCase().replace(/[\s]+/g, '_').replace(/[^a-z0-9_\-]/g, '');
            if (emojiMap[sl]) {
                return createCanvasBadgeSprite(label, emojiMap[sl]);
            }
            const slug = (label || '').toLowerCase().replace(/[\s]+/g, '_').replace(/[^a-z0-9_\-]/g, '');
            const urls = [
                `/images/badges/${slug}.png`,
                `/images/badges/${slug}.jpg`,
                `/images/badges/${slug}.svg`
            ];

            const loader = new THREE.TextureLoader();
            for (let i = 0; i < urls.length; i++) {
                const url = urls[i];
                try {
                    const tex = await new Promise((resolve, reject) => loader.load(url, resolve, undefined, reject));
                    if (!tex) continue;
                    try { tex.encoding = THREE.sRGBEncoding; } catch(e) {}
                    const mat = new THREE.SpriteMaterial({ map: tex, transparent: true });
                    const sprite = new THREE.Sprite(mat);
                    sprite.scale.set(1.1, 1.1, 1);
                    return sprite;
                } catch (e) {
                    // not found, try next
                }
            }

            // fallback
            return createCanvasBadgeSprite(label);
        }

        const satCount = Math.max(4, Math.min(12, (badgeLabels && badgeLabels.length) || 6));
        if (badgeLabels && badgeLabels.length > 0) {
            // use provided labels (one sprite per label, up to satCount)
            const spritePromises = [];
            for (let i = 0; i < satCount; i++) {
                const label = badgeLabels[i % badgeLabels.length];
                spritePromises.push(createBadgeSprite(label));
            }

            const sprites = await Promise.all(spritePromises);
            for (let i = 0; i < sprites.length; i++) {
                const sprite = sprites[i] || new THREE.Sprite(new THREE.SpriteMaterial({ color: 0xffffff }));
                scene.add(sprite);
                satellites.push({ mesh: sprite, radius: 2.6 + i * 0.36 + Math.random() * 0.4, speed: ((0.15 + Math.random() * 0.45) * 0.6) * (i % 2 ? 1 : -1), phase: Math.random() * Math.PI * 2, incl: (Math.random() * 0.6 - 0.3) });
            }
        } else {
            // fallback: original rocket meshes
            for (let i=0;i<satCount;i++){
                const rocket = new THREE.Group();
                const bodyGeo = new THREE.ConeGeometry(0.08, 0.28, 12);
                const bodyMat = new THREE.MeshStandardMaterial({ color: 0xff8a3d, metalness: 0.2, roughness: 0.4, emissive: 0x330900, emissiveIntensity: 0.2 });
                const body = new THREE.Mesh(bodyGeo, bodyMat);
                body.rotation.x = Math.PI;
                body.position.set(0,0,0);
                rocket.add(body);
                const tailGeo = new THREE.CylinderGeometry(0.04,0.05,0.08,8);
                const tailMat = new THREE.MeshStandardMaterial({ color: 0xffc48a, emissive: 0xff6a1a, emissiveIntensity: 0.6 });
                const tail = new THREE.Mesh(tailGeo, tailMat);
                tail.position.set(0, -0.18, 0);
                tail.rotation.x = Math.PI/2;
                rocket.add(tail);
                const finGeo = new THREE.BoxGeometry(0.02, 0.06, 0.002);
                const finMat = new THREE.MeshStandardMaterial({ color: 0xff6a2e });
                for (let f=0; f<3; f++){
                    const fin = new THREE.Mesh(finGeo, finMat);
                    const ang = (f/3)*Math.PI*2;
                    fin.position.set(Math.cos(ang)*0.06, -0.14, Math.sin(ang)*0.06);
                    fin.lookAt(0,-0.4,0);
                    rocket.add(fin);
                }
                const bulb = new THREE.Mesh(new THREE.SphereGeometry(0.03,8,8), new THREE.MeshBasicMaterial({ color: 0xffdbb3 }));
                bulb.position.set(0,0.14,0);
                rocket.add(bulb);
                scene.add(rocket);
                satellites.push({ mesh: rocket, radius: 2.6 + i*0.36 + Math.random()*0.4, speed: ((0.15 + Math.random()*0.45) * 0.6) * (i%2?1:-1), phase: Math.random()*Math.PI*2, incl: (Math.random()*0.6-0.3) });
            }
        }

        // Load OrbitControls module (ESM). The importmap maps 'three' so module resolution works.
        let controlsAvailable = false;
        try {
            const mod = await import('https://unpkg.com/three@0.160.0/examples/jsm/controls/OrbitControls.js');
            const OrbitControls = mod.OrbitControls;
            controls = new OrbitControls(camera, renderer.domElement);
            controls.enableDamping = true;
            controls.dampingFactor = 0.05;
            controls.enablePan = false;
            controls.enableZoom = true;
            controls.rotateSpeed = 0.8;
            controls.minDistance = 3;
            controls.maxDistance = 8;
            controlsAvailable = true;
        } catch (e) {
            console.error('interactiveGlobe: failed to load OrbitControls module', e);
        }

        if (!controlsAvailable) {
            console.warn('interactiveGlobe: OrbitControls not available, interaction disabled');
        }

        // Gestion du resize
        function onResize() {
            const newWidth = canvas.clientWidth || canvas.parentElement.clientWidth || 400;
            const newHeight = canvas.clientHeight || newWidth;

            camera.aspect = newWidth / newHeight;
            camera.updateProjectionMatrix();
            renderer.setSize(newWidth, newHeight);
        }

        window.addEventListener("resize", onResize);

        // Boucle d'animation
        const start = performance.now();
        function animate() {
            animationId = requestAnimationFrame(animate);
            const t = (performance.now() - start) * 0.001;

            // slow earth rotation (reduced speed)
            earth.rotation.y = t * 0.025;

            // rotate scanlines slowly
            if (scanTex) {
                scanTex.offset && (scanTex.offset.y = (t*0.05) % 1);
            }

            // slight rotation of the star layers for subtle motion
            if (typeof mainStars !== 'undefined') mainStars.rotation.y = t * 0.008;
            if (typeof wideStars !== 'undefined') wideStars.rotation.y = t * 0.004;

            // update satellites positions
            for (let i=0;i<satellites.length;i++){
                const s = satellites[i];
                const ang = s.phase + t * s.speed;
                const x = Math.cos(ang) * s.radius;
                const y = Math.sin(ang) * s.radius * 0.6;
                const z = Math.sin(ang * 0.7) * s.incl * 1.2;
                s.mesh.position.set(x,y,z);
                s.mesh.lookAt(0,0,0);
            }

            if (controls) controls.update();
            renderer.render(scene, camera);
        }

        animate();
        console.info('interactiveGlobe: initialized', { canvasId, width, height });
        } catch (ex) {
            console.error('interactiveGlobe: init failed', ex);
        }
    }

    return {
        init: init
    };
})();
