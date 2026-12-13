using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LoginQueueSignUpdateNtf : IMessage<LoginQueueSignUpdateNtf>, IMessage, IEquatable<LoginQueueSignUpdateNtf>, IDeepCloneable<LoginQueueSignUpdateNtf>
{
	private static readonly MessageParser<LoginQueueSignUpdateNtf> _parser = new MessageParser<LoginQueueSignUpdateNtf>(() => new LoginQueueSignUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int expiredTimeFieldNumber = 1;

	private long expiredTime_;

	public const int SignFieldNumber = 2;

	private string Sign_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<LoginQueueSignUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long expiredTime
	{
		get
		{
			return expiredTime_;
		}
		set
		{
			expiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public LoginQueueSignUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public LoginQueueSignUpdateNtf(LoginQueueSignUpdateNtf _1)
		: this()
	{
		expiredTime_ = _1.expiredTime_;
		Sign_ = _1.Sign_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginQueueSignUpdateNtf Clone()
	{
		return new LoginQueueSignUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LoginQueueSignUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginQueueSignUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (expiredTime != _1.expiredTime)
		{
			return false;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (expiredTime != 0L)
		{
			num ^= expiredTime.GetHashCode();
		}
		if (Sign.Length != 0)
		{
			num ^= Sign.GetHashCode();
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
		if (expiredTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(expiredTime);
		}
		if (Sign.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Sign);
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
		if (expiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(expiredTime);
		}
		if (Sign.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sign);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LoginQueueSignUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.expiredTime != 0L)
			{
				expiredTime = _1.expiredTime;
			}
			if (_1.Sign.Length != 0)
			{
				Sign = _1.Sign;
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
				expiredTime = _1.ReadInt64();
				break;
			case 18u:
				Sign = _1.ReadString();
				break;
			}
		}
	}
}
