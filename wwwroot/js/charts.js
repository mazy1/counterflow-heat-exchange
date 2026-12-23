"use strict";

const source = document.getElementById("temperature-data");
if (source) {
    const points = JSON.parse(source.textContent);
    const palette = getComputedStyle(document.documentElement);
    renderChart("temperature-chart", points, [
        { key: "solid", color: palette.getPropertyValue("--solid").trim() },
        { key: "gas", color: palette.getPropertyValue("--gas").trim() }
    ], "Температура, °C");
    renderChart("difference-chart", points, [
        { key: "difference", color: palette.getPropertyValue("--difference").trim() }
    ], "Разность, К", true);
}

function renderChart(id, points, series, yLabel, includeZero = false) {
    const canvas = document.getElementById(id);
    const context = canvas.getContext("2d");
    if (!context) return;

    const values = series.flatMap(({key}) => points.map(point => point[key]));
    if (includeZero) values.push(0);
    let minValue = Math.min(...values);
    let maxValue = Math.max(...values);
    if (maxValue - minValue < 0.01) {
        minValue -= 0.5;
        maxValue += 0.5;
    }

    const roughStep = (maxValue - minValue) / 5;
    const magnitude = 10 ** Math.floor(Math.log10(roughStep));
    const step = magnitude * [1, 2, 2.5, 5, 10].find(value => value >= roughStep / magnitude);
    const minTick = Math.floor(minValue / step);
    const maxTick = Math.ceil(maxValue / step);
    const fullDepth = points.at(-1).depth;
    const number = new Intl.NumberFormat("ru-RU", { maximumFractionDigits: 4 });

    function draw() {
        const { width, height } = canvas.getBoundingClientRect();
        if (width < 100 || height < 100) return;

        const ratio = window.devicePixelRatio || 1;
        canvas.width = Math.round(width * ratio);
        canvas.height = Math.round(height * ratio);
        context.setTransform(ratio, 0, 0, ratio, 0, 0);
        context.font = "12px system-ui, sans-serif";

        const left = Math.max(43, context.measureText(number.format(minTick * step)).width + 12,
            context.measureText(number.format(maxTick * step)).width + 12);
        const right = width - 18;
        const top = 26;
        const bottom = height - 46;
        const x = depth => left + depth / fullDepth * (right - left);
        const y = value => bottom - (value / step - minTick) / (maxTick - minTick) * (bottom - top);

        context.fillStyle = "#526565";
        context.textAlign = "left";
        context.textBaseline = "middle";
        context.fillText(yLabel, left, 10);
        context.textAlign = "right";
        for (let tick = minTick; tick <= maxTick; tick++) {
            const level = y(tick * step);
            line(left, level, right, level, tick === 0 ? "#a5bbb6" : "#e2eae8");
            context.fillText(number.format(tick * step), left - 8, level);
        }

        const divisions = width < 380 ? 4 : 5;
        context.textAlign = "center";
        for (let index = 0; index <= divisions; index++) {
            const depth = fullDepth * index / divisions;
            const position = x(depth);
            line(position, top, position, bottom, "#e2eae8");
            context.fillText(number.format(depth), position, bottom + 14);
        }
        context.fillText("Расстояние от верха слоя, м", (left + right) / 2, height - 9);

        for (const {key, color} of series) {
            context.strokeStyle = color;
            context.lineWidth = 2.8;
            context.lineJoin = "round";
            context.lineCap = "round";
            context.beginPath();
            context.moveTo(x(points[0].depth), y(points[0][key]));
            for (const point of points.slice(1)) {
                context.lineTo(x(point.depth), y(point[key]));
            }
            context.stroke();
        }
    }

    function line(x1, y1, x2, y2, color) {
        context.beginPath();
        context.strokeStyle = color;
        context.lineWidth = 1;
        context.moveTo(x1, y1);
        context.lineTo(x2, y2);
        context.stroke();
    }

    new ResizeObserver(draw).observe(canvas);
}
