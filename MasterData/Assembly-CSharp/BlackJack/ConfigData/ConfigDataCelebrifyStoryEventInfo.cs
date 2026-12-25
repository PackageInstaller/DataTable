using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryEventInfo : IMessage<ConfigDataCelebrifyStoryEventInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryEventInfo>, IDeepCloneable<ConfigDataCelebrifyStoryEventInfo>
{
	private static Dictionary<int, List<ConfigDataCelebrifyStoryEventInfo>> s_groupInfos = new Dictionary<int, List<ConfigDataCelebrifyStoryEventInfo>>();

	private static readonly MessageParser<ConfigDataCelebrifyStoryEventInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryEventInfo>(() => new ConfigDataCelebrifyStoryEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryGroupIdFieldNumber = 3;

	private int EntryGroupId_;

	public const int RateGroupIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RateGroupIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RateGroupIds_ = CommonFields.DefaultInts;

	public const int TriggeOnceFieldNumber = 5;

	private bool TriggeOnce_;

	public const int PreConditionIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_PreConditionIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> PreConditionIds_ = CommonFields.DefaultInts;

	public const int AgeRangesFieldNumber = 7;

	private static readonly FieldCodec<CStoryAgeRangeInfo> _repeated_AgeRanges_codec = FieldCodec.ForMessage(58u, CStoryAgeRangeInfo.Parser);

	private RepeatedField<CStoryAgeRangeInfo> AgeRanges_ = CommonFields.DefaultCStoryAgeRangeInfos;

	public const int EventRateBaseFieldNumber = 8;

	private int EventRateBase_;

	public const int KeepAgeFieldNumber = 9;

	private int KeepAge_;

	public const int IsEffectOrFieldNumber = 10;

	private bool IsEffectOr_;

	public const int EffectIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int ShowAtResultFieldNumber = 12;

	private bool ShowAtResult_;

	public const int RarityFieldNumber = 13;

	private Rarity Rarity_;

	public const int ParamsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	public const int SoundFieldNumber = 15;

	private int Sound_;

	public const int EventDescStrKeyFieldNumber = 16;

	private string EventDescStrKey_ = "";

	public const int EffectDescStrKeyFieldNumber = 17;

	private string EffectDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryGroupId
	{
		get
		{
			return EntryGroupId_;
		}
		set
		{
			EntryGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RateGroupIds => RateGroupIds_;

	[DebuggerNonUserCode]
	public bool TriggeOnce
	{
		get
		{
			return TriggeOnce_;
		}
		set
		{
			TriggeOnce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PreConditionIds => PreConditionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CStoryAgeRangeInfo> AgeRanges => AgeRanges_;

	[DebuggerNonUserCode]
	public int EventRateBase
	{
		get
		{
			return EventRateBase_;
		}
		set
		{
			EventRateBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KeepAge
	{
		get
		{
			return KeepAge_;
		}
		set
		{
			KeepAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEffectOr
	{
		get
		{
			return IsEffectOr_;
		}
		set
		{
			IsEffectOr_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectIds => EffectIds_;

	[DebuggerNonUserCode]
	public bool ShowAtResult
	{
		get
		{
			return ShowAtResult_;
		}
		set
		{
			ShowAtResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public int Sound
	{
		get
		{
			return Sound_;
		}
		set
		{
			Sound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EventDescStrKey
	{
		get
		{
			return EventDescStrKey_;
		}
		set
		{
			EventDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EventDesc => ConfigDataUtils._0024Shb(EventDescStrKey);

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

	public static void RegistInfo(ConfigDataCelebrifyStoryEventInfo p1)
	{
		if (!s_groupInfos.TryGetValue(p1.EntryGroupId, out var value))
		{
			value = new List<ConfigDataCelebrifyStoryEventInfo>();
			s_groupInfos.set_Item(p1.EntryGroupId, value);
		}
		value.Add(p1);
		value.Sort((ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo, ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo2) => configDataCelebrifyStoryEventInfo.ID - configDataCelebrifyStoryEventInfo2.ID);
	}

	public static List<ConfigDataCelebrifyStoryEventInfo> GetAllByGroup(int p1)
	{
		if (!s_groupInfos.TryGetValue(p1, out var value))
		{
			return new List<ConfigDataCelebrifyStoryEventInfo>();
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEventInfo(ConfigDataCelebrifyStoryEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryGroupId_ = p1.EntryGroupId_;
		RateGroupIds_ = p1.RateGroupIds_.Clone();
		TriggeOnce_ = p1.TriggeOnce_;
		PreConditionIds_ = p1.PreConditionIds_.Clone();
		AgeRanges_ = p1.AgeRanges_.Clone();
		EventRateBase_ = p1.EventRateBase_;
		KeepAge_ = p1.KeepAge_;
		IsEffectOr_ = p1.IsEffectOr_;
		EffectIds_ = p1.EffectIds_.Clone();
		ShowAtResult_ = p1.ShowAtResult_;
		Rarity_ = p1.Rarity_;
		Params_ = p1.Params_.Clone();
		Sound_ = p1.Sound_;
		EventDescStrKey_ = p1.EventDescStrKey_;
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEventInfo Clone()
	{
		return new ConfigDataCelebrifyStoryEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCelebrifyStoryEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryEventInfo p1)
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
		if (EntryGroupId != p1.EntryGroupId)
		{
			return false;
		}
		if (!RateGroupIds_.Equals(p1.RateGroupIds_))
		{
			return false;
		}
		if (TriggeOnce != p1.TriggeOnce)
		{
			return false;
		}
		if (!PreConditionIds_.Equals(p1.PreConditionIds_))
		{
			return false;
		}
		if (!AgeRanges_.Equals(p1.AgeRanges_))
		{
			return false;
		}
		if (EventRateBase != p1.EventRateBase)
		{
			return false;
		}
		if (KeepAge != p1.KeepAge)
		{
			return false;
		}
		if (IsEffectOr != p1.IsEffectOr)
		{
			return false;
		}
		if (!EffectIds_.Equals(p1.EffectIds_))
		{
			return false;
		}
		if (ShowAtResult != p1.ShowAtResult)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		if (Sound != p1.Sound)
		{
			return false;
		}
		if (EventDescStrKey != p1.EventDescStrKey)
		{
			return false;
		}
		if (EffectDescStrKey != p1.EffectDescStrKey)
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
		if (EntryGroupId != 0)
		{
			num ^= EntryGroupId.GetHashCode();
		}
		num ^= RateGroupIds_.GetHashCode();
		if (TriggeOnce)
		{
			num ^= TriggeOnce.GetHashCode();
		}
		num ^= PreConditionIds_.GetHashCode();
		num ^= AgeRanges_.GetHashCode();
		if (EventRateBase != 0)
		{
			num ^= EventRateBase.GetHashCode();
		}
		if (KeepAge != 0)
		{
			num ^= KeepAge.GetHashCode();
		}
		if (IsEffectOr)
		{
			num ^= IsEffectOr.GetHashCode();
		}
		num ^= EffectIds_.GetHashCode();
		if (ShowAtResult)
		{
			num ^= ShowAtResult.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (Sound != 0)
		{
			num ^= Sound.GetHashCode();
		}
		if (EventDescStrKey.Length != 0)
		{
			num ^= EventDescStrKey.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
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
		if (EntryGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryGroupId);
		}
		RateGroupIds_.WriteTo(p1, _repeated_RateGroupIds_codec);
		if (TriggeOnce)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(TriggeOnce);
		}
		PreConditionIds_.WriteTo(p1, _repeated_PreConditionIds_codec);
		AgeRanges_.WriteTo(p1, _repeated_AgeRanges_codec);
		if (EventRateBase != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EventRateBase);
		}
		if (KeepAge != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(KeepAge);
		}
		if (IsEffectOr)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(IsEffectOr);
		}
		EffectIds_.WriteTo(p1, _repeated_EffectIds_codec);
		if (ShowAtResult)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(ShowAtResult);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(104);
			p1.WriteEnum((int)Rarity);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (Sound != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(Sound);
		}
		if (EventDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(EventDescStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(EffectDescStrKey);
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
		if (EntryGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryGroupId);
		}
		num += RateGroupIds_.CalculateSize(_repeated_RateGroupIds_codec);
		if (TriggeOnce)
		{
			num += 2;
		}
		num += PreConditionIds_.CalculateSize(_repeated_PreConditionIds_codec);
		num += AgeRanges_.CalculateSize(_repeated_AgeRanges_codec);
		if (EventRateBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventRateBase);
		}
		if (KeepAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeepAge);
		}
		if (IsEffectOr)
		{
			num += 2;
		}
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
		if (ShowAtResult)
		{
			num += 2;
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (Sound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sound);
		}
		if (EventDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EventDescStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EntryGroupId != 0)
		{
			EntryGroupId = p1.EntryGroupId;
		}
		if (RateGroupIds_ == CommonFields.DefaultInts)
		{
			RateGroupIds_ = CommonFields.TempInts;
			RateGroupIds_.Add(p1.RateGroupIds_);
			if (RateGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RateGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RateGroupIds_.Add(p1.RateGroupIds_);
		}
		if (p1.TriggeOnce)
		{
			TriggeOnce = p1.TriggeOnce;
		}
		if (PreConditionIds_ == CommonFields.DefaultInts)
		{
			PreConditionIds_ = CommonFields.TempInts;
			PreConditionIds_.Add(p1.PreConditionIds_);
			if (PreConditionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreConditionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreConditionIds_.Add(p1.PreConditionIds_);
		}
		if (AgeRanges_ == CommonFields.DefaultCStoryAgeRangeInfos)
		{
			AgeRanges_ = CommonFields.TempCStoryAgeRangeInfos;
			AgeRanges_.Add(p1.AgeRanges_);
			if (AgeRanges_.Count != 0)
			{
				CommonFields.TempCStoryAgeRangeInfos = new RepeatedField<CStoryAgeRangeInfo>();
			}
			else
			{
				AgeRanges_ = CommonFields.DefaultCStoryAgeRangeInfos;
			}
		}
		else
		{
			AgeRanges_.Add(p1.AgeRanges_);
		}
		if (p1.EventRateBase != 0)
		{
			EventRateBase = p1.EventRateBase;
		}
		if (p1.KeepAge != 0)
		{
			KeepAge = p1.KeepAge;
		}
		if (p1.IsEffectOr)
		{
			IsEffectOr = p1.IsEffectOr;
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(p1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(p1.EffectIds_);
		}
		if (p1.ShowAtResult)
		{
			ShowAtResult = p1.ShowAtResult;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(p1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Params_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Params_.Add(p1.Params_);
		}
		if (p1.Sound != 0)
		{
			Sound = p1.Sound;
		}
		if (p1.EventDescStrKey.Length != 0)
		{
			EventDescStrKey = p1.EventDescStrKey;
		}
		if (p1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = p1.EffectDescStrKey;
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
			case 24u:
				EntryGroupId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (RateGroupIds_ == CommonFields.DefaultInts)
				{
					RateGroupIds_ = CommonFields.TempInts;
					RateGroupIds_.AddEntriesFrom(p1, _repeated_RateGroupIds_codec);
					if (RateGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RateGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RateGroupIds_.AddEntriesFrom(p1, _repeated_RateGroupIds_codec);
				}
				break;
			case 40u:
				TriggeOnce = p1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (PreConditionIds_ == CommonFields.DefaultInts)
				{
					PreConditionIds_ = CommonFields.TempInts;
					PreConditionIds_.AddEntriesFrom(p1, _repeated_PreConditionIds_codec);
					if (PreConditionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreConditionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreConditionIds_.AddEntriesFrom(p1, _repeated_PreConditionIds_codec);
				}
				break;
			case 58u:
				if (AgeRanges_ == CommonFields.DefaultCStoryAgeRangeInfos)
				{
					AgeRanges_ = CommonFields.TempCStoryAgeRangeInfos;
					AgeRanges_.AddEntriesFrom(p1, _repeated_AgeRanges_codec);
					if (AgeRanges_.Count != 0)
					{
						CommonFields.TempCStoryAgeRangeInfos = new RepeatedField<CStoryAgeRangeInfo>();
					}
					else
					{
						AgeRanges_ = CommonFields.DefaultCStoryAgeRangeInfos;
					}
				}
				else
				{
					AgeRanges_.AddEntriesFrom(p1, _repeated_AgeRanges_codec);
				}
				break;
			case 64u:
				EventRateBase = p1.ReadInt32();
				break;
			case 72u:
				KeepAge = p1.ReadInt32();
				break;
			case 80u:
				IsEffectOr = p1.ReadBool();
				break;
			case 88u:
			case 90u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
				}
				break;
			case 96u:
				ShowAtResult = p1.ReadBool();
				break;
			case 104u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 112u:
			case 114u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Params_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				}
				break;
			case 120u:
				Sound = p1.ReadInt32();
				break;
			case 130u:
				EventDescStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
