using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNoviceLevelMissionRewardInfo : IMessage<ConfigDataNoviceLevelMissionRewardInfo>, IMessage, IEquatable<ConfigDataNoviceLevelMissionRewardInfo>, IDeepCloneable<ConfigDataNoviceLevelMissionRewardInfo>
{
	private static readonly MessageParser<ConfigDataNoviceLevelMissionRewardInfo> _parser = new MessageParser<ConfigDataNoviceLevelMissionRewardInfo>(() => new ConfigDataNoviceLevelMissionRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FreeRewardFieldNumber = 3;

	private int FreeReward_;

	public const int ChargeRewardFieldNumber = 4;

	private int ChargeReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNoviceLevelMissionRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNoviceLevelMissionRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FreeReward
	{
		get
		{
			return FreeReward_;
		}
		set
		{
			FreeReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChargeReward
	{
		get
		{
			return ChargeReward_;
		}
		set
		{
			ChargeReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceLevelMissionRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceLevelMissionRewardInfo(ConfigDataNoviceLevelMissionRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FreeReward_ = _1.FreeReward_;
		ChargeReward_ = _1.ChargeReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceLevelMissionRewardInfo Clone()
	{
		return new ConfigDataNoviceLevelMissionRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataNoviceLevelMissionRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNoviceLevelMissionRewardInfo _1)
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
		if (FreeReward != _1.FreeReward)
		{
			return false;
		}
		if (ChargeReward != _1.ChargeReward)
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
		if (FreeReward != 0)
		{
			num ^= FreeReward.GetHashCode();
		}
		if (ChargeReward != 0)
		{
			num ^= ChargeReward.GetHashCode();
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
		if (FreeReward != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FreeReward);
		}
		if (ChargeReward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChargeReward);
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
		if (FreeReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeReward);
		}
		if (ChargeReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChargeReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNoviceLevelMissionRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FreeReward != 0)
			{
				FreeReward = _1.FreeReward;
			}
			if (_1.ChargeReward != 0)
			{
				ChargeReward = _1.ChargeReward;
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
				FreeReward = _1.ReadInt32();
				break;
			case 32u:
				ChargeReward = _1.ReadInt32();
				break;
			}
		}
	}
}
