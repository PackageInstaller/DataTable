using System;
using UnityEngine;

[Serializable]
public struct ColorDef(int Channels, uint MCol, uint ACol)
{
	public int chan = Channels;

	public uint mCol = MCol;

	public uint aCol = ACol;

	public static uint ToUInt(Color32 color)
	{
		return (uint)((color.a << 24) | (color.r << 16) | (color.g << 8) | color.b);
	}

	public static Color32 ToColor(uint color)
	{
		byte a = (byte)((color >> 24) & 0xFF);
		byte r = (byte)((color >> 16) & 0xFF);
		byte g = (byte)((color >> 8) & 0xFF);
		byte b = (byte)(color & 0xFF);
		return new Color32(r, g, b, a);
	}
}
