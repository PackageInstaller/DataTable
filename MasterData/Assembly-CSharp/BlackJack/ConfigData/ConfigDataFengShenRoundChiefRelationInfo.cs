using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenRoundChiefRelationInfo : IMessage<ConfigDataFengShenRoundChiefRelationInfo>, IMessage, IEquatable<ConfigDataFengShenRoundChiefRelationInfo>, IDeepCloneable<ConfigDataFengShenRoundChiefRelationInfo>
{
	private static Dictionary<int, Dictionary<int, ConfigDataFengShenRoundChiefRelationInfo>> m_relationInfos;

	private static readonly MessageParser<ConfigDataFengShenRoundChiefRelationInfo> _parser = new MessageParser<ConfigDataFengShenRoundChiefRelationInfo>(() => new ConfigDataFengShenRoundChiefRelationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChiefIdFieldNumber = 3;

	private int ChiefId_;

	public const int RoundIdFieldNumber = 4;

	private int RoundId_;

	public const int InitTrainingPropertyFieldNumber = 5;

	private static readonly FieldCodec<FengShenTrainingProperty> _repeated_InitTrainingProperty_codec = FieldCodec.ForMessage(42u, FengShenTrainingProperty.Parser);

	private RepeatedField<FengShenTrainingProperty> InitTrainingProperty_ = CommonFields.DefaultFengShenTrainingPropertys;

	public const int LoopBattleScenesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_LoopBattleScenes_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> LoopBattleScenes_ = CommonFields.DefaultInts;

	public const int LoopAssistListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_LoopAssistList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> LoopAssistList_ = CommonFields.DefaultInts;

	public const int LoopAssistTrainingSkillPoolListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_LoopAssistTrainingSkillPoolList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> LoopAssistTrainingSkillPoolList_ = CommonFields.DefaultInts;

	public const int SoldiersFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_Soldiers_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> Soldiers_ = CommonFields.DefaultInts;

	public const int RecordImageFieldNumber = 10;

	private string RecordImage_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenRoundChiefRelationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenRoundChiefRelationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ChiefId
	{
		get
		{
			return ChiefId_;
		}
		set
		{
			ChiefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FengShenTrainingProperty> InitTrainingProperty => InitTrainingProperty_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LoopBattleScenes => LoopBattleScenes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LoopAssistList => LoopAssistList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LoopAssistTrainingSkillPoolList => LoopAssistTrainingSkillPoolList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Soldiers => Soldiers_;

	[DebuggerNonUserCode]
	public string RecordImage
	{
		get
		{
			return RecordImage_;
		}
		set
		{
			RecordImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public static void SetRelationInfo(ConfigDataFengShenRoundChiefRelationInfo p1)
	{
		if (m_relationInfos == null)
		{
			m_relationInfos = new Dictionary<int, Dictionary<int, ConfigDataFengShenRoundChiefRelationInfo>>();
		}
		if (!m_relationInfos.TryGetValue(p1.RoundId, out var value))
		{
			value = new Dictionary<int, ConfigDataFengShenRoundChiefRelationInfo>();
			m_relationInfos.Add(p1.RoundId, value);
		}
		if (!value.ContainsKey(p1.ChiefId))
		{
			value.Add(p1.ChiefId, p1);
		}
	}

	public static ConfigDataFengShenRoundChiefRelationInfo GetRelationInfo(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenRoundChiefRelationInfo();
		if (m_relationInfos == null)
		{
			return null;
		}
		if (!m_relationInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		value.TryGetValue(p2, out var value2);
		return value2;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_relationInfos = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRoundChiefRelationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRoundChiefRelationInfo(ConfigDataFengShenRoundChiefRelationInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChiefId_ = p1.ChiefId_;
		RoundId_ = p1.RoundId_;
		InitTrainingProperty_ = p1.InitTrainingProperty_.Clone();
		LoopBattleScenes_ = p1.LoopBattleScenes_.Clone();
		LoopAssistList_ = p1.LoopAssistList_.Clone();
		LoopAssistTrainingSkillPoolList_ = p1.LoopAssistTrainingSkillPoolList_.Clone();
		Soldiers_ = p1.Soldiers_.Clone();
		RecordImage_ = p1.RecordImage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRoundChiefRelationInfo Clone()
	{
		return new ConfigDataFengShenRoundChiefRelationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenRoundChiefRelationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenRoundChiefRelationInfo p1)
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
		if (ChiefId != p1.ChiefId)
		{
			return false;
		}
		if (RoundId != p1.RoundId)
		{
			return false;
		}
		if (!InitTrainingProperty_.Equals(p1.InitTrainingProperty_))
		{
			return false;
		}
		if (!LoopBattleScenes_.Equals(p1.LoopBattleScenes_))
		{
			return false;
		}
		if (!LoopAssistList_.Equals(p1.LoopAssistList_))
		{
			return false;
		}
		if (!LoopAssistTrainingSkillPoolList_.Equals(p1.LoopAssistTrainingSkillPoolList_))
		{
			return false;
		}
		if (!Soldiers_.Equals(p1.Soldiers_))
		{
			return false;
		}
		if (RecordImage != p1.RecordImage)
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
		if (ChiefId != 0)
		{
			num ^= ChiefId.GetHashCode();
		}
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		num ^= InitTrainingProperty_.GetHashCode();
		num ^= LoopBattleScenes_.GetHashCode();
		num ^= LoopAssistList_.GetHashCode();
		num ^= LoopAssistTrainingSkillPoolList_.GetHashCode();
		num ^= Soldiers_.GetHashCode();
		if (RecordImage.Length != 0)
		{
			num ^= RecordImage.GetHashCode();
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
		if (ChiefId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChiefId);
		}
		if (RoundId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoundId);
		}
		InitTrainingProperty_.WriteTo(p1, _repeated_InitTrainingProperty_codec);
		LoopBattleScenes_.WriteTo(p1, _repeated_LoopBattleScenes_codec);
		LoopAssistList_.WriteTo(p1, _repeated_LoopAssistList_codec);
		LoopAssistTrainingSkillPoolList_.WriteTo(p1, _repeated_LoopAssistTrainingSkillPoolList_codec);
		Soldiers_.WriteTo(p1, _repeated_Soldiers_codec);
		if (RecordImage.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(RecordImage);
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
		if (ChiefId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefId);
		}
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		num += InitTrainingProperty_.CalculateSize(_repeated_InitTrainingProperty_codec);
		num += LoopBattleScenes_.CalculateSize(_repeated_LoopBattleScenes_codec);
		num += LoopAssistList_.CalculateSize(_repeated_LoopAssistList_codec);
		num += LoopAssistTrainingSkillPoolList_.CalculateSize(_repeated_LoopAssistTrainingSkillPoolList_codec);
		num += Soldiers_.CalculateSize(_repeated_Soldiers_codec);
		if (RecordImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecordImage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenRoundChiefRelationInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ChiefId != 0)
		{
			ChiefId = p1.ChiefId;
		}
		if (p1.RoundId != 0)
		{
			RoundId = p1.RoundId;
		}
		if (InitTrainingProperty_ == CommonFields.DefaultFengShenTrainingPropertys)
		{
			InitTrainingProperty_ = CommonFields.TempFengShenTrainingPropertys;
			InitTrainingProperty_.Add(p1.InitTrainingProperty_);
			if (InitTrainingProperty_.Count != 0)
			{
				CommonFields.TempFengShenTrainingPropertys = new RepeatedField<FengShenTrainingProperty>();
			}
			else
			{
				InitTrainingProperty_ = CommonFields.DefaultFengShenTrainingPropertys;
			}
		}
		else
		{
			InitTrainingProperty_.Add(p1.InitTrainingProperty_);
		}
		if (LoopBattleScenes_ == CommonFields.DefaultInts)
		{
			LoopBattleScenes_ = CommonFields.TempInts;
			LoopBattleScenes_.Add(p1.LoopBattleScenes_);
			if (LoopBattleScenes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LoopBattleScenes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LoopBattleScenes_.Add(p1.LoopBattleScenes_);
		}
		if (LoopAssistList_ == CommonFields.DefaultInts)
		{
			LoopAssistList_ = CommonFields.TempInts;
			LoopAssistList_.Add(p1.LoopAssistList_);
			if (LoopAssistList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LoopAssistList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LoopAssistList_.Add(p1.LoopAssistList_);
		}
		if (LoopAssistTrainingSkillPoolList_ == CommonFields.DefaultInts)
		{
			LoopAssistTrainingSkillPoolList_ = CommonFields.TempInts;
			LoopAssistTrainingSkillPoolList_.Add(p1.LoopAssistTrainingSkillPoolList_);
			if (LoopAssistTrainingSkillPoolList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LoopAssistTrainingSkillPoolList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LoopAssistTrainingSkillPoolList_.Add(p1.LoopAssistTrainingSkillPoolList_);
		}
		if (Soldiers_ == CommonFields.DefaultInts)
		{
			Soldiers_ = CommonFields.TempInts;
			Soldiers_.Add(p1.Soldiers_);
			if (Soldiers_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Soldiers_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Soldiers_.Add(p1.Soldiers_);
		}
		if (p1.RecordImage.Length != 0)
		{
			RecordImage = p1.RecordImage;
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
				ChiefId = p1.ReadInt32();
				break;
			case 32u:
				RoundId = p1.ReadInt32();
				break;
			case 42u:
				if (InitTrainingProperty_ == CommonFields.DefaultFengShenTrainingPropertys)
				{
					InitTrainingProperty_ = CommonFields.TempFengShenTrainingPropertys;
					InitTrainingProperty_.AddEntriesFrom(p1, _repeated_InitTrainingProperty_codec);
					if (InitTrainingProperty_.Count != 0)
					{
						CommonFields.TempFengShenTrainingPropertys = new RepeatedField<FengShenTrainingProperty>();
					}
					else
					{
						InitTrainingProperty_ = CommonFields.DefaultFengShenTrainingPropertys;
					}
				}
				else
				{
					InitTrainingProperty_.AddEntriesFrom(p1, _repeated_InitTrainingProperty_codec);
				}
				break;
			case 48u:
			case 50u:
				if (LoopBattleScenes_ == CommonFields.DefaultInts)
				{
					LoopBattleScenes_ = CommonFields.TempInts;
					LoopBattleScenes_.AddEntriesFrom(p1, _repeated_LoopBattleScenes_codec);
					if (LoopBattleScenes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LoopBattleScenes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LoopBattleScenes_.AddEntriesFrom(p1, _repeated_LoopBattleScenes_codec);
				}
				break;
			case 56u:
			case 58u:
				if (LoopAssistList_ == CommonFields.DefaultInts)
				{
					LoopAssistList_ = CommonFields.TempInts;
					LoopAssistList_.AddEntriesFrom(p1, _repeated_LoopAssistList_codec);
					if (LoopAssistList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LoopAssistList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LoopAssistList_.AddEntriesFrom(p1, _repeated_LoopAssistList_codec);
				}
				break;
			case 64u:
			case 66u:
				if (LoopAssistTrainingSkillPoolList_ == CommonFields.DefaultInts)
				{
					LoopAssistTrainingSkillPoolList_ = CommonFields.TempInts;
					LoopAssistTrainingSkillPoolList_.AddEntriesFrom(p1, _repeated_LoopAssistTrainingSkillPoolList_codec);
					if (LoopAssistTrainingSkillPoolList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LoopAssistTrainingSkillPoolList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LoopAssistTrainingSkillPoolList_.AddEntriesFrom(p1, _repeated_LoopAssistTrainingSkillPoolList_codec);
				}
				break;
			case 72u:
			case 74u:
				if (Soldiers_ == CommonFields.DefaultInts)
				{
					Soldiers_ = CommonFields.TempInts;
					Soldiers_.AddEntriesFrom(p1, _repeated_Soldiers_codec);
					if (Soldiers_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Soldiers_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Soldiers_.AddEntriesFrom(p1, _repeated_Soldiers_codec);
				}
				break;
			case 82u:
				RecordImage = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
