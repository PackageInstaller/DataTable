using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaDanRewardSettleTimeInfo : IMessage<ConfigDataPeakArenaDanRewardSettleTimeInfo>, IMessage, IEquatable<ConfigDataPeakArenaDanRewardSettleTimeInfo>, IDeepCloneable<ConfigDataPeakArenaDanRewardSettleTimeInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaDanRewardSettleTimeInfo> _parser = new MessageParser<ConfigDataPeakArenaDanRewardSettleTimeInfo>(() => new ConfigDataPeakArenaDanRewardSettleTimeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int SettleStartTimeFieldNumber = 4;

	private int SettleStartTime_;

	public const int SettleEndTimeFieldNumber = 5;

	private int SettleEndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaDanRewardSettleTimeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaDanRewardSettleTimeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SettleStartTime
	{
		get
		{
			return SettleStartTime_;
		}
		set
		{
			SettleStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SettleEndTime
	{
		get
		{
			return SettleEndTime_;
		}
		set
		{
			SettleEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanRewardSettleTimeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanRewardSettleTimeInfo(ConfigDataPeakArenaDanRewardSettleTimeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Desc_ = p1.Desc_;
		SettleStartTime_ = p1.SettleStartTime_;
		SettleEndTime_ = p1.SettleEndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanRewardSettleTimeInfo Clone()
	{
		return new ConfigDataPeakArenaDanRewardSettleTimeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaDanRewardSettleTimeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaDanRewardSettleTimeInfo p1)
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
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (SettleStartTime != p1.SettleStartTime)
		{
			return false;
		}
		if (SettleEndTime != p1.SettleEndTime)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (SettleStartTime != 0)
		{
			num ^= SettleStartTime.GetHashCode();
		}
		if (SettleEndTime != 0)
		{
			num ^= SettleEndTime.GetHashCode();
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
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Desc);
		}
		if (SettleStartTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SettleStartTime);
		}
		if (SettleEndTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SettleEndTime);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (SettleStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SettleStartTime);
		}
		if (SettleEndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SettleEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaDanRewardSettleTimeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Desc.Length != 0)
			{
				Desc = p1.Desc;
			}
			if (p1.SettleStartTime != 0)
			{
				SettleStartTime = p1.SettleStartTime;
			}
			if (p1.SettleEndTime != 0)
			{
				SettleEndTime = p1.SettleEndTime;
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
				Desc = string.Intern(p1.ReadString());
				break;
			case 32u:
				SettleStartTime = p1.ReadInt32();
				break;
			case 40u:
				SettleEndTime = p1.ReadInt32();
				break;
			}
		}
	}
}
