#include <stdint.h>
#include <math.h>

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT
#endif

uint32_t GetColor(int iterations, int max_iterations) {
    if (iterations == max_iterations) return 0xFF000000;

    double t = (double)iterations / max_iterations;
    uint8_t r = (uint8_t)(9 * (1 - t) * t * t * 255);
    uint8_t g = (uint8_t)(15 * (1 - t) * (1 - t) * t * 255);
    uint8_t b = (uint8_t)(8.5 * (1 - t) * (1 - t) * (1 - t) * 255);

    return (0xFF000000) | (r << 16) | (g << 8) | b;
}

EXPORT void GenerateMandelbrot(
    uint32_t* buffer,
    int width,
    int height,
    double centerX,
    double centerY,
    double zoom,
    int maxIterations
) {
    double aspectRatio = (double)width / height;
    double scale = 4.0 / zoom;

    for (int y = 0; y < height; y++) {
        for (int x = 0; x < width; x++) {

            double cx = (x - width / 2.0) * (scale / width * aspectRatio) + centerX;
            double cy = (y - height / 2.0) * (scale / height) + centerY;

            double zx = 0.0;
            double zy = 0.0;
            int iter = 0;

            while ((zx * zx + zy * zy < 4.0) && (iter < maxIterations)) {
                double tempZx = zx * zx - zy * zy + cx;
                zy = 2.0 * zx * zy + cy;
                zx = tempZx;
                iter++;
            }

            buffer[y * width + x] = GetColor(iter, maxIterations);
        }
    }
}