// Configuration de la devise
const CURRENCY = {
    symbol: 'د.م.',
    code: 'MAD',
    name: 'Dirham Marocain',
    position: 'after' // 'before' ou 'after'
};

// Fonction pour formater le prix
function formatPrice(price) {
    if (CURRENCY.position === 'before') {
        return CURRENCY.symbol + ' ' + price.toFixed(2);
    } else {
        return price.toFixed(2) + ' ' + CURRENCY.symbol;
    }
}

// Fonction pour formater le prix avec séparateur
function formatPriceWithSeparator(price) {
    const formatted = price.toLocaleString('fr-FR', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
    
    if (CURRENCY.position === 'before') {
        return CURRENCY.symbol + ' ' + formatted;
    } else {
        return formatted + ' ' + CURRENCY.symbol;
    }
}
