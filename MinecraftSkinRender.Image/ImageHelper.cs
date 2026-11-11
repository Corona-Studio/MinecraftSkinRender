using System.Numerics;
using SkiaSharp;

namespace MinecraftSkinRender.Image;

public static class ImageHelper
{
    public static float[] MapScalars(SKMatrix44 matrix44, ReadOnlySpan<float> srcVector4)
    {
        var vector = new Vector4(srcVector4[0], srcVector4[1], srcVector4[2], srcVector4[3]);
        var t = Vector4.Transform(vector, matrix44);
        return [t.X, t.Y, t.Z, t.W];
    }

    public static void MapScalars(SKMatrix44 matrix44, ReadOnlySpan<float> srcVector4, Span<float> dstVector4)
    {
        var vector = new Vector4(srcVector4[0], srcVector4[1], srcVector4[2], srcVector4[3]);
        var t = Vector4.Transform(vector, matrix44);
        dstVector4[0] = t.X;
        dstVector4[1] = t.Y;
        dstVector4[2] = t.Z;
        dstVector4[3] = t.W;
    }

    extension(SKBitmap image)
    {
        /// <summary>
        /// 复制像素到指定区域，同时每个像素都以填充方式填充
        /// </summary>
        /// <param name="source">读的图像</param>
        /// <param name="x">写左边距</param>
        /// <param name="y">写又边距</param>
        /// <param name="sx">读的左边距</param>
        /// <param name="sy">读的右边距</param>
        /// <param name="swidth">读的宽度</param>
        /// <param name="sheight">读的高度</param>
        /// <param name="width">写像素宽度</param>
        /// <param name="height">写像素高度</param>
        public void ExtractSubsetWithFillImage(SKBitmap source, int x, int y, int sx, int sy,
            int swidth, int sheight, int width, int height)
        {
            for (int i = 0; i < swidth; i++)
            {
                for (int j = 0; j < sheight; j++)
                {
                    image.FillImage(i * width + x, j * height + y, width, height, source.GetPixel(i + sx, j + sy));
                }
            }
        }

        /// <summary>
        /// 复制像素到指定区域，同时每个像素都以填充方式填充混合
        /// </summary>
        /// <param name="source">读的图像</param>
        /// <param name="x">写左边距</param>
        /// <param name="y">写又边距</param>
        /// <param name="sx">读的左边距</param>
        /// <param name="sy">读的右边距</param>
        /// <param name="swidth">读的宽度</param>
        /// <param name="sheight">读的高度</param>
        /// <param name="width">写像素宽度</param>
        /// <param name="height">写像素高度</param>
        public void ExtractSubsetWithFillImageMix(SKBitmap source, int x, int y, int sx, int sy,
            int swidth, int sheight, int width, int height)
        {
            for (int i = 0; i < swidth; i++)
            {
                for (int j = 0; j < sheight; j++)
                {
                    image.FillImageMix(i * width + x, j * height + y, width, height, source.GetPixel(i + sx, j + sy));
                }
            }
        }

        /// <summary>
        /// 在指定区域填充颜色
        /// </summary>
        /// <param name="x">填充左边距</param>
        /// <param name="y">填充右边距</param>
        /// <param name="width">填充宽度</param>
        /// <param name="height">填充高度</param>
        /// <param name="pix">填充颜色</param>
        public void FillImage(int x, int y, int width, int height, SKColor pix)
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    image.SetPixel(i + x, j + y, pix);
                }
            }
        }

        /// <summary>
        /// 带混合的填充
        /// </summary>
        /// <param name="x">填充左边距</param>
        /// <param name="y">填充右边距</param>
        /// <param name="width">填充宽度</param>
        /// <param name="height">填充高度</param>
        /// <param name="pix">填充颜色</param>
        public void FillImageMix(int x, int y, int width, int height, SKColor pix)
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    image.SetPixel(i + x, j + y, image.GetPixel(i + x, j + y).Mix(pix));
                }
            }
        }

        /// <summary>
        /// 提取像素并覆盖
        /// </summary>
        /// <param name="source">读取的图像</param>
        /// <param name="x">写的X位置</param>
        /// <param name="y">写的Y位置</param>
        /// <param name="sx">读的X位置</param>
        /// <param name="sy">读的Y位置</param>
        /// <param name="width">宽度</param>
        /// <param name="height">高度</param>
        public void ExtractSubset(SKBitmap source, int x, int y, int sx, int sy, int width,
            int height)
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    image.SetPixel(x + i, y + j, source.GetPixel(i + sx, j + sy));
                }
            }
        }

        /// <summary>
        /// 带混合的提取像素
        /// </summary>
        /// <param name="source">读取的图像</param>
        /// <param name="x">写的X位置</param>
        /// <param name="y">写的Y位置</param>
        /// <param name="sx">读的X位置</param>
        /// <param name="sy">读的Y位置</param>
        /// <param name="width">宽度</param>
        /// <param name="height">高度</param>
        public void ExtractSubsetMix(SKBitmap source, int x, int y, int sx, int sy, int width,
            int height)
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    image.SetPixel(x + i, y + j, image.GetPixel(x + i, y + j).Mix(source.GetPixel(i + sx, j + sy)));
                }
            }
        }

        /// <summary>
        /// 保存图片
        /// </summary>
        /// <param name="file">文件名</param>
        public void SavePng(string file)
        {
            using var temp = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.Create(file);
            temp.AsStream().CopyTo(stream);
        }
    }

    extension(SKColor rgba)
    {
        /// <summary>
        /// 混合像素
        /// </summary>
        /// <param name="mix">目标</param>
        /// <returns>结果</returns>
        public SKColor Mix(SKColor mix)
        {
            double ap = mix.Alpha / 255;
            double dp = 1 - ap;

            var red = (byte)(mix.Red * ap + rgba.Red * dp);
            var green = (byte)(mix.Green * ap + rgba.Green * dp);
            var blue = (byte)(mix.Blue * ap + rgba.Blue * dp);
            if (rgba.Alpha == 0 && mix.Alpha == 0)
            {
                return new(red, green, blue, 0);
            }

            return new(red, green, blue);
        }
    }

    extension(SKImage image)
    {
        /// <summary>
        /// 保存图片
        /// </summary>
        /// <param name="file">文件名</param>
        public void SavePng(string file)
        {
            using var temp = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.Create(file);
            temp.AsStream().CopyTo(stream);
        }
    }
}