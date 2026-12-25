using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PushInfoInitReq : IMessage<PushInfoInitReq>, IMessage, IEquatable<PushInfoInitReq>, IDeepCloneable<PushInfoInitReq>
{
	private static readonly MessageParser<PushInfoInitReq> _parser = new MessageParser<PushInfoInitReq>(() => new PushInfoInitReq());

	private UnknownFieldSet _unknownFields;

	public const int DeviceTypeFieldNumber = 1;

	private int DeviceType_;

	public const int ChannelIdFieldNumber = 2;

	private string ChannelId_ = "";

	public const int TokenFieldNumber = 3;

	private string Token_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PushInfoInitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PushReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DeviceType
	{
		get
		{
			return DeviceType_;
		}
		set
		{
			DeviceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ChannelId
	{
		get
		{
			return ChannelId_;
		}
		set
		{
			ChannelId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Token
	{
		get
		{
			return Token_;
		}
		set
		{
			Token_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public PushInfoInitReq()
	{
	}

	[DebuggerNonUserCode]
	public PushInfoInitReq(PushInfoInitReq p1)
		: this()
	{
		DeviceType_ = p1.DeviceType_;
		ChannelId_ = p1.ChannelId_;
		Token_ = p1.Token_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PushInfoInitReq Clone()
	{
		return new PushInfoInitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PushInfoInitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PushInfoInitReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DeviceType != p1.DeviceType)
		{
			return false;
		}
		if (ChannelId != p1.ChannelId)
		{
			return false;
		}
		if (Token != p1.Token)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DeviceType != 0)
		{
			num ^= DeviceType.GetHashCode();
		}
		if (ChannelId.Length != 0)
		{
			num ^= ChannelId.GetHashCode();
		}
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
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
		if (DeviceType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DeviceType);
		}
		if (ChannelId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ChannelId);
		}
		if (Token.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Token);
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
		if (DeviceType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeviceType);
		}
		if (ChannelId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChannelId);
		}
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PushInfoInitReq p1)
	{
		if (p1 != null)
		{
			if (p1.DeviceType != 0)
			{
				DeviceType = p1.DeviceType;
			}
			if (p1.ChannelId.Length != 0)
			{
				ChannelId = p1.ChannelId;
			}
			if (p1.Token.Length != 0)
			{
				Token = p1.Token;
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
				DeviceType = p1.ReadInt32();
				break;
			case 18u:
				ChannelId = p1.ReadString();
				break;
			case 26u:
				Token = p1.ReadString();
				break;
			}
		}
	}
}
