using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ToolUtil;

public static class ProtobufGoogleHelper
{
	public static object DeserializeMsgByType(Type _1, Stream _1)
	{
		try
		{
			IMessage message = (IMessage)Activator.CreateInstance(_1);
			message.MergeFrom(_1);
			return message;
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static object DeserializeMsgByType(Type _1, ByteString _1)
	{
		try
		{
			IMessage message = (IMessage)Activator.CreateInstance(_1);
			message.MergeFrom(_1);
			return message;
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static object DeserializeMsgByType(Type _1, byte[] _1, int _1, int _1)
	{
		try
		{
			IMessage message = (IMessage)Activator.CreateInstance(_1);
			message.MergeFrom(_1, _1, _1);
			return message;
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static void DeserializeListObject<T>(Type _1, byte[] _1, int _1, int _1, ref List<T> _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<T>();
		}
		int num = _1;
		while (num < _1)
		{
			int network = BitConverter.ToInt32(_1, num);
			network = IPAddress.NetworkToHostOrder(network);
			num += 4;
			object obj = DeserializeMsgByType(_1, _1, num, network);
			if (obj != null)
			{
				_1.Add((T)obj);
			}
			num += network;
		}
	}

	public static void DeserializeListObject<T>(Type _1, byte[] _1, ref List<T> _1) where T : IMessage<T>, new()
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<T>();
		}
		int num = 0;
		while (num < _1.Length)
		{
			int network = BitConverter.ToInt32(_1, num);
			network = IPAddress.NetworkToHostOrder(network);
			num += 4;
			T val = DeserializeObject<T>(_1, num, network);
			if (val != null)
			{
				_1.Add(val);
			}
			num += network;
		}
	}

	public static void DeserializeListObject<T>(Dictionary<int, T> _1, byte[] _1) where T : IMessage<T>, new()
	{
		if (_1 == null)
		{
			return;
		}
		FieldDescriptor fieldDescriptor = null;
		int num = 0;
		while (num < _1.Length)
		{
			int network = BitConverter.ToInt32(_1, num);
			network = IPAddress.NetworkToHostOrder(network);
			num += 4;
			T val = DeserializeObject<T>(_1, num, network);
			if (val != null)
			{
				if (fieldDescriptor == null)
				{
					fieldDescriptor = val.Descriptor.FindFieldByName("ID");
				}
				int key = (int)fieldDescriptor.Accessor.GetValue(val);
				_1.Add(key, val);
			}
			num += network;
		}
	}

	public static T DeserializeObject<T>(byte[] _1) where T : IMessage<T>, new()
	{
		return new MessageParser<T>(() => new T()).ParseFrom(_1);
	}

	public static T DeserializeObject<T>(byte[] _1, int _1, int _1) where T : IMessage<T>, new()
	{
		return new MessageParser<T>(() => new T()).ParseFrom(_1, _1, _1);
	}

	public static void SerializeObject(object _1, Stream _1)
	{
		try
		{
			if (_1 is IMessage)
			{
				((IMessage)_1).WriteTo(_1);
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static byte[] SerializeObject(object _1)
	{
		try
		{
			if (_1 is IMessage)
			{
				return ((IMessage)_1).ToByteArray();
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
		return null;
	}

	public static byte[] SerializeObject<T>(T _1) where T : IMessage
	{
		try
		{
			return _1.ToByteArray();
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static int GetObjectSerializeSize(object _1)
	{
		if (_1 is IMessage)
		{
			return ((IMessage)_1).CalculateSize();
		}
		return 0;
	}

	public static void SerializeList<T>(List<T> _1, Stream _1)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			foreach (T item in _1)
			{
				memoryStream.Position = 0L;
				((IMessage)(object)item).WriteTo(memoryStream);
				int num = (int)memoryStream.Position;
				byte[] bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(num));
				_1.Write(bytes, 0, bytes.Length);
				_1.Write(memoryStream.ToArray(), 0, num);
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}
}
