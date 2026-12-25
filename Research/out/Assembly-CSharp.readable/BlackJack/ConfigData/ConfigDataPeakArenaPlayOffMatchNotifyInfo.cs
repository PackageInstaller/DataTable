using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaPlayOffMatchNotifyInfo : IMessage<ConfigDataPeakArenaPlayOffMatchNotifyInfo>, IMessage, IEquatable<ConfigDataPeakArenaPlayOffMatchNotifyInfo>, IDeepCloneable<ConfigDataPeakArenaPlayOffMatchNotifyInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaPlayOffMatchNotifyInfo> _parser = new MessageParser<ConfigDataPeakArenaPlayOffMatchNotifyInfo>(() => new ConfigDataPeakArenaPlayOffMatchNotifyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MarqueeSendBeforeTimeFieldNumber = 3;

	private int MarqueeSendBeforeTime_;

	public const int ContestantSendBeforeTimeFieldNumber = 4;

	private int ContestantSendBeforeTime_;

	public const int MarqueeTitleStrKeyFieldNumber = 5;

	private string MarqueeTitleStrKey_ = "";

	public const int MarqueeContentStrKeyFieldNumber = 6;

	private string MarqueeContentStrKey_ = "";

	public const int ContestantNotifyStrKeyFieldNumber = 7;

	private string ContestantNotifyStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaPlayOffMatchNotifyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaPlayOffMatchNotifyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MarqueeSendBeforeTime
	{
		get
		{
			return MarqueeSendBeforeTime_;
		}
		set
		{
			MarqueeSendBeforeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ContestantSendBeforeTime
	{
		get
		{
			return ContestantSendBeforeTime_;
		}
		set
		{
			ContestantSendBeforeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MarqueeTitleStrKey
	{
		get
		{
			return MarqueeTitleStrKey_;
		}
		set
		{
			MarqueeTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MarqueeTitle => ConfigDataUtils._0024Shb(MarqueeTitleStrKey);

	[DebuggerNonUserCode]
	public string MarqueeContentStrKey
	{
		get
		{
			return MarqueeContentStrKey_;
		}
		set
		{
			MarqueeContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MarqueeContent => ConfigDataUtils._0024Shb(MarqueeContentStrKey);

	[DebuggerNonUserCode]
	public string ContestantNotifyStrKey
	{
		get
		{
			return ContestantNotifyStrKey_;
		}
		set
		{
			ContestantNotifyStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ContestantNotify => ConfigDataUtils._0024Shb(ContestantNotifyStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffMatchNotifyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffMatchNotifyInfo(ConfigDataPeakArenaPlayOffMatchNotifyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MarqueeSendBeforeTime_ = p1.MarqueeSendBeforeTime_;
		ContestantSendBeforeTime_ = p1.ContestantSendBeforeTime_;
		MarqueeTitleStrKey_ = p1.MarqueeTitleStrKey_;
		MarqueeContentStrKey_ = p1.MarqueeContentStrKey_;
		ContestantNotifyStrKey_ = p1.ContestantNotifyStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffMatchNotifyInfo Clone()
	{
		return new ConfigDataPeakArenaPlayOffMatchNotifyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaPlayOffMatchNotifyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPlayOffMatchNotifyInfo p1)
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
		if (MarqueeSendBeforeTime != p1.MarqueeSendBeforeTime)
		{
			return false;
		}
		if (ContestantSendBeforeTime != p1.ContestantSendBeforeTime)
		{
			return false;
		}
		if (MarqueeTitleStrKey != p1.MarqueeTitleStrKey)
		{
			return false;
		}
		if (MarqueeContentStrKey != p1.MarqueeContentStrKey)
		{
			return false;
		}
		if (ContestantNotifyStrKey != p1.ContestantNotifyStrKey)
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
		if (MarqueeSendBeforeTime != 0)
		{
			num ^= MarqueeSendBeforeTime.GetHashCode();
		}
		if (ContestantSendBeforeTime != 0)
		{
			num ^= ContestantSendBeforeTime.GetHashCode();
		}
		if (MarqueeTitleStrKey.Length != 0)
		{
			num ^= MarqueeTitleStrKey.GetHashCode();
		}
		if (MarqueeContentStrKey.Length != 0)
		{
			num ^= MarqueeContentStrKey.GetHashCode();
		}
		if (ContestantNotifyStrKey.Length != 0)
		{
			num ^= ContestantNotifyStrKey.GetHashCode();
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
		if (MarqueeSendBeforeTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MarqueeSendBeforeTime);
		}
		if (ContestantSendBeforeTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ContestantSendBeforeTime);
		}
		if (MarqueeTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(MarqueeTitleStrKey);
		}
		if (MarqueeContentStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(MarqueeContentStrKey);
		}
		if (ContestantNotifyStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ContestantNotifyStrKey);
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
		if (MarqueeSendBeforeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarqueeSendBeforeTime);
		}
		if (ContestantSendBeforeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContestantSendBeforeTime);
		}
		if (MarqueeTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MarqueeTitleStrKey);
		}
		if (MarqueeContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MarqueeContentStrKey);
		}
		if (ContestantNotifyStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContestantNotifyStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaPlayOffMatchNotifyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MarqueeSendBeforeTime != 0)
			{
				MarqueeSendBeforeTime = p1.MarqueeSendBeforeTime;
			}
			if (p1.ContestantSendBeforeTime != 0)
			{
				ContestantSendBeforeTime = p1.ContestantSendBeforeTime;
			}
			if (p1.MarqueeTitleStrKey.Length != 0)
			{
				MarqueeTitleStrKey = p1.MarqueeTitleStrKey;
			}
			if (p1.MarqueeContentStrKey.Length != 0)
			{
				MarqueeContentStrKey = p1.MarqueeContentStrKey;
			}
			if (p1.ContestantNotifyStrKey.Length != 0)
			{
				ContestantNotifyStrKey = p1.ContestantNotifyStrKey;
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
			case 24u:
				MarqueeSendBeforeTime = p1.ReadInt32();
				break;
			case 32u:
				ContestantSendBeforeTime = p1.ReadInt32();
				break;
			case 42u:
				MarqueeTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				MarqueeContentStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				ContestantNotifyStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
