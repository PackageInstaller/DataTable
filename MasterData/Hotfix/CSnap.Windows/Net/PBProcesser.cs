#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Reflection;
using CSnap.Core;
using Google.Protobuf;

namespace Net;

public class PBProcesser : IProcesser
{
	private Dictionary<Type, ushort> _typeToId = new Dictionary<Type, ushort>();

	private Dictionary<ushort, Type> _idToType = new Dictionary<ushort, Type>();

	private bool _isLittleEndian;

	private byte[] _idBuffer;

	public PBProcesser(bool isLittleEndian)
	{
		_isLittleEndian = isLittleEndian;
		_idBuffer = new byte[2];
	}

	public void Marshal(DoubleEndStream stream, object obj)
	{
		IMessage message = obj as IMessage;
		Type type = obj.GetType();
		if (message == null)
		{
			Log.Error("msg type error {0}", type);
			return;
		}
		if (!_typeToId.TryGetValue(type, out var value))
		{
			Log.Error("unregister msg type {0}", type);
			return;
		}
		message.WriteTo(stream);
		lock (this)
		{
			if (_isLittleEndian)
			{
				_idBuffer[0] = (byte)(value & 0xFF);
				_idBuffer[1] = (byte)((value >> 8) & 0xFF);
			}
			else
			{
				_idBuffer[0] = (byte)((value >> 8) & 0xFF);
				_idBuffer[1] = (byte)(value & 0xFF);
			}
			stream.Write(_idBuffer, 0, 2);
		}
	}

	public object Unmarshal(DoubleEndStream stream)
	{
		byte[] buffer = stream.buffer;
		long position = stream.Position;
		ushort num = ((!_isLittleEndian) ? ((ushort)((buffer[position + 1] << 8) | buffer[position])) : ((ushort)(buffer[position] | (buffer[position + 1] << 8))));
		if (!_idToType.TryGetValue(num, out var value))
		{
			Log.Error("unregister msg type id {0}", num);
			return null;
		}
		stream.Position += 2L;
		int num2 = (int)(stream.Length - stream.Position);
		if (num2 < 0)
		{
			Log.Error("msg data length error {0}, type : {1}, stream length : {2}", num2, value, stream.Length);
			return null;
		}
		object obj = value.GetProperty("Parser", BindingFlags.Static | BindingFlags.Public).GetGetMethod().Invoke(null, null);
		IMessage result = obj.GetType().GetMethod("ParseFrom", new Type[3]
		{
			typeof(byte[]),
			typeof(int),
			typeof(int)
		}).Invoke(obj, new object[3]
		{
			buffer,
			(int)stream.Position,
			num2
		}) as IMessage;
		stream.Position += num2;
		return result;
	}

	public void Register<T>() where T : IMessage
	{
		Type typeFromHandle = typeof(T);
		ushort num = (ushort)_typeToId.Count;
		_typeToId.Add(typeFromHandle, num);
		_idToType.Add(num, typeFromHandle);
	}

	public void Register(Type t)
	{
		if (t.GetInterface("IMessage") == null)
		{
			Log.Error("register protobuf type error {0}", t);
		}
		else
		{
			ushort num = (ushort)_typeToId.Count;
			_typeToId.Add(t, num);
			_idToType.Add(num, t);
		}
	}
}
