using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTalismanEffectInfo : IMessage<ConfigDataTalismanEffectInfo>, IMessage, IEquatable<ConfigDataTalismanEffectInfo>, IDeepCloneable<ConfigDataTalismanEffectInfo>
{
	private static readonly MessageParser<ConfigDataTalismanEffectInfo> _parser = new MessageParser<ConfigDataTalismanEffectInfo>(() => new ConfigDataTalismanEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TalismanEffectConditionListFieldNumber = 3;

	private static readonly FieldCodec<TalismanEffectCond> _repeated_TalismanEffectConditionList_codec = FieldCodec.ForMessage(26u, TalismanEffectCond.Parser);

	private RepeatedField<TalismanEffectCond> TalismanEffectConditionList_ = CommonFields.DefaultTalismanEffectConds;

	public const int BattleAssistIdFieldNumber = 4;

	private int BattleAssistId_;

	public const int BattleEffectListFieldNumber = 5;

	private static readonly FieldCodec<BattleEffect> _repeated_BattleEffectList_codec = FieldCodec.ForMessage(42u, BattleEffect.Parser);

	private RepeatedField<BattleEffect> BattleEffectList_ = CommonFields.DefaultBattleEffects;

	public const int BattleEffectCoefFieldNumber = 6;

	private static readonly FieldCodec<BattleEffectCoef> _repeated_BattleEffectCoef_codec = FieldCodec.ForMessage(50u, BlackJack.ConfigData.BattleEffectCoef.Parser);

	private RepeatedField<BattleEffectCoef> BattleEffectCoef_ = CommonFields.DefaultBattleEffectCoefs;

	public const int BattleEffectConditionListFieldNumber = 7;

	private static readonly FieldCodec<BattleEffectCond> _repeated_BattleEffectConditionList_codec = FieldCodec.ForMessage(58u, BattleEffectCond.Parser);

	private RepeatedField<BattleEffectCond> BattleEffectConditionList_ = CommonFields.DefaultBattleEffectConds;

	public const int TriggerTimingFieldNumber = 8;

	private static readonly FieldCodec<TalismanTriggerTime> _repeated_TriggerTiming_codec = FieldCodec.ForMessage(66u, TalismanTriggerTime.Parser);

	private RepeatedField<TalismanTriggerTime> TriggerTiming_ = CommonFields.DefaultTalismanTriggerTimes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTalismanEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTalismanEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<TalismanEffectCond> TalismanEffectConditionList => TalismanEffectConditionList_;

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BattleEffect> BattleEffectList => BattleEffectList_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleEffectCoef> BattleEffectCoef => BattleEffectCoef_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleEffectCond> BattleEffectConditionList => BattleEffectConditionList_;

	[DebuggerNonUserCode]
	public RepeatedField<TalismanTriggerTime> TriggerTiming => TriggerTiming_;

	[DebuggerNonUserCode]
	public ConfigDataTalismanEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTalismanEffectInfo(ConfigDataTalismanEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TalismanEffectConditionList_ = p1.TalismanEffectConditionList_.Clone();
		BattleAssistId_ = p1.BattleAssistId_;
		BattleEffectList_ = p1.BattleEffectList_.Clone();
		BattleEffectCoef_ = p1.BattleEffectCoef_.Clone();
		BattleEffectConditionList_ = p1.BattleEffectConditionList_.Clone();
		TriggerTiming_ = p1.TriggerTiming_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTalismanEffectInfo Clone()
	{
		return new ConfigDataTalismanEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTalismanEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTalismanEffectInfo p1)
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
		if (!TalismanEffectConditionList_.Equals(p1.TalismanEffectConditionList_))
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!BattleEffectList_.Equals(p1.BattleEffectList_))
		{
			return false;
		}
		if (!BattleEffectCoef_.Equals(p1.BattleEffectCoef_))
		{
			return false;
		}
		if (!BattleEffectConditionList_.Equals(p1.BattleEffectConditionList_))
		{
			return false;
		}
		if (!TriggerTiming_.Equals(p1.TriggerTiming_))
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
		num ^= TalismanEffectConditionList_.GetHashCode();
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= BattleEffectList_.GetHashCode();
		num ^= BattleEffectCoef_.GetHashCode();
		num ^= BattleEffectConditionList_.GetHashCode();
		num ^= TriggerTiming_.GetHashCode();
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
		TalismanEffectConditionList_.WriteTo(p1, _repeated_TalismanEffectConditionList_codec);
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleAssistId);
		}
		BattleEffectList_.WriteTo(p1, _repeated_BattleEffectList_codec);
		BattleEffectCoef_.WriteTo(p1, _repeated_BattleEffectCoef_codec);
		BattleEffectConditionList_.WriteTo(p1, _repeated_BattleEffectConditionList_codec);
		TriggerTiming_.WriteTo(p1, _repeated_TriggerTiming_codec);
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
		num += TalismanEffectConditionList_.CalculateSize(_repeated_TalismanEffectConditionList_codec);
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += BattleEffectList_.CalculateSize(_repeated_BattleEffectList_codec);
		num += BattleEffectCoef_.CalculateSize(_repeated_BattleEffectCoef_codec);
		num += BattleEffectConditionList_.CalculateSize(_repeated_BattleEffectConditionList_codec);
		num += TriggerTiming_.CalculateSize(_repeated_TriggerTiming_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTalismanEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (TalismanEffectConditionList_ == CommonFields.DefaultTalismanEffectConds)
		{
			TalismanEffectConditionList_ = CommonFields.TempTalismanEffectConds;
			TalismanEffectConditionList_.Add(p1.TalismanEffectConditionList_);
			if (TalismanEffectConditionList_.Count != 0)
			{
				CommonFields.TempTalismanEffectConds = new RepeatedField<TalismanEffectCond>();
			}
			else
			{
				TalismanEffectConditionList_ = CommonFields.DefaultTalismanEffectConds;
			}
		}
		else
		{
			TalismanEffectConditionList_.Add(p1.TalismanEffectConditionList_);
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
		}
		if (BattleEffectList_ == CommonFields.DefaultBattleEffects)
		{
			BattleEffectList_ = CommonFields.TempBattleEffects;
			BattleEffectList_.Add(p1.BattleEffectList_);
			if (BattleEffectList_.Count != 0)
			{
				CommonFields.TempBattleEffects = new RepeatedField<BattleEffect>();
			}
			else
			{
				BattleEffectList_ = CommonFields.DefaultBattleEffects;
			}
		}
		else
		{
			BattleEffectList_.Add(p1.BattleEffectList_);
		}
		if (BattleEffectCoef_ == CommonFields.DefaultBattleEffectCoefs)
		{
			BattleEffectCoef_ = CommonFields.TempBattleEffectCoefs;
			BattleEffectCoef_.Add(p1.BattleEffectCoef_);
			if (BattleEffectCoef_.Count != 0)
			{
				CommonFields.TempBattleEffectCoefs = new RepeatedField<BattleEffectCoef>();
			}
			else
			{
				BattleEffectCoef_ = CommonFields.DefaultBattleEffectCoefs;
			}
		}
		else
		{
			BattleEffectCoef_.Add(p1.BattleEffectCoef_);
		}
		if (BattleEffectConditionList_ == CommonFields.DefaultBattleEffectConds)
		{
			BattleEffectConditionList_ = CommonFields.TempBattleEffectConds;
			BattleEffectConditionList_.Add(p1.BattleEffectConditionList_);
			if (BattleEffectConditionList_.Count != 0)
			{
				CommonFields.TempBattleEffectConds = new RepeatedField<BattleEffectCond>();
			}
			else
			{
				BattleEffectConditionList_ = CommonFields.DefaultBattleEffectConds;
			}
		}
		else
		{
			BattleEffectConditionList_.Add(p1.BattleEffectConditionList_);
		}
		if (TriggerTiming_ == CommonFields.DefaultTalismanTriggerTimes)
		{
			TriggerTiming_ = CommonFields.TempTalismanTriggerTimes;
			TriggerTiming_.Add(p1.TriggerTiming_);
			if (TriggerTiming_.Count != 0)
			{
				CommonFields.TempTalismanTriggerTimes = new RepeatedField<TalismanTriggerTime>();
			}
			else
			{
				TriggerTiming_ = CommonFields.DefaultTalismanTriggerTimes;
			}
		}
		else
		{
			TriggerTiming_.Add(p1.TriggerTiming_);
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
				if (TalismanEffectConditionList_ == CommonFields.DefaultTalismanEffectConds)
				{
					TalismanEffectConditionList_ = CommonFields.TempTalismanEffectConds;
					TalismanEffectConditionList_.AddEntriesFrom(p1, _repeated_TalismanEffectConditionList_codec);
					if (TalismanEffectConditionList_.Count != 0)
					{
						CommonFields.TempTalismanEffectConds = new RepeatedField<TalismanEffectCond>();
					}
					else
					{
						TalismanEffectConditionList_ = CommonFields.DefaultTalismanEffectConds;
					}
				}
				else
				{
					TalismanEffectConditionList_.AddEntriesFrom(p1, _repeated_TalismanEffectConditionList_codec);
				}
				break;
			case 32u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 42u:
				if (BattleEffectList_ == CommonFields.DefaultBattleEffects)
				{
					BattleEffectList_ = CommonFields.TempBattleEffects;
					BattleEffectList_.AddEntriesFrom(p1, _repeated_BattleEffectList_codec);
					if (BattleEffectList_.Count != 0)
					{
						CommonFields.TempBattleEffects = new RepeatedField<BattleEffect>();
					}
					else
					{
						BattleEffectList_ = CommonFields.DefaultBattleEffects;
					}
				}
				else
				{
					BattleEffectList_.AddEntriesFrom(p1, _repeated_BattleEffectList_codec);
				}
				break;
			case 50u:
				if (BattleEffectCoef_ == CommonFields.DefaultBattleEffectCoefs)
				{
					BattleEffectCoef_ = CommonFields.TempBattleEffectCoefs;
					BattleEffectCoef_.AddEntriesFrom(p1, _repeated_BattleEffectCoef_codec);
					if (BattleEffectCoef_.Count != 0)
					{
						CommonFields.TempBattleEffectCoefs = new RepeatedField<BattleEffectCoef>();
					}
					else
					{
						BattleEffectCoef_ = CommonFields.DefaultBattleEffectCoefs;
					}
				}
				else
				{
					BattleEffectCoef_.AddEntriesFrom(p1, _repeated_BattleEffectCoef_codec);
				}
				break;
			case 58u:
				if (BattleEffectConditionList_ == CommonFields.DefaultBattleEffectConds)
				{
					BattleEffectConditionList_ = CommonFields.TempBattleEffectConds;
					BattleEffectConditionList_.AddEntriesFrom(p1, _repeated_BattleEffectConditionList_codec);
					if (BattleEffectConditionList_.Count != 0)
					{
						CommonFields.TempBattleEffectConds = new RepeatedField<BattleEffectCond>();
					}
					else
					{
						BattleEffectConditionList_ = CommonFields.DefaultBattleEffectConds;
					}
				}
				else
				{
					BattleEffectConditionList_.AddEntriesFrom(p1, _repeated_BattleEffectConditionList_codec);
				}
				break;
			case 66u:
				if (TriggerTiming_ == CommonFields.DefaultTalismanTriggerTimes)
				{
					TriggerTiming_ = CommonFields.TempTalismanTriggerTimes;
					TriggerTiming_.AddEntriesFrom(p1, _repeated_TriggerTiming_codec);
					if (TriggerTiming_.Count != 0)
					{
						CommonFields.TempTalismanTriggerTimes = new RepeatedField<TalismanTriggerTime>();
					}
					else
					{
						TriggerTiming_ = CommonFields.DefaultTalismanTriggerTimes;
					}
				}
				else
				{
					TriggerTiming_.AddEntriesFrom(p1, _repeated_TriggerTiming_codec);
				}
				break;
			}
		}
	}
}
