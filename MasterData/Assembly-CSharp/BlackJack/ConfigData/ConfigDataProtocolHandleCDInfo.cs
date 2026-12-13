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
	public ConfigDataProtocolHandleCDInfo(ConfigDataProtocolHandleCDInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Req_ = _1.Req_;
		Ack_ = _1.Ack_;
		CD_ = _1.CD_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataProtocolHandleCDInfo Clone()
	{
		return new ConfigDataProtocolHandleCDInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataProtocolHandleCDInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataProtocolHandleCDInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Req != _1.Req)
		{
			return false;
		}
		if (Ack != _1.Ack)
		{
			return false;
		}
		if (CD != _1.CD)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Req.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Req);
		}
		if (Ack.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Ack);
		}
		if (CD != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CD);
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
	public void MergeFrom(ConfigDataProtocolHandleCDInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Req.Length != 0)
			{
				Req = _1.Req;
			}
			if (_1.Ack.Length != 0)
			{
				Ack = _1.Ack;
			}
			if (_1.CD != 0)
			{
				CD = _1.CD;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				Req = string.Intern(_1.ReadString());
				break;
			case 34u:
				Ack = string.Intern(_1.ReadString());
				break;
			case 40u:
				CD = _1.ReadInt32();
				break;
			}
		}
	}
}
