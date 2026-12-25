using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFacilitieInfo : IMessage<ConfigDataFacilitieInfo>, IMessage, IEquatable<ConfigDataFacilitieInfo>, IDeepCloneable<ConfigDataFacilitieInfo>
{
	private static readonly MessageParser<ConfigDataFacilitieInfo> _parser = new MessageParser<ConfigDataFacilitieInfo>(() => new ConfigDataFacilitieInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StatesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_States_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> States_ = CommonFields.DefaultInts;

	public const int PriorityFieldNumber = 4;

	private int Priority_;

	public const int CategoryFieldNumber = 5;

	private int Category_;

	public const int ElapseTurnFieldNumber = 6;

	private int ElapseTurn_;

	public const int SizeXFieldNumber = 7;

	private int SizeX_;

	public const int SizeYFieldNumber = 8;

	private int SizeY_;

	public const int GenerateAnchorTypeFieldNumber = 9;

	private int GenerateAnchorType_;

	public const int CharacterIDFieldNumber = 10;

	private int CharacterID_;

	public const int ValidGridTypesFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_ValidGridTypes_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> ValidGridTypes_ = CommonFields.DefaultInts;

	public const int CanNotOverriteFieldNumber = 12;

	private int CanNotOverrite_;

	public const int CanNotGrowAtTheFootOfCharFieldNumber = 13;

	private int CanNotGrowAtTheFootOfChar_;

	public const int DeadEffectFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_DeadEffect_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> DeadEffect_ = CommonFields.DefaultInts;

	public const int InVisibleFieldNumber = 15;

	private bool InVisible_;

	public const int CanDeleteByBufCampFieldNumber = 16;

	private int CanDeleteByBufCamp_;

	public const int SouShenSpellEffectsFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_SouShenSpellEffects_codec = FieldCodec.ForInt32(138u);

	private RepeatedField<int> SouShenSpellEffects_ = CommonFields.DefaultInts;

	public const int CanRotateFieldNumber = 18;

	private bool CanRotate_;

	public const int DisableOtherSkillStageBufsFieldNumber = 19;

	private bool DisableOtherSkillStageBufs_;

	public const int NameDescStrKeyFieldNumber = 20;

	private string NameDescStrKey_ = "";

	public const int BuffDescStrKeyFieldNumber = 21;

	private string BuffDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFacilitieInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFacilitieInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> States => States_;

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Category
	{
		get
		{
			return Category_;
		}
		set
		{
			Category_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ElapseTurn
	{
		get
		{
			return ElapseTurn_;
		}
		set
		{
			ElapseTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SizeX
	{
		get
		{
			return SizeX_;
		}
		set
		{
			SizeX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SizeY
	{
		get
		{
			return SizeY_;
		}
		set
		{
			SizeY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GenerateAnchorType
	{
		get
		{
			return GenerateAnchorType_;
		}
		set
		{
			GenerateAnchorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ValidGridTypes => ValidGridTypes_;

	[DebuggerNonUserCode]
	public int CanNotOverrite
	{
		get
		{
			return CanNotOverrite_;
		}
		set
		{
			CanNotOverrite_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanNotGrowAtTheFootOfChar
	{
		get
		{
			return CanNotGrowAtTheFootOfChar_;
		}
		set
		{
			CanNotGrowAtTheFootOfChar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DeadEffect => DeadEffect_;

	[DebuggerNonUserCode]
	public bool InVisible
	{
		get
		{
			return InVisible_;
		}
		set
		{
			InVisible_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanDeleteByBufCamp
	{
		get
		{
			return CanDeleteByBufCamp_;
		}
		set
		{
			CanDeleteByBufCamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SouShenSpellEffects => SouShenSpellEffects_;

	[DebuggerNonUserCode]
	public bool CanRotate
	{
		get
		{
			return CanRotate_;
		}
		set
		{
			CanRotate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DisableOtherSkillStageBufs
	{
		get
		{
			return DisableOtherSkillStageBufs_;
		}
		set
		{
			DisableOtherSkillStageBufs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameDescStrKey
	{
		get
		{
			return NameDescStrKey_;
		}
		set
		{
			NameDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NameDesc => ConfigDataUtils._0024Shb(NameDescStrKey);

	[DebuggerNonUserCode]
	public string BuffDescStrKey
	{
		get
		{
			return BuffDescStrKey_;
		}
		set
		{
			BuffDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffDesc => ConfigDataUtils._0024Shb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFacilitieInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieInfo(ConfigDataFacilitieInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		States_ = p1.States_.Clone();
		Priority_ = p1.Priority_;
		Category_ = p1.Category_;
		ElapseTurn_ = p1.ElapseTurn_;
		SizeX_ = p1.SizeX_;
		SizeY_ = p1.SizeY_;
		GenerateAnchorType_ = p1.GenerateAnchorType_;
		CharacterID_ = p1.CharacterID_;
		ValidGridTypes_ = p1.ValidGridTypes_.Clone();
		CanNotOverrite_ = p1.CanNotOverrite_;
		CanNotGrowAtTheFootOfChar_ = p1.CanNotGrowAtTheFootOfChar_;
		DeadEffect_ = p1.DeadEffect_.Clone();
		InVisible_ = p1.InVisible_;
		CanDeleteByBufCamp_ = p1.CanDeleteByBufCamp_;
		SouShenSpellEffects_ = p1.SouShenSpellEffects_.Clone();
		CanRotate_ = p1.CanRotate_;
		DisableOtherSkillStageBufs_ = p1.DisableOtherSkillStageBufs_;
		NameDescStrKey_ = p1.NameDescStrKey_;
		BuffDescStrKey_ = p1.BuffDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieInfo Clone()
	{
		return new ConfigDataFacilitieInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFacilitieInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFacilitieInfo p1)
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
		if (!States_.Equals(p1.States_))
		{
			return false;
		}
		if (Priority != p1.Priority)
		{
			return false;
		}
		if (Category != p1.Category)
		{
			return false;
		}
		if (ElapseTurn != p1.ElapseTurn)
		{
			return false;
		}
		if (SizeX != p1.SizeX)
		{
			return false;
		}
		if (SizeY != p1.SizeY)
		{
			return false;
		}
		if (GenerateAnchorType != p1.GenerateAnchorType)
		{
			return false;
		}
		if (CharacterID != p1.CharacterID)
		{
			return false;
		}
		if (!ValidGridTypes_.Equals(p1.ValidGridTypes_))
		{
			return false;
		}
		if (CanNotOverrite != p1.CanNotOverrite)
		{
			return false;
		}
		if (CanNotGrowAtTheFootOfChar != p1.CanNotGrowAtTheFootOfChar)
		{
			return false;
		}
		if (!DeadEffect_.Equals(p1.DeadEffect_))
		{
			return false;
		}
		if (InVisible != p1.InVisible)
		{
			return false;
		}
		if (CanDeleteByBufCamp != p1.CanDeleteByBufCamp)
		{
			return false;
		}
		if (!SouShenSpellEffects_.Equals(p1.SouShenSpellEffects_))
		{
			return false;
		}
		if (CanRotate != p1.CanRotate)
		{
			return false;
		}
		if (DisableOtherSkillStageBufs != p1.DisableOtherSkillStageBufs)
		{
			return false;
		}
		if (NameDescStrKey != p1.NameDescStrKey)
		{
			return false;
		}
		if (BuffDescStrKey != p1.BuffDescStrKey)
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
		num ^= States_.GetHashCode();
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		if (Category != 0)
		{
			num ^= Category.GetHashCode();
		}
		if (ElapseTurn != 0)
		{
			num ^= ElapseTurn.GetHashCode();
		}
		if (SizeX != 0)
		{
			num ^= SizeX.GetHashCode();
		}
		if (SizeY != 0)
		{
			num ^= SizeY.GetHashCode();
		}
		if (GenerateAnchorType != 0)
		{
			num ^= GenerateAnchorType.GetHashCode();
		}
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		num ^= ValidGridTypes_.GetHashCode();
		if (CanNotOverrite != 0)
		{
			num ^= CanNotOverrite.GetHashCode();
		}
		if (CanNotGrowAtTheFootOfChar != 0)
		{
			num ^= CanNotGrowAtTheFootOfChar.GetHashCode();
		}
		num ^= DeadEffect_.GetHashCode();
		if (InVisible)
		{
			num ^= InVisible.GetHashCode();
		}
		if (CanDeleteByBufCamp != 0)
		{
			num ^= CanDeleteByBufCamp.GetHashCode();
		}
		num ^= SouShenSpellEffects_.GetHashCode();
		if (CanRotate)
		{
			num ^= CanRotate.GetHashCode();
		}
		if (DisableOtherSkillStageBufs)
		{
			num ^= DisableOtherSkillStageBufs.GetHashCode();
		}
		if (NameDescStrKey.Length != 0)
		{
			num ^= NameDescStrKey.GetHashCode();
		}
		if (BuffDescStrKey.Length != 0)
		{
			num ^= BuffDescStrKey.GetHashCode();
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
		States_.WriteTo(p1, _repeated_States_codec);
		if (Priority != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Priority);
		}
		if (Category != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Category);
		}
		if (ElapseTurn != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ElapseTurn);
		}
		if (SizeX != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SizeX);
		}
		if (SizeY != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SizeY);
		}
		if (GenerateAnchorType != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(GenerateAnchorType);
		}
		if (CharacterID != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CharacterID);
		}
		ValidGridTypes_.WriteTo(p1, _repeated_ValidGridTypes_codec);
		if (CanNotOverrite != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CanNotOverrite);
		}
		if (CanNotGrowAtTheFootOfChar != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CanNotGrowAtTheFootOfChar);
		}
		DeadEffect_.WriteTo(p1, _repeated_DeadEffect_codec);
		if (InVisible)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(InVisible);
		}
		if (CanDeleteByBufCamp != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CanDeleteByBufCamp);
		}
		SouShenSpellEffects_.WriteTo(p1, _repeated_SouShenSpellEffects_codec);
		if (CanRotate)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteBool(CanRotate);
		}
		if (DisableOtherSkillStageBufs)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteBool(DisableOtherSkillStageBufs);
		}
		if (NameDescStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(BuffDescStrKey);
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
		num += States_.CalculateSize(_repeated_States_codec);
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (Category != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Category);
		}
		if (ElapseTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElapseTurn);
		}
		if (SizeX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeX);
		}
		if (SizeY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeY);
		}
		if (GenerateAnchorType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GenerateAnchorType);
		}
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		num += ValidGridTypes_.CalculateSize(_repeated_ValidGridTypes_codec);
		if (CanNotOverrite != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanNotOverrite);
		}
		if (CanNotGrowAtTheFootOfChar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanNotGrowAtTheFootOfChar);
		}
		num += DeadEffect_.CalculateSize(_repeated_DeadEffect_codec);
		if (InVisible)
		{
			num += 2;
		}
		if (CanDeleteByBufCamp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CanDeleteByBufCamp);
		}
		num += SouShenSpellEffects_.CalculateSize(_repeated_SouShenSpellEffects_codec);
		if (CanRotate)
		{
			num += 3;
		}
		if (DisableOtherSkillStageBufs)
		{
			num += 3;
		}
		if (NameDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFacilitieInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (States_ == CommonFields.DefaultInts)
		{
			States_ = CommonFields.TempInts;
			States_.Add(p1.States_);
			if (States_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				States_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			States_.Add(p1.States_);
		}
		if (p1.Priority != 0)
		{
			Priority = p1.Priority;
		}
		if (p1.Category != 0)
		{
			Category = p1.Category;
		}
		if (p1.ElapseTurn != 0)
		{
			ElapseTurn = p1.ElapseTurn;
		}
		if (p1.SizeX != 0)
		{
			SizeX = p1.SizeX;
		}
		if (p1.SizeY != 0)
		{
			SizeY = p1.SizeY;
		}
		if (p1.GenerateAnchorType != 0)
		{
			GenerateAnchorType = p1.GenerateAnchorType;
		}
		if (p1.CharacterID != 0)
		{
			CharacterID = p1.CharacterID;
		}
		if (ValidGridTypes_ == CommonFields.DefaultInts)
		{
			ValidGridTypes_ = CommonFields.TempInts;
			ValidGridTypes_.Add(p1.ValidGridTypes_);
			if (ValidGridTypes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ValidGridTypes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ValidGridTypes_.Add(p1.ValidGridTypes_);
		}
		if (p1.CanNotOverrite != 0)
		{
			CanNotOverrite = p1.CanNotOverrite;
		}
		if (p1.CanNotGrowAtTheFootOfChar != 0)
		{
			CanNotGrowAtTheFootOfChar = p1.CanNotGrowAtTheFootOfChar;
		}
		if (DeadEffect_ == CommonFields.DefaultInts)
		{
			DeadEffect_ = CommonFields.TempInts;
			DeadEffect_.Add(p1.DeadEffect_);
			if (DeadEffect_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DeadEffect_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DeadEffect_.Add(p1.DeadEffect_);
		}
		if (p1.InVisible)
		{
			InVisible = p1.InVisible;
		}
		if (p1.CanDeleteByBufCamp != 0)
		{
			CanDeleteByBufCamp = p1.CanDeleteByBufCamp;
		}
		if (SouShenSpellEffects_ == CommonFields.DefaultInts)
		{
			SouShenSpellEffects_ = CommonFields.TempInts;
			SouShenSpellEffects_.Add(p1.SouShenSpellEffects_);
			if (SouShenSpellEffects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SouShenSpellEffects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SouShenSpellEffects_.Add(p1.SouShenSpellEffects_);
		}
		if (p1.CanRotate)
		{
			CanRotate = p1.CanRotate;
		}
		if (p1.DisableOtherSkillStageBufs)
		{
			DisableOtherSkillStageBufs = p1.DisableOtherSkillStageBufs;
		}
		if (p1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = p1.NameDescStrKey;
		}
		if (p1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = p1.BuffDescStrKey;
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
				if (States_ == CommonFields.DefaultInts)
				{
					States_ = CommonFields.TempInts;
					States_.AddEntriesFrom(p1, _repeated_States_codec);
					if (States_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						States_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					States_.AddEntriesFrom(p1, _repeated_States_codec);
				}
				break;
			case 32u:
				Priority = p1.ReadInt32();
				break;
			case 40u:
				Category = p1.ReadInt32();
				break;
			case 48u:
				ElapseTurn = p1.ReadInt32();
				break;
			case 56u:
				SizeX = p1.ReadInt32();
				break;
			case 64u:
				SizeY = p1.ReadInt32();
				break;
			case 72u:
				GenerateAnchorType = p1.ReadInt32();
				break;
			case 80u:
				CharacterID = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (ValidGridTypes_ == CommonFields.DefaultInts)
				{
					ValidGridTypes_ = CommonFields.TempInts;
					ValidGridTypes_.AddEntriesFrom(p1, _repeated_ValidGridTypes_codec);
					if (ValidGridTypes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ValidGridTypes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ValidGridTypes_.AddEntriesFrom(p1, _repeated_ValidGridTypes_codec);
				}
				break;
			case 96u:
				CanNotOverrite = p1.ReadInt32();
				break;
			case 104u:
				CanNotGrowAtTheFootOfChar = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (DeadEffect_ == CommonFields.DefaultInts)
				{
					DeadEffect_ = CommonFields.TempInts;
					DeadEffect_.AddEntriesFrom(p1, _repeated_DeadEffect_codec);
					if (DeadEffect_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DeadEffect_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DeadEffect_.AddEntriesFrom(p1, _repeated_DeadEffect_codec);
				}
				break;
			case 120u:
				InVisible = p1.ReadBool();
				break;
			case 128u:
				CanDeleteByBufCamp = p1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (SouShenSpellEffects_ == CommonFields.DefaultInts)
				{
					SouShenSpellEffects_ = CommonFields.TempInts;
					SouShenSpellEffects_.AddEntriesFrom(p1, _repeated_SouShenSpellEffects_codec);
					if (SouShenSpellEffects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SouShenSpellEffects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SouShenSpellEffects_.AddEntriesFrom(p1, _repeated_SouShenSpellEffects_codec);
				}
				break;
			case 144u:
				CanRotate = p1.ReadBool();
				break;
			case 152u:
				DisableOtherSkillStageBufs = p1.ReadBool();
				break;
			case 162u:
				NameDescStrKey = string.Intern(p1.ReadString());
				break;
			case 170u:
				BuffDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
