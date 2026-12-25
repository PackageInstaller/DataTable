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
	public LoginBySessionTokenAck(LoginBySessionTokenAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SessionKey_ = p1.SessionKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenAck Clone()
	{
		return new LoginBySessionTokenAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LoginBySessionTokenAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginBySessionTokenAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (SessionKey != p1.SessionKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SessionKey != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(SessionKey);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(LoginBySessionTokenAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SessionKey != 0L)
			{
				SessionKey = p1.SessionKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				SessionKey = p1.ReadUInt64();
				break;
			}
		}
	}
}
