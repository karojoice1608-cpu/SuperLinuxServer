/**
 * SuperLinuxServers.com - Master Client JavaScript
 * Branding: Powerful Linux Servers. Built for Your Business.
 * Compatible with Bootstrap 5 & ASP.NET Core MVC
 */

window.slsCurrency = localStorage.getItem('sls_currency') || 'INR';
window.slsUsdRate = 0.012;

function getCurrencySymbol() {
    return window.slsCurrency === 'USD' ? '$' : '₹';
}

function convertFromInr(inrAmount) {
    if (window.slsCurrency === 'USD') {
        return Math.max(1, Math.round(inrAmount * window.slsUsdRate));
    }
    return Math.round(inrAmount);
}

function formatConvertedNumber(convertedAmount) {
    return convertedAmount.toLocaleString(window.slsCurrency === 'USD' ? 'en-US' : 'en-IN');
}

function formatSlsMoney(inrAmount, includeSymbol) {
    var val = convertFromInr(inrAmount);
    var formatted = formatConvertedNumber(val);
    return includeSymbol ? getCurrencySymbol() + formatted : formatted;
}

document.addEventListener("DOMContentLoaded", function () {
    console.log("SuperLinuxServers.com scripts loaded.");

    // Initialize Bootstrap Tooltips
    initTooltips();

    // Active Navigation Highlighting
    highlightActiveNavLink();

    // Smooth Scrolling for Anchors
    setupSmoothScroll();

    // Pricing Tabs Synchronizer (if any hash in URL)
    setupPricingTabsFromHash();

    // Pricing Billing Cycle Switcher (Monthly / Yearly)
    initPricingCycleToggle();

    // Tabbed & Searchable FAQ Filter
    initFaqFilter();

    // Interactive Linux Price Calculator
    initCalculator();

    // Contact Form Query Pre-fill from Calculator
    initContactPrefill();

    // Global INR / USD Currency Switcher
    initCurrencySwitcher();

    // Form Submissions to Company Email Endpoint
    initInquiryForms();
});

/**
 * Initialize Bootstrap 5 Tooltips safely
 */
function initTooltips() {
    if (typeof bootstrap !== 'undefined' && bootstrap.Tooltip) {
        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }
}

/**
 * Highlights navigation items and parent dropdowns matching the current page
 */
function highlightActiveNavLink() {
    var path = window.location.pathname.toLowerCase();

    if (path === "/" || path.endsWith("/default.aspx") || path.endsWith("/superlinuxserver/")) {
        var homeLink = document.querySelector('.nav-link[href="/DedicatedServers"], .nav-link[href*="DedicatedServers"], .nav-link[href="/"]');
        if (homeLink) homeLink.classList.add("active");
        return;
    }

    var links = document.querySelectorAll(".navbar-nav .nav-link, .navbar-nav .dropdown-item");
    links.forEach(function (link) {
        var href = link.getAttribute("href");
        if (!href || href === "#" || href.startsWith("#")) return;

        var cleanHref = href.split("?")[0].split("#")[0].toLowerCase();
        if (cleanHref && path.endsWith(cleanHref)) {
            link.classList.add("active");
            var parentDropdown = link.closest(".dropdown");
            if (parentDropdown) {
                var toggle = parentDropdown.querySelector(".dropdown-toggle");
                if (toggle) toggle.classList.add("active");
            }
        }
    });
}

/**
 * Smooth scrolling for page hash links
 */
function setupSmoothScroll() {
    var anchorLinks = document.querySelectorAll('a[href^="#"]:not([href="#"]):not([data-bs-toggle])');
    anchorLinks.forEach(function (anchor) {
        anchor.addEventListener("click", function (e) {
            var targetId = this.getAttribute("href");
            var targetElement = document.querySelector(targetId);
            if (targetElement) {
                e.preventDefault();
                var headerOffset = 80;
                var elementPosition = targetElement.getBoundingClientRect().top;
                var offsetPosition = elementPosition + window.pageYOffset - headerOffset;

                window.scrollTo({
                    top: offsetPosition,
                    behavior: "smooth"
                });
            }
        });
    });
}

/**
 * Enables selecting a pricing tab if linked via hash (e.g., #dedicated-plans)
 */
function setupPricingTabsFromHash() {
    if (window.location.hash) {
        var hash = window.location.hash;
        var tabTrigger = document.querySelector('.pricing-tabs button[data-bs-target="' + hash + '"]');
        if (tabTrigger && typeof bootstrap !== 'undefined' && bootstrap.Tab) {
            var tab = new bootstrap.Tab(tabTrigger);
            tab.show();
        }
    }
}

/**
 * FAQ Category Filter & Live Search (from localhost:5182 pattern)
 */
function initFaqFilter() {
    var faqSearchInput = document.getElementById('faqSearch');
    var faqCategoryPills = document.querySelectorAll('.faq-cat-pill');
    var faqItems = document.querySelectorAll('.faq-item-entry');

    if (!faqItems.length) return;

    function filterFaqs() {
        var query = faqSearchInput ? faqSearchInput.value.toLowerCase().trim() : '';
        var activePill = document.querySelector('.faq-cat-pill.active');
        var activeCategory = activePill ? activePill.getAttribute('data-category') : 'All';

        faqItems.forEach(function (item) {
            var cat = item.getAttribute('data-category') || '';
            var btn = item.querySelector('.accordion-button');
            var body = item.querySelector('.accordion-body');
            var qText = btn ? btn.textContent.toLowerCase() : '';
            var aText = body ? body.textContent.toLowerCase() : '';

            var matchesCategory = (activeCategory === 'All' || cat === activeCategory);
            var matchesQuery = (!query || qText.indexOf(query) !== -1 || aText.indexOf(query) !== -1);

            if (matchesCategory && matchesQuery) {
                item.style.display = '';
                var collapseEl = item.querySelector('.accordion-collapse');
                if (query.length > 2 && collapseEl && btn) {
                    collapseEl.classList.add('show');
                    btn.classList.remove('collapsed');
                }
            } else {
                item.style.display = 'none';
            }
        });
    }

    if (faqSearchInput) {
        faqSearchInput.addEventListener('input', filterFaqs);
    }

    faqCategoryPills.forEach(function (pill) {
        pill.addEventListener('click', function () {
            faqCategoryPills.forEach(function (p) { p.classList.remove('active'); });
            pill.classList.add('active');
            filterFaqs();
        });
    });

    filterFaqs();
}

/**
 * Interactive Linux Server Price Calculator Logic (VPS / Dedicated / Cloud)
 */
function initCalculator() {
    var cpuSlider = document.getElementById('slider-cpu');
    var ramSlider = document.getElementById('slider-ram');
    var storageSlider = document.getElementById('slider-storage');

    if (!cpuSlider || !ramSlider || !storageSlider) return;

    var cpuValEl = document.getElementById('calc-cpu-val');
    var ramValEl = document.getElementById('calc-ram-val');
    var storageValEl = document.getElementById('calc-storage-val');

    var modeBadgeEl = document.getElementById('calc-mode-badge');
    var summaryDescEl = document.getElementById('calc-summary-desc');
    var yearlyNoteEl = document.getElementById('calc-yearly-note');
    var calcPriceEl = document.getElementById('calc-total-price');
    var calcSymbolEl = document.getElementById('calc-currency-symbol');
    var calcApplyBtn = document.getElementById('calc-apply-btn');
    var discountBadge = document.getElementById('calc-discount-badge');

    var monthlyBtn = document.getElementById('calc-monthly-btn');
    var yearlyBtn = document.getElementById('calc-yearly-btn');

    var currentCalcCycle = 'monthly';

    function getCpuName(cores) {
        if (cores <= 4) return 'Intel Quad Core';
        if (cores === 8) return 'Intel Dual Quad Cores';
        return 'Intel Dual Hexa Cores';
    }

    function getTierMeta(cpu, ram, bw) {
        if (cpu === 4 && ram === 8 && bw === 5) {
            return {
                badge: 'Plan 1 · Dedicated Starter',
                disk: '2 x 500 GB SATA Hard Disks',
                port: '100 Mbps Port Speed',
                ips: '2 Dedicated IP Addresses'
            };
        }
        if (cpu === 4 && ram === 16 && bw === 10) {
            return {
                badge: 'Plan 2 · Dedicated Business',
                disk: '2 x 500 GB SATA Hard Disks',
                port: '100 Mbps Port Speed',
                ips: '2 Dedicated IP Addresses'
            };
        }
        if (cpu === 4 && ram === 32 && bw === 10) {
            return {
                badge: 'Plan 3 · Dedicated Pro',
                disk: '2 x 1 TB Enterprise SATA Disks',
                port: '1 Gbps Port Speed',
                ips: '2 Dedicated IP Addresses'
            };
        }
        if (cpu === 8 && ram === 48 && bw === 20) {
            return {
                badge: 'Plan 4 · Dual Quad Enterprise',
                disk: '2 x 1 TB Enterprise SATA Disks',
                port: '1 Gbps Port Speed',
                ips: '5 Dedicated IP Addresses'
            };
        }
        if (cpu === 12 && ram === 64 && bw === 30) {
            return {
                badge: 'Plan 5 · Dual Hexa Enterprise',
                disk: '2 x 1 TB Enterprise SATA Disks',
                port: '1 Gbps Port Speed',
                ips: '5 Dedicated IP Addresses'
            };
        }
        return {
            badge: 'Custom Dedicated Server',
            disk: (cpu >= 8 || ram >= 32) ? '2 x 1 TB Enterprise SATA Disks' : '2 x 500 GB SATA Hard Disks',
            port: (cpu >= 8 || ram >= 32 || bw >= 15) ? '1 Gbps Port Speed' : '100 Mbps Port Speed',
            ips: (cpu >= 8 || ram >= 48 || bw >= 20) ? '5 Dedicated IP Addresses' : '2 Dedicated IP Addresses'
        };
    }

    function calcMonthlyInr(cpu, ram, bw) {
        var cpuPremium = 0;
        if (cpu === 8) cpuPremium = 6000;
        else if (cpu >= 12) cpuPremium = 24000;
        var extraRam = ((ram - 8) / 8) * 1000;
        var extraBw = ((bw - 5) / 5) * 1000;
        return Math.max(9998, Math.round(9998 + cpuPremium + extraRam + extraBw));
    }

    if (monthlyBtn && yearlyBtn) {
        monthlyBtn.addEventListener('click', function () {
            currentCalcCycle = 'monthly';
            monthlyBtn.classList.add('active');
            monthlyBtn.classList.remove('text-muted');
            yearlyBtn.classList.remove('active');
            yearlyBtn.classList.add('text-muted');
            updateCalculatorPrice();
        });

        yearlyBtn.addEventListener('click', function () {
            currentCalcCycle = 'yearly';
            yearlyBtn.classList.add('active');
            yearlyBtn.classList.remove('text-muted');
            monthlyBtn.classList.remove('active');
            monthlyBtn.classList.add('text-muted');
            updateCalculatorPrice();
        });
    }

    function updateCalculatorPrice() {
        var cpu = parseInt(cpuSlider.value, 10);
        var ram = parseInt(ramSlider.value, 10);
        var bw = parseInt(storageSlider.value, 10);

        var cpuLabel = getCpuName(cpu);
        var ramStr = ram + ' GB RAM';
        var bwStr = bw + ' TB / Month';
        var meta = getTierMeta(cpu, ram, bw);

        if (cpuValEl) cpuValEl.textContent = cpuLabel;
        if (ramValEl) ramValEl.textContent = ramStr;
        if (storageValEl) storageValEl.textContent = bwStr;

        if (modeBadgeEl) modeBadgeEl.textContent = meta.badge;
        if (summaryDescEl) {
            summaryDescEl.textContent = 'Includes ' + meta.disk + ', ' + meta.port + ', ' + meta.ips + ', FREE SSL, and full root access.';
        }

        var monthlyInr = calcMonthlyInr(cpu, ram, bw);
        var unitMonthly = convertFromInr(monthlyInr);
        var sym = getCurrencySymbol();

        var displayConverted = unitMonthly;
        if (currentCalcCycle === 'yearly') {
            var annualTotal = unitMonthly * 10;
            var annualSave = unitMonthly * 2;
            displayConverted = Math.round(annualTotal / 12);
            if (yearlyNoteEl) {
                yearlyNoteEl.innerHTML = '<i class="bi bi-check-circle me-1"></i> Billed ' + sym + formatConvertedNumber(annualTotal) + ' / year (Save ' + sym + formatConvertedNumber(annualSave) + ')';
            }
            if (discountBadge) discountBadge.classList.remove('d-none');
        } else {
            if (discountBadge) discountBadge.classList.add('d-none');
        }

        if (calcSymbolEl) calcSymbolEl.textContent = sym;
        if (calcPriceEl) calcPriceEl.textContent = formatConvertedNumber(displayConverted);

        if (calcApplyBtn) {
            var specsStr = meta.badge + ' (' + cpuLabel + ', ' + ramStr + ', ' + meta.disk + ', ' + bw + ' TB Bandwidth/mo, ' + meta.port + ', ' + meta.ips + ' — ' + (currentCalcCycle === 'yearly' ? 'Yearly Plan' : 'Monthly Plan') + ')';
            calcApplyBtn.href = '/Contact?service=Dedicated' +
                '&specs=' + encodeURIComponent(specsStr) +
                '&price=' + encodeURIComponent(displayConverted) +
                '&currency=' + encodeURIComponent(window.slsCurrency);
        }
    }

    window.refreshSlsCalculator = updateCalculatorPrice;

    [cpuSlider, ramSlider, storageSlider].forEach(function (slider) {
        slider.addEventListener('input', updateCalculatorPrice);
    });

    updateCalculatorPrice();
}

/**
 * Automatically pre-fill Contact Form when directed from Calculator
 */
function initContactPrefill() {
    if (!window.location.search) return;

    var urlParams = new URLSearchParams(window.location.search);
    var specsParam = urlParams.get('specs');
    var priceParam = urlParams.get('price');
    var serviceParam = urlParams.get('service');

    if (specsParam) {
        var serverSpecsInput = document.getElementById('serverSpecs');
        if (serverSpecsInput) {
            serverSpecsInput.value = specsParam;
        }

        var serviceCat = document.getElementById('serviceCategory');
        if (serviceCat) {
            serviceCat.value = serviceParam || 'Dedicated';
        }

        var msgArea = document.getElementById('inquiryMessage') || document.getElementById('gsMessage');
        if (msgArea && !msgArea.value) {
            var currencyParam = urlParams.get('currency') || 'INR';
            var curSym = currencyParam === 'USD' ? '$' : '₹';
            var curLocale = currencyParam === 'USD' ? 'en-US' : 'en-IN';
            var formattedPrice = priceParam ? ' (Estimated at ' + curSym + Number(priceParam).toLocaleString(curLocale) + '/month)' : '';
            msgArea.value = 'Hello SuperLinuxServers team,\n\nI configured a custom server instance: ' + specsParam + formattedPrice + '.\nPlease provide provisioning details and deployment quote.';
        }

        var contactSection = document.getElementById('contact-form-section') || document.getElementById('get-started');
        if (contactSection) {
            setTimeout(function () {
                contactSection.scrollIntoView({ behavior: 'smooth' });
            }, 300);
        }
    }
}

/**
 * Billing Cycle Switcher (Monthly / Yearly - 2 Months Free) in Pricing Sections
 */
function initPricingCycleToggle() {
    var cycleBtns = document.querySelectorAll('.billing-cycle-btn');
    if (!cycleBtns.length) return;

    function applyCycle(cycle) {
        cycleBtns.forEach(function (btn) {
            if (btn.getAttribute('data-cycle') === cycle) {
                btn.classList.add('active');
            } else {
                btn.classList.remove('active');
            }
        });

        // Update period text on legacy pricing cards cleanly
        var pricePeriods = document.querySelectorAll('.pricing-card .price-period');
        pricePeriods.forEach(function (el) {
            el.textContent = (cycle === 'yearly')
                ? 'per month (billed yearly — 2 Months Free)'
                : 'per month (monthly billing)';
        });

        // Update dynamic pricing cards (.plan-price-box)
        var planBoxes = document.querySelectorAll('.plan-price-box[data-inr-monthly]');
        planBoxes.forEach(function (box) {
            var monthlyInr = parseFloat(box.getAttribute('data-inr-monthly') || '0');
            var origInr = parseFloat(box.getAttribute('data-inr-original') || '0');
            var symbolEl = box.querySelector('.plan-currency');
            var amountEl = box.querySelector('.plan-amount');
            var subPeriodEl = box.querySelector('.plan-sub-period');
            var origCurrEl = box.querySelector('.orig-currency');
            var origAmtEl = box.querySelector('.orig-amount');
            var cardEl = box.closest('.pricing-card');
            var saveBadgeEl = cardEl ? cardEl.querySelector('.save-badge-text') : null;
            var savePillContainer = cardEl ? cardEl.querySelector('.plan-save-pill') : null;

            if (!symbolEl || !amountEl) return;

            var sym = getCurrencySymbol();
            var unitMonthly = convertFromInr(monthlyInr);
            var unitOrig = origInr > 0 ? convertFromInr(origInr) : 0;

            if (origCurrEl) origCurrEl.textContent = sym;
            if (origAmtEl && unitOrig > 0) origAmtEl.textContent = formatConvertedNumber(unitOrig);

            if (cycle === 'monthly') {
                symbolEl.textContent = sym;
                amountEl.textContent = formatConvertedNumber(unitMonthly);
                if (subPeriodEl) {
                    if (unitOrig > unitMonthly) {
                        var monthlyDiff = unitOrig - unitMonthly;
                        subPeriodEl.innerHTML = 'Regular ' + sym + formatConvertedNumber(unitOrig) + ' / mo &mdash; Save ' + sym + formatConvertedNumber(monthlyDiff) + ' / mo';
                    } else {
                        subPeriodEl.innerHTML = '<span class="text-secondary fw-normal">Flexible &mdash; cancel anytime</span>';
                    }
                }
                if (saveBadgeEl) {
                    var annualSave = unitMonthly * 2;
                    saveBadgeEl.textContent = 'Pay yearly to save ' + sym + formatConvertedNumber(annualSave) + ' (17% off)';
                }
                if (savePillContainer) {
                    savePillContainer.style.opacity = '0.85';
                }
            } else {
                var totalDisplay = unitMonthly * 10;
                var normalDisplay = unitMonthly * 12;
                var saveDisplay = normalDisplay - totalDisplay;
                var effectiveDisplay = Math.round(totalDisplay / 12);

                symbolEl.textContent = sym;
                amountEl.textContent = formatConvertedNumber(effectiveDisplay);
                if (subPeriodEl) {
                    subPeriodEl.innerHTML = 'Billed ' + sym + formatConvertedNumber(totalDisplay) + ' / year <span class="text-muted text-decoration-line-through fw-normal ms-1">(' + sym + formatConvertedNumber(normalDisplay) + ')</span>';
                }
                if (saveBadgeEl) {
                    saveBadgeEl.textContent = 'Save ' + sym + formatConvertedNumber(saveDisplay) + ' &mdash; 2 months free (17% off)';
                }
                if (savePillContainer) {
                    savePillContainer.style.opacity = '1';
                }
            }
        });
    }

    window.refreshSlsPricingCycle = function () {
        var activeBtn = document.querySelector('.billing-cycle-btn.active');
        applyCycle(activeBtn ? activeBtn.getAttribute('data-cycle') : 'yearly');
    };

    cycleBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            var selectedCycle = btn.getAttribute('data-cycle') || 'yearly';
            applyCycle(selectedCycle);
        });
    });

    // Apply initial active state
    var activeBtn = document.querySelector('.billing-cycle-btn.active');
    applyCycle(activeBtn ? activeBtn.getAttribute('data-cycle') : 'yearly');
}

/**
 * Global Currency Switcher (INR / USD) in Top Announcement Bar
 */
function initCurrencySwitcher() {
    var currencyBtns = document.querySelectorAll('.currency-toggle-btn[data-currency]');

    function applyCurrency(currency) {
        window.slsCurrency = (currency === 'USD') ? 'USD' : 'INR';
        localStorage.setItem('sls_currency', window.slsCurrency);

        currencyBtns.forEach(function (btn) {
            if (btn.getAttribute('data-currency') === window.slsCurrency) {
                btn.classList.add('active');
                btn.setAttribute('aria-pressed', 'true');
            } else {
                btn.classList.remove('active');
                btn.setAttribute('aria-pressed', 'false');
            }
        });

        // Update static INR spans (.currency-val[data-inr])
        document.querySelectorAll('.currency-val[data-inr]').forEach(function (el) {
            var inrVal = parseFloat(el.getAttribute('data-inr') || '0');
            el.textContent = formatSlsMoney(inrVal, true);
        });

        // Update any select option labels containing ₹ amounts
        document.querySelectorAll('select option').forEach(function (opt) {
            if (!opt.hasAttribute('data-inr-template') && opt.textContent.indexOf('₹') !== -1) {
                opt.setAttribute('data-inr-template', opt.textContent);
            }
            var tpl = opt.getAttribute('data-inr-template');
            if (tpl) {
                opt.textContent = tpl.replace(/₹([\d,]+(?:\.\d+)?)/g, function (match, numStr) {
                    var inr = parseFloat(numStr.replace(/,/g, ''));
                    return isNaN(inr) ? match : formatSlsMoney(inr, true);
                });
            }
        });

        if (typeof window.refreshSlsPricingCycle === 'function') {
            window.refreshSlsPricingCycle();
        }
        if (typeof window.refreshSlsCalculator === 'function') {
            window.refreshSlsCalculator();
        }
    }

    window.refreshSlsPricing = function () {
        applyCurrency(window.slsCurrency);
    };

    currencyBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            var chosen = btn.getAttribute('data-currency') || 'INR';
            applyCurrency(chosen);
        });
    });

    applyCurrency(window.slsCurrency);
}

/**
 * Inquiry & Consultation Forms -> POST /Home/SubmitInquiry (Company Email)
 */
function initInquiryForms() {
    var forms = document.querySelectorAll('.sls-inquiry-form');
    if (!forms.length) return;

    forms.forEach(function (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();

            var formType = form.getAttribute('data-form-type') || 'Website Inquiry';
            var alertId = form.getAttribute('data-alert-id');
            var alertEl = alertId ? document.getElementById(alertId) : null;
            var submitBtn = form.querySelector('button[type="submit"]');
            var originalBtnHtml = submitBtn ? submitBtn.innerHTML : '';

            var formData = new FormData(form);
            var payload = {
                formType: formType,
                fullName: (formData.get('FullName') || '').toString().trim(),
                email: (formData.get('Email') || '').toString().trim(),
                phone: (formData.get('Phone') || '').toString().trim(),
                company: (formData.get('Company') || '').toString().trim(),
                message: (formData.get('Message') || '').toString().trim(),
                extraFields: {}
            };

            var mailLines = [
                'Form: ' + formType,
                'Full Name: ' + payload.fullName,
                'Email: ' + payload.email
            ];
            if (payload.phone) mailLines.push('Phone: ' + payload.phone);
            if (payload.company) mailLines.push('Company: ' + payload.company);

            formData.forEach(function (value, key) {
                if (['FullName', 'Email', 'Phone', 'Company', 'Message'].indexOf(key) === -1) {
                    var strVal = (value || '').toString().trim();
                    if (strVal) {
                        payload.extraFields[key] = strVal;
                        mailLines.push(key + ': ' + strVal);
                    }
                }
            });

            if (payload.message) {
                mailLines.push('');
                mailLines.push('Details / Message:');
                mailLines.push(payload.message);
            }

            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>Sending...';
            }

            fetch('/Home/SubmitInquiry', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            })
                .then(function (resp) { return resp.json(); })
                .then(function (data) {
                    var targetEmail = (data && data.companyEmail) ? data.companyEmail : 'contact@superlinuxservers.com';
                    if (alertEl) {
                        var subject = encodeURIComponent('[SuperLinuxServers] ' + formType + ' - ' + payload.fullName);
                        var body = encodeURIComponent(mailLines.join('\n'));
                        var mailtoUrl = 'mailto:' + targetEmail + '?subject=' + subject + '&body=' + body;

                        alertEl.classList.remove('d-none', 'alert-danger');
                        alertEl.classList.add('alert-success');
                        alertEl.innerHTML = '<i class="bi bi-check-circle-fill me-2"></i><strong>Thank you!</strong> Your ' + formType + ' has been submitted to <strong>' + targetEmail + '</strong>.' +
                            (!data.smtpSent ? ' <a href="' + mailtoUrl + '" class="alert-link ms-2 text-decoration-underline">Open in Email App</a>' : '');
                        alertEl.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    }
                    form.reset();
                })
                .catch(function () {
                    var mailtoUrl = 'mailto:contact@superlinuxservers.com?subject=' +
                        encodeURIComponent('[SuperLinuxServers] ' + formType + ' - ' + payload.fullName) +
                        '&body=' + encodeURIComponent(mailLines.join('\n'));
                    window.location.href = mailtoUrl;
                })
                .finally(function () {
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        submitBtn.innerHTML = originalBtnHtml;
                    }
                });
        });
    });
}
