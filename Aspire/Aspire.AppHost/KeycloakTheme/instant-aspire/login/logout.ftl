<#-- Auto-logout template: immediately posts to the current URL to confirm logout -->
<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Logging out</title>
</head>
<body>
    <form id="kc-logout-form" action="" method="post">
        <noscript>
            <p>Please click the button to log out.</p>
            <button type="submit">Logout</button>
        </noscript>
    </form>

    <script>
        (function(){
            try {
                document.getElementById('kc-logout-form').submit();
            } catch(e) {
                // fallback: redirect to same URL to trigger server-side logout
                window.location.href = window.location.href;
            }
        })();
    </script>
</body>
</html>
