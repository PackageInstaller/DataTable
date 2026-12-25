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
	public ConfigDataCliqueChallengeLinBaoMatCollectInfo(ConfigDataCliqueChallengeLinBaoMatCollectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Conditions_ = p1.Conditions_.Clone();
		SweepPlayerExp_ = p1.SweepPlayerExp_;
		SweepEnergyCost_ = p1.SweepEnergyCost_;
		IsAccumulateTimes_ = p1.IsAccumulateTimes_;
		MatDropId_ = p1.MatDropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLinBaoMatCollectInfo Clone()
	{
		return new ConfigDataCliqueChallengeLinBaoMatCollectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeLinBaoMatCollectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeLinBaoMatCollectInfo p1)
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
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (SweepPlayerExp != p1.SweepPlayerExp)
		{
			return false;
		}
		if (SweepEnergyCost != p1.SweepEnergyCost)
		{
			return false;
		}
		if (IsAccumulateTimes != p1.IsAccumulateTimes)
		{
			return false;
		}
		if (MatDropId != p1.MatDropId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		if (SweepPlayerExp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SweepPlayerExp);
		}
		if (SweepEnergyCost != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SweepEnergyCost);
		}
		if (IsAccumulateTimes)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsAccumulateTimes);
		}
		if (MatDropId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MatDropId);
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
	public void MergeFrom(ConfigDataCliqueChallengeLinBaoMatCollectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(p1.Conditions_);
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
			Conditions_.Add(p1.Conditions_);
		}
		if (p1.SweepPlayerExp != 0)
		{
			SweepPlayerExp = p1.SweepPlayerExp;
		}
		if (p1.SweepEnergyCost != 0)
		{
			SweepEnergyCost = p1.SweepEnergyCost;
		}
		if (p1.IsAccumulateTimes)
		{
			IsAccumulateTimes = p1.IsAccumulateTimes;
		}
		if (p1.MatDropId != 0)
		{
			MatDropId = p1.MatDropId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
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
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 32u:
				SweepPlayerExp = p1.ReadInt32();
				break;
			case 40u:
				SweepEnergyCost = p1.ReadInt32();
				break;
			case 48u:
				IsAccumulateTimes = p1.ReadBool();
				break;
			case 56u:
				MatDropId = p1.ReadInt32();
				break;
			}
		}
	}
}
