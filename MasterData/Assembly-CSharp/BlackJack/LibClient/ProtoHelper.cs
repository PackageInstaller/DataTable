using System;
using System.IO;
using BlackJack.LibClient.Protocol;
using Google.Protobuf;
using QuickLZSharp;

namespace BlackJack.LibClient;

public static class ProtoHelper
{
	public static object DecodeMessage(MessageBlock p1, IProtoProvider p2, out int p3, Func<Stream, Type, int, object> p4 = null, bool p5 = false)
	{
		int num = 8;
		p3 = 0;
		if (p1.Length < num)
		{
			if (p5)
			{
				Debug.Log($"DecodeMessage Not enough data for header. rCache.Length={p1.Length} < headLength={num}");
			}
			return null;
		}
		uint num2 = p1.ReadUInt32();
		if (num2 < num)
		{
			throw new ProtoException($"Hack stream, TotalLength={num2}");
		}
		int num3 = (int)(num2 - num);
		if (p5)
		{
			Debug.Log($"DecodeMessage Before pakFullLength={num2} pakBodyLength={num3} ");
		}
		if (p1.Length < num3 + 4)
		{
			if (p5)
			{
				int num4 = (int)(p1.ReadUInt32() & 0x7FFFFFFF);
				Debug.Log($"DecodeMessage Not enough data for body rCache.Length={p1.Length} < pakBodyLength={num3}, msgId = {num4}");
				p1.ReadPtr(-4);
			}
			p1.ReadPtr(-4);
			return null;
		}
		uint num5 = p1.ReadUInt32();
		bool flag = num5 >> 31 == 1;
		Type typeById = p2.GetTypeById(p3 = (int)(num5 & 0x7FFFFFFF));
		object obj = Activator.CreateInstance(typeById);
		if (p5)
		{
			Debug.Log($"DecodeMessage msgId={p3} pakBodyLength={num3} isCompressed={flag} pakType={typeById.ToString()}");
		}
		try
		{
			if (flag)
			{
				using MemoryStream memoryStream = p1.GetReadStream(num3);
				byte[] array = QuickLZ.decompress(memoryStream.ToArray());
				int count = array.Length;
				using MemoryStream memoryStream2 = new MemoryStream(array, 0, count);
				if (p4 != null)
				{
					obj = p4(memoryStream2, typeById, p3);
				}
				else
				{
					((IMessage)obj).MergeFrom(memoryStream2);
				}
			}
			else
			{
				using MemoryStream memoryStream3 = p1.GetReadStream(num3);
				if (p4 != null)
				{
					obj = p4(memoryStream3, typeById, p3);
				}
				else
				{
					((IMessage)obj).MergeFrom(memoryStream3);
				}
			}
		}
		catch (Exception ex)
		{
			throw new Exception($"msgId={p3}, isCompressed={flag} pakBodyLength={num3} ex={ex}", ex);
		}
		return obj;
	}

	public static ArraySegment<byte> EncodeMessage(object p1, IProtoProvider p2, ulong? p3 = null)
	{
		byte[] array = new byte[65536];
		MemoryStream memoryStream = new MemoryStream(array);
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(0u);
		binaryWriter.Write(0u);
		((IMessage)p1).WriteTo(memoryStream);
		uint num;
		if (memoryStream.Position - 8 >= 400)
		{
			using (MemoryStream memoryStream2 = new MemoryStream(memoryStream.ToArray(), 8, (int)memoryStream.Position - 8))
			{
				byte[] array2 = QuickLZ.compress(memoryStream2.ToArray(), 3);
				memoryStream.Seek(8L, SeekOrigin.Begin);
				memoryStream.Write(array2, 0, array2.Length);
			}
			num = (uint)memoryStream.Position;
			binaryWriter.Seek(0, SeekOrigin.Begin);
			binaryWriter.Write(num);
			uint idByType = (uint)p2.GetIdByType(p1.GetType());
			idByType |= 0x80000000u;
			binaryWriter.Write(idByType);
		}
		else
		{
			num = (uint)memoryStream.Position;
			binaryWriter.Seek(0, SeekOrigin.Begin);
			binaryWriter.Write(num);
			uint idByType2 = (uint)p2.GetIdByType(p1.GetType());
			idByType2 &= 0x7FFFFFFF;
			binaryWriter.Write(idByType2);
		}
		EncryptBufferByXor(array, 0, 8, p3);
		EncryptBufferByXor(array, 8, (int)(num - 8), p3);
		return new ArraySegment<byte>(array, 0, (int)num);
	}

	public static void EncryptBufferByXor(byte[] p1, int p2, int p3, ulong? p4 = null)
	{
		if (p4.HasValue)
		{
			byte[] bytes = BitConverter.GetBytes(p4.Value);
			int num = 0;
			int num2 = p2;
			while (num < p3)
			{
				p1[num2] = (byte)(bytes[num % 8] ^ p1[num2]);
				num++;
				num2++;
			}
		}
	}
}
