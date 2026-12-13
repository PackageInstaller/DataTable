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

	protected delegate void SubscribeDelegate(NetDataReader _1, object _1);

	private readonly NetSerializer _netSerializer;

	private readonly Dictionary<ulong, SubscribeDelegate> _callbacks = new Dictionary<ulong, SubscribeDelegate>();

	private readonly NetDataWriter _netDataWriter = new NetDataWriter();

	public NetPacketProcessor()
	{
		_netSerializer = new NetSerializer();
	}

	public NetPacketProcessor(int _1)
	{
		_netSerializer = new NetSerializer(_1);
	}

	protected virtual ulong GetHash<T>()
	{
		return HashCache<T>.Id;
	}

	protected virtual SubscribeDelegate GetCallbackFromData(NetDataReader _1)
	{
		ulong uLong = _1.GetULong();
		if (!_callbacks.TryGetValue(uLong, out var value))
		{
			throw new ParseException("Undefined packet in NetDataReader");
		}
		return value;
	}

	protected virtual void WriteHash<T>(NetDataWriter _1)
	{
		_1.Put(GetHash<T>());
	}

	public void RegisterNestedType<T>() where T : struct, INetSerializable
	{
		_netSerializer.RegisterNestedType<T>();
	}

	public void RegisterNestedType<T>(Action<NetDataWriter, T> _1, Func<NetDataReader, T> _1)
	{
		_netSerializer.RegisterNestedType(_1, _1);
	}

	public void RegisterNestedType<T>(Func<T> _1) where T : class, INetSerializable
	{
		_netSerializer.RegisterNestedType(_1);
	}

	public void ReadAllPackets(NetDataReader _1)
	{
		while (_1.AvailableBytes > 0)
		{
			ReadPacket(_1);
		}
	}

	public void ReadAllPackets(NetDataReader _1, object _1)
	{
		while (_1.AvailableBytes > 0)
		{
			ReadPacket(_1, _1);
		}
	}

	public void ReadPacket(NetDataReader _1)
	{
		ReadPacket(_1, null);
	}

	public void Send<T>(NetPeer _1, T _1, DeliveryMethod _1) where T : class, new()
	{
		_netDataWriter.Reset();
		Write(_netDataWriter, _1);
		_1.Send(_netDataWriter, _1);
	}

	public void SendNetSerializable<T>(NetPeer _1, T _1, DeliveryMethod _1) where T : INetSerializable
	{
		_netDataWriter.Reset();
		WriteNetSerializable(_netDataWriter, _1);
		_1.Send(_netDataWriter, _1);
	}

	public void Send<T>(NetManager _1, T _1, DeliveryMethod _1) where T : class, new()
	{
		_netDataWriter.Reset();
		Write(_netDataWriter, _1);
		_1.SendToAll(_netDataWriter, _1);
	}

	public void SendNetSerializable<T>(NetManager _1, T _1, DeliveryMethod _1) where T : INetSerializable
	{
		_netDataWriter.Reset();
		WriteNetSerializable(_netDataWriter, _1);
		_1.SendToAll(_netDataWriter, _1);
	}

	public void Write<T>(NetDataWriter _1, T _1) where T : class, new()
	{
		WriteHash<T>(_1);
		_netSerializer.Serialize(_1, _1);
	}

	public void WriteNetSerializable<T>(NetDataWriter _1, T _1) where T : INetSerializable
	{
		WriteHash<T>(_1);
		_1.Serialize(_1);
	}

	public byte[] Write<T>(T _1) where T : class, new()
	{
		_netDataWriter.Reset();
		WriteHash<T>(_netDataWriter);
		_netSerializer.Serialize(_netDataWriter, _1);
		return _netDataWriter.CopyData();
	}

	public byte[] WriteNetSerializable<T>(T _1) where T : INetSerializable
	{
		_netDataWriter.Reset();
		WriteHash<T>(_netDataWriter);
		_1.Serialize(_netDataWriter);
		return _netDataWriter.CopyData();
	}

	public void ReadPacket(NetDataReader _1, object _1)
	{
		GetCallbackFromData(_1)(_1, _1);
	}

	public void Subscribe<T>(Action<T> _1, Func<T> _1) where T : class, new()
	{
		_netSerializer.Register<T>();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			T val = _1();
			_netSerializer.Deserialize(netDataReader, val);
			_1(val);
		}));
	}

	public void Subscribe<T, TUserData>(Action<T, TUserData> _1, Func<T> _1) where T : class, new()
	{
		_netSerializer.Register<T>();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			T val = _1();
			_netSerializer.Deserialize(netDataReader, val);
			_1(val, (TUserData)obj);
		}));
	}

	public void SubscribeReusable<T>(Action<T> _1) where T : class, new()
	{
		_netSerializer.Register<T>();
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			_netSerializer.Deserialize(netDataReader, reference);
			_1(reference);
		}));
	}

	public void SubscribeReusable<T, TUserData>(Action<T, TUserData> _1) where T : class, new()
	{
		_netSerializer.Register<T>();
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			_netSerializer.Deserialize(netDataReader, reference);
			_1(reference, (TUserData)obj);
		}));
	}

	public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> _1, Func<T> _1) where T : INetSerializable
	{
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			T arg = _1();
			arg.Deserialize(netDataReader);
			_1(arg, (TUserData)obj);
		}));
	}

	public void SubscribeNetSerializable<T>(Action<T> _1, Func<T> _1) where T : INetSerializable
	{
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj2) =>
		{
			T obj = _1();
			obj.Deserialize(netDataReader);
			_1(obj);
		}));
	}

	public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> _1) where T : INetSerializable, new()
	{
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			reference.Deserialize(netDataReader);
			_1(reference, (TUserData)obj);
		}));
	}

	public void SubscribeNetSerializable<T>(Action<T> _1) where T : INetSerializable, new()
	{
		T reference = new T();
		_callbacks.set_Item(GetHash<T>(), (SubscribeDelegate)((NetDataReader netDataReader, object obj) =>
		{
			reference.Deserialize(netDataReader);
			_1(reference);
		}));
	}

	public bool RemoveSubscription<T>()
	{
		return _callbacks.Remove(GetHash<T>());
	}
}
