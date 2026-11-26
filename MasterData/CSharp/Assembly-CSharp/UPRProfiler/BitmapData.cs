using Unity.Collections;
using UnityEngine;

namespace UPRProfiler;

public class BitmapData
{
	public int height;

	public int width;

	private byte[] rawbyte;

	private Color result;

	private NativeArray<byte> nativeRawByte;

	public BitmapData(byte[] rawbyte, int _width, int _height)
	{
		this.rawbyte = rawbyte;
		height = _height;
		width = _width;
	}

	public Color getPixelColor(int x, int y, int type)
	{
		if (x >= width)
		{
			x = width - 1;
		}
		if (y >= height)
		{
			y = height - 1;
		}
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		result.r = (int)rawbyte[y * width * 3 + x * 3];
		result.g = (int)rawbyte[y * width * 3 + x * 3 + 1];
		result.b = (int)rawbyte[y * width * 3 + x * 3 + 2];
		return result;
	}

	public BitmapData(NativeArray<byte> nativerawbyte, int _width, int _height)
	{
		nativeRawByte = nativerawbyte;
		height = _height;
		width = _width;
	}

	public Color getNativePixelColor(int x, int y, int type)
	{
		if (x >= width)
		{
			x = width - 1;
		}
		if (y >= height)
		{
			y = height - 1;
		}
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		result.r = (int)nativeRawByte.get_Item(y * width * 3 + x * 3);
		result.g = (int)nativeRawByte.get_Item(y * width * 3 + x * 3 + 1);
		result.b = (int)nativeRawByte.get_Item(y * width * 3 + x * 3 + 2);
		return result;
	}
}
