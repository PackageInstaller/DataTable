using System;
using System.Collections.Generic;

namespace FlyingWormConsole3.LiteNetLib.Utils;

public class NetPacketProcessor
{
	private static class HashCache<T>
	{
		public static readonly ulong Id;

		static HashCache()
		{
			ulong num = 14695981039346656037uL;
			string text = typeof(T).ToString();
			for (int i = 0; i < text.Length; i++)
			{
				num ^= text.get_Chars(i);
				num *= 1099511628211L;
			}
			Id = num;
		}
	}

	protected delegate void SubscribeDelegate(NetDataReader p1, object p2);

	private readonly NetSerializer _netSerializer;

	private readonly Dictionary<ulong, SubscribeDelegate> _callbacks = new Dictionary<ulong, SubscribeDelegate>();

	private readonly NetDataWriter _netDataWriter = new NetDataWriter();

	public NetPacketProcessor()
	{
		_netSerializer = new NetSerializer();
	}

	public NetPacketProcessor(int p1)
	{
		_netSerializer = new NetSerializer(p1);
	}

	protected virtual ulong GetHash<T>()
	{
		return HashCache<T>.Id;
	}

	protected virtual SubscribeDelegate GetCallbackFromData(NetDataReader p1)
	{
		ulong uLong = p1.GetULong();
		if (!_callbacks.TryGetValue(uLong, out var value))
		{
			throw new ParseException("Undefined packet in NetDataReader");
		}
		return value;
	}

	protected virtual void WriteHash<T>(NetDataWriter p1)
	{
		p1.Put(GetHash<T>());
	}

	public void RegisterNestedType<T>() where T : struct, INetSerializable
	{
		_netSerializer.RegisterNestedType<T>();
	}

	public void RegisterNestedType<T>(Action<NetDataWriter, T> p1, Func<NetDataReader, T> p2)
	{
		_netSerializer.RegisterNestedType(p1, p2);
	}

	public void RegisterNestedType<T>(Func<T> p1) where T : class, INetSerializable
	{
		_netSerializer.RegisterNestedType(p1);
	}

	public void ReadAllPackets(NetDataReader p1)
	{
		while (p1.AvailableBytes > 0)
		{
			ReadPacket(p1);
		}
	}

	public void ReadAllPackets(NetDataReader p1, object p2)
	{
		while (p1.AvailableBytes > 0)
		{
			ReadPacket(p1, p2);
		}
	}

	public void ReadPacket(NetDataReader p1)
	{
		ReadPacket(p1, null);
	}

	public void Send<T>(NetPeer p1, T p2, DeliveryMethod p3) where T : class, new()
	{
		_netDataWriter.Reset();
		Write(_netDataWriter, p2);
		p1.Send(_netDataWriter, p3);
	}

	public void SendNetSerializable<T>(NetPeer p1, T p2, DeliveryMethod p3) where T : INetSerializable
	{
		_netDataWriter.Reset();
		WriteNetSerializable(_netDataWriter, p2);
		p1.Send(_netDataWriter, p3);
	}

	public void Send<T>(NetManager p1, T p2, DeliveryMethod p3) where T : class, new()
	{
		_netDataWriter.Reset();
		Write(_netDataWriter, p2);
		p1.SendToAll(_netDataWriter, p3);
	}

	public void SendNetSerializable<T>(NetManager p1, T p2, DeliveryMethod p3) where T : INetSerializable
	{
		_netDataWriter.Reset();
		WriteNetSerializable(_netDataWriter, p2);
		p1.SendToAll(_netDataWriter, p3);
	}

	public void Write<T>(NetDataWriter p1, T p2) where T : class, new()
	{
		WriteHash<T>(p1);
		_netSerializer.Serialize(p1, p2);
	}

	public void WriteNetSerializable<T>(NetDataWriter p1, T p2) where T : INetSerializable
	{
		WriteHash<T>(p1);
		p2.Serialize(p1);
	}

	public byte[] Write<T>(T p1) where T : class, new()
	{
		_netDataWriter.Reset();
		WriteHash<T>(_netDataWriter);
		_netSerializer.Serialize(_netDataWriter, p1);
		return _netDataWriter.CopyData();
	}

	public byte[] WriteNetSerializable<T>(T p1) where T : INetSerializable
	{
		_netDataWriter.Reset();
		WriteHash<T>(_netDataWriter);
		p1.Serialize(_netDataWriter);
		return _netDataWriter.CopyData();
	}

	public void ReadPacket(NetDataReader p1, object p2)
	{
		GetCallbackFromData(p1)(p1, p2);
	}

	public void Subscribe<T>(Action<T> p1, Func<T> p2) where T : class, new()
	{
		_netSerializer.Register<T>();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p3, object obj) =>
		{
			T val = p2();
			_netSerializer.Deserialize(p3, val);
			p1(val);
		}));
	}

	public void Subscribe<T, TUserData>(Action<T, TUserData> p1, Func<T> p2) where T : class, new()
	{
		_netSerializer.Register<T>();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p3, object obj) =>
		{
			T val = p2();
			_netSerializer.Deserialize(p3, val);
			p1(val, (TUserData)obj);
		}));
	}

	public void SubscribeReusable<T>(Action<T> p1) where T : class, new()
	{
		_netSerializer.Register<T>();
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p2, object obj) =>
		{
			_netSerializer.Deserialize(p2, reference);
			p1(reference);
		}));
	}

	public void SubscribeReusable<T, TUserData>(Action<T, TUserData> p1) where T : class, new()
	{
		_netSerializer.Register<T>();
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p2, object obj) =>
		{
			_netSerializer.Deserialize(p2, reference);
			p1(reference, (TUserData)obj);
		}));
	}

	public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> p1, Func<T> p2) where T : INetSerializable
	{
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p3, object obj) =>
		{
			T arg = p2();
			arg.Deserialize(p3);
			p1(arg, (TUserData)obj);
		}));
	}

	public void SubscribeNetSerializable<T>(Action<T> p1, Func<T> p2) where T : INetSerializable
	{
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p3, object obj2) =>
		{
			T obj = p2();
			obj.Deserialize(p3);
			p1(obj);
		}));
	}

	public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> p1) where T : INetSerializable, new()
	{
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p2, object obj) =>
		{
			reference.Deserialize(p2);
			p1(reference, (TUserData)obj);
		}));
	}

	public void SubscribeNetSerializable<T>(Action<T> p1) where T : INetSerializable, new()
	{
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader p2, object obj) =>
		{
			reference.Deserialize(p2);
			p1(reference);
		}));
	}

	public bool RemoveSubscription<T>()
	{
		return _callbacks.Remove(GetHash<T>());
	}
}
