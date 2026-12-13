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
	public ConfigDataSouShenCardGameRuleInfo(ConfigDataSouShenCardGameRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardCount_ = _1.CardCount_;
		PrepareTimeout_ = _1.PrepareTimeout_;
		TurnTimeout_ = _1.TurnTimeout_;
		RemindTimeout_ = _1.RemindTimeout_;
		InitCost_ = _1.InitCost_;
		MaxCost_ = _1.MaxCost_;
		TurnAddCost_ = _1.TurnAddCost_;
		FirstHardCardCount_ = _1.FirstHardCardCount_;
		SecondHardCardCount_ = _1.SecondHardCardCount_;
		SecondHardExtraCard_ = _1.SecondHardExtraCard_;
		DrawCardCount_ = _1.DrawCardCount_;
		DrawCardDamage_ = _1.DrawCardDamage_;
		HandCardMaxCount_ = _1.HandCardMaxCount_;
		CharacterCardLevel_ = _1.CharacterCardLevel_;
		FatigueBufId_ = _1.FatigueBufId_;
		AtkMonsterRefinerActorId_ = _1.AtkMonsterRefinerActorId_;
		DefMonsterRefinerActorId_ = _1.DefMonsterRefinerActorId_;
		FirstTurnActionCost_ = _1.FirstTurnActionCost_;
		CharacterCountLimit_ = _1.CharacterCountLimit_;
		EachTurnUseCardLimit_ = _1.EachTurnUseCardLimit_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGameRuleInfo Clone()
	{
		return new ConfigDataSouShenCardGameRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenCardGameRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardGameRuleInfo _1)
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
		if (CardCount != _1.CardCount)
		{
			return false;
		}
		if (PrepareTimeout != _1.PrepareTimeout)
		{
			return false;
		}
		if (TurnTimeout != _1.TurnTimeout)
		{
			return false;
		}
		if (RemindTimeout != _1.RemindTimeout)
		{
			return false;
		}
		if (InitCost != _1.InitCost)
		{
			return false;
		}
		if (MaxCost != _1.MaxCost)
		{
			return false;
		}
		if (TurnAddCost != _1.TurnAddCost)
		{
			return false;
		}
		if (FirstHardCardCount != _1.FirstHardCardCount)
		{
			return false;
		}
		if (SecondHardCardCount != _1.SecondHardCardCount)
		{
			return false;
		}
		if (SecondHardExtraCard != _1.SecondHardExtraCard)
		{
			return false;
		}
		if (DrawCardCount != _1.DrawCardCount)
		{
			return false;
		}
		if (DrawCardDamage != _1.DrawCardDamage)
		{
			return false;
		}
		if (HandCardMaxCount != _1.HandCardMaxCount)
		{
			return false;
		}
		if (CharacterCardLevel != _1.CharacterCardLevel)
		{
			return false;
		}
		if (FatigueBufId != _1.FatigueBufId)
		{
			return false;
		}
		if (AtkMonsterRefinerActorId != _1.AtkMonsterRefinerActorId)
		{
			return false;
		}
		if (DefMonsterRefinerActorId != _1.DefMonsterRefinerActorId)
		{
			return false;
		}
		if (FirstTurnActionCost != _1.FirstTurnActionCost)
		{
			return false;
		}
		if (CharacterCountLimit != _1.CharacterCountLimit)
		{
			return false;
		}
		if (EachTurnUseCardLimit != _1.EachTurnUseCardLimit)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CardCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardCount);
		}
		if (PrepareTimeout != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PrepareTimeout);
		}
		if (TurnTimeout != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TurnTimeout);
		}
		if (RemindTimeout != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RemindTimeout);
		}
		if (InitCost != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(InitCost);
		}
		if (MaxCost != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MaxCost);
		}
		if (TurnAddCost != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TurnAddCost);
		}
		if (FirstHardCardCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(FirstHardCardCount);
		}
		if (SecondHardCardCount != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(SecondHardCardCount);
		}
		if (SecondHardExtraCard != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SecondHardExtraCard);
		}
		if (DrawCardCount != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DrawCardCount);
		}
		if (DrawCardDamage != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(DrawCardDamage);
		}
		if (HandCardMaxCount != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(HandCardMaxCount);
		}
		if (CharacterCardLevel != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(CharacterCardLevel);
		}
		if (FatigueBufId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(FatigueBufId);
		}
		if (AtkMonsterRefinerActorId != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(AtkMonsterRefinerActorId);
		}
		if (DefMonsterRefinerActorId != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(DefMonsterRefinerActorId);
		}
		if (FirstTurnActionCost != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(FirstTurnActionCost);
		}
		if (CharacterCountLimit != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(CharacterCountLimit);
		}
		if (EachTurnUseCardLimit != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(EachTurnUseCardLimit);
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
	public void MergeFrom(ConfigDataSouShenCardGameRuleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CardCount != 0)
			{
				CardCount = _1.CardCount;
			}
			if (_1.PrepareTimeout != 0)
			{
				PrepareTimeout = _1.PrepareTimeout;
			}
			if (_1.TurnTimeout != 0)
			{
				TurnTimeout = _1.TurnTimeout;
			}
			if (_1.RemindTimeout != 0)
			{
				RemindTimeout = _1.RemindTimeout;
			}
			if (_1.InitCost != 0)
			{
				InitCost = _1.InitCost;
			}
			if (_1.MaxCost != 0)
			{
				MaxCost = _1.MaxCost;
			}
			if (_1.TurnAddCost != 0)
			{
				TurnAddCost = _1.TurnAddCost;
			}
			if (_1.FirstHardCardCount != 0)
			{
				FirstHardCardCount = _1.FirstHardCardCount;
			}
			if (_1.SecondHardCardCount != 0)
			{
				SecondHardCardCount = _1.SecondHardCardCount;
			}
			if (_1.SecondHardExtraCard != 0)
			{
				SecondHardExtraCard = _1.SecondHardExtraCard;
			}
			if (_1.DrawCardCount != 0)
			{
				DrawCardCount = _1.DrawCardCount;
			}
			if (_1.DrawCardDamage != 0)
			{
				DrawCardDamage = _1.DrawCardDamage;
			}
			if (_1.HandCardMaxCount != 0)
			{
				HandCardMaxCount = _1.HandCardMaxCount;
			}
			if (_1.CharacterCardLevel != 0)
			{
				CharacterCardLevel = _1.CharacterCardLevel;
			}
			if (_1.FatigueBufId != 0)
			{
				FatigueBufId = _1.FatigueBufId;
			}
			if (_1.AtkMonsterRefinerActorId != 0)
			{
				AtkMonsterRefinerActorId = _1.AtkMonsterRefinerActorId;
			}
			if (_1.DefMonsterRefinerActorId != 0)
			{
				DefMonsterRefinerActorId = _1.DefMonsterRefinerActorId;
			}
			if (_1.FirstTurnActionCost != 0)
			{
				FirstTurnActionCost = _1.FirstTurnActionCost;
			}
			if (_1.CharacterCountLimit != 0)
			{
				CharacterCountLimit = _1.CharacterCountLimit;
			}
			if (_1.EachTurnUseCardLimit != 0)
			{
				EachTurnUseCardLimit = _1.EachTurnUseCardLimit;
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
				CardCount = _1.ReadInt32();
				break;
			case 32u:
				PrepareTimeout = _1.ReadInt32();
				break;
			case 40u:
				TurnTimeout = _1.ReadInt32();
				break;
			case 48u:
				RemindTimeout = _1.ReadInt32();
				break;
			case 56u:
				InitCost = _1.ReadInt32();
				break;
			case 64u:
				MaxCost = _1.ReadInt32();
				break;
			case 72u:
				TurnAddCost = _1.ReadInt32();
				break;
			case 80u:
				FirstHardCardCount = _1.ReadInt32();
				break;
			case 88u:
				SecondHardCardCount = _1.ReadInt32();
				break;
			case 96u:
				SecondHardExtraCard = _1.ReadInt32();
				break;
			case 104u:
				DrawCardCount = _1.ReadInt32();
				break;
			case 112u:
				DrawCardDamage = _1.ReadInt32();
				break;
			case 120u:
				HandCardMaxCount = _1.ReadInt32();
				break;
			case 128u:
				CharacterCardLevel = _1.ReadInt32();
				break;
			case 136u:
				FatigueBufId = _1.ReadInt32();
				break;
			case 144u:
				AtkMonsterRefinerActorId = _1.ReadInt32();
				break;
			case 152u:
				DefMonsterRefinerActorId = _1.ReadInt32();
				break;
			case 160u:
				FirstTurnActionCost = _1.ReadInt32();
				break;
			case 168u:
				CharacterCountLimit = _1.ReadInt32();
				break;
			case 176u:
				EachTurnUseCardLimit = _1.ReadInt32();
				break;
			}
		}
	}
}
