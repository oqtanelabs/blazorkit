var JSInterop = JSInterop || {};

JSInterop.WeatherDashboard = {
    createChart: async function (divid, type, labels, datasets, options) {
        container = document.getElementById(divid);
        if (container) {
            if (container.hasChildNodes()) {
                while (container.firstChild) {
                    container.removeChild(container.firstChild);
                }
            }
            const canvas = document.createElement('canvas');
            canvas.id = divid + '-canvas';
            container.appendChild(canvas);
            const ctx = canvas.getContext('2d');
            const chart = new Chart(ctx, {
                type: type,
                data: {
                    labels: labels,
                    datasets: datasets
                },
                options: options
            });
        }
    },
    createGauge: async function (divid, min, max, value, options) {
        let container = document.getElementById(divid);
        if (container) {
            if (container.hasChildNodes()) {
                while (container.firstChild) {
                    container.removeChild(container.firstChild);
                }
            }
            const canvas = document.createElement('canvas');
            canvas.id = divid + '-canvas';
            canvas.className = 'mx-auto d-block';
            canvas.width = 200;
            canvas.height = 200;
            container.appendChild(canvas);
            const gauge = new Donut(canvas).setOptions(options);
            gauge.maxValue = max;
            gauge.setMinValue(min);
            gauge.animationSpeed = 32;
            gauge.set(value);
        }
    }
};
