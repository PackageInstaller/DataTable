using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardGameRuleInfo : IMessage<ConfigDataSouShenCardGameRuleInfo>, IMessage, IEquatable<ConfigDataSouShenCardGameRuleInfo>, IDeepCloneable<ConfigDataSouShenCardGameRuleInfo>
{
	private static readonly MessageParser<ConfigDataSouShenCardGameRuleInfo> _parser = new MessageParser<ConfigDataSouShenCardGameRuleInfo>(() => new ConfigDataSouShenCardGameRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardCountFieldNumber = 3;

	private int CardCount_;

	public const int PrepareTimeoutFieldNumber = 4;

	private int PrepareTimeout_;

	public const int TurnTimeoutFieldNumber = 5;

	private int TurnTimeout_;

	public const int RemindTimeoutFieldNumber = 6;

	private int RemindTimeout_;

	public const int InitCostFieldNumber = 7;

	private int InitCost_;

	public const int MaxCostFieldNumber = 8;

	private int MaxCost_;

	public const int TurnAddCostFieldNumber = 9;

	private int TurnAddCost_;

	public const int FirstHardCardCountFieldNumber = 10;

	private int FirstHardCardCount_;

	public const int SecondHardCardCountFieldNumber = 11;

	private int SecondHardCardCount_;

	public const int SecondHardExtraCardFieldNumber = 12;

	private int SecondHardExtraCard_;

	public const int DrawCardCountFieldNumber = 13;

	private int DrawCardCount_;

	public const int DrawCardDamageFieldNumber = 14;

	private int DrawCardDamage_;

	public const int HandCardMaxCountFieldNumber = 15;

	private int HandCardMaxCount_;

	public const int CharacterCardLevelFieldNumber = 16;

	private int CharacterCardLevel_;

	public const int FatigueBufIdFieldNumber = 17;

	private int FatigueBufId_;

	public const int AtkMonsterRefinerActorIdFieldNumber = 18;

	private int AtkMonsterRefinerActorId_;

	public const int DefMonsterRefinerActorIdFieldNumber = 19;

	private int DefMonsterRefinerActorId_;

	public const int FirstTurnActionCostFieldNumber = 20;

	private int FirstTurnActionCost_;

	public const int CharacterCountLimitFieldNumber = 21;

	private int CharacterCountLimit_;

	public const int EachTurnUseCardLimitFieldNumber = 22;

	private int EachTurnUseCardLimit_;

	public static ConfigDataSouShenCardGameRuleInfo Instance { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardGameRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardGameRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardCount
	{
		get
		{
			return CardCount_;
		}
		set
		{
			CardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PrepareTimeout
	{
		get
		{
			return PrepareTimeout_;
		}
		set
		{
			PrepareTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnTimeout
	{
		get
		{
			return TurnTimeout_;
		}
		set
		{
			TurnTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RemindTimeout
	{
		get
		{
			return RemindTimeout_;
		}
		set
		{
			RemindTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitCost
	{
		get
		{
			return InitCost_;
		}
		set
		{
			InitCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxCost
	{
		get
		{
			return MaxCost_;
		}
		set
		{
			MaxCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnAddCost
	{
		get
		{
			return TurnAddCost_;
		}
		set
		{
			TurnAddCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstHardCardCount
	{
		get
		{
			return FirstHardCardCount_;
		}
		set
		{
			FirstHardCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecondHardCardCount
	{
		get
		{
			return SecondHardCardCount_;
		}
		set
		{
			SecondHardCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecondHardExtraCard
	{
		get
		{
			return SecondHardExtraCard_;
		}
		set
		{
			SecondHardExtraCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DrawCardCount
	{
		get
		{
			return DrawCardCount_;
		}
		set
		{
			DrawCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DrawCardDamage
	{
		get
		{
			return DrawCardDamage_;
		}
		set
		{
			DrawCardDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HandCardMaxCount
	{
		get
		{
			return HandCardMaxCount_;
		}
		set
		{
			HandCardMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterCardLevel
	{
		get
		{
			return CharacterCardLevel_;
		}
		set
		{
			CharacterCardLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FatigueBufId
	{
		get
		{
			return FatigueBufId_;
		}
		set
		{
			FatigueBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AtkMonsterRefinerActorId
	{
		get
		{
			return AtkMonsterRefinerActorId_;
		}
		set
		{
			AtkMonsterRefinerActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefMonsterRefinerActorId
	{
		get
		{
			return DefMonsterRefinerActorId_;
		}
		set
		{
			DefMonsterRefinerActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstTurnActionCost
	{
		get
		{
			return FirstTurnActionCost_;
		}
		set
		{
			FirstTurnActionCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterCountLimit
	{
		get
		{
			return CharacterCountLimit_;
		}
		set
		{
			CharacterCountLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EachTurnUseCardLimit
	{
		get
		{
			return EachTurnUseCardLimit_;
		}
		set
		{
			EachTurnUseCardLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGameRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGameRuleInfo(ConfigDataSouShenCardGameRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardCount_ = p1.CardCount_;
		PrepareTimeout_ = p1.PrepareTimeout_;
		TurnTimeout_ = p1.TurnTimeout_;
		RemindTimeout_ = p1.RemindTimeout_;
		InitCost_ = p1.InitCost_;
		MaxCost_ = p1.MaxCost_;
		TurnAddCost_ = p1.TurnAddCost_;
		FirstHardCardCount_ = p1.FirstHardCardCount_;
		SecondHardCardCount_ = p1.SecondHardCardCount_;
		SecondHardExtraCard_ = p1.SecondHardExtraCard_;
		DrawCardCount_ = p1.DrawCardCount_;
		DrawCardDamage_ = p1.DrawCardDamage_;
		HandCardMaxCount_ = p1.HandCardMaxCount_;
		CharacterCardLevel_ = p1.CharacterCardLevel_;
		FatigueBufId_ = p1.FatigueBufId_;
		AtkMonsterRefinerActorId_ = p1.AtkMonsterRefinerActorId_;
		DefMonsterRefinerActorId_ = p1.DefMonsterRefinerActorId_;
		FirstTurnActionCost_ = p1.FirstTurnActionCost_;
		CharacterCountLimit_ = p1.CharacterCountLimit_;
		EachTurnUseCardLimit_ = p1.EachTurnUseCardLimit_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGameRuleInfo Clone()
	{
		return new ConfigDataSouShenCardGameRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCardGameRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardGameRuleInfo p1)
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
		if (CardCount != p1.CardCount)
		{
			return false;
		}
		if (PrepareTimeout != p1.PrepareTimeout)
		{
			return false;
		}
		if (TurnTimeout != p1.TurnTimeout)
		{
			return false;
		}
		if (RemindTimeout != p1.RemindTimeout)
		{
			return false;
		}
		if (InitCost != p1.InitCost)
		{
			return false;
		}
		if (MaxCost != p1.MaxCost)
		{
			return false;
		}
		if (TurnAddCost != p1.TurnAddCost)
		{
			return false;
		}
		if (FirstHardCardCount != p1.FirstHardCardCount)
		{
			return false;
		}
		if (SecondHardCardCount != p1.SecondHardCardCount)
		{
			return false;
		}
		if (SecondHardExtraCard != p1.SecondHardExtraCard)
		{
			return false;
		}
		if (DrawCardCount != p1.DrawCardCount)
		{
			return false;
		}
		if (DrawCardDamage != p1.DrawCardDamage)
		{
			return false;
		}
		if (HandCardMaxCount != p1.HandCardMaxCount)
		{
			return false;
		}
		if (CharacterCardLevel != p1.CharacterCardLevel)
		{
			return false;
		}
		if (FatigueBufId != p1.FatigueBufId)
		{
			return false;
		}
		if (AtkMonsterRefinerActorId != p1.AtkMonsterRefinerActorId)
		{
			return false;
		}
		if (DefMonsterRefinerActorId != p1.DefMonsterRefinerActorId)
		{
			return false;
		}
		if (FirstTurnActionCost != p1.FirstTurnActionCost)
		{
			return false;
		}
		if (CharacterCountLimit != p1.CharacterCountLimit)
		{
			return false;
		}
		if (EachTurnUseCardLimit != p1.EachTurnUseCardLimit)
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
		if (CardCount != 0)
		{
			num ^= CardCount.GetHashCode();
		}
		if (PrepareTimeout != 0)
		{
			num ^= PrepareTimeout.GetHashCode();
		}
		if (TurnTimeout != 0)
		{
			num ^= TurnTimeout.GetHashCode();
		}
		if (RemindTimeout != 0)
		{
			num ^= RemindTimeout.GetHashCode();
		}
		if (InitCost != 0)
		{
			num ^= InitCost.GetHashCode();
		}
		if (MaxCost != 0)
		{
			num ^= MaxCost.GetHashCode();
		}
		if (TurnAddCost != 0)
		{
			num ^= TurnAddCost.GetHashCode();
		}
		if (FirstHardCardCount != 0)
		{
			num ^= FirstHardCardCount.GetHashCode();
		}
		if (SecondHardCardCount != 0)
		{
			num ^= SecondHardCardCount.GetHashCode();
		}
		if (SecondHardExtraCard != 0)
		{
			num ^= SecondHardExtraCard.GetHashCode();
		}
		if (DrawCardCount != 0)
		{
			num ^= DrawCardCount.GetHashCode();
		}
		if (DrawCardDamage != 0)
		{
			num ^= DrawCardDamage.GetHashCode();
		}
		if (HandCardMaxCount != 0)
		{
			num ^= HandCardMaxCount.GetHashCode();
		}
		if (CharacterCardLevel != 0)
		{
			num ^= CharacterCardLevel.GetHashCode();
		}
		if (FatigueBufId != 0)
		{
			num ^= FatigueBufId.GetHashCode();
		}
		if (AtkMonsterRefinerActorId != 0)
		{
			num ^= AtkMonsterRefinerActorId.GetHashCode();
		}
		if (DefMonsterRefinerActorId != 0)
		{
			num ^= DefMonsterRefinerActorId.GetHashCode();
		}
		if (FirstTurnActionCost != 0)
		{
			num ^= FirstTurnActionCost.GetHashCode();
		}
		if (CharacterCountLimit != 0)
		{
			num ^= CharacterCountLimit.GetHashCode();
		}
		if (EachTurnUseCardLimit != 0)
		{
			num ^= EachTurnUseCardLimit.GetHashCode();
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
		if (CardCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardCount);
		}
		if (PrepareTimeout != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PrepareTimeout);
		}
		if (TurnTimeout != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TurnTimeout);
		}
		if (RemindTimeout != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RemindTimeout);
		}
		if (InitCost != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(InitCost);
		}
		if (MaxCost != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MaxCost);
		}
		if (TurnAddCost != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TurnAddCost);
		}
		if (FirstHardCardCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(FirstHardCardCount);
		}
		if (SecondHardCardCount != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SecondHardCardCount);
		}
		if (SecondHardExtraCard != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SecondHardExtraCard);
		}
		if (DrawCardCount != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(DrawCardCount);
		}
		if (DrawCardDamage != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(DrawCardDamage);
		}
		if (HandCardMaxCount != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(HandCardMaxCount);
		}
		if (CharacterCardLevel != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CharacterCardLevel);
		}
		if (FatigueBufId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(FatigueBufId);
		}
		if (AtkMonsterRefinerActorId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(AtkMonsterRefinerActorId);
		}
		if (DefMonsterRefinerActorId != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(DefMonsterRefinerActorId);
		}
		if (FirstTurnActionCost != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(FirstTurnActionCost);
		}
		if (CharacterCountLimit != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(CharacterCountLimit);
		}
		if (EachTurnUseCardLimit != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(EachTurnUseCardLimit);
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
		if (CardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardCount);
		}
		if (PrepareTimeout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrepareTimeout);
		}
		if (TurnTimeout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnTimeout);
		}
		if (RemindTimeout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemindTimeout);
		}
		if (InitCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitCost);
		}
		if (MaxCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCost);
		}
		if (TurnAddCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnAddCost);
		}
		if (FirstHardCardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstHardCardCount);
		}
		if (SecondHardCardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHardCardCount);
		}
		if (SecondHardExtraCard != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHardExtraCard);
		}
		if (DrawCardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DrawCardCount);
		}
		if (DrawCardDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DrawCardDamage);
		}
		if (HandCardMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardMaxCount);
		}
		if (CharacterCardLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterCardLevel);
		}
		if (FatigueBufId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FatigueBufId);
		}
		if (AtkMonsterRefinerActorId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AtkMonsterRefinerActorId);
		}
		if (DefMonsterRefinerActorId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefMonsterRefinerActorId);
		}
		if (FirstTurnActionCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstTurnActionCost);
		}
		if (CharacterCountLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterCountLimit);
		}
		if (EachTurnUseCardLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EachTurnUseCardLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCardGameRuleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CardCount != 0)
			{
				CardCount = p1.CardCount;
			}
			if (p1.PrepareTimeout != 0)
			{
				PrepareTimeout = p1.PrepareTimeout;
			}
			if (p1.TurnTimeout != 0)
			{
				TurnTimeout = p1.TurnTimeout;
			}
			if (p1.RemindTimeout != 0)
			{
				RemindTimeout = p1.RemindTimeout;
			}
			if (p1.InitCost != 0)
			{
				InitCost = p1.InitCost;
			}
			if (p1.MaxCost != 0)
			{
				MaxCost = p1.MaxCost;
			}
			if (p1.TurnAddCost != 0)
			{
				TurnAddCost = p1.TurnAddCost;
			}
			if (p1.FirstHardCardCount != 0)
			{
				FirstHardCardCount = p1.FirstHardCardCount;
			}
			if (p1.SecondHardCardCount != 0)
			{
				SecondHardCardCount = p1.SecondHardCardCount;
			}
			if (p1.SecondHardExtraCard != 0)
			{
				SecondHardExtraCard = p1.SecondHardExtraCard;
			}
			if (p1.DrawCardCount != 0)
			{
				DrawCardCount = p1.DrawCardCount;
			}
			if (p1.DrawCardDamage != 0)
			{
				DrawCardDamage = p1.DrawCardDamage;
			}
			if (p1.HandCardMaxCount != 0)
			{
				HandCardMaxCount = p1.HandCardMaxCount;
			}
			if (p1.CharacterCardLevel != 0)
			{
				CharacterCardLevel = p1.CharacterCardLevel;
			}
			if (p1.FatigueBufId != 0)
			{
				FatigueBufId = p1.FatigueBufId;
			}
			if (p1.AtkMonsterRefinerActorId != 0)
			{
				AtkMonsterRefinerActorId = p1.AtkMonsterRefinerActorId;
			}
			if (p1.DefMonsterRefinerActorId != 0)
			{
				DefMonsterRefinerActorId = p1.DefMonsterRefinerActorId;
			}
			if (p1.FirstTurnActionCost != 0)
			{
				FirstTurnActionCost = p1.FirstTurnActionCost;
			}
			if (p1.CharacterCountLimit != 0)
			{
				CharacterCountLimit = p1.CharacterCountLimit;
			}
			if (p1.EachTurnUseCardLimit != 0)
			{
				EachTurnUseCardLimit = p1.EachTurnUseCardLimit;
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
			case 24u:
				CardCount = p1.ReadInt32();
				break;
			case 32u:
				PrepareTimeout = p1.ReadInt32();
				break;
			case 40u:
				TurnTimeout = p1.ReadInt32();
				break;
			case 48u:
				RemindTimeout = p1.ReadInt32();
				break;
			case 56u:
				InitCost = p1.ReadInt32();
				break;
			case 64u:
				MaxCost = p1.ReadInt32();
				break;
			case 72u:
				TurnAddCost = p1.ReadInt32();
				break;
			case 80u:
				FirstHardCardCount = p1.ReadInt32();
				break;
			case 88u:
				SecondHardCardCount = p1.ReadInt32();
				break;
			case 96u:
				SecondHardExtraCard = p1.ReadInt32();
				break;
			case 104u:
				DrawCardCount = p1.ReadInt32();
				break;
			case 112u:
				DrawCardDamage = p1.ReadInt32();
				break;
			case 120u:
				HandCardMaxCount = p1.ReadInt32();
				break;
			case 128u:
				CharacterCardLevel = p1.ReadInt32();
				break;
			case 136u:
				FatigueBufId = p1.ReadInt32();
				break;
			case 144u:
				AtkMonsterRefinerActorId = p1.ReadInt32();
				break;
			case 152u:
				DefMonsterRefinerActorId = p1.ReadInt32();
				break;
			case 160u:
				FirstTurnActionCost = p1.ReadInt32();
				break;
			case 168u:
				CharacterCountLimit = p1.ReadInt32();
				break;
			case 176u:
				EachTurnUseCardLimit = p1.ReadInt32();
				break;
			}
		}
	}
}
