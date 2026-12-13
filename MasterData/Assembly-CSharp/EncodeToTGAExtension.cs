using System.IO;
using UnityEngine;

public static class EncodeToTGAExtension
{
	public enum Compression
	{
		None,
		RLE
	}

	private enum RLEPacketType
	{
		RLE,
		RAW
	}

	private static readonly byte[] c_arV2Signature = new byte[18]
	{
		84, 82, 85, 69, 86, 73, 83, 73, 79, 78,
		45, 88, 70, 73, 76, 69, 46, 0
	};

	public static byte[] EncodeToTGA(this Texture2D _1, Compression _1 = Compression.RLE)
	{
		int num = ((_1.format == TextureFormat.ARGB32 || _1.format == TextureFormat.RGBA32) ? 4 : 3);
		using MemoryStream memoryStream = new MemoryStream(18 + _1.width * _1.height * num);
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			binaryWriter.Write((byte)0);
			binaryWriter.Write((byte)0);
			binaryWriter.Write((byte)((_1 == Compression.None) ? 2u : 10u));
			binaryWriter.Write((short)0);
			binaryWriter.Write((short)0);
			binaryWriter.Write((byte)0);
			binaryWriter.Write((short)0);
			binaryWriter.Write((short)0);
			binaryWriter.Write((short)_1.width);
			binaryWriter.Write((short)_1.height);
			binaryWriter.Write((byte)(num * 8));
			binaryWriter.Write((byte)0);
			Color32[] pixels = _1.GetPixels32();
			if (_1 == Compression.None)
			{
				for (int i = 0; i < pixels.Length; i++)
				{
					Color32 color = pixels[i];
					binaryWriter.Write(color.b);
					binaryWriter.Write(color.g);
					binaryWriter.Write(color.r);
					if (num == 4)
					{
						binaryWriter.Write(color.a);
					}
				}
			}
			else
			{
				int num2 = 0;
				int num3 = 0;
				while (num2 < pixels.Length)
				{
					Color32 color2 = pixels[num2];
					RLEPacketType rLEPacketType = PacketType(pixels, num2);
					int num4 = Mathf.Min(num2 + 128, pixels.Length);
					for (num3 = num2 + 1; num3 < num4; num3++)
					{
						bool flag = Equals(pixels[num3 - 1], pixels[num3]);
						if (((rLEPacketType == RLEPacketType.RAW) & flag) || (rLEPacketType == RLEPacketType.RLE && !flag))
						{
							break;
						}
					}
					int num5 = num3 - num2;
					switch (rLEPacketType)
					{
					case RLEPacketType.RLE:
						binaryWriter.Write((byte)((num5 - 1) | 0x80));
						binaryWriter.Write(color2.b);
						binaryWriter.Write(color2.g);
						binaryWriter.Write(color2.r);
						if (num == 4)
						{
							binaryWriter.Write(color2.a);
						}
						break;
					case RLEPacketType.RAW:
					{
						binaryWriter.Write((byte)(num5 - 1));
						for (int j = num2; j < num3; j++)
						{
							Color32 color3 = pixels[j];
							binaryWriter.Write(color3.b);
							binaryWriter.Write(color3.g);
							binaryWriter.Write(color3.r);
							if (num == 4)
							{
								binaryWriter.Write(color3.a);
							}
						}
						break;
					}
					}
					num2 = num3;
				}
			}
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write(c_arV2Signature);
		}
		return memoryStream.ToArray();
	}

	private static bool Equals(Color32 _1, Color32 _1)
	{
		if (_1.r == _1.r && _1.g == _1.g && _1.b == _1.b)
		{
			return _1.a == _1.a;
		}
		return false;
	}

	private static RLEPacketType PacketType(Color32[] _1, int _1)
	{
		if (_1 != _1.Length - 1 && Equals(_1[_1], _1[_1 + 1]))
		{
			return RLEPacketType.RLE;
		}
		return RLEPacketType.RAW;
	}
}
