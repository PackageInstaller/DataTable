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
	public ConfigDataPeakArenaDanRewardSettleTimeInfo(ConfigDataPeakArenaDanRewardSettleTimeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Desc_ = _1.Desc_;
		SettleStartTime_ = _1.SettleStartTime_;
		SettleEndTime_ = _1.SettleEndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanRewardSettleTimeInfo Clone()
	{
		return new ConfigDataPeakArenaDanRewardSettleTimeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaDanRewardSettleTimeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaDanRewardSettleTimeInfo _1)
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
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (SettleStartTime != _1.SettleStartTime)
		{
			return false;
		}
		if (SettleEndTime != _1.SettleEndTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Desc);
		}
		if (SettleStartTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SettleStartTime);
		}
		if (SettleEndTime != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SettleEndTime);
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
	public void MergeFrom(ConfigDataPeakArenaDanRewardSettleTimeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Desc.Length != 0)
			{
				Desc = _1.Desc;
			}
			if (_1.SettleStartTime != 0)
			{
				SettleStartTime = _1.SettleStartTime;
			}
			if (_1.SettleEndTime != 0)
			{
				SettleEndTime = _1.SettleEndTime;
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
				Desc = string.Intern(_1.ReadString());
				break;
			case 32u:
				SettleStartTime = _1.ReadInt32();
				break;
			case 40u:
				SettleEndTime = _1.ReadInt32();
				break;
			}
		}
	}
}
