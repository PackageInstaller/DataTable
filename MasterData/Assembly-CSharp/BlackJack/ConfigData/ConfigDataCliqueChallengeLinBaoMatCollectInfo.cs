using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeLinBaoMatCollectInfo : IMessage<ConfigDataCliqueChallengeLinBaoMatCollectInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeLinBaoMatCollectInfo>, IDeepCloneable<ConfigDataCliqueChallengeLinBaoMatCollectInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeLinBaoMatCollectInfo> _parser = new MessageParser<ConfigDataCliqueChallengeLinBaoMatCollectInfo>(() => new ConfigDataCliqueChallengeLinBaoMatCollectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditionsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Conditions_ = CommonFields.DefaultConditionInfos;

	public const int SweepPlayerExpFieldNumber = 4;

	private int SweepPlayerExp_;

	public const int SweepEnergyCostFieldNumber = 5;

	private int SweepEnergyCost_;

	public const int IsAccumulateTimesFieldNumber = 6;

	private bool IsAccumulateTimes_;

	public const int MatDropIdFieldNumber = 7;

	private int MatDropId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeLinBaoMatCollectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeLinBaoMatCollectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public int SweepPlayerExp
	{
		get
		{
			return SweepPlayerExp_;
		}
		set
		{
			SweepPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepEnergyCost
	{
		get
		{
			return SweepEnergyCost_;
		}
		set
		{
			SweepEnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAccumulateTimes
	{
		get
		{
			return IsAccumulateTimes_;
		}
		set
		{
			IsAccumulateTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MatDropId
	{
		get
		{
			return MatDropId_;
		}
		set
		{
			MatDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLinBaoMatCollectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLinBaoMatCollectInfo(ConfigDataCliqueChallengeLinBaoMatCollectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Conditions_ = _1.Conditions_.Clone();
		SweepPlayerExp_ = _1.SweepPlayerExp_;
		SweepEnergyCost_ = _1.SweepEnergyCost_;
		IsAccumulateTimes_ = _1.IsAccumulateTimes_;
		MatDropId_ = _1.MatDropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLinBaoMatCollectInfo Clone()
	{
		return new ConfigDataCliqueChallengeLinBaoMatCollectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeLinBaoMatCollectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeLinBaoMatCollectInfo _1)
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
		if (!Conditions_.Equals(_1.Conditions_))
		{
			return false;
		}
		if (SweepPlayerExp != _1.SweepPlayerExp)
		{
			return false;
		}
		if (SweepEnergyCost != _1.SweepEnergyCost)
		{
			return false;
		}
		if (IsAccumulateTimes != _1.IsAccumulateTimes)
		{
			return false;
		}
		if (MatDropId != _1.MatDropId)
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
		num ^= Conditions_.GetHashCode();
		if (SweepPlayerExp != 0)
		{
			num ^= SweepPlayerExp.GetHashCode();
		}
		if (SweepEnergyCost != 0)
		{
			num ^= SweepEnergyCost.GetHashCode();
		}
		if (IsAccumulateTimes)
		{
			num ^= IsAccumulateTimes.GetHashCode();
		}
		if (MatDropId != 0)
		{
			num ^= MatDropId.GetHashCode();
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
		Conditions_.WriteTo(_1, _repeated_Conditions_codec);
		if (SweepPlayerExp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SweepPlayerExp);
		}
		if (SweepEnergyCost != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SweepEnergyCost);
		}
		if (IsAccumulateTimes)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsAccumulateTimes);
		}
		if (MatDropId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MatDropId);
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
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (SweepPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepPlayerExp);
		}
		if (SweepEnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepEnergyCost);
		}
		if (IsAccumulateTimes)
		{
			num += 2;
		}
		if (MatDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatDropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeLinBaoMatCollectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(_1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Conditions_.Add(_1.Conditions_);
		}
		if (_1.SweepPlayerExp != 0)
		{
			SweepPlayerExp = _1.SweepPlayerExp;
		}
		if (_1.SweepEnergyCost != 0)
		{
			SweepEnergyCost = _1.SweepEnergyCost;
		}
		if (_1.IsAccumulateTimes)
		{
			IsAccumulateTimes = _1.IsAccumulateTimes;
		}
		if (_1.MatDropId != 0)
		{
			MatDropId = _1.MatDropId;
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
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
				}
				break;
			case 32u:
				SweepPlayerExp = _1.ReadInt32();
				break;
			case 40u:
				SweepEnergyCost = _1.ReadInt32();
				break;
			case 48u:
				IsAccumulateTimes = _1.ReadBool();
				break;
			case 56u:
				MatDropId = _1.ReadInt32();
				break;
			}
		}
	}
}
