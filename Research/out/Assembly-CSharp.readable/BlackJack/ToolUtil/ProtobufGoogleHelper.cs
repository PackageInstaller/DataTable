using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ToolUtil;

public static class ProtobufGoogleHelper
{
	public static object DeserializeMsgByType(Type p1, Stream p2)
	{
		try
		{
			IMessage message = (IMessage)Activator.CreateInstance(p1);
			message.MergeFrom(p2);
			return message;
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static object DeserializeMsgByType(Type p1, ByteString p2)
	{
		try
		{
			IMessage message = (IMessage)Activator.CreateInstance(p1);
			message.MergeFrom(p2);
			return message;
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static object DeserializeMsgByType(Type p1, byte[] p2, int p3, int p4)
	{
		try
		{
			IMessage message = (IMessage)Activator.CreateInstance(p1);
			message.MergeFrom(p2, p3, p4);
			return message;
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static void DeserializeListObject<T>(Type p1, byte[] p2, int p3, int p4, ref List<T> p5)
	{
		if (p2 == null)
		{
			return;
		}
		if (p5 == null)
		{
			p5 = new List<T>();
		}
		int num = p3;
		while (num < p4)
		{
			int network = BitConverter.ToInt32(p2, num);
			network = IPAddress.NetworkToHostOrder(network);
			num += 4;
			object obj = DeserializeMsgByType(p1, p2, num, network);
			if (obj != null)
			{
				p5.Add((T)obj);
			}
			num += network;
		}
	}

	public static void DeserializeListObject<T>(Type p1, byte[] p2, ref List<T> p3) where T : IMessage<T>, new()
	{
		if (p2 == null)
		{
			return;
		}
		if (p3 == null)
		{
			p3 = new List<T>();
		}
		int num = 0;
		while (num < p2.Length)
		{
			int network = BitConverter.ToInt32(p2, num);
			network = IPAddress.NetworkToHostOrder(network);
			num += 4;
			T val = DeserializeObject<T>(p2, num, network);
			if (val != null)
			{
				p3.Add(val);
			}
			num += network;
		}
	}

	public static void DeserializeListObject<T>(Dictionary<int, T> p1, byte[] p2) where T : IMessage<T>, new()
	{
		if (p2 == null)
		{
			return;
		}
		FieldDescriptor fieldDescriptor = null;
		int num = 0;
		while (num < p2.Length)
		{
			int network = BitConverter.ToInt32(p2, num);
			network = IPAddress.NetworkToHostOrder(network);
			num += 4;
			T val = DeserializeObject<T>(p2, num, network);
			if (val != null)
			{
				if (fieldDescriptor == null)
				{
					fieldDescriptor = val.Descriptor.FindFieldByName("ID");
				}
				int key = (int)fieldDescriptor.Accessor.GetValue(val);
				p1.Add(key, val);
			}
			num += network;
		}
	}

	public static T DeserializeObject<T>(byte[] p1) where T : IMessage<T>, new()
	{
		return new MessageParser<T>(() => new T()).ParseFrom(p1);
	}

	public static T DeserializeObject<T>(byte[] p1, int p2, int p3) where T : IMessage<T>, new()
	{
		return new MessageParser<T>(() => new T()).ParseFrom(p1, p2, p3);
	}

	public static void SerializeObject(object p1, Stream p2)
	{
		try
		{
			if (p1 is IMessage)
			{
				((IMessage)p1).WriteTo(p2);
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static byte[] SerializeObject(object p1)
	{
		try
		{
			if (p1 is IMessage)
			{
				return ((IMessage)p1).ToByteArray();
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
		return null;
	}

	public static byte[] SerializeObject<T>(T p1) where T : IMessage
	{
		try
		{
			return p1.ToByteArray();
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}

	public static int GetObjectSerializeSize(object p1)
	{
		if (p1 is IMessage)
		{
			return ((IMessage)p1).CalculateSize();
		}
		return 0;
	}

	public static void SerializeList<T>(List<T> p1, Stream p2)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			foreach (T item in p1)
			{
				memoryStream.Position = 0L;
				((IMessage)(object)item).WriteTo(memoryStream);
				int num = (int)memoryStream.Position;
				byte[] bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(num));
				p2.Write(bytes, 0, bytes.Length);
				p2.Write(memoryStream.ToArray(), 0, num);
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("ex={0}", arg);
			throw;
		}
	}
}
