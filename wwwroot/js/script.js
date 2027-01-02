/**
 * SuperLinuxServers.com - Master Client JavaScript
 * Branding: Powerful Linux Servers. Built for Your Business.
 * Compatible with Bootstrap 5 & ASP.NET Core MVC
 */

window.slsCurrency = localStorage.getItem('sls_currency') || 'INR';
window.slsUsdDivisor = 75;

function getCurrencySymbol() {
    return window.slsCurrency === 'USD' ? '$' : '₹';
}

function convertFromInr(inrAmount) {
    if (window.slsCurrency === 'USD') {
        return Math.round((inrAmount / window.slsUsdDivisor) * 10) / 10;
    }
    return Math.round(inrAmount);
}

function formatConvertedNumber(convertedAmount) {
    if (window.slsCurrency === 'USD') {
        return Number(convertedAmount).toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }
    return Math.round(convertedAmount).toLocaleString('en-IN');
}

function formatSlsMoneyHtml(convertedAmount) {
    return '<span class="sls-curr-sym">' + getCurrencySymbol() + '</span>' + formatConvertedNumber(convertedAmount);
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
    var periodLabelEl = document.getElementById('calc-period-label');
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
                badge: 'Plan 1 · Small Biz',
                disk: '2 x 500 GB SATA Hard Disks',
                port: '100 Mbps Port Speed',
                ips: '2 Dedicated IP Addresses'
            };
        }
        if (cpu === 4 && ram === 16 && bw === 10) {
            return {
                badge: 'Plan 2 · SME',
                disk: '2 x 500 GB SATA Hard Disks',
                port: '100 Mbps Port Speed',
                ips: '2 Dedicated IP Addresses'
            };
        }
        if (cpu === 4 && ram === 32 && bw === 10) {
            return {
                badge: 'Plan 3 · Corporate',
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
        var unitOrigMonthly = (window.slsCurrency === 'USD') ? (unitMonthly * 1.25) : Math.round(unitMonthly * 1.25);
        var sym = getCurrencySymbol();

        var displayConverted = unitMonthly;
        if (currentCalcCycle === 'yearly') {
            var annualTotal = unitMonthly * 10;
            var origAnnual = unitOrigMonthly * 10;
            var annualSave = origAnnual - annualTotal;
            var monthlyEquiv = (window.slsCurrency === 'USD') ? (annualTotal / 12) : Math.round(annualTotal / 12);
            displayConverted = annualTotal;
            if (periodLabelEl) periodLabelEl.textContent = '/ year';
            if (yearlyNoteEl) {
                yearlyNoteEl.innerHTML = '<i class="bi bi-check-circle me-1"></i> ' + formatSlsMoneyHtml(monthlyEquiv) + ' / month &bull; Save ' + formatSlsMoneyHtml(annualSave) + ' / year';
            }
            if (discountBadge) discountBadge.classList.remove('d-none');
        } else {
            if (periodLabelEl) periodLabelEl.textContent = '/ month';
            if (discountBadge) discountBadge.classList.add('d-none');
        }

        if (calcSymbolEl) calcSymbolEl.textContent = sym;
        if (calcPriceEl) calcPriceEl.textContent = formatConvertedNumber(displayConverted);

        if (calcApplyBtn) {
            var specsStr = meta.badge + ' (' + cpuLabel + ', ' + ramStr + ', ' + meta.disk + ', ' + bw + ' TB Bandwidth/mo, ' + meta.port + ', ' + meta.ips + ')';
            var activePriceStr = (window.slsCurrency === 'USD') ? Number(displayConverted).toFixed(2) : String(Math.round(displayConverted));
            calcApplyBtn.href = '/Contact?service=Dedicated' +
                '&specs=' + encodeURIComponent(specsStr) +
                '&price=' + encodeURIComponent(activePriceStr) +
                '&currency=' + encodeURIComponent(window.slsCurrency) +
                '&billing=' + encodeURIComponent(currentCalcCycle) +
                '#contact-form';
        }
    }

    window.refreshSlsCalculator = updateCalculatorPrice;

    [cpuSlider, ramSlider, storageSlider].forEach(function (slider) {
        slider.addEventListener('input', updateCalculatorPrice);
    });

    updateCalculatorPrice();
}

/**
 * Automatically pre-fill Contact Form when directed from Pricing Cards or Calculator
 */
function initContactPrefill() {
    if (!window.location.search) return;

    var urlParams = new URLSearchParams(window.location.search);
    var specsParam = urlParams.get('specs');
    var priceParam = urlParams.get('price');
    var serviceParam = urlParams.get('service');
    var billingParam = (urlParams.get('billing') || 'monthly').toLowerCase();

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
        if (msgArea) {
            var currencyParam = (urlParams.get('currency') || 'INR').toUpperCase();
            var curSym = currencyParam === 'USD' ? '$' : '₹';
            var periodWord = billingParam === 'yearly' ? 'year' : 'month';
            var numVal = priceParam ? Number(priceParam) : NaN;
            var formattedNum = !isNaN(numVal)
                ? (currencyParam === 'USD'
                    ? numVal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
                    : Math.round(numVal).toLocaleString('en-IN'))
                : '';
            var rateLine = formattedNum ? '\nEstimated Rate: ' + curSym + formattedNum + '/' + periodWord + ' (' + currencyParam + ')' : '';
            msgArea.value = 'Hello SuperLinuxServers team,\n\nI configured/selected: ' + specsParam + '.' + rateLine + '\nPlease provide provisioning details and deployment quote.';
        }

        var contactSection = document.getElementById('contact-form') || document.getElementById('get-started');
        if (contactSection) {
            setTimeout(function () {
                contactSection.scrollIntoView({ behavior: 'smooth' });
            }, 300);
        }
    }
}

/**
 * Billing Cycle Switcher (Monthly / Yearly - Save 20%) in Pricing Sections
 */
function initPricingCycleToggle() {
    var cycleBtns = document.querySelectorAll('.billing-cycle-btn');
    if (!cycleBtns.length) return;

    function updateBenefitStrip(cycle) {
        var chip1 = document.getElementById('benefit-chip-1');
        var chip2 = document.getElementById('benefit-chip-2');
        var chip3 = document.getElementById('benefit-chip-3');
        if (!chip1 || !chip2 || !chip3) return;

        // Top plan = CORPORATE (Monthly INR 13,998)
        var topMonthly = convertFromInr(13998);
        var topOrigMonthly = (window.slsCurrency === 'USD') ? (topMonthly * 1.25) : Math.round(topMonthly * 1.25);

        if (cycle === 'yearly') {
            var topAnnual = topMonthly * 10;
            var topOrigAnnual = topOrigMonthly * 10;
            var topAnnualSave = topOrigAnnual - topAnnual;
            chip1.innerHTML = '<i class="bi bi-gift-fill text-danger"></i> Pay for 10 months, use for 12 (2 Months Free)';
            chip2.innerHTML = '<i class="bi bi-cash-stack text-success"></i> Save up to ' + formatSlsMoneyHtml(topAnnualSave) + '/yr on CORPORATE';
            chip3.innerHTML = '<i class="bi bi-shield-lock-fill text-danger"></i> Lock in your price for a full year';
        } else {
            var topMonthlySave = topOrigMonthly - topMonthly;
            chip1.innerHTML = '<i class="bi bi-calendar-check text-danger"></i> Flexible month-to-month billing';
            chip2.innerHTML = '<i class="bi bi-cash-stack text-success"></i> Save up to ' + formatSlsMoneyHtml(topMonthlySave) + '/mo on CORPORATE';
            chip3.innerHTML = '<i class="bi bi-sliders text-danger"></i> Scale or cancel anytime &mdash; no lock-in';
        }
    }

    function applyCycle(cycle) {
        cycleBtns.forEach(function (btn) {
            if (btn.getAttribute('data-cycle') === cycle) {
                btn.classList.add('active');
            } else {
                btn.classList.remove('active');
            }
        });

        updateBenefitStrip(cycle);

        // Update dynamic pricing cards (.plan-price-box)
        var planBoxes = document.querySelectorAll('.plan-price-box[data-inr-monthly]');
        planBoxes.forEach(function (box) {
            var monthlyInr = parseFloat(box.getAttribute('data-inr-monthly') || '0');
            var symbolEl = box.querySelector('.plan-currency');
            var amountEl = box.querySelector('.plan-amount');
            var periodEl = box.querySelector('.plan-period');
            var subPeriodEl = box.querySelector('.plan-sub-period');
            var origCurrEl = box.querySelector('.orig-currency');
            var origAmtEl = box.querySelector('.orig-amount');
            var cardEl = box.closest('.pricing-card');
            var buyBtn = cardEl ? cardEl.querySelector('.plan-buy-btn') : null;

            if (!symbolEl || !amountEl) return;

            var sym = getCurrencySymbol();
            var unitMonthly = convertFromInr(monthlyInr);
            var unitOrigMonthly = (window.slsCurrency === 'USD') ? (unitMonthly * 1.25) : Math.round(unitMonthly * 1.25);

            var activePrice = unitMonthly;
            if (cycle === 'monthly') {
                symbolEl.textContent = sym;
                amountEl.textContent = formatConvertedNumber(unitMonthly);
                if (periodEl) periodEl.textContent = '/ month';
                if (origCurrEl) origCurrEl.textContent = sym;
                if (origAmtEl) origAmtEl.textContent = formatConvertedNumber(unitOrigMonthly);

                if (subPeriodEl) {
                    subPeriodEl.classList.remove('d-none');
                    subPeriodEl.innerHTML = 'Billed monthly &bull; Switch to Yearly for 20% off';
                }
                activePrice = unitMonthly;
            } else {
                var annualDiscounted = unitMonthly * 10;
                var origAnnual = unitOrigMonthly * 10;

                symbolEl.textContent = sym;
                amountEl.textContent = formatConvertedNumber(annualDiscounted);
                if (periodEl) periodEl.textContent = '/ year';
                if (origCurrEl) origCurrEl.textContent = sym;
                if (origAmtEl) origAmtEl.textContent = formatConvertedNumber(origAnnual);

                if (subPeriodEl) {
                    subPeriodEl.classList.add('d-none');
                    subPeriodEl.innerHTML = '';
                }
                activePrice = annualDiscounted;
            }

            if (buyBtn) {
                var svc = buyBtn.getAttribute('data-plan-service') || 'Dedicated';
                var spc = buyBtn.getAttribute('data-plan-specs') || '';
                var priceStr = (window.slsCurrency === 'USD') ? Number(activePrice).toFixed(2) : String(Math.round(activePrice));
                buyBtn.href = '/Contact?service=' + encodeURIComponent(svc) +
                    '&specs=' + encodeURIComponent(spc) +
                    '&price=' + encodeURIComponent(priceStr) +
                    '&currency=' + encodeURIComponent(window.slsCurrency) +
                    '&billing=' + encodeURIComponent(cycle) +
                    '#contact-form';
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
            el.innerHTML = formatSlsMoneyHtml(convertFromInr(inrVal));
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
 * Validate and normalize international phone numbers (all countries, default India +91)
 * to E.164 using libphonenumber-js
 */
var SLS_PHONE_PLACEHOLDERS = {
    IN: '98765 43210',
    US: '(213) 373-4253',
    GB: '020 7946 0958',
    AE: '50 123 4567',
    SG: '9123 4567',
    AU: '0412 345 678',
    CA: '(416) 555-0199'
};

var SLS_REGION_DISPLAY = (typeof Intl !== 'undefined' && typeof Intl.DisplayNames === 'function')
    ? new Intl.DisplayNames(['en'], { type: 'region' })
    : null;

function getPhoneCountryName(countryCode) {
    if (!countryCode) return '';
    try {
        return (SLS_REGION_DISPLAY ? SLS_REGION_DISPLAY.of(countryCode) : countryCode) || countryCode;
    } catch (_) {
        return countryCode;
    }
}

function getPhoneCountryLabel(countryCode) {
    var callingCode = (typeof window.libphonenumber !== 'undefined' && typeof window.libphonenumber.getCountryCallingCode === 'function')
        ? window.libphonenumber.getCountryCallingCode(countryCode)
        : '';
    var name = getPhoneCountryName(countryCode);
    return callingCode ? (name + ' (+' + callingCode + ')') : name;
}

function getPhoneExample(countryCode) {
    if (typeof window.SLS_PHONE_EXAMPLES === 'object' && window.SLS_PHONE_EXAMPLES && window.SLS_PHONE_EXAMPLES[countryCode]) {
        return window.SLS_PHONE_EXAMPLES[countryCode];
    }
    return SLS_PHONE_PLACEHOLDERS[countryCode] || '';
}

function getPhonePlaceholder(countryCode) {
    return getPhoneExample(countryCode) || 'Enter phone number';
}

function populatePhoneCountrySelect(selectEl) {
    if (!selectEl ||
        typeof window.libphonenumber === 'undefined' ||
        typeof window.libphonenumber.getCountries !== 'function' ||
        typeof window.libphonenumber.getCountryCallingCode !== 'function') {
        return;
    }

    var previousVal = selectEl.value || 'IN';
    var countries = window.libphonenumber.getCountries().map(function (code) {
        var callingCode = window.libphonenumber.getCountryCallingCode(code);
        var name = getPhoneCountryName(code);
        return { code: code, name: name, callingCode: callingCode, label: name + ' (+' + callingCode + ')' };
    });

    countries.sort(function (a, b) {
        return a.name.localeCompare(b.name);
    });

    var fragment = document.createDocumentFragment();
    countries.forEach(function (item) {
        var opt = document.createElement('option');
        opt.value = item.code;
        opt.textContent = item.label;
        if (item.code === previousVal) {
            opt.selected = true;
        }
        fragment.appendChild(opt);
    });

    selectEl.innerHTML = '';
    selectEl.appendChild(fragment);
    if (!selectEl.value) {
        selectEl.value = 'IN';
    }
}

function sanitizePhoneDisplayInput(raw) {
    return String(raw || '')
        .trim()
        // Keep optional leading '+' while collapsing spaces, dashes, dots, and parentheses cleanly
        .replace(/[().\-\s]+/g, ' ')
        .trim();
}

function validateAndNormalizePhone(rawInput, countryCode) {
    var region = (countryCode || 'IN').toUpperCase();
    var trimmed = String(rawInput || '').trim();

    if (typeof window.libphonenumber === 'undefined' ||
        typeof window.libphonenumber.parsePhoneNumberFromString !== 'function') {
        return { valid: false, empty: !trimmed, error: 'Phone validation library failed to load. Please refresh the page.' };
    }

    var allCountries = (typeof window.libphonenumber.getCountries === 'function')
        ? window.libphonenumber.getCountries()
        : ['IN', 'US'];
    if (allCountries.indexOf(region) === -1) {
        region = 'IN';
    }

    var selectedLabel = getPhoneCountryLabel(region);
    var example = getPhoneExample(region);

    if (!trimmed) {
        return {
            valid: false,
            empty: true,
            error: 'Phone number is required' + (example ? ' (e.g., ' + example + ' for ' + selectedLabel + ').' : '.')
        };
    }

    if (!/^[+\d\s().\-]+$/.test(trimmed)) {
        return {
            valid: false,
            empty: false,
            error: 'Phone number can only contain digits, spaces, dashes, parentheses, and a leading +' + (example ? ' (e.g., ' + example + ').' : '.')
        };
    }

    var cleaned = sanitizePhoneDisplayInput(trimmed);
    var parsed = window.libphonenumber.parsePhoneNumberFromString(cleaned, region);

    if (!parsed || !parsed.isValid()) {
        return {
            valid: false,
            empty: false,
            error: 'Please enter a valid ' + selectedLabel + ' phone number' + (example ? ' (e.g., ' + example + ').' : '.')
        };
    }

    if (parsed.country && parsed.country !== region) {
        var detectedLabel = getPhoneCountryLabel(parsed.country);
        return {
            valid: false,
            empty: false,
            error: 'This number belongs to ' + detectedLabel + ', not ' + selectedLabel + '.' + (example ? ' Example: ' + example + '.' : ' Please select the matching country code.')
        };
    }

    return {
        valid: true,
        empty: false,
        country: parsed.country || region,
        e164: parsed.format('E.164'),
        error: ''
    };
}

/**
 * Upgrade a populated <select class="sls-phone-country"> into a searchable dropdown
 * while keeping the original <select> synced as the form's source of truth.
 */
function initSearchablePhoneCountryDropdown(selectEl) {
    if (!selectEl || selectEl.dataset.searchableReady === '1') return null;
    var group = selectEl.closest('.sls-phone-group');
    if (!group) return null;

    selectEl.dataset.searchableReady = '1';

    var items = Array.prototype.slice.call(selectEl.options).map(function (opt) {
        var code = opt.value;
        var label = opt.textContent || code;
        var dialMatch = label.match(/\(\+\d+\)/);
        var dial = dialMatch ? dialMatch[0].replace(/[()]/g, '') : '';
        return {
            code: code,
            label: label,
            dial: dial,
            searchText: (label + ' ' + code + ' ' + dial.replace('+', '')).toLowerCase()
        };
    });

    // Hide native select while preserving it for FormData / events
    selectEl.classList.add('d-none');

    var wrapper = document.createElement('div');
    wrapper.className = 'sls-country-picker';

    var toggleBtn = document.createElement('button');
    toggleBtn.type = 'button';
    toggleBtn.className = 'form-select py-2 sls-country-picker-toggle';
    toggleBtn.setAttribute('aria-haspopup', 'listbox');
    toggleBtn.setAttribute('aria-expanded', 'false');
    toggleBtn.setAttribute('aria-label', 'Select country code');

    var labelSpan = document.createElement('span');
    labelSpan.className = 'sls-country-picker-label';
    toggleBtn.appendChild(labelSpan);

    var menu = document.createElement('div');
    menu.className = 'sls-country-picker-menu d-none';
    menu.setAttribute('role', 'listbox');

    var searchWrap = document.createElement('div');
    searchWrap.className = 'sls-country-picker-search';

    var searchInput = document.createElement('input');
    searchInput.type = 'search';
    searchInput.className = 'form-control form-control-sm';
    searchInput.placeholder = 'Search country or code...';
    searchInput.autocomplete = 'off';
    searchInput.setAttribute('aria-label', 'Search country or dial code');
    searchWrap.appendChild(searchInput);

    var listEl = document.createElement('div');
    listEl.className = 'sls-country-picker-list';

    menu.appendChild(searchWrap);
    menu.appendChild(listEl);
    wrapper.appendChild(toggleBtn);
    wrapper.appendChild(menu);

    group.insertBefore(wrapper, selectEl);

    function syncLabel() {
        var current = items.find(function (it) { return it.code === selectEl.value; }) || items[0];
        if (current) {
            labelSpan.textContent = current.label;
            toggleBtn.title = current.label;
        }
    }

    function renderList(query) {
        var q = String(query || '').trim().toLowerCase();
        var filtered = !q ? items : items.filter(function (it) {
            return it.searchText.indexOf(q) !== -1;
        });

        listEl.innerHTML = '';
        if (!filtered.length) {
            var empty = document.createElement('div');
            empty.className = 'sls-country-picker-empty';
            empty.textContent = 'No matching country';
            listEl.appendChild(empty);
            return [];
        }

        var fragment = document.createDocumentFragment();
        filtered.forEach(function (it) {
            var btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'sls-country-picker-option' + (it.code === selectEl.value ? ' active' : '');
            btn.setAttribute('role', 'option');
            btn.setAttribute('aria-selected', it.code === selectEl.value ? 'true' : 'false');
            btn.textContent = it.label;
            btn.addEventListener('click', function () {
                selectEl.value = it.code;
                syncLabel();
                closeMenu();
                selectEl.dispatchEvent(new Event('change', { bubbles: true }));
            });
            fragment.appendChild(btn);
        });
        listEl.appendChild(fragment);
        return filtered;
    }

    function openMenu() {
        // Close any other open country dropdown on the page
        document.querySelectorAll('.sls-country-picker-menu:not(.d-none)').forEach(function (other) {
            if (other !== menu) {
                other.classList.add('d-none');
                var otherToggle = other.parentElement ? other.parentElement.querySelector('.sls-country-picker-toggle') : null;
                if (otherToggle) otherToggle.setAttribute('aria-expanded', 'false');
            }
        });

        menu.classList.remove('d-none');
        toggleBtn.setAttribute('aria-expanded', 'true');
        searchInput.value = '';
        renderList('');

        // Scroll active country into view
        var activeBtn = listEl.querySelector('.sls-country-picker-option.active');
        if (activeBtn && typeof activeBtn.scrollIntoView === 'function') {
            activeBtn.scrollIntoView({ block: 'nearest' });
        }

        setTimeout(function () {
            searchInput.focus();
        }, 0);
    }

    function closeMenu() {
        menu.classList.add('d-none');
        toggleBtn.setAttribute('aria-expanded', 'false');
    }

    toggleBtn.addEventListener('click', function () {
        if (menu.classList.contains('d-none')) {
            openMenu();
        } else {
            closeMenu();
        }
    });

    searchInput.addEventListener('input', function () {
        renderList(searchInput.value);
    });

    searchInput.addEventListener('keydown', function (ev) {
        if (ev.key === 'Escape') {
            ev.preventDefault();
            closeMenu();
            toggleBtn.focus();
        } else if (ev.key === 'Enter') {
            ev.preventDefault();
            var firstOpt = listEl.querySelector('.sls-country-picker-option');
            if (firstOpt) firstOpt.click();
        }
    });

    wrapper.addEventListener('keydown', function (ev) {
        if (ev.key === 'Escape' && !menu.classList.contains('d-none')) {
            ev.preventDefault();
            closeMenu();
            toggleBtn.focus();
        }
    });

    document.addEventListener('click', function (ev) {
        if (!wrapper.contains(ev.target)) {
            closeMenu();
        }
    });

    selectEl.addEventListener('change', syncLabel);
    syncLabel();

    return { sync: syncLabel, close: closeMenu };
}

/**
 * Inquiry & Consultation Forms -> POST /Home/SubmitInquiry (Company Email)
 */
function initInquiryForms() {
    var forms = document.querySelectorAll('.sls-inquiry-form');
    if (!forms.length) return;

    forms.forEach(function (form) {
        var nameInput = form.querySelector('input[name="FullName"]');
        var emailInput = form.querySelector('input[name="Email"]');
        var phoneCountrySelect = form.querySelector('.sls-phone-country');
        var phoneInput = form.querySelector('input[name="Phone"]');
        var phoneErrorEl = form.querySelector('.sls-phone-error');
        var lastPhoneE164 = '';

        function showPhoneError(message) {
            if (phoneInput) {
                phoneInput.classList.add('is-invalid');
                phoneInput.classList.remove('is-valid');
                phoneInput.setAttribute('aria-invalid', 'true');
            }
            if (phoneErrorEl) {
                phoneErrorEl.textContent = message;
                phoneErrorEl.classList.remove('d-none');
                phoneErrorEl.classList.add('d-block');
            }
        }

        function clearPhoneError(markValid) {
            if (phoneInput) {
                phoneInput.classList.remove('is-invalid');
                phoneInput.removeAttribute('aria-invalid');
                if (markValid) {
                    phoneInput.classList.add('is-valid');
                } else {
                    phoneInput.classList.remove('is-valid');
                }
            }
            if (phoneErrorEl) {
                phoneErrorEl.textContent = '';
                phoneErrorEl.classList.add('d-none');
                phoneErrorEl.classList.remove('d-block');
            }
        }

        function validateNameField() {
            if (!nameInput) return true;
            var noDigits = nameInput.value.replace(/[0-9]/g, '');
            if (noDigits !== nameInput.value) {
                nameInput.value = noDigits;
            }
            var trimmed = noDigits.trim();
            var letterCount = trimmed.replace(/[^A-Za-z]/g, '').length;
            if (!trimmed) {
                nameInput.setCustomValidity('Full name is required.');
                return false;
            }
            if (/\d/.test(trimmed)) {
                nameInput.setCustomValidity('Name cannot contain numbers.');
                return false;
            }
            if (letterCount < 3) {
                nameInput.setCustomValidity('Name must contain at least 3 letters.');
                return false;
            }
            nameInput.setCustomValidity('');
            return true;
        }

        function validatePhoneField(showEmptyError) {
            if (!phoneInput) return true;
            var region = phoneCountrySelect ? phoneCountrySelect.value : 'IN';
            var result = validateAndNormalizePhone(phoneInput.value, region);
            if (!result.valid) {
                lastPhoneE164 = '';
                phoneInput.setCustomValidity(result.error);
                if (!result.empty || showEmptyError) {
                    showPhoneError(result.error);
                } else {
                    clearPhoneError(false);
                }
                return false;
            }
            lastPhoneE164 = result.e164;
            phoneInput.setCustomValidity('');
            clearPhoneError(true);
            return true;
        }

        function validateEmailField() {
            if (!emailInput) return true;
            var val = emailInput.value.trim();
            if (!val) {
                emailInput.setCustomValidity('Email address is required.');
                return false;
            }
            if (!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(val)) {
                emailInput.setCustomValidity('Please enter a valid email address with @ (e.g. name@company.com).');
                return false;
            }
            emailInput.setCustomValidity('');
            return true;
        }

        if (nameInput) nameInput.addEventListener('input', validateNameField);
        if (emailInput) emailInput.addEventListener('input', validateEmailField);

        var phoneCountryPicker = null;
        if (phoneCountrySelect && phoneInput) {
            populatePhoneCountrySelect(phoneCountrySelect);
            phoneCountryPicker = initSearchablePhoneCountryDropdown(phoneCountrySelect);
            phoneInput.placeholder = getPhonePlaceholder(phoneCountrySelect.value || 'IN');

            phoneCountrySelect.addEventListener('change', function () {
                phoneInput.placeholder = getPhonePlaceholder(phoneCountrySelect.value || 'IN');
                if (phoneInput.value.trim()) {
                    validatePhoneField(false);
                } else {
                    phoneInput.setCustomValidity('');
                    clearPhoneError(false);
                }
            });
        }

        if (phoneInput) {
            phoneInput.addEventListener('blur', function () {
                if (phoneInput.value.trim()) {
                    validatePhoneField(false);
                }
            });
            phoneInput.addEventListener('input', function () {
                if (phoneInput.classList.contains('is-invalid')) {
                    validatePhoneField(false);
                } else {
                    phoneInput.setCustomValidity('');
                    clearPhoneError(false);
                }
            });
        }

        form.addEventListener('submit', function (e) {
            e.preventDefault();

            var okName = validateNameField();
            var okEmail = validateEmailField();
            var okPhone = validatePhoneField(true);
            if (!okName || !okEmail || !okPhone || !form.reportValidity()) {
                return;
            }

            var formType = form.getAttribute('data-form-type') || 'Website Inquiry';
            var alertId = form.getAttribute('data-alert-id');
            var alertEl = alertId ? document.getElementById(alertId) : null;
            var submitBtn = form.querySelector('button[type="submit"]');
            var originalBtnHtml = submitBtn ? submitBtn.innerHTML : '';

            var formData = new FormData(form);
            var tokenInput = form.querySelector('input[name="__RequestVerificationToken"]');
            var antiForgeryToken = tokenInput ? tokenInput.value : '';
            var consentInput = form.querySelector('input[type="checkbox"][id$="Consent"]');
            var marketingConsent = consentInput ? Boolean(consentInput.checked) : false;

            var payload = {
                formType: formType,
                fullName: (formData.get('FullName') || '').toString().trim(),
                email: (formData.get('Email') || '').toString().trim(),
                phone: lastPhoneE164 || (formData.get('Phone') || '').toString().trim(),
                company: (formData.get('Company') || '').toString().trim(),
                message: (formData.get('Message') || '').toString().trim(),
                marketingConsent: marketingConsent,
                extraFields: {}
            };

            var mailLines = [
                'Form: ' + formType,
                'Full Name: ' + payload.fullName,
                'Email: ' + payload.email
            ];
            if (payload.phone) mailLines.push('Phone: ' + payload.phone);
            if (payload.company) mailLines.push('Company: ' + payload.company);
            mailLines.push('Marketing Consent: ' + (marketingConsent ? 'Yes' : 'No'));

            formData.forEach(function (value, key) {
                if (['FullName', 'Email', 'Phone', 'PhoneCountry', 'Company', 'Message', '__RequestVerificationToken'].indexOf(key) === -1) {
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

            var headers = { 'Content-Type': 'application/json' };
            if (antiForgeryToken) {
                headers['RequestVerificationToken'] = antiForgeryToken;
            }

            function escapeHtml(str) {
                return String(str || '')
                    .replace(/&/g, '&amp;')
                    .replace(/</g, '&lt;')
                    .replace(/>/g, '&gt;')
                    .replace(/"/g, '&quot;')
                    .replace(/'/g, '&#39;');
            }

            fetch('/Home/SubmitInquiry', {
                method: 'POST',
                headers: headers,
                body: JSON.stringify(payload)
            })
                .then(function (resp) {
                    return resp.text().then(function (text) {
                        var data = null;
                        if (text) {
                            try { data = JSON.parse(text); } catch (_) { data = null; }
                        }
                        return { ok: resp.ok, status: resp.status, data: data };
                    });
                })
                .then(function (result) {
                    var data = result.data;

                    if (!result.ok || !data || !data.success) {
                        if (data && data.errors && data.errors.Phone) {
                            showPhoneError(data.errors.Phone);
                        }
                        var errorMsg = 'Unable to submit your request. Please check your details and try again.';
                        if (result.status === 429) {
                            errorMsg = 'Too many requests submitted. Please wait a few minutes and try again.';
                        } else if (data && data.errors && typeof data.errors === 'object') {
                            var errorList = Object.keys(data.errors).map(function (k) {
                                return '<li>' + escapeHtml(data.errors[k]) + '</li>';
                            }).join('');
                            if (errorList) {
                                errorMsg = '<ul class="mb-0 ps-3">' + errorList + '</ul>';
                            }
                        } else if (data && data.error) {
                            errorMsg = escapeHtml(data.error);
                        }

                        if (alertEl) {
                            alertEl.classList.remove('d-none', 'alert-success');
                            alertEl.classList.add('alert-danger');
                            alertEl.innerHTML = '<i class="bi bi-exclamation-triangle-fill me-2"></i><strong>Please fix the following:</strong><div class="mt-1">' + errorMsg + '</div>';
                            alertEl.scrollIntoView({ behavior: 'smooth', block: 'center' });
                        }
                        return;
                    }

                    var targetEmail = data.companyEmail || 'contact@superlinuxservers.com';
                    if (alertEl) {
                        alertEl.classList.remove('d-none', 'alert-danger');
                        alertEl.classList.add('alert-success');
                        alertEl.innerHTML = '<i class="bi bi-check-circle-fill me-2"></i><strong>Thank you!</strong> Your ' + escapeHtml(formType) + ' has been submitted to <strong>' + escapeHtml(targetEmail) + '</strong>.';
                        alertEl.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    }
                    form.reset();
                    lastPhoneE164 = '';
                    clearPhoneError(false);
                    if (phoneCountrySelect && phoneInput) {
                        phoneCountrySelect.value = 'IN';
                        if (phoneCountryPicker) phoneCountryPicker.sync();
                        phoneInput.placeholder = getPhonePlaceholder('IN');
                    }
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
