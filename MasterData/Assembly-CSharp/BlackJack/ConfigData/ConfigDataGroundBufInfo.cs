using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGroundBufInfo : IMessage<ConfigDataGroundBufInfo>, IMessage, IEquatable<ConfigDataGroundBufInfo>, IDeepCloneable<ConfigDataGroundBufInfo>
{
	private static readonly MessageParser<ConfigDataGroundBufInfo> _parser = new MessageParser<ConfigDataGroundBufInfo>(() => new ConfigDataGroundBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TriggerFuncTpFieldNumber = 3;

	private TriggerFuncType TriggerFuncTp_;

	public const int ValidCampFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ValidCamp_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ValidCamp_ = CommonFields.DefaultInts;

	public const int ValidSignFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ValidSign_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ValidSign_ = CommonFields.DefaultInts;

	public const int ValidTargetFieldNumber = 6;

	private int ValidTarget_;

	public const int PriorityFieldNumber = 7;

	private int Priority_;

	public const int CategoryFieldNumber = 8;

	private int Category_;

	public const int ElapseTurnFieldNumber = 9;

	private int ElapseTurn_;

	public const int CharacterIDFieldNumber = 10;

	private int CharacterID_;

	public const int SizeXFieldNumber = 11;

	private int SizeX_;

	public const int SizeYFieldNumber = 12;

	private int SizeY_;

	public const int ValidGridTypesFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_ValidGridTypes_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> ValidGridTypes_ = CommonFields.DefaultInts;

	public const int BuffListFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_BuffList_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> BuffList_ = CommonFields.DefaultInts;

	public const int AIMoveWeightFieldNumber = 15;

	private int AIMoveWeight_;

	public const int CanDeleteByBufCampFieldNumber = 16;

	private int CanDeleteByBufCamp_;

	public const int CategoriesFieldNumber = 17;

	private static readonly FieldCodec<GroundBufCategory> _repeated_Categories_codec = FieldCodec.ForEnum(138u, (GroundBufCategory p1) => (int)p1, (int p1) => (GroundBufCategory)p1);

	private RepeatedField<GroundBufCategory> Categories_ = CommonFields.DefaultGroundBufCategorys;

	public const int NameDescStrKeyFieldNumber = 18;

	private string NameDescStrKey_ = "";

	public const int BuffDescStrKeyFieldNumber = 19;

	private string BuffDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGroundBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGroundBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TriggerFuncType TriggerFuncTp
	{
		get
		{
			return TriggerFuncTp_;
		}
		set
		{
			TriggerFuncTp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ValidCamp => ValidCamp_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ValidSign => ValidSign_;

	[DebuggerNonUserCode]
	public int ValidTarget
	{
		get
		{
			return ValidTarget_;
		}
		set
		{
			ValidTarget_ = value;
		}
	}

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
	public RepeatedField<int> ValidGridTypes => ValidGridTypes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BuffList => BuffList_;

	[DebuggerNonUserCode]
	public int AIMoveWeight
	{
		get
		{
			return AIMoveWeight_;
		}
		set
		{
			AIMoveWeight_ = value;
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
	public RepeatedField<GroundBufCategory> Categories => Categories_;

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
	public ConfigDataGroundBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGroundBufInfo(ConfigDataGroundBufInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TriggerFuncTp_ = p1.TriggerFuncTp_;
		ValidCamp_ = p1.ValidCamp_.Clone();
		ValidSign_ = p1.ValidSign_.Clone();
		ValidTarget_ = p1.ValidTarget_;
		Priority_ = p1.Priority_;
		Category_ = p1.Category_;
		ElapseTurn_ = p1.ElapseTurn_;
		CharacterID_ = p1.CharacterID_;
		SizeX_ = p1.SizeX_;
		SizeY_ = p1.SizeY_;
		ValidGridTypes_ = p1.ValidGridTypes_.Clone();
		BuffList_ = p1.BuffList_.Clone();
		AIMoveWeight_ = p1.AIMoveWeight_;
		CanDeleteByBufCamp_ = p1.CanDeleteByBufCamp_;
		Categories_ = p1.Categories_.Clone();
		NameDescStrKey_ = p1.NameDescStrKey_;
		BuffDescStrKey_ = p1.BuffDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGroundBufInfo Clone()
	{
		return new ConfigDataGroundBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGroundBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGroundBufInfo p1)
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
		if (TriggerFuncTp != p1.TriggerFuncTp)
		{
			return false;
		}
		if (!ValidCamp_.Equals(p1.ValidCamp_))
		{
			return false;
		}
		if (!ValidSign_.Equals(p1.ValidSign_))
		{
			return false;
		}
		if (ValidTarget != p1.ValidTarget)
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
		if (CharacterID != p1.CharacterID)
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
		if (!ValidGridTypes_.Equals(p1.ValidGridTypes_))
		{
			return false;
		}
		if (!BuffList_.Equals(p1.BuffList_))
		{
			return false;
		}
		if (AIMoveWeight != p1.AIMoveWeight)
		{
			return false;
		}
		if (CanDeleteByBufCamp != p1.CanDeleteByBufCamp)
		{
			return false;
		}
		if (!Categories_.Equals(p1.Categories_))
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
		if (TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			num ^= TriggerFuncTp.GetHashCode();
		}
		num ^= ValidCamp_.GetHashCode();
		num ^= ValidSign_.GetHashCode();
		if (ValidTarget != 0)
		{
			num ^= ValidTarget.GetHashCode();
		}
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
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		if (SizeX != 0)
		{
			num ^= SizeX.GetHashCode();
		}
		if (SizeY != 0)
		{
			num ^= SizeY.GetHashCode();
		}
		num ^= ValidGridTypes_.GetHashCode();
		num ^= BuffList_.GetHashCode();
		if (AIMoveWeight != 0)
		{
			num ^= AIMoveWeight.GetHashCode();
		}
		if (CanDeleteByBufCamp != 0)
		{
			num ^= CanDeleteByBufCamp.GetHashCode();
		}
		num ^= Categories_.GetHashCode();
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
		if (TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)TriggerFuncTp);
		}
		ValidCamp_.WriteTo(p1, _repeated_ValidCamp_codec);
		ValidSign_.WriteTo(p1, _repeated_ValidSign_codec);
		if (ValidTarget != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ValidTarget);
		}
		if (Priority != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Priority);
		}
		if (Category != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Category);
		}
		if (ElapseTurn != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ElapseTurn);
		}
		if (CharacterID != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CharacterID);
		}
		if (SizeX != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SizeX);
		}
		if (SizeY != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SizeY);
		}
		ValidGridTypes_.WriteTo(p1, _repeated_ValidGridTypes_codec);
		BuffList_.WriteTo(p1, _repeated_BuffList_codec);
		if (AIMoveWeight != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(AIMoveWeight);
		}
		if (CanDeleteByBufCamp != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CanDeleteByBufCamp);
		}
		Categories_.WriteTo(p1, _repeated_Categories_codec);
		if (NameDescStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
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
		if (TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerFuncTp);
		}
		num += ValidCamp_.CalculateSize(_repeated_ValidCamp_codec);
		num += ValidSign_.CalculateSize(_repeated_ValidSign_codec);
		if (ValidTarget != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ValidTarget);
		}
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
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		if (SizeX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeX);
		}
		if (SizeY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeY);
		}
		num += ValidGridTypes_.CalculateSize(_repeated_ValidGridTypes_codec);
		num += BuffList_.CalculateSize(_repeated_BuffList_codec);
		if (AIMoveWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AIMoveWeight);
		}
		if (CanDeleteByBufCamp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CanDeleteByBufCamp);
		}
		num += Categories_.CalculateSize(_repeated_Categories_codec);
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
	public void MergeFrom(ConfigDataGroundBufInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			TriggerFuncTp = p1.TriggerFuncTp;
		}
		if (ValidCamp_ == CommonFields.DefaultInts)
		{
			ValidCamp_ = CommonFields.TempInts;
			ValidCamp_.Add(p1.ValidCamp_);
			if (ValidCamp_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ValidCamp_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ValidCamp_.Add(p1.ValidCamp_);
		}
		if (ValidSign_ == CommonFields.DefaultInts)
		{
			ValidSign_ = CommonFields.TempInts;
			ValidSign_.Add(p1.ValidSign_);
			if (ValidSign_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ValidSign_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ValidSign_.Add(p1.ValidSign_);
		}
		if (p1.ValidTarget != 0)
		{
			ValidTarget = p1.ValidTarget;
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
		if (p1.CharacterID != 0)
		{
			CharacterID = p1.CharacterID;
		}
		if (p1.SizeX != 0)
		{
			SizeX = p1.SizeX;
		}
		if (p1.SizeY != 0)
		{
			SizeY = p1.SizeY;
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
		if (BuffList_ == CommonFields.DefaultInts)
		{
			BuffList_ = CommonFields.TempInts;
			BuffList_.Add(p1.BuffList_);
			if (BuffList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BuffList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BuffList_.Add(p1.BuffList_);
		}
		if (p1.AIMoveWeight != 0)
		{
			AIMoveWeight = p1.AIMoveWeight;
		}
		if (p1.CanDeleteByBufCamp != 0)
		{
			CanDeleteByBufCamp = p1.CanDeleteByBufCamp;
		}
		if (Categories_ == CommonFields.DefaultGroundBufCategorys)
		{
			Categories_ = CommonFields.TempGroundBufCategorys;
			Categories_.Add(p1.Categories_);
			if (Categories_.Count != 0)
			{
				CommonFields.TempGroundBufCategorys = new RepeatedField<GroundBufCategory>();
			}
			else
			{
				Categories_ = CommonFields.DefaultGroundBufCategorys;
			}
		}
		else
		{
			Categories_.Add(p1.Categories_);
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
				TriggerFuncTp_ = (TriggerFuncType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ValidCamp_ == CommonFields.DefaultInts)
				{
					ValidCamp_ = CommonFields.TempInts;
					ValidCamp_.AddEntriesFrom(p1, _repeated_ValidCamp_codec);
					if (ValidCamp_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ValidCamp_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ValidCamp_.AddEntriesFrom(p1, _repeated_ValidCamp_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ValidSign_ == CommonFields.DefaultInts)
				{
					ValidSign_ = CommonFields.TempInts;
					ValidSign_.AddEntriesFrom(p1, _repeated_ValidSign_codec);
					if (ValidSign_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ValidSign_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ValidSign_.AddEntriesFrom(p1, _repeated_ValidSign_codec);
				}
				break;
			case 48u:
				ValidTarget = p1.ReadInt32();
				break;
			case 56u:
				Priority = p1.ReadInt32();
				break;
			case 64u:
				Category = p1.ReadInt32();
				break;
			case 72u:
				ElapseTurn = p1.ReadInt32();
				break;
			case 80u:
				CharacterID = p1.ReadInt32();
				break;
			case 88u:
				SizeX = p1.ReadInt32();
				break;
			case 96u:
				SizeY = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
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
			case 112u:
			case 114u:
				if (BuffList_ == CommonFields.DefaultInts)
				{
					BuffList_ = CommonFields.TempInts;
					BuffList_.AddEntriesFrom(p1, _repeated_BuffList_codec);
					if (BuffList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BuffList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BuffList_.AddEntriesFrom(p1, _repeated_BuffList_codec);
				}
				break;
			case 120u:
				AIMoveWeight = p1.ReadInt32();
				break;
			case 128u:
				CanDeleteByBufCamp = p1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (Categories_ == CommonFields.DefaultGroundBufCategorys)
				{
					Categories_ = CommonFields.TempGroundBufCategorys;
					Categories_.AddEntriesFrom(p1, _repeated_Categories_codec);
					if (Categories_.Count != 0)
					{
						CommonFields.TempGroundBufCategorys = new RepeatedField<GroundBufCategory>();
					}
					else
					{
						Categories_ = CommonFields.DefaultGroundBufCategorys;
					}
				}
				else
				{
					Categories_.AddEntriesFrom(p1, _repeated_Categories_codec);
				}
				break;
			case 146u:
				NameDescStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				BuffDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
