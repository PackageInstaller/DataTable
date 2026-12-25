using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterBaseGodDemonInfo : IMessage<ConfigDataCharacterBaseGodDemonInfo>, IMessage, IEquatable<ConfigDataCharacterBaseGodDemonInfo>, IDeepCloneable<ConfigDataCharacterBaseGodDemonInfo>
{
	private static readonly MessageParser<ConfigDataCharacterBaseGodDemonInfo> _parser = new MessageParser<ConfigDataCharacterBaseGodDemonInfo>(() => new ConfigDataCharacterBaseGodDemonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackSignFieldNumber = 3;

	private static readonly FieldCodec<ActorSign> _repeated_AttackSign_codec = FieldCodec.ForEnum(26u, (ActorSign p1) => (int)p1, (int p1) => (ActorSign)p1);

	private RepeatedField<ActorSign> AttackSign_ = CommonFields.DefaultActorSigns;

	public const int AttackRarityFieldNumber = 4;

	private static readonly FieldCodec<Rarity> _repeated_AttackRarity_codec = FieldCodec.ForEnum(34u, (Rarity p1) => (int)p1, (int p1) => (Rarity)p1);

	private RepeatedField<Rarity> AttackRarity_ = CommonFields.DefaultRaritys;

	public const int AttackLinkSlotIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AttackLinkSlotIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> AttackLinkSlotIds_ = CommonFields.DefaultInts;

	public const int AttackLinkExtRatioesFieldNumber = 6;

	private static readonly FieldCodec<LinkExtInfo> _repeated_AttackLinkExtRatioes_codec = FieldCodec.ForMessage(50u, LinkExtInfo.Parser);

	private RepeatedField<LinkExtInfo> AttackLinkExtRatioes_ = CommonFields.DefaultLinkExtInfos;

	public const int DefendSignFieldNumber = 7;

	private static readonly FieldCodec<ActorSign> _repeated_DefendSign_codec = FieldCodec.ForEnum(58u, (ActorSign p1) => (int)p1, (int p1) => (ActorSign)p1);

	private RepeatedField<ActorSign> DefendSign_ = CommonFields.DefaultActorSigns;

	public const int DefendRarityFieldNumber = 8;

	private static readonly FieldCodec<Rarity> _repeated_DefendRarity_codec = FieldCodec.ForEnum(66u, (Rarity p1) => (int)p1, (int p1) => (Rarity)p1);

	private RepeatedField<Rarity> DefendRarity_ = CommonFields.DefaultRaritys;

	public const int DefendLinkSlotIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_DefendLinkSlotIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> DefendLinkSlotIds_ = CommonFields.DefaultInts;

	public const int DefendLinkExtRatioesFieldNumber = 10;

	private static readonly FieldCodec<LinkExtInfo> _repeated_DefendLinkExtRatioes_codec = FieldCodec.ForMessage(82u, LinkExtInfo.Parser);

	private RepeatedField<LinkExtInfo> DefendLinkExtRatioes_ = CommonFields.DefaultLinkExtInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterBaseGodDemonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterBaseGodDemonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ActorSign> AttackSign => AttackSign_;

	[DebuggerNonUserCode]
	public RepeatedField<Rarity> AttackRarity => AttackRarity_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackLinkSlotIds => AttackLinkSlotIds_;

	[DebuggerNonUserCode]
	public RepeatedField<LinkExtInfo> AttackLinkExtRatioes => AttackLinkExtRatioes_;

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> DefendSign => DefendSign_;

	[DebuggerNonUserCode]
	public RepeatedField<Rarity> DefendRarity => DefendRarity_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendLinkSlotIds => DefendLinkSlotIds_;

	[DebuggerNonUserCode]
	public RepeatedField<LinkExtInfo> DefendLinkExtRatioes => DefendLinkExtRatioes_;

	[DebuggerNonUserCode]
	public ConfigDataCharacterBaseGodDemonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterBaseGodDemonInfo(ConfigDataCharacterBaseGodDemonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AttackSign_ = p1.AttackSign_.Clone();
		AttackRarity_ = p1.AttackRarity_.Clone();
		AttackLinkSlotIds_ = p1.AttackLinkSlotIds_.Clone();
		AttackLinkExtRatioes_ = p1.AttackLinkExtRatioes_.Clone();
		DefendSign_ = p1.DefendSign_.Clone();
		DefendRarity_ = p1.DefendRarity_.Clone();
		DefendLinkSlotIds_ = p1.DefendLinkSlotIds_.Clone();
		DefendLinkExtRatioes_ = p1.DefendLinkExtRatioes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterBaseGodDemonInfo Clone()
	{
		return new ConfigDataCharacterBaseGodDemonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterBaseGodDemonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterBaseGodDemonInfo p1)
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
		if (!AttackSign_.Equals(p1.AttackSign_))
		{
			return false;
		}
		if (!AttackRarity_.Equals(p1.AttackRarity_))
		{
			return false;
		}
		if (!AttackLinkSlotIds_.Equals(p1.AttackLinkSlotIds_))
		{
			return false;
		}
		if (!AttackLinkExtRatioes_.Equals(p1.AttackLinkExtRatioes_))
		{
			return false;
		}
		if (!DefendSign_.Equals(p1.DefendSign_))
		{
			return false;
		}
		if (!DefendRarity_.Equals(p1.DefendRarity_))
		{
			return false;
		}
		if (!DefendLinkSlotIds_.Equals(p1.DefendLinkSlotIds_))
		{
			return false;
		}
		if (!DefendLinkExtRatioes_.Equals(p1.DefendLinkExtRatioes_))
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
		num ^= AttackSign_.GetHashCode();
		num ^= AttackRarity_.GetHashCode();
		num ^= AttackLinkSlotIds_.GetHashCode();
		num ^= AttackLinkExtRatioes_.GetHashCode();
		num ^= DefendSign_.GetHashCode();
		num ^= DefendRarity_.GetHashCode();
		num ^= DefendLinkSlotIds_.GetHashCode();
		num ^= DefendLinkExtRatioes_.GetHashCode();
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
		AttackSign_.WriteTo(p1, _repeated_AttackSign_codec);
		AttackRarity_.WriteTo(p1, _repeated_AttackRarity_codec);
		AttackLinkSlotIds_.WriteTo(p1, _repeated_AttackLinkSlotIds_codec);
		AttackLinkExtRatioes_.WriteTo(p1, _repeated_AttackLinkExtRatioes_codec);
		DefendSign_.WriteTo(p1, _repeated_DefendSign_codec);
		DefendRarity_.WriteTo(p1, _repeated_DefendRarity_codec);
		DefendLinkSlotIds_.WriteTo(p1, _repeated_DefendLinkSlotIds_codec);
		DefendLinkExtRatioes_.WriteTo(p1, _repeated_DefendLinkExtRatioes_codec);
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
		num += AttackSign_.CalculateSize(_repeated_AttackSign_codec);
		num += AttackRarity_.CalculateSize(_repeated_AttackRarity_codec);
		num += AttackLinkSlotIds_.CalculateSize(_repeated_AttackLinkSlotIds_codec);
		num += AttackLinkExtRatioes_.CalculateSize(_repeated_AttackLinkExtRatioes_codec);
		num += DefendSign_.CalculateSize(_repeated_DefendSign_codec);
		num += DefendRarity_.CalculateSize(_repeated_DefendRarity_codec);
		num += DefendLinkSlotIds_.CalculateSize(_repeated_DefendLinkSlotIds_codec);
		num += DefendLinkExtRatioes_.CalculateSize(_repeated_DefendLinkExtRatioes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterBaseGodDemonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AttackSign_ == CommonFields.DefaultActorSigns)
		{
			AttackSign_ = CommonFields.TempActorSigns;
			AttackSign_.Add(p1.AttackSign_);
			if (AttackSign_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				AttackSign_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			AttackSign_.Add(p1.AttackSign_);
		}
		if (AttackRarity_ == CommonFields.DefaultRaritys)
		{
			AttackRarity_ = CommonFields.TempRaritys;
			AttackRarity_.Add(p1.AttackRarity_);
			if (AttackRarity_.Count != 0)
			{
				CommonFields.TempRaritys = new RepeatedField<Rarity>();
			}
			else
			{
				AttackRarity_ = CommonFields.DefaultRaritys;
			}
		}
		else
		{
			AttackRarity_.Add(p1.AttackRarity_);
		}
		if (AttackLinkSlotIds_ == CommonFields.DefaultInts)
		{
			AttackLinkSlotIds_ = CommonFields.TempInts;
			AttackLinkSlotIds_.Add(p1.AttackLinkSlotIds_);
			if (AttackLinkSlotIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackLinkSlotIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackLinkSlotIds_.Add(p1.AttackLinkSlotIds_);
		}
		if (AttackLinkExtRatioes_ == CommonFields.DefaultLinkExtInfos)
		{
			AttackLinkExtRatioes_ = CommonFields.TempLinkExtInfos;
			AttackLinkExtRatioes_.Add(p1.AttackLinkExtRatioes_);
			if (AttackLinkExtRatioes_.Count != 0)
			{
				CommonFields.TempLinkExtInfos = new RepeatedField<LinkExtInfo>();
			}
			else
			{
				AttackLinkExtRatioes_ = CommonFields.DefaultLinkExtInfos;
			}
		}
		else
		{
			AttackLinkExtRatioes_.Add(p1.AttackLinkExtRatioes_);
		}
		if (DefendSign_ == CommonFields.DefaultActorSigns)
		{
			DefendSign_ = CommonFields.TempActorSigns;
			DefendSign_.Add(p1.DefendSign_);
			if (DefendSign_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				DefendSign_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			DefendSign_.Add(p1.DefendSign_);
		}
		if (DefendRarity_ == CommonFields.DefaultRaritys)
		{
			DefendRarity_ = CommonFields.TempRaritys;
			DefendRarity_.Add(p1.DefendRarity_);
			if (DefendRarity_.Count != 0)
			{
				CommonFields.TempRaritys = new RepeatedField<Rarity>();
			}
			else
			{
				DefendRarity_ = CommonFields.DefaultRaritys;
			}
		}
		else
		{
			DefendRarity_.Add(p1.DefendRarity_);
		}
		if (DefendLinkSlotIds_ == CommonFields.DefaultInts)
		{
			DefendLinkSlotIds_ = CommonFields.TempInts;
			DefendLinkSlotIds_.Add(p1.DefendLinkSlotIds_);
			if (DefendLinkSlotIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendLinkSlotIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendLinkSlotIds_.Add(p1.DefendLinkSlotIds_);
		}
		if (DefendLinkExtRatioes_ == CommonFields.DefaultLinkExtInfos)
		{
			DefendLinkExtRatioes_ = CommonFields.TempLinkExtInfos;
			DefendLinkExtRatioes_.Add(p1.DefendLinkExtRatioes_);
			if (DefendLinkExtRatioes_.Count != 0)
			{
				CommonFields.TempLinkExtInfos = new RepeatedField<LinkExtInfo>();
			}
			else
			{
				DefendLinkExtRatioes_ = CommonFields.DefaultLinkExtInfos;
			}
		}
		else
		{
			DefendLinkExtRatioes_.Add(p1.DefendLinkExtRatioes_);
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
			case 26u:
				if (AttackSign_ == CommonFields.DefaultActorSigns)
				{
					AttackSign_ = CommonFields.TempActorSigns;
					AttackSign_.AddEntriesFrom(p1, _repeated_AttackSign_codec);
					if (AttackSign_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						AttackSign_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					AttackSign_.AddEntriesFrom(p1, _repeated_AttackSign_codec);
				}
				break;
			case 32u:
			case 34u:
				if (AttackRarity_ == CommonFields.DefaultRaritys)
				{
					AttackRarity_ = CommonFields.TempRaritys;
					AttackRarity_.AddEntriesFrom(p1, _repeated_AttackRarity_codec);
					if (AttackRarity_.Count != 0)
					{
						CommonFields.TempRaritys = new RepeatedField<Rarity>();
					}
					else
					{
						AttackRarity_ = CommonFields.DefaultRaritys;
					}
				}
				else
				{
					AttackRarity_.AddEntriesFrom(p1, _repeated_AttackRarity_codec);
				}
				break;
			case 40u:
			case 42u:
				if (AttackLinkSlotIds_ == CommonFields.DefaultInts)
				{
					AttackLinkSlotIds_ = CommonFields.TempInts;
					AttackLinkSlotIds_.AddEntriesFrom(p1, _repeated_AttackLinkSlotIds_codec);
					if (AttackLinkSlotIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackLinkSlotIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackLinkSlotIds_.AddEntriesFrom(p1, _repeated_AttackLinkSlotIds_codec);
				}
				break;
			case 50u:
				if (AttackLinkExtRatioes_ == CommonFields.DefaultLinkExtInfos)
				{
					AttackLinkExtRatioes_ = CommonFields.TempLinkExtInfos;
					AttackLinkExtRatioes_.AddEntriesFrom(p1, _repeated_AttackLinkExtRatioes_codec);
					if (AttackLinkExtRatioes_.Count != 0)
					{
						CommonFields.TempLinkExtInfos = new RepeatedField<LinkExtInfo>();
					}
					else
					{
						AttackLinkExtRatioes_ = CommonFields.DefaultLinkExtInfos;
					}
				}
				else
				{
					AttackLinkExtRatioes_.AddEntriesFrom(p1, _repeated_AttackLinkExtRatioes_codec);
				}
				break;
			case 56u:
			case 58u:
				if (DefendSign_ == CommonFields.DefaultActorSigns)
				{
					DefendSign_ = CommonFields.TempActorSigns;
					DefendSign_.AddEntriesFrom(p1, _repeated_DefendSign_codec);
					if (DefendSign_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						DefendSign_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					DefendSign_.AddEntriesFrom(p1, _repeated_DefendSign_codec);
				}
				break;
			case 64u:
			case 66u:
				if (DefendRarity_ == CommonFields.DefaultRaritys)
				{
					DefendRarity_ = CommonFields.TempRaritys;
					DefendRarity_.AddEntriesFrom(p1, _repeated_DefendRarity_codec);
					if (DefendRarity_.Count != 0)
					{
						CommonFields.TempRaritys = new RepeatedField<Rarity>();
					}
					else
					{
						DefendRarity_ = CommonFields.DefaultRaritys;
					}
				}
				else
				{
					DefendRarity_.AddEntriesFrom(p1, _repeated_DefendRarity_codec);
				}
				break;
			case 72u:
			case 74u:
				if (DefendLinkSlotIds_ == CommonFields.DefaultInts)
				{
					DefendLinkSlotIds_ = CommonFields.TempInts;
					DefendLinkSlotIds_.AddEntriesFrom(p1, _repeated_DefendLinkSlotIds_codec);
					if (DefendLinkSlotIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendLinkSlotIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendLinkSlotIds_.AddEntriesFrom(p1, _repeated_DefendLinkSlotIds_codec);
				}
				break;
			case 82u:
				if (DefendLinkExtRatioes_ == CommonFields.DefaultLinkExtInfos)
				{
					DefendLinkExtRatioes_ = CommonFields.TempLinkExtInfos;
					DefendLinkExtRatioes_.AddEntriesFrom(p1, _repeated_DefendLinkExtRatioes_codec);
					if (DefendLinkExtRatioes_.Count != 0)
					{
						CommonFields.TempLinkExtInfos = new RepeatedField<LinkExtInfo>();
					}
					else
					{
						DefendLinkExtRatioes_ = CommonFields.DefaultLinkExtInfos;
					}
				}
				else
				{
					DefendLinkExtRatioes_.AddEntriesFrom(p1, _repeated_DefendLinkExtRatioes_codec);
				}
				break;
			}
		}
	}
}
