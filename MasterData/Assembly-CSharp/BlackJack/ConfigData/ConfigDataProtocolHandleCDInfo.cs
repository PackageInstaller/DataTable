using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataProtocolHandleCDInfo : IMessage<ConfigDataProtocolHandleCDInfo>, IMessage, IEquatable<ConfigDataProtocolHandleCDInfo>, IDeepCloneable<ConfigDataProtocolHandleCDInfo>
{
	private static readonly MessageParser<ConfigDataProtocolHandleCDInfo> _parser = new MessageParser<ConfigDataProtocolHandleCDInfo>(() => new ConfigDataProtocolHandleCDInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ReqFieldNumber = 3;

	private string Req_ = "";

	public const int AckFieldNumber = 4;

	private string Ack_ = "";

	public const int CDFieldNumber = 5;

	private int CD_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataProtocolHandleCDInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataProtocolHandleCDInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Req
	{
		get
		{
			return Req_;
		}
		set
		{
			Req_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Ack
	{
		get
		{
			return Ack_;
		}
		set
		{
			Ack_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CD
	{
		get
		{
			return CD_;
		}
		set
		{
			CD_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataProtocolHandleCDInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataProtocolHandleCDInfo(ConfigDataProtocolHandleCDInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Req_ = p1.Req_;
		Ack_ = p1.Ack_;
		CD_ = p1.CD_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataProtocolHandleCDInfo Clone()
	{
		return new ConfigDataProtocolHandleCDInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataProtocolHandleCDInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataProtocolHandleCDInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Req != p1.Req)
		{
			return false;
		}
		if (Ack != p1.Ack)
		{
			return false;
		}
		if (CD != p1.CD)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Req.Length != 0)
		{
			num ^= Req.GetHashCode();
		}
		if (Ack.Length != 0)
		{
			num ^= Ack.GetHashCode();
		}
		if (CD != 0)
		{
			num ^= CD.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Req.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Req);
		}
		if (Ack.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Ack);
		}
		if (CD != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CD);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Req.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Req);
		}
		if (Ack.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Ack);
		}
		if (CD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CD);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataProtocolHandleCDInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Req.Length != 0)
			{
				Req = p1.Req;
			}
			if (p1.Ack.Length != 0)
			{
				Ack = p1.Ack;
			}
			if (p1.CD != 0)
			{
				CD = p1.CD;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				Req = string.Intern(p1.ReadString());
				break;
			case 34u:
				Ack = string.Intern(p1.ReadString());
				break;
			case 40u:
				CD = p1.ReadInt32();
				break;
			}
		}
	}
}
