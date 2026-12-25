using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFoodInfo : IMessage<ConfigDataFoodInfo>, IMessage, IEquatable<ConfigDataFoodInfo>, IDeepCloneable<ConfigDataFoodInfo>
{
	public int BaseFoodId;

	private static readonly MessageParser<ConfigDataFoodInfo> _parser = new MessageParser<ConfigDataFoodInfo>(() => new ConfigDataFoodInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaterialsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Materials_ = CommonFields.DefaultItemInfos;

	public const int FoodQualityFieldNumber = 4;

	private static readonly FieldCodec<Count2EnergyVal> _repeated_FoodQuality_codec = FieldCodec.ForMessage(34u, Count2EnergyVal.Parser);

	private RepeatedField<Count2EnergyVal> FoodQuality_ = CommonFields.DefaultCount2EnergyVals;

	public const int KnackCountFieldNumber = 5;

	private int KnackCount_;

	public const int DeliciousFoodIdFieldNumber = 6;

	private int DeliciousFoodId_;

	public const int NeedSeasoningSequqnceFieldNumber = 7;

	private static readonly FieldCodec<HomeCookingSeasoningType> _repeated_NeedSeasoningSequqnce_codec = FieldCodec.ForEnum(58u, (HomeCookingSeasoningType p1) => (int)p1, (int p1) => (HomeCookingSeasoningType)p1);

	private RepeatedField<HomeCookingSeasoningType> NeedSeasoningSequqnce_ = CommonFields.DefaultHomeCookingSeasoningTypes;

	public const int NormalEnergyValFieldNumber = 8;

	private int NormalEnergyVal_;

	public const int SignalGameMaxKnackFieldNumber = 9;

	private int SignalGameMaxKnack_;

	public const int MaxKnackFieldNumber = 10;

	private int MaxKnack_;

	public const int SolidFoodIdFieldNumber = 11;

	private int SolidFoodId_;

	public const int FavorabilityFieldNumber = 12;

	private int Favorability_;

	public const int TargetKnackCountFieldNumber = 13;

	private int TargetKnackCount_;

	public const int JammingIngredientsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_JammingIngredients_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> JammingIngredients_ = CommonFields.DefaultInts;

	public const int AppearSeasoningsFieldNumber = 15;

	private static readonly FieldCodec<HomeCookingSeasoningType> _repeated_AppearSeasonings_codec = FieldCodec.ForEnum(122u, (HomeCookingSeasoningType p1) => (int)p1, (int p1) => (HomeCookingSeasoningType)p1);

	private RepeatedField<HomeCookingSeasoningType> AppearSeasonings_ = CommonFields.DefaultHomeCookingSeasoningTypes;

	public const int DishNameStrKeyFieldNumber = 16;

	private string DishNameStrKey_ = "";

	public const int SecretDishDescriptionStrKeyFieldNumber = 17;

	private string SecretDishDescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFoodInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFoodInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public RepeatedField<Count2EnergyVal> FoodQuality => FoodQuality_;

	[DebuggerNonUserCode]
	public int KnackCount
	{
		get
		{
			return KnackCount_;
		}
		set
		{
			KnackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeliciousFoodId
	{
		get
		{
			return DeliciousFoodId_;
		}
		set
		{
			DeliciousFoodId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<HomeCookingSeasoningType> NeedSeasoningSequqnce => NeedSeasoningSequqnce_;

	[DebuggerNonUserCode]
	public int NormalEnergyVal
	{
		get
		{
			return NormalEnergyVal_;
		}
		set
		{
			NormalEnergyVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignalGameMaxKnack
	{
		get
		{
			return SignalGameMaxKnack_;
		}
		set
		{
			SignalGameMaxKnack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxKnack
	{
		get
		{
			return MaxKnack_;
		}
		set
		{
			MaxKnack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SolidFoodId
	{
		get
		{
			return SolidFoodId_;
		}
		set
		{
			SolidFoodId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Favorability
	{
		get
		{
			return Favorability_;
		}
		set
		{
			Favorability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetKnackCount
	{
		get
		{
			return TargetKnackCount_;
		}
		set
		{
			TargetKnackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JammingIngredients => JammingIngredients_;

	[DebuggerNonUserCode]
	public RepeatedField<HomeCookingSeasoningType> AppearSeasonings => AppearSeasonings_;

	[DebuggerNonUserCode]
	public string DishNameStrKey
	{
		get
		{
			return DishNameStrKey_;
		}
		set
		{
			DishNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DishName => ConfigDataUtils._0024Shb(DishNameStrKey);

	[DebuggerNonUserCode]
	public string SecretDishDescriptionStrKey
	{
		get
		{
			return SecretDishDescriptionStrKey_;
		}
		set
		{
			SecretDishDescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SecretDishDescription => ConfigDataUtils._0024Shb(SecretDishDescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFoodInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFoodInfo(ConfigDataFoodInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Materials_ = p1.Materials_.Clone();
		FoodQuality_ = p1.FoodQuality_.Clone();
		KnackCount_ = p1.KnackCount_;
		DeliciousFoodId_ = p1.DeliciousFoodId_;
		NeedSeasoningSequqnce_ = p1.NeedSeasoningSequqnce_.Clone();
		NormalEnergyVal_ = p1.NormalEnergyVal_;
		SignalGameMaxKnack_ = p1.SignalGameMaxKnack_;
		MaxKnack_ = p1.MaxKnack_;
		SolidFoodId_ = p1.SolidFoodId_;
		Favorability_ = p1.Favorability_;
		TargetKnackCount_ = p1.TargetKnackCount_;
		JammingIngredients_ = p1.JammingIngredients_.Clone();
		AppearSeasonings_ = p1.AppearSeasonings_.Clone();
		DishNameStrKey_ = p1.DishNameStrKey_;
		SecretDishDescriptionStrKey_ = p1.SecretDishDescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFoodInfo Clone()
	{
		return new ConfigDataFoodInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFoodInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFoodInfo p1)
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
		if (!Materials_.Equals(p1.Materials_))
		{
			return false;
		}
		if (!FoodQuality_.Equals(p1.FoodQuality_))
		{
			return false;
		}
		if (KnackCount != p1.KnackCount)
		{
			return false;
		}
		if (DeliciousFoodId != p1.DeliciousFoodId)
		{
			return false;
		}
		if (!NeedSeasoningSequqnce_.Equals(p1.NeedSeasoningSequqnce_))
		{
			return false;
		}
		if (NormalEnergyVal != p1.NormalEnergyVal)
		{
			return false;
		}
		if (SignalGameMaxKnack != p1.SignalGameMaxKnack)
		{
			return false;
		}
		if (MaxKnack != p1.MaxKnack)
		{
			return false;
		}
		if (SolidFoodId != p1.SolidFoodId)
		{
			return false;
		}
		if (Favorability != p1.Favorability)
		{
			return false;
		}
		if (TargetKnackCount != p1.TargetKnackCount)
		{
			return false;
		}
		if (!JammingIngredients_.Equals(p1.JammingIngredients_))
		{
			return false;
		}
		if (!AppearSeasonings_.Equals(p1.AppearSeasonings_))
		{
			return false;
		}
		if (DishNameStrKey != p1.DishNameStrKey)
		{
			return false;
		}
		if (SecretDishDescriptionStrKey != p1.SecretDishDescriptionStrKey)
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
		num ^= Materials_.GetHashCode();
		num ^= FoodQuality_.GetHashCode();
		if (KnackCount != 0)
		{
			num ^= KnackCount.GetHashCode();
		}
		if (DeliciousFoodId != 0)
		{
			num ^= DeliciousFoodId.GetHashCode();
		}
		num ^= NeedSeasoningSequqnce_.GetHashCode();
		if (NormalEnergyVal != 0)
		{
			num ^= NormalEnergyVal.GetHashCode();
		}
		if (SignalGameMaxKnack != 0)
		{
			num ^= SignalGameMaxKnack.GetHashCode();
		}
		if (MaxKnack != 0)
		{
			num ^= MaxKnack.GetHashCode();
		}
		if (SolidFoodId != 0)
		{
			num ^= SolidFoodId.GetHashCode();
		}
		if (Favorability != 0)
		{
			num ^= Favorability.GetHashCode();
		}
		if (TargetKnackCount != 0)
		{
			num ^= TargetKnackCount.GetHashCode();
		}
		num ^= JammingIngredients_.GetHashCode();
		num ^= AppearSeasonings_.GetHashCode();
		if (DishNameStrKey.Length != 0)
		{
			num ^= DishNameStrKey.GetHashCode();
		}
		if (SecretDishDescriptionStrKey.Length != 0)
		{
			num ^= SecretDishDescriptionStrKey.GetHashCode();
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
		Materials_.WriteTo(p1, _repeated_Materials_codec);
		FoodQuality_.WriteTo(p1, _repeated_FoodQuality_codec);
		if (KnackCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(KnackCount);
		}
		if (DeliciousFoodId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DeliciousFoodId);
		}
		NeedSeasoningSequqnce_.WriteTo(p1, _repeated_NeedSeasoningSequqnce_codec);
		if (NormalEnergyVal != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(NormalEnergyVal);
		}
		if (SignalGameMaxKnack != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SignalGameMaxKnack);
		}
		if (MaxKnack != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(MaxKnack);
		}
		if (SolidFoodId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SolidFoodId);
		}
		if (Favorability != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(Favorability);
		}
		if (TargetKnackCount != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(TargetKnackCount);
		}
		JammingIngredients_.WriteTo(p1, _repeated_JammingIngredients_codec);
		AppearSeasonings_.WriteTo(p1, _repeated_AppearSeasonings_codec);
		if (DishNameStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(DishNameStrKey);
		}
		if (SecretDishDescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(SecretDishDescriptionStrKey);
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
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		num += FoodQuality_.CalculateSize(_repeated_FoodQuality_codec);
		if (KnackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KnackCount);
		}
		if (DeliciousFoodId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeliciousFoodId);
		}
		num += NeedSeasoningSequqnce_.CalculateSize(_repeated_NeedSeasoningSequqnce_codec);
		if (NormalEnergyVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalEnergyVal);
		}
		if (SignalGameMaxKnack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignalGameMaxKnack);
		}
		if (MaxKnack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxKnack);
		}
		if (SolidFoodId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SolidFoodId);
		}
		if (Favorability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Favorability);
		}
		if (TargetKnackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetKnackCount);
		}
		num += JammingIngredients_.CalculateSize(_repeated_JammingIngredients_codec);
		num += AppearSeasonings_.CalculateSize(_repeated_AppearSeasonings_codec);
		if (DishNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DishNameStrKey);
		}
		if (SecretDishDescriptionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SecretDishDescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFoodInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(p1.Materials_);
			if (Materials_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Materials_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Materials_.Add(p1.Materials_);
		}
		if (FoodQuality_ == CommonFields.DefaultCount2EnergyVals)
		{
			FoodQuality_ = CommonFields.TempCount2EnergyVals;
			FoodQuality_.Add(p1.FoodQuality_);
			if (FoodQuality_.Count != 0)
			{
				CommonFields.TempCount2EnergyVals = new RepeatedField<Count2EnergyVal>();
			}
			else
			{
				FoodQuality_ = CommonFields.DefaultCount2EnergyVals;
			}
		}
		else
		{
			FoodQuality_.Add(p1.FoodQuality_);
		}
		if (p1.KnackCount != 0)
		{
			KnackCount = p1.KnackCount;
		}
		if (p1.DeliciousFoodId != 0)
		{
			DeliciousFoodId = p1.DeliciousFoodId;
		}
		if (NeedSeasoningSequqnce_ == CommonFields.DefaultHomeCookingSeasoningTypes)
		{
			NeedSeasoningSequqnce_ = CommonFields.TempHomeCookingSeasoningTypes;
			NeedSeasoningSequqnce_.Add(p1.NeedSeasoningSequqnce_);
			if (NeedSeasoningSequqnce_.Count != 0)
			{
				CommonFields.TempHomeCookingSeasoningTypes = new RepeatedField<HomeCookingSeasoningType>();
			}
			else
			{
				NeedSeasoningSequqnce_ = CommonFields.DefaultHomeCookingSeasoningTypes;
			}
		}
		else
		{
			NeedSeasoningSequqnce_.Add(p1.NeedSeasoningSequqnce_);
		}
		if (p1.NormalEnergyVal != 0)
		{
			NormalEnergyVal = p1.NormalEnergyVal;
		}
		if (p1.SignalGameMaxKnack != 0)
		{
			SignalGameMaxKnack = p1.SignalGameMaxKnack;
		}
		if (p1.MaxKnack != 0)
		{
			MaxKnack = p1.MaxKnack;
		}
		if (p1.SolidFoodId != 0)
		{
			SolidFoodId = p1.SolidFoodId;
		}
		if (p1.Favorability != 0)
		{
			Favorability = p1.Favorability;
		}
		if (p1.TargetKnackCount != 0)
		{
			TargetKnackCount = p1.TargetKnackCount;
		}
		if (JammingIngredients_ == CommonFields.DefaultInts)
		{
			JammingIngredients_ = CommonFields.TempInts;
			JammingIngredients_.Add(p1.JammingIngredients_);
			if (JammingIngredients_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				JammingIngredients_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			JammingIngredients_.Add(p1.JammingIngredients_);
		}
		if (AppearSeasonings_ == CommonFields.DefaultHomeCookingSeasoningTypes)
		{
			AppearSeasonings_ = CommonFields.TempHomeCookingSeasoningTypes;
			AppearSeasonings_.Add(p1.AppearSeasonings_);
			if (AppearSeasonings_.Count != 0)
			{
				CommonFields.TempHomeCookingSeasoningTypes = new RepeatedField<HomeCookingSeasoningType>();
			}
			else
			{
				AppearSeasonings_ = CommonFields.DefaultHomeCookingSeasoningTypes;
			}
		}
		else
		{
			AppearSeasonings_.Add(p1.AppearSeasonings_);
		}
		if (p1.DishNameStrKey.Length != 0)
		{
			DishNameStrKey = p1.DishNameStrKey;
		}
		if (p1.SecretDishDescriptionStrKey.Length != 0)
		{
			SecretDishDescriptionStrKey = p1.SecretDishDescriptionStrKey;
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
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
					if (Materials_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Materials_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
				}
				break;
			case 34u:
				if (FoodQuality_ == CommonFields.DefaultCount2EnergyVals)
				{
					FoodQuality_ = CommonFields.TempCount2EnergyVals;
					FoodQuality_.AddEntriesFrom(p1, _repeated_FoodQuality_codec);
					if (FoodQuality_.Count != 0)
					{
						CommonFields.TempCount2EnergyVals = new RepeatedField<Count2EnergyVal>();
					}
					else
					{
						FoodQuality_ = CommonFields.DefaultCount2EnergyVals;
					}
				}
				else
				{
					FoodQuality_.AddEntriesFrom(p1, _repeated_FoodQuality_codec);
				}
				break;
			case 40u:
				KnackCount = p1.ReadInt32();
				break;
			case 48u:
				DeliciousFoodId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (NeedSeasoningSequqnce_ == CommonFields.DefaultHomeCookingSeasoningTypes)
				{
					NeedSeasoningSequqnce_ = CommonFields.TempHomeCookingSeasoningTypes;
					NeedSeasoningSequqnce_.AddEntriesFrom(p1, _repeated_NeedSeasoningSequqnce_codec);
					if (NeedSeasoningSequqnce_.Count != 0)
					{
						CommonFields.TempHomeCookingSeasoningTypes = new RepeatedField<HomeCookingSeasoningType>();
					}
					else
					{
						NeedSeasoningSequqnce_ = CommonFields.DefaultHomeCookingSeasoningTypes;
					}
				}
				else
				{
					NeedSeasoningSequqnce_.AddEntriesFrom(p1, _repeated_NeedSeasoningSequqnce_codec);
				}
				break;
			case 64u:
				NormalEnergyVal = p1.ReadInt32();
				break;
			case 72u:
				SignalGameMaxKnack = p1.ReadInt32();
				break;
			case 80u:
				MaxKnack = p1.ReadInt32();
				break;
			case 88u:
				SolidFoodId = p1.ReadInt32();
				break;
			case 96u:
				Favorability = p1.ReadInt32();
				break;
			case 104u:
				TargetKnackCount = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (JammingIngredients_ == CommonFields.DefaultInts)
				{
					JammingIngredients_ = CommonFields.TempInts;
					JammingIngredients_.AddEntriesFrom(p1, _repeated_JammingIngredients_codec);
					if (JammingIngredients_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						JammingIngredients_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					JammingIngredients_.AddEntriesFrom(p1, _repeated_JammingIngredients_codec);
				}
				break;
			case 120u:
			case 122u:
				if (AppearSeasonings_ == CommonFields.DefaultHomeCookingSeasoningTypes)
				{
					AppearSeasonings_ = CommonFields.TempHomeCookingSeasoningTypes;
					AppearSeasonings_.AddEntriesFrom(p1, _repeated_AppearSeasonings_codec);
					if (AppearSeasonings_.Count != 0)
					{
						CommonFields.TempHomeCookingSeasoningTypes = new RepeatedField<HomeCookingSeasoningType>();
					}
					else
					{
						AppearSeasonings_ = CommonFields.DefaultHomeCookingSeasoningTypes;
					}
				}
				else
				{
					AppearSeasonings_.AddEntriesFrom(p1, _repeated_AppearSeasonings_codec);
				}
				break;
			case 130u:
				DishNameStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				SecretDishDescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
