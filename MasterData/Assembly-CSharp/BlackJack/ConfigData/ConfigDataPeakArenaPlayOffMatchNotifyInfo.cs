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

	public string MarqueeTitle => ConfigDataUtils._0024MGb(MarqueeTitleStrKey);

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

	public string MarqueeContent => ConfigDataUtils._0024MGb(MarqueeContentStrKey);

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

	public string ContestantNotify => ConfigDataUtils._0024MGb(ContestantNotifyStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffMatchNotifyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffMatchNotifyInfo(ConfigDataPeakArenaPlayOffMatchNotifyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MarqueeSendBeforeTime_ = _1.MarqueeSendBeforeTime_;
		ContestantSendBeforeTime_ = _1.ContestantSendBeforeTime_;
		MarqueeTitleStrKey_ = _1.MarqueeTitleStrKey_;
		MarqueeContentStrKey_ = _1.MarqueeContentStrKey_;
		ContestantNotifyStrKey_ = _1.ContestantNotifyStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffMatchNotifyInfo Clone()
	{
		return new ConfigDataPeakArenaPlayOffMatchNotifyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaPlayOffMatchNotifyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPlayOffMatchNotifyInfo _1)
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
		if (MarqueeSendBeforeTime != _1.MarqueeSendBeforeTime)
		{
			return false;
		}
		if (ContestantSendBeforeTime != _1.ContestantSendBeforeTime)
		{
			return false;
		}
		if (MarqueeTitleStrKey != _1.MarqueeTitleStrKey)
		{
			return false;
		}
		if (MarqueeContentStrKey != _1.MarqueeContentStrKey)
		{
			return false;
		}
		if (ContestantNotifyStrKey != _1.ContestantNotifyStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MarqueeSendBeforeTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MarqueeSendBeforeTime);
		}
		if (ContestantSendBeforeTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ContestantSendBeforeTime);
		}
		if (MarqueeTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(MarqueeTitleStrKey);
		}
		if (MarqueeContentStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MarqueeContentStrKey);
		}
		if (ContestantNotifyStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ContestantNotifyStrKey);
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
	public void MergeFrom(ConfigDataPeakArenaPlayOffMatchNotifyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MarqueeSendBeforeTime != 0)
			{
				MarqueeSendBeforeTime = _1.MarqueeSendBeforeTime;
			}
			if (_1.ContestantSendBeforeTime != 0)
			{
				ContestantSendBeforeTime = _1.ContestantSendBeforeTime;
			}
			if (_1.MarqueeTitleStrKey.Length != 0)
			{
				MarqueeTitleStrKey = _1.MarqueeTitleStrKey;
			}
			if (_1.MarqueeContentStrKey.Length != 0)
			{
				MarqueeContentStrKey = _1.MarqueeContentStrKey;
			}
			if (_1.ContestantNotifyStrKey.Length != 0)
			{
				ContestantNotifyStrKey = _1.ContestantNotifyStrKey;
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
			case 24u:
				MarqueeSendBeforeTime = _1.ReadInt32();
				break;
			case 32u:
				ContestantSendBeforeTime = _1.ReadInt32();
				break;
			case 42u:
				MarqueeTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				MarqueeContentStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				ContestantNotifyStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
