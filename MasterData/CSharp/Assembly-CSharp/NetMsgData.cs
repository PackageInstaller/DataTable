using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Gameplay.Utility;
using ProtoBuf;

public class NetMsgData : INetMsg
{
	private static Queue<NetMsgData> s_queue = new Queue<NetMsgData>();

	private static object s_lockObject = new object();

	public ushort crc16;

	public ushort errorId;

	public uint seqNo;

	[Obsolete]
	public uint playerId;

	public byte[] bytes;

	public IExtensible protoData;

	public uint pushSeq;

	public bool isMask;

	public ushort msgId { get; private set; }

	public OnNetMsgCallback callback { get; private set; }

	public static NetMsgData Get()
	{
		using (new ProfilerScopeName("NetMsgData MutexLock"))
		{
			lock (s_lockObject)
			{
				if (s_queue.Count > 0)
				{
					return s_queue.Dequeue();
				}
				return new NetMsgData();
			}
		}
	}

	public static void Return(NetMsgData obj, RecycleProtoType recycleProtoType = RecycleProtoType.All)
	{
		if (obj == null)
		{
			return;
		}
		ProtoPoolBase protoPoolBase = null;
		int messageId = 0;
		using (new ProfilerScopeName("NetMsgData MutexLock"))
		{
			lock (s_lockObject)
			{
				if (obj.protoData != null && recycleProtoType != RecycleProtoType.None)
				{
					protoPoolBase = obj.protoData as ProtoPoolBase;
					messageId = ((recycleProtoType == RecycleProtoType.WhiteList) ? obj.msgId : 0);
				}
				obj.Clear();
				s_queue.Enqueue(obj);
			}
		}
		if (protoPoolBase != null)
		{
			ProtoFactory.Recycle(protoPoolBase, messageId);
		}
	}

	public static int Count()
	{
		using (new ProfilerScopeName("NetMsgData MutexLock"))
		{
			lock (s_lockObject)
			{
				return s_queue.Count;
			}
		}
	}

	public static void ClearCache()
	{
		using (new ProfilerScopeName("NetMsgData MutexLock"))
		{
			lock (s_lockObject)
			{
				s_queue.Clear();
			}
		}
	}

	public void SetData(ushort msgId, uint seqNo, uint playerId, ushort errorId, uint pushSeq)
	{
		Clear();
		this.msgId = msgId;
		this.seqNo = seqNo;
		this.errorId = errorId;
		this.playerId = playerId;
		this.pushSeq = pushSeq;
	}

	public void SetData(ushort msgId, uint playerId, IExtensible protoData, OnNetMsgCallback callback, bool isMask)
	{
		Clear();
		this.msgId = msgId;
		this.playerId = playerId;
		this.protoData = protoData;
		this.callback = callback;
		this.isMask = isMask;
	}

	public void SetData(ushort msgId, uint playerId, byte[] bytes, OnNetMsgCallback callback, bool isMask, bool isLogin)
	{
		Clear();
		this.msgId = msgId;
		this.playerId = playerId;
		this.bytes = bytes;
		this.callback = callback;
		this.isMask = isMask;
	}

	public void SetData(ushort msgId, uint playerId, uint seqNo, IExtensible protoData, OnNetMsgCallback callback, bool isMask)
	{
		Clear();
		this.msgId = msgId;
		this.playerId = playerId;
		this.seqNo = seqNo;
		this.protoData = protoData;
		this.callback = callback;
		this.isMask = isMask;
	}

	public void Clear()
	{
		msgId = 0;
		crc16 = 0;
		errorId = 0;
		seqNo = 0u;
		bytes = null;
		protoData = null;
		pushSeq = 0u;
	}
}
