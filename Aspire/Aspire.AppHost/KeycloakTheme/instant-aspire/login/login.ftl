<#import "template.ftl" as layout>
<@layout.registrationLayout displayInfo=realm.password && social.providers?has_content; section>
<#if section == "header">
    
<#elseif section == "form">
<div id="kc-content-wrapper">
    <aside class="login-hero">
        <h2>Instant Aspire</h2>
        <p>Connectez-vous pour retrouver votre progression, vos jeux solidaires et suivre les dons generes par la communaute.</p>
    </aside>
    <div id="kc-form">
        <#if realm.password>
            <form id="kc-form-login" onsubmit="login.disabled = true; return true;" action="" method="post">
                <input type="hidden" id="credentialId" name="credentialId" value="" />

                <#if message?has_content>
                    <div class="alert"></div>
                </#if>

                <div class="form-group">
                    <label for="username"></label>
                    <input tabindex="1" id="username" class="form-control" name="username" value="" autocomplete="username" />
                </div>

                <div class="form-group">
                    <label for="password"></label>
                    <input tabindex="2" id="password" class="form-control" name="password" type="password" autocomplete="current-password" />
                </div>

                <div class="login-pf-settings">
                    <div class="checkbox">
                        <input tabindex="3" id="rememberMe" name="rememberMe" type="checkbox"  />
                        <label for="rememberMe"></label>
                    </div>
                    <#if realm.resetPasswordAllowed>
                        <span class="login-pf-signup">
                            <a tabindex="5" href=""></a>
                        </span>
                    </#if>
                </div>

                <div class="form-group">
                    <input type="submit" class="btn btn-primary" value="" tabindex="4" />
                </div>
            </form>
        </#if>

        <#if social.providers?has_content>
            <div class="social-providers">
                <p></p>
                <ul>
                    <#list social.providers as p>
                        <li>
                            <a class="btn btn-social" href=""></a>
                        </li>
                    </#list>
                </ul>
            </div>
        </#if>

        <#if realm.registrationAllowed && !registrationDisabled??>
            <p class="login-pf-signup">
                 <a href=""></a>
            </p>
        </#if>
    </div>
</div>
<#elseif section == "info">
    <#if realm.password && social.providers?has_content>
        
    </#if>
</#if>
</@layout.registrationLayout>
