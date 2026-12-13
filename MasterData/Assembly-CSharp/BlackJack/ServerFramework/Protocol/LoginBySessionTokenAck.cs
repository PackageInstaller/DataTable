using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public sealed class LoginBySessionTokenAck : IMessage<LoginBySessionTokenAck>, IMessage, IEquatable<LoginBySessionTokenAck>, IDeepCloneable<LoginBySessionTokenAck>
{
	private static readonly MessageParser<LoginBySessionTokenAck> _parser = new MessageParser<LoginBySessionTokenAck>(() => new LoginBySessionTokenAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SessionKeyFieldNumber = 2;

	private ulong SessionKey_;

	[DebuggerNonUserCode]
	public static MessageParser<LoginBySessionTokenAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginBySessionTokenAckReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong SessionKey
	{
		get
		{
			return SessionKey_;
		}
		set
		{
			SessionKey_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenAck()
	{
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenAck(LoginBySessionTokenAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SessionKey_ = _1.SessionKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenAck Clone()
	{
		return new LoginBySessionTokenAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LoginBySessionTokenAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginBySessionTokenAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (SessionKey != _1.SessionKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SessionKey != 0L)
		{
			num ^= SessionKey.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SessionKey != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(SessionKey);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SessionKey != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SessionKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LoginBySessionTokenAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SessionKey != 0L)
			{
				SessionKey = _1.SessionKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				SessionKey = _1.ReadUInt64();
				break;
			}
		}
	}
}
