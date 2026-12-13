using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpringFestivalMakeMoneyInfo : IMessage<ConfigDataSpringFestivalMakeMoneyInfo>, IMessage, IEquatable<ConfigDataSpringFestivalMakeMoneyInfo>, IDeepCloneable<ConfigDataSpringFestivalMakeMoneyInfo>
{
	private static readonly MessageParser<ConfigDataSpringFestivalMakeMoneyInfo> _parser = new MessageParser<ConfigDataSpringFestivalMakeMoneyInfo>(() => new ConfigDataSpringFestivalMakeMoneyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MonstersKilledLimitInfoFieldNumber = 3;

	private static readonly FieldCodec<Id2Count> _repeated_MonstersKilledLimitInfo_codec = FieldCodec.ForMessage(26u, Id2Count.Parser);

	private RepeatedField<Id2Count> MonstersKilledLimitInfo_ = CommonFields.DefaultId2Counts;

	public const int MaxScoreFieldNumber = 4;

	private int MaxScore_;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpringFestivalMakeMoneyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpringFestivalMakeMoneyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<Id2Count> MonstersKilledLimitInfo => MonstersKilledLimitInfo_;

	[DebuggerNonUserCode]
	public int MaxScore
	{
		get
		{
			return MaxScore_;
		}
		set
		{
			MaxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalMakeMoneyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalMakeMoneyInfo(ConfigDataSpringFestivalMakeMoneyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MonstersKilledLimitInfo_ = _1.MonstersKilledLimitInfo_.Clone();
		MaxScore_ = _1.MaxScore_;
		Reward_ = _1.Reward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalMakeMoneyInfo Clone()
	{
		return new ConfigDataSpringFestivalMakeMoneyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSpringFestivalMakeMoneyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalMakeMoneyInfo _1)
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
		if (!MonstersKilledLimitInfo_.Equals(_1.MonstersKilledLimitInfo_))
		{
			return false;
		}
		if (MaxScore != _1.MaxScore)
		{
			return false;
		}
		if (Reward != _1.Reward)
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
		num ^= MonstersKilledLimitInfo_.GetHashCode();
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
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
		MonstersKilledLimitInfo_.WriteTo(_1, _repeated_MonstersKilledLimitInfo_codec);
		if (MaxScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxScore);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Reward);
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
		num += MonstersKilledLimitInfo_.CalculateSize(_repeated_MonstersKilledLimitInfo_codec);
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpringFestivalMakeMoneyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MonstersKilledLimitInfo_ == CommonFields.DefaultId2Counts)
		{
			MonstersKilledLimitInfo_ = CommonFields.TempId2Counts;
			MonstersKilledLimitInfo_.Add(_1.MonstersKilledLimitInfo_);
			if (MonstersKilledLimitInfo_.Count != 0)
			{
				CommonFields.TempId2Counts = new RepeatedField<Id2Count>();
			}
			else
			{
				MonstersKilledLimitInfo_ = CommonFields.DefaultId2Counts;
			}
		}
		else
		{
			MonstersKilledLimitInfo_.Add(_1.MonstersKilledLimitInfo_);
		}
		if (_1.MaxScore != 0)
		{
			MaxScore = _1.MaxScore;
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (MonstersKilledLimitInfo_ == CommonFields.DefaultId2Counts)
				{
					MonstersKilledLimitInfo_ = CommonFields.TempId2Counts;
					MonstersKilledLimitInfo_.AddEntriesFrom(_1, _repeated_MonstersKilledLimitInfo_codec);
					if (MonstersKilledLimitInfo_.Count != 0)
					{
						CommonFields.TempId2Counts = new RepeatedField<Id2Count>();
					}
					else
					{
						MonstersKilledLimitInfo_ = CommonFields.DefaultId2Counts;
					}
				}
				else
				{
					MonstersKilledLimitInfo_.AddEntriesFrom(_1, _repeated_MonstersKilledLimitInfo_codec);
				}
				break;
			case 32u:
				MaxScore = _1.ReadInt32();
				break;
			case 40u:
				Reward = _1.ReadInt32();
				break;
			}
		}
	}
}
