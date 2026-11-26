using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Lens.Framework.GCOptimize;
using Lens.Framework.Managers;
using ProtoBuf;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Core.Net;

public class Translator : INetTranslator
{
	private readonly byte[] m_encryptBox = new byte[256];

	private readonly byte[] m_decryptBox = new byte[256];

	private byte[] m_pwd;

	private GateGcmCipher m_gcm;

	private volatile bool m_keyInstalled;

	private readonly byte[] m_key = new byte[256];

	private readonly string m_weakPwd64 = "UlRFV2dkc3QlXiYyM2ZiODcqI1czcmRmZDY3VyQjJl4qJipAIyEkREZlZGZ0eSReJVRXIyNFI0AlJGRzVEheKiYqJmZhc2RmYTw+PD8+PkxmZGZkZkYkVCRnZ2Fkc2Y0XiZrJUAjJCopIyFGR0ZER3MkIyUlJiVER0ZlYXdlZg==";

	private byte[] m_weakKey;

	private HashSet<ushort> m_sendEncryptBlockSet = new HashSet<ushort> { 1001, 5001 };

	private bool m_isFirstReceived = true;

	public const int HeaderLength = 25;

	public const int EncryptStart = 7;

	public CompressMethod cmprsMethod = CompressMethod.LZ4;

	private const int CompressHeader = 5;

	private StreamBuffer m_sendStreamBuffer;

	private StreamBuffer m_receiveStreamBuffer;

	private int m_processStartIndex = 4;

	private int m_processEndIndex = 11;

	private NetChannel m_currChannel;

	private RuntimeTypeModel m_protobufModel;

	private ulong m_signature;

	public bool HasEncryptKey
	{
		get
		{
			if (Volatile.Read(ref m_gcm) == null)
			{
				return Volatile.Read(ref m_pwd) != null;
			}
			return true;
		}
	}

	public Stream ReceiveStream => m_receiveStreamBuffer?.memStream;

	public Translator(NetChannel channel)
	{
		m_currChannel = channel;
		m_weakKey = Convert.FromBase64String(m_weakPwd64);
	}

	public void Init(int sendBuffLen = 262144, int receiveBuffLen = 393216)
	{
		m_sendStreamBuffer = new StreamBuffer(sendBuffLen, canWrite: true, canRead: false);
		m_receiveStreamBuffer = new StreamBuffer(receiveBuffLen, canWrite: false, canRead: true);
		m_protobufModel = RuntimeTypeModel.Default;
		m_protobufModel.bufferPoolDelegate = StreamBufferPool.GetBuffer;
		m_protobufModel.netDataPoolDelegate = ProtoFactory.Get;
	}

	public void SetEncryptKey(byte[] key, uint crytype = 0u)
	{
		GateGcmCipher gateGcmCipher = Volatile.Read(ref m_gcm);
		if (crytype != 1 || gateGcmCipher == null || !gateGcmCipher.MatchesKey(key))
		{
			if (m_keyInstalled && (crytype == 1 || gateGcmCipher != null))
			{
				throw new InvalidDataException("Gate encryption key cannot change on this connection.");
			}
			if (crytype == 1)
			{
				GateGcmCipher value = new GateGcmCipher(key);
				Volatile.Write(ref m_gcm, value);
			}
			else if (key != null && key.Length != 0)
			{
				Gen256Key(m_key, key);
				Volatile.Write(ref m_pwd, (byte[])key.Clone());
			}
			else
			{
				m_pwd = null;
			}
			m_keyInstalled = true;
		}
	}

	public void SetSignature(ulong signature)
	{
		m_signature = signature;
	}

	public void Pack(INetMsg realMsg, out int len, out byte[] data)
	{
		GateGcmCipher gateGcmCipher = Volatile.Read(ref m_gcm);
		len = SerializeMessage((NetMsgData)realMsg, gateGcmCipher != null);
		data = m_sendStreamBuffer.GetBuffer();
		if (gateGcmCipher != null)
		{
			len = gateGcmCipher.Seal(data, len, out data);
		}
	}

	private int SerializeMessage(NetMsgData realMsg, bool useGcm)
	{
		m_sendStreamBuffer.Seek(0L, SeekOrigin.Begin);
		m_sendStreamBuffer.memStream.SetLength(0L);
		BinaryWriter binaryWriter = m_sendStreamBuffer.binaryWriter;
		MessageFlag messageFlag = MessageFlag.None;
		if (useGcm)
		{
			messageFlag |= MessageFlag.GCMEncrypt;
		}
		else if (!m_sendEncryptBlockSet.Contains(realMsg.msgId) && Volatile.Read(ref m_pwd) != null)
		{
			messageFlag |= MessageFlag.Encrypt;
		}
		binaryWriter.Write(0);
		binaryWriter.Write((byte)0);
		binaryWriter.Write(EndianBitConverter.GetBigEndian(realMsg.msgId));
		binaryWriter.Write(EndianBitConverter.GetBigEndian(realMsg.crc16));
		binaryWriter.Write(EndianBitConverter.GetBigEndian(realMsg.seqNo));
		binaryWriter.Write(EndianBitConverter.GetBigEndian(realMsg.pushSeq));
		binaryWriter.Write(EndianBitConverter.GetBigEndian(m_signature));
		if (realMsg.protoData != null)
		{
			m_protobufModel.Serialize(m_sendStreamBuffer.memStream, realMsg.protoData);
		}
		else if (realMsg.bytes != null)
		{
			binaryWriter.Write(realMsg.bytes);
		}
		int num = (int)m_sendStreamBuffer.Position;
		realMsg.crc16 = CrcUtility.GetCrcModbus(m_sendStreamBuffer.GetBuffer(), 9, num);
		int num2 = num - 25;
		if (num2 >= 1024)
		{
			int num3 = CompressUtility.Compress(cmprsMethod, m_sendStreamBuffer.memStream, 25, num2);
			if (num3 > 0 && num3 < num2)
			{
				messageFlag |= MessageFlag.Compress;
				byte[] buffer = m_sendStreamBuffer.GetBuffer();
				Array.Copy(buffer, num, buffer, 25, num3);
				num = 25 + num3;
			}
			if (25 + num2 >= 20480)
			{
				Debug.LogError($"发送包体 (proto:{realMsg.msgId}, pushSeq:{realMsg.pushSeq}) 过大: {25 + num2}" + ((num3 > 0) ? $", 压缩后: {num}" : string.Empty));
			}
		}
		if (messageFlag.HasFlag(MessageFlag.Encrypt))
		{
			Encrypt(m_key, m_encryptBox, m_pwd, m_sendStreamBuffer.GetBuffer(), 7, num - 1);
		}
		else if (!useGcm)
		{
			Obfuscate(m_weakKey, m_sendStreamBuffer.GetBuffer(), 7, num - 1, num / 3);
		}
		m_sendStreamBuffer.Seek(0L, SeekOrigin.Begin);
		binaryWriter.Write(EndianBitConverter.GetBigEndian(num));
		binaryWriter.Write((byte)messageFlag);
		return num;
	}

	[Obsolete]
	private void PrintData(string tag)
	{
		string text = "";
		byte[] array = new byte[m_processEndIndex - m_processStartIndex + 1];
		int num = 0;
		for (int i = m_processStartIndex; i <= m_processEndIndex; i++)
		{
			array[num] = m_sendStreamBuffer.GetBuffer()[i];
			text = text + array[num] + " ";
			num++;
		}
		_ = array[0] << 8;
		int num2 = array[1];
		_ = array[2] << 24;
		num2 = array[3] << 16;
		int num3 = array[4] << 8;
		int num4 = array[5];
	}

	[Obsolete]
	private void TryDecrypt(string tag)
	{
		string text = "";
		int num = 0;
		byte[] array = new byte[m_processEndIndex - m_processStartIndex + 1];
		for (int i = m_processStartIndex; i <= m_processEndIndex; i++)
		{
			array[num] = m_sendStreamBuffer.GetBuffer()[i];
			num++;
		}
		Decrypt(m_key, m_decryptBox, m_pwd, array, 0, array.Length - 1);
		for (int j = 0; j < array.Length; j++)
		{
			text = text + array[j] + " ";
		}
		_ = array[0] << 8;
		int num2 = array[1];
		_ = array[2] << 24;
		num2 = array[3] << 16;
		int num3 = array[4] << 8;
		int num4 = array[5];
	}

	public NetPacketReadResult UnPackHeader(out INetMsg msg, out MessageFlag flag, out int packetLength)
	{
		msg = null;
		flag = MessageFlag.None;
		packetLength = 0;
		m_receiveStreamBuffer.Refresh();
		int readIndex = m_receiveStreamBuffer.readIndex;
		m_receiveStreamBuffer.readIndex = readIndex + 4;
		flag = (MessageFlag)m_receiveStreamBuffer.ReadByte();
		m_receiveStreamBuffer.readIndex = readIndex;
		int num = m_receiveStreamBuffer.ReadInt32();
		bool flag2 = (flag & MessageFlag.GCMEncrypt) != 0;
		if (flag2 && (flag & MessageFlag.Encrypt) != 0)
		{
			throw new InvalidDataException("Invalid Gate packet flags.");
		}
		GateGcmCipher gateGcmCipher = Volatile.Read(ref m_gcm);
		if (flag2)
		{
			if (gateGcmCipher == null)
			{
				if (m_keyInstalled)
				{
					throw new InvalidDataException("GCM packet received with a non-GCM key.");
				}
				return NetPacketReadResult.WaitingEncryptKey;
			}
			gateGcmCipher.Open(m_receiveStreamBuffer.GetBuffer(), num);
			num -= 24;
			m_receiveStreamBuffer.Length = num;
		}
		else if (flag.HasFlag(MessageFlag.Encrypt))
		{
			if (m_pwd == null)
			{
				if (gateGcmCipher != null)
				{
					throw new InvalidDataException("RC4 packet received with a GCM key.");
				}
				return NetPacketReadResult.WaitingEncryptKey;
			}
			Decrypt(m_key, m_decryptBox, m_pwd, m_receiveStreamBuffer.GetBuffer(), 7, num - 1);
		}
		else
		{
			Obfuscate(m_weakKey, m_receiveStreamBuffer.GetBuffer(), 7, num - 1, num / 3);
		}
		m_receiveStreamBuffer.ReadByte();
		ushort num2 = m_receiveStreamBuffer.ReadUInt16();
		ushort errorId = m_receiveStreamBuffer.ReadUInt16();
		uint seqNo = m_receiveStreamBuffer.ReadUInt32();
		uint num3 = m_receiveStreamBuffer.ReadUInt32();
		m_receiveStreamBuffer.ReadUInt64();
		if (m_isFirstReceived)
		{
			m_isFirstReceived = false;
		}
		if (flag.HasFlag(MessageFlag.Compress))
		{
			try
			{
				m_receiveStreamBuffer.Position = m_receiveStreamBuffer.readIndex;
				int num4 = CompressUtility.Decompress(CompressMethod.LZ4, m_receiveStreamBuffer.memStream, num, 0);
				byte[] buffer = m_receiveStreamBuffer.GetBuffer();
				Buffer.BlockCopy(buffer, num, buffer, 25, num4);
				num = 25 + num4;
			}
			catch (Exception ex)
			{
				Debug.LogError($"解压失败 proto:{num2} length:{num} pushSeq:{num3}" + ", 错误原因: " + ex.ToString());
				if (flag2)
				{
					throw;
				}
			}
			m_receiveStreamBuffer.Length = num;
		}
		NetMsgData netMsgData = NetMsgData.Get();
		netMsgData.SetData(num2, seqNo, 0u, errorId, num3);
		msg = netMsgData;
		m_receiveStreamBuffer.Position = 25L;
		packetLength = num;
		return NetPacketReadResult.Success;
	}

	public bool UnPackPacket(INetMsg msg, MessageFlag flag)
	{
		if (!(msg is NetMsgData netMsgData))
		{
			return false;
		}
		int num = (int)ReceiveStream.Position;
		int num2 = (int)ReceiveStream.Length - num;
		if (ClientProtocal.ClientProtocalMap.TryGetValue((CSProtoIDType)netMsgData.msgId, out var value))
		{
			IExtensible extensible;
			try
			{
				extensible = m_protobufModel.Deserialize(ReceiveStream, value, num2) as IExtensible;
			}
			catch (Exception ex)
			{
				extensible = null;
				Debug.LogError($"协议 {netMsgData.msgId} 解析失败, 错误原因: {ex.ToString()}");
			}
			if (extensible == null)
			{
				ClientProtocal.ClientProtoDescMap.TryGetValue((CSProtoIDType)netMsgData.msgId, out var value2);
				Debug.LogError($"协议 {netMsgData.msgId} {value2} 解析失败" + $", 包体加密 {flag.HasFlag(MessageFlag.Encrypt)}" + $", 压缩 {flag.HasFlag(MessageFlag.Compress)}");
				return false;
			}
			netMsgData.protoData = extensible;
		}
		if (ClientProtocal.LuaProtoHash.ContainsKey(netMsgData.msgId))
		{
			ReceiveStream.Position = num;
			m_receiveStreamBuffer.Refresh();
			netMsgData.bytes = m_receiveStreamBuffer.ReadBytes(num2);
		}
		return true;
	}

	[Obsolete]
	private bool IsEncrypt(byte flag)
	{
		return (flag & 1) > 0;
	}

	private void Obfuscate(byte[] key, byte[] data, int startIndex, int endIndex, int beginPlace)
	{
		for (int i = startIndex; i <= endIndex; i++)
		{
			data[i] ^= key[(i - startIndex + beginPlace) % key.Length];
		}
	}

	private void Gen256Key(byte[] key, byte[] pwd)
	{
		if (pwd != null)
		{
			for (int i = 0; i < 256; i++)
			{
				key[i] = (byte)i;
			}
			byte b = 0;
			for (int j = 0; j < 256; j++)
			{
				b = (byte)(b + key[j] + pwd[j % pwd.Length]);
				ref byte reference = ref key[j];
				ref byte reference2 = ref key[b];
				byte b2 = key[b];
				byte b3 = key[j];
				reference = b2;
				reference2 = b3;
			}
		}
	}

	public byte[] Encrypt(byte[] key, byte[] box, byte[] pwd, byte[] data, int startIndex, int endIndex)
	{
		if (pwd == null)
		{
			return data;
		}
		Buffer.BlockCopy(key, 0, box, 0, 256);
		byte b = 0;
		byte b2 = 0;
		for (int i = startIndex; i <= endIndex; i++)
		{
			b++;
			b2 += box[b];
			ref byte reference = ref box[b];
			ref byte reference2 = ref box[b2];
			byte b3 = box[b2];
			byte b4 = box[b];
			reference = b3;
			reference2 = b4;
			byte b5 = (byte)(box[b] + box[b2]);
			data[i] ^= box[b5];
		}
		return data;
	}

	[MethodImpl((MethodImplOptions)256)]
	public byte[] Decrypt(byte[] key, byte[] box, byte[] pwd, byte[] data, int startIndex, int endIndex)
	{
		return Encrypt(key, box, pwd, data, startIndex, endIndex);
	}

	public void Reset()
	{
		ClearEncryption();
		m_pwd = null;
		m_signature = 0uL;
		m_isFirstReceived = true;
		if (m_sendStreamBuffer != null)
		{
			m_sendStreamBuffer = null;
		}
		m_receiveStreamBuffer?.Reset();
		if (m_receiveStreamBuffer != null)
		{
			m_receiveStreamBuffer = null;
		}
	}

	public void Dispose()
	{
		ClearEncryption();
		m_pwd = null;
		m_signature = 0uL;
		if (m_sendStreamBuffer != null)
		{
			m_sendStreamBuffer.Dispose();
			m_sendStreamBuffer = null;
		}
		if (m_receiveStreamBuffer != null)
		{
			m_receiveStreamBuffer.Dispose();
			m_receiveStreamBuffer = null;
		}
	}

	private void ClearEncryption()
	{
		Volatile.Write(ref m_gcm, null);
		Volatile.Write(ref m_pwd, null);
		m_keyInstalled = false;
	}
}
