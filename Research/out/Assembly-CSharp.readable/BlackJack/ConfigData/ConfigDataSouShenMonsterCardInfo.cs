using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenMonsterCardInfo : IMessage<ConfigDataSouShenMonsterCardInfo>, IMessage, IEquatable<ConfigDataSouShenMonsterCardInfo>, IDeepCloneable<ConfigDataSouShenMonsterCardInfo>
{
	private static readonly MessageParser<ConfigDataSouShenMonsterCardInfo> _parser = new MessageParser<ConfigDataSouShenMonsterCardInfo>(() => new ConfigDataSouShenMonsterCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	public const int NPCLevelFieldNumber = 4;

	private int NPCLevel_;

	public const int OverridePropertiesTemplateGroupIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_OverridePropertiesTemplateGroupIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;

	public const int LifeTurnFieldNumber = 6;

	private int LifeTurn_;

	public const int CanFirstTurnActionFieldNumber = 7;

	private int CanFirstTurnAction_;

	public const int CardEffectsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_CardEffects_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> CardEffects_ = CommonFields.DefaultInts;

	public const int TalentIdFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_TalentId_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> TalentId_ = CommonFields.DefaultInts;

	public const int CardTypeNameStrKeyFieldNumber = 10;

	private string CardTypeNameStrKey_ = "";

	public const int CardEffectNameStrKeyFieldNumber = 11;

	private string CardEffectNameStrKey_ = "";

	public const int CardEffectDescStrKeyFieldNumber = 12;

	private string CardEffectDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenMonsterCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenMonsterCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NPCLevel
	{
		get
		{
			return NPCLevel_;
		}
		set
		{
			NPCLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OverridePropertiesTemplateGroupIds => OverridePropertiesTemplateGroupIds_;

	[DebuggerNonUserCode]
	public int LifeTurn
	{
		get
		{
			return LifeTurn_;
		}
		set
		{
			LifeTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanFirstTurnAction
	{
		get
		{
			return CanFirstTurnAction_;
		}
		set
		{
			CanFirstTurnAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CardEffects => CardEffects_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentId => TalentId_;

	[DebuggerNonUserCode]
	public string CardTypeNameStrKey
	{
		get
		{
			return CardTypeNameStrKey_;
		}
		set
		{
			CardTypeNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CardTypeName => ConfigDataUtils._0024Shb(CardTypeNameStrKey);

	[DebuggerNonUserCode]
	public string CardEffectNameStrKey
	{
		get
		{
			return CardEffectNameStrKey_;
		}
		set
		{
			CardEffectNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CardEffectName => ConfigDataUtils._0024Shb(CardEffectNameStrKey);

	[DebuggerNonUserCode]
	public string CardEffectDescStrKey
	{
		get
		{
			return CardEffectDescStrKey_;
		}
		set
		{
			CardEffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CardEffectDesc => ConfigDataUtils._0024Shb(CardEffectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterCardInfo(ConfigDataSouShenMonsterCardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterId_ = p1.CharacterId_;
		NPCLevel_ = p1.NPCLevel_;
		OverridePropertiesTemplateGroupIds_ = p1.OverridePropertiesTemplateGroupIds_.Clone();
		LifeTurn_ = p1.LifeTurn_;
		CanFirstTurnAction_ = p1.CanFirstTurnAction_;
		CardEffects_ = p1.CardEffects_.Clone();
		TalentId_ = p1.TalentId_.Clone();
		CardTypeNameStrKey_ = p1.CardTypeNameStrKey_;
		CardEffectNameStrKey_ = p1.CardEffectNameStrKey_;
		CardEffectDescStrKey_ = p1.CardEffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterCardInfo Clone()
	{
		return new ConfigDataSouShenMonsterCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenMonsterCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenMonsterCardInfo p1)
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
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (NPCLevel != p1.NPCLevel)
		{
			return false;
		}
		if (!OverridePropertiesTemplateGroupIds_.Equals(p1.OverridePropertiesTemplateGroupIds_))
		{
			return false;
		}
		if (LifeTurn != p1.LifeTurn)
		{
			return false;
		}
		if (CanFirstTurnAction != p1.CanFirstTurnAction)
		{
			return false;
		}
		if (!CardEffects_.Equals(p1.CardEffects_))
		{
			return false;
		}
		if (!TalentId_.Equals(p1.TalentId_))
		{
			return false;
		}
		if (CardTypeNameStrKey != p1.CardTypeNameStrKey)
		{
			return false;
		}
		if (CardEffectNameStrKey != p1.CardEffectNameStrKey)
		{
			return false;
		}
		if (CardEffectDescStrKey != p1.CardEffectDescStrKey)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (NPCLevel != 0)
		{
			num ^= NPCLevel.GetHashCode();
		}
		num ^= OverridePropertiesTemplateGroupIds_.GetHashCode();
		if (LifeTurn != 0)
		{
			num ^= LifeTurn.GetHashCode();
		}
		if (CanFirstTurnAction != 0)
		{
			num ^= CanFirstTurnAction.GetHashCode();
		}
		num ^= CardEffects_.GetHashCode();
		num ^= TalentId_.GetHashCode();
		if (CardTypeNameStrKey.Length != 0)
		{
			num ^= CardTypeNameStrKey.GetHashCode();
		}
		if (CardEffectNameStrKey.Length != 0)
		{
			num ^= CardEffectNameStrKey.GetHashCode();
		}
		if (CardEffectDescStrKey.Length != 0)
		{
			num ^= CardEffectDescStrKey.GetHashCode();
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterId);
		}
		if (NPCLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NPCLevel);
		}
		OverridePropertiesTemplateGroupIds_.WriteTo(p1, _repeated_OverridePropertiesTemplateGroupIds_codec);
		if (LifeTurn != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LifeTurn);
		}
		if (CanFirstTurnAction != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CanFirstTurnAction);
		}
		CardEffects_.WriteTo(p1, _repeated_CardEffects_codec);
		TalentId_.WriteTo(p1, _repeated_TalentId_codec);
		if (CardTypeNameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(CardTypeNameStrKey);
		}
		if (CardEffectNameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(CardEffectNameStrKey);
		}
		if (CardEffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(CardEffectDescStrKey);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (NPCLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NPCLevel);
		}
		num += OverridePropertiesTemplateGroupIds_.CalculateSize(_repeated_OverridePropertiesTemplateGroupIds_codec);
		if (LifeTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifeTurn);
		}
		if (CanFirstTurnAction != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanFirstTurnAction);
		}
		num += CardEffects_.CalculateSize(_repeated_CardEffects_codec);
		num += TalentId_.CalculateSize(_repeated_TalentId_codec);
		if (CardTypeNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CardTypeNameStrKey);
		}
		if (CardEffectNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CardEffectNameStrKey);
		}
		if (CardEffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CardEffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenMonsterCardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharacterId != 0)
		{
			CharacterId = p1.CharacterId;
		}
		if (p1.NPCLevel != 0)
		{
			NPCLevel = p1.NPCLevel;
		}
		if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
		{
			OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
			OverridePropertiesTemplateGroupIds_.Add(p1.OverridePropertiesTemplateGroupIds_);
			if (OverridePropertiesTemplateGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OverridePropertiesTemplateGroupIds_.Add(p1.OverridePropertiesTemplateGroupIds_);
		}
		if (p1.LifeTurn != 0)
		{
			LifeTurn = p1.LifeTurn;
		}
		if (p1.CanFirstTurnAction != 0)
		{
			CanFirstTurnAction = p1.CanFirstTurnAction;
		}
		if (CardEffects_ == CommonFields.DefaultInts)
		{
			CardEffects_ = CommonFields.TempInts;
			CardEffects_.Add(p1.CardEffects_);
			if (CardEffects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardEffects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardEffects_.Add(p1.CardEffects_);
		}
		if (TalentId_ == CommonFields.DefaultInts)
		{
			TalentId_ = CommonFields.TempInts;
			TalentId_.Add(p1.TalentId_);
			if (TalentId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TalentId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TalentId_.Add(p1.TalentId_);
		}
		if (p1.CardTypeNameStrKey.Length != 0)
		{
			CardTypeNameStrKey = p1.CardTypeNameStrKey;
		}
		if (p1.CardEffectNameStrKey.Length != 0)
		{
			CardEffectNameStrKey = p1.CardEffectNameStrKey;
		}
		if (p1.CardEffectDescStrKey.Length != 0)
		{
			CardEffectDescStrKey = p1.CardEffectDescStrKey;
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
				CharacterId = p1.ReadInt32();
				break;
			case 32u:
				NPCLevel = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
				{
					OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(p1, _repeated_OverridePropertiesTemplateGroupIds_codec);
					if (OverridePropertiesTemplateGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(p1, _repeated_OverridePropertiesTemplateGroupIds_codec);
				}
				break;
			case 48u:
				LifeTurn = p1.ReadInt32();
				break;
			case 56u:
				CanFirstTurnAction = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (CardEffects_ == CommonFields.DefaultInts)
				{
					CardEffects_ = CommonFields.TempInts;
					CardEffects_.AddEntriesFrom(p1, _repeated_CardEffects_codec);
					if (CardEffects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardEffects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardEffects_.AddEntriesFrom(p1, _repeated_CardEffects_codec);
				}
				break;
			case 72u:
			case 74u:
				if (TalentId_ == CommonFields.DefaultInts)
				{
					TalentId_ = CommonFields.TempInts;
					TalentId_.AddEntriesFrom(p1, _repeated_TalentId_codec);
					if (TalentId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TalentId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TalentId_.AddEntriesFrom(p1, _repeated_TalentId_codec);
				}
				break;
			case 82u:
				CardTypeNameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				CardEffectNameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				CardEffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
