using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterReInforceInfo : IMessage<ConfigDataCharacterReInforceInfo>, IMessage, IEquatable<ConfigDataCharacterReInforceInfo>, IDeepCloneable<ConfigDataCharacterReInforceInfo>
{
	public static int S_FORMATION_NUM_MAX = 3;

	private static readonly List<BattleType> s_reinforceBattleType = new List<BattleType>
	{
		BattleType.BattleType_None,
		BattleType.BattleType_GMTest,
		BattleType.BattleType_AbysslChallenge,
		BattleType.BattleType_AbysslChallengeNewHard,
		BattleType.BattleType_GDTribulation,
		BattleType.BattleType_BotGame,
		BattleType.BattleType_BotGameReward,
		BattleType.BattleType_PeakArena,
		BattleType.BattleType_FastMatchingArena,
		BattleType.BattleType_PeakArenaPlus,
		BattleType.BattleType_PeakArenaLobby,
		BattleType.BattleType_ArenaBattle,
		BattleType.BattleType_CliqueChallengeNormal,
		BattleType.BattleType_CliqueChallengeChallenge,
		BattleType.BattleType_TearlessGate
	};

	private static readonly MessageParser<ConfigDataCharacterReInforceInfo> _parser = new MessageParser<ConfigDataCharacterReInforceInfo>(() => new ConfigDataCharacterReInforceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int UnlockNeedStarFieldNumber = 4;

	private int UnlockNeedStar_;

	public const int UnlockNeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_UnlockNeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> UnlockNeedItems_ = CommonFields.DefaultItemInfos;

	public const int Skill4StarFieldNumber = 6;

	private int Skill4Star_;

	public const int Skill56StarFieldNumber = 7;

	private int Skill56Star_;

	public const int AssistId4StarFieldNumber = 8;

	private int AssistId4Star_;

	public const int AssistId56StarFieldNumber = 9;

	private int AssistId56Star_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterReInforceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterReInforceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockNeedStar
	{
		get
		{
			return UnlockNeedStar_;
		}
		set
		{
			UnlockNeedStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> UnlockNeedItems => UnlockNeedItems_;

	[DebuggerNonUserCode]
	public int Skill4Star
	{
		get
		{
			return Skill4Star_;
		}
		set
		{
			Skill4Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Skill56Star
	{
		get
		{
			return Skill56Star_;
		}
		set
		{
			Skill56Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistId4Star
	{
		get
		{
			return AssistId4Star_;
		}
		set
		{
			AssistId4Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistId56Star
	{
		get
		{
			return AssistId56Star_;
		}
		set
		{
			AssistId56Star_ = value;
		}
	}

	public int GetSkillId(int p1, bool p2 = false)
	{
		if (p1 == 4)
		{
			return Skill4Star;
		}
		if (p1 > 4)
		{
			return Skill56Star;
		}
		if (p2)
		{
			if (Skill4Star <= 0)
			{
				return Skill56Star;
			}
			return Skill4Star;
		}
		return 0;
	}

	public static bool BattleIsSupportReInforce(BattleType p1)
	{
		return s_reinforceBattleType.Contains(p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterReInforceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterReInforceInfo(ConfigDataCharacterReInforceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		UnlockNeedStar_ = p1.UnlockNeedStar_;
		UnlockNeedItems_ = p1.UnlockNeedItems_.Clone();
		Skill4Star_ = p1.Skill4Star_;
		Skill56Star_ = p1.Skill56Star_;
		AssistId4Star_ = p1.AssistId4Star_;
		AssistId56Star_ = p1.AssistId56Star_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterReInforceInfo Clone()
	{
		return new ConfigDataCharacterReInforceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterReInforceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterReInforceInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (UnlockNeedStar != p1.UnlockNeedStar)
		{
			return false;
		}
		if (!UnlockNeedItems_.Equals(p1.UnlockNeedItems_))
		{
			return false;
		}
		if (Skill4Star != p1.Skill4Star)
		{
			return false;
		}
		if (Skill56Star != p1.Skill56Star)
		{
			return false;
		}
		if (AssistId4Star != p1.AssistId4Star)
		{
			return false;
		}
		if (AssistId56Star != p1.AssistId56Star)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (UnlockNeedStar != 0)
		{
			num ^= UnlockNeedStar.GetHashCode();
		}
		num ^= UnlockNeedItems_.GetHashCode();
		if (Skill4Star != 0)
		{
			num ^= Skill4Star.GetHashCode();
		}
		if (Skill56Star != 0)
		{
			num ^= Skill56Star.GetHashCode();
		}
		if (AssistId4Star != 0)
		{
			num ^= AssistId4Star.GetHashCode();
		}
		if (AssistId56Star != 0)
		{
			num ^= AssistId56Star.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (UnlockNeedStar != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockNeedStar);
		}
		UnlockNeedItems_.WriteTo(p1, _repeated_UnlockNeedItems_codec);
		if (Skill4Star != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Skill4Star);
		}
		if (Skill56Star != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Skill56Star);
		}
		if (AssistId4Star != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(AssistId4Star);
		}
		if (AssistId56Star != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AssistId56Star);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (UnlockNeedStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockNeedStar);
		}
		num += UnlockNeedItems_.CalculateSize(_repeated_UnlockNeedItems_codec);
		if (Skill4Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Skill4Star);
		}
		if (Skill56Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Skill56Star);
		}
		if (AssistId4Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId4Star);
		}
		if (AssistId56Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId56Star);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterReInforceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.UnlockNeedStar != 0)
		{
			UnlockNeedStar = p1.UnlockNeedStar;
		}
		if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
		{
			UnlockNeedItems_ = CommonFields.TempItemInfos;
			UnlockNeedItems_.Add(p1.UnlockNeedItems_);
			if (UnlockNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				UnlockNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			UnlockNeedItems_.Add(p1.UnlockNeedItems_);
		}
		if (p1.Skill4Star != 0)
		{
			Skill4Star = p1.Skill4Star;
		}
		if (p1.Skill56Star != 0)
		{
			Skill56Star = p1.Skill56Star;
		}
		if (p1.AssistId4Star != 0)
		{
			AssistId4Star = p1.AssistId4Star;
		}
		if (p1.AssistId56Star != 0)
		{
			AssistId56Star = p1.AssistId56Star;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				UnlockNeedStar = p1.ReadInt32();
				break;
			case 42u:
				if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
				{
					UnlockNeedItems_ = CommonFields.TempItemInfos;
					UnlockNeedItems_.AddEntriesFrom(p1, _repeated_UnlockNeedItems_codec);
					if (UnlockNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						UnlockNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					UnlockNeedItems_.AddEntriesFrom(p1, _repeated_UnlockNeedItems_codec);
				}
				break;
			case 48u:
				Skill4Star = p1.ReadInt32();
				break;
			case 56u:
				Skill56Star = p1.ReadInt32();
				break;
			case 64u:
				AssistId4Star = p1.ReadInt32();
				break;
			case 72u:
				AssistId56Star = p1.ReadInt32();
				break;
			}
		}
	}
}
