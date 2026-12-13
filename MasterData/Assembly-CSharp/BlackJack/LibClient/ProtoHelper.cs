using System;
using System.IO;
using BlackJack.LibClient.Protocol;
using Google.Protobuf;
using QuickLZSharp;

namespace BlackJack.LibClient;

public static class ProtoHelper
{
	public static object DecodeMessage(MessageBlock _1, IProtoProvider _1, out int _1, Func<Stream, Type, int, object> _1 = null, bool _1 = false)
	{
		int num = 8;
		_1 = 0;
		if (_1.Length < num)
		{
			if (_1)
			{
				Debug.Log($"DecodeMessage Not enough data for header. rCache.Length={_1.Length} < headLength={num}");
			}
			return null;
		}
		uint num2 = _1.ReadUInt32();
		if (num2 < num)
		{
			throw new ProtoException($"Hack stream, TotalLength={num2}");
		}
		int num3 = (int)(num2 - num);
		if (_1)
		{
			Debug.Log($"DecodeMessage Before pakFullLength={num2} pakBodyLength={num3} ");
		}
		if (_1.Length < num3 + 4)
		{
			if (_1)
			{
				int num4 = (int)(_1.ReadUInt32() & 0x7FFFFFFF);
				Debug.Log($"DecodeMessage Not enough data for body rCache.Length={_1.Length} < pakBodyLength={num3}, msgId = {num4}");
				_1.ReadPtr(-4);
			}
			_1.ReadPtr(-4);
			return null;
		}
		uint num5 = _1.ReadUInt32();
		bool flag = num5 >> 31 == 1;
		Type typeById = _1.GetTypeById(_1 = (int)(num5 & 0x7FFFFFFF));
		object obj = Activator.CreateInstance(typeById);
		if (_1)
		{
			Debug.Log($"DecodeMessage msgId={_1} pakBodyLength={num3} isCompressed={flag} pakType={typeById.ToString()}");
		}
		try
		{
			if (flag)
			{
				using MemoryStream memoryStream = _1.GetReadStream(num3);
				byte[] array = QuickLZ.decompress(memoryStream.ToArray());
				int count = array.Length;
				using MemoryStream memoryStream2 = new MemoryStream(array, 0, count);
				if (_1 != null)
				{
					obj = _1(memoryStream2, typeById, _1);
				}
				else
				{
					((IMessage)obj).MergeFrom(memoryStream2);
				}
			}
			else
			{
				using MemoryStream memoryStream3 = _1.GetReadStream(num3);
				if (_1 != null)
				{
					obj = _1(memoryStream3, typeById, _1);
				}
				else
				{
					((IMessage)obj).MergeFrom(memoryStream3);
				}
			}
		}
		catch (Exception ex)
		{
			throw new Exception($"msgId={_1}, isCompressed={flag} pakBodyLength={num3} ex={ex}", ex);
		}
		return obj;
	}

	public static ArraySegment<byte> EncodeMessage(object _1, IProtoProvider _1, ulong? _1 = null)
	{
		byte[] array = new byte[65536];
		MemoryStream memoryStream = new MemoryStream(array);
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(0u);
		binaryWriter.Write(0u);
		((IMessage)_1).WriteTo(memoryStream);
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
			uint idByType = (uint)_1.GetIdByType(_1.GetType());
			idByType |= 0x80000000u;
			binaryWriter.Write(idByType);
		}
		else
		{
			num = (uint)memoryStream.Position;
			binaryWriter.Seek(0, SeekOrigin.Begin);
			binaryWriter.Write(num);
			uint idByType2 = (uint)_1.GetIdByType(_1.GetType());
			idByType2 &= 0x7FFFFFFF;
			binaryWriter.Write(idByType2);
		}
		EncryptBufferByXor(array, 0, 8, _1);
		EncryptBufferByXor(array, 8, (int)(num - 8), _1);
		return new ArraySegment<byte>(array, 0, (int)num);
	}

	public static void EncryptBufferByXor(byte[] _1, int _1, int _1, ulong? _1 = null)
	{
		if (_1.HasValue)
		{
			byte[] bytes = BitConverter.GetBytes(_1.Value);
			int num = 0;
			int num2 = _1;
			while (num < _1)
			{
				_1[num2] = (byte)(bytes[num % 8] ^ _1[num2]);
				num++;
				num2++;
			}
		}
	}
}
