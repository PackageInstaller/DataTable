using System;
using System.ComponentModel;
using System.IO;
using LZ4Net.LZ4;
using Unity.SharpZipLib.Zip.Compression;

namespace Azur.Gameplay.Core.Net;

public static class CompressUtility
{
	public const int MaxDecompressedPacketLength = 8388608;

	private const int MaxLz4BufferLength = 9437184;

	private static Deflater s_deflater;

	private static Inflater s_inflater;

	public static int Compress(CompressMethod method, MemoryStream ms, int inputOffset, int inputLength)
	{
		return method switch
		{
			CompressMethod.Deflate => CompressDeflate(ms, inputOffset, inputLength), 
			CompressMethod.LZ4 => CompressLZ4(ms, inputOffset, inputLength), 
			CompressMethod.None => 0, 
			_ => throw new InvalidEnumArgumentException("method", (int)method, typeof(CompressMethod)), 
		};
	}

	public static int Decompress(CompressMethod method, MemoryStream ms, int outputOffset, int requiredLength)
	{
		return method switch
		{
			CompressMethod.Deflate => DecompressDeflate(ms, outputOffset, requiredLength), 
			CompressMethod.LZ4 => DecompressLZ4(ms, outputOffset, requiredLength), 
			CompressMethod.None => 0, 
			_ => throw new InvalidEnumArgumentException("method", (int)method, typeof(CompressMethod)), 
		};
	}

	private static int CompressLZ4(MemoryStream ms, int inputOffset, int inputLength)
	{
		int num = LZ4Codec.MaximumOutputLength(inputLength);
		int num2 = (int)ms.Length + num;
		ms.SetLength(num2);
		int outputOffset = (int)ms.Position;
		byte[] buffer = ms.GetBuffer();
		return LZ4Codec.Encode(buffer, inputOffset, inputLength, buffer, outputOffset, num);
	}

	private static int DecompressLZ4(MemoryStream ms, int outputOffset, int requiredLength)
	{
		bool flag = requiredLength > 0;
		if (!flag)
		{
			requiredLength = 8388608 - (int)ms.Position;
		}
		int num = (int)ms.Length + requiredLength;
		if (num > 9437184)
		{
			throw new InvalidDataException("LZ4 working buffer length out of range.");
		}
		if (ms.Capacity < num)
		{
			ms.Capacity = Math.Min(9437184, Math.Max(num, ms.Capacity * 2));
		}
		ms.SetLength(num);
		int num2 = (int)ms.Position;
		byte[] buffer = ms.GetBuffer();
		return LZ4Codec.Decode(buffer, num2, outputOffset - num2, buffer, outputOffset, requiredLength, flag);
	}

	private static int ZlibMaximinSize(int inputLength, bool noHeader = false)
	{
		inputLength += (inputLength >> 15) * 5 + 5;
		inputLength += ((!noHeader) ? 6 : 0);
		return inputLength;
	}

	private static int CompressDeflate(MemoryStream ms, int inputOffset, int inputLength)
	{
		if (s_deflater == null)
		{
			s_deflater = new Deflater(4, noZlibHeaderOrFooter: true);
		}
		s_deflater.Reset();
		int num = ZlibMaximinSize(inputLength, noHeader: true);
		int num2 = (int)ms.Length + num;
		ms.SetLength(num2);
		int offset = (int)ms.Position;
		byte[] buffer = ms.GetBuffer();
		s_deflater.SetInput(buffer, inputOffset, inputLength);
		s_deflater.Finish();
		return s_deflater.Deflate(buffer, offset, num);
	}

	private static int DecompressDeflate(MemoryStream ms, int outputOffset, int requiredLength)
	{
		if (s_inflater == null)
		{
			s_inflater = new Inflater(noHeader: true);
		}
		s_inflater.Reset();
		if (requiredLength <= 0)
		{
			requiredLength = 1048576 - (int)ms.Length;
		}
		int num = (int)ms.Length + requiredLength;
		ms.SetLength(num);
		int num2 = (int)ms.Position;
		byte[] buffer = ms.GetBuffer();
		s_inflater.SetInput(buffer, num2, outputOffset - num2);
		return s_inflater.Inflate(buffer, outputOffset, requiredLength);
	}
}
