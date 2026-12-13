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

	private static readonly FieldCodec<HomeCookingSeasoningType> _repeated_NeedSeasoningSequqnce_codec = FieldCodec.ForEnum(58u, (HomeCookingSeasoningType result) => (int)result, (int result) => (HomeCookingSeasoningType)result);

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

	private static readonly FieldCodec<HomeCookingSeasoningType> _repeated_AppearSeasonings_codec = FieldCodec.ForEnum(122u, (HomeCookingSeasoningType result) => (int)result, (int result) => (HomeCookingSeasoningType)result);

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

	public string DishName => ConfigDataUtils._0024MGb(DishNameStrKey);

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

	public string SecretDishDescription => ConfigDataUtils._0024MGb(SecretDishDescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFoodInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFoodInfo(ConfigDataFoodInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Materials_ = _1.Materials_.Clone();
		FoodQuality_ = _1.FoodQuality_.Clone();
		KnackCount_ = _1.KnackCount_;
		DeliciousFoodId_ = _1.DeliciousFoodId_;
		NeedSeasoningSequqnce_ = _1.NeedSeasoningSequqnce_.Clone();
		NormalEnergyVal_ = _1.NormalEnergyVal_;
		SignalGameMaxKnack_ = _1.SignalGameMaxKnack_;
		MaxKnack_ = _1.MaxKnack_;
		SolidFoodId_ = _1.SolidFoodId_;
		Favorability_ = _1.Favorability_;
		TargetKnackCount_ = _1.TargetKnackCount_;
		JammingIngredients_ = _1.JammingIngredients_.Clone();
		AppearSeasonings_ = _1.AppearSeasonings_.Clone();
		DishNameStrKey_ = _1.DishNameStrKey_;
		SecretDishDescriptionStrKey_ = _1.SecretDishDescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFoodInfo Clone()
	{
		return new ConfigDataFoodInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFoodInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFoodInfo _1)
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
		if (!Materials_.Equals(_1.Materials_))
		{
			return false;
		}
		if (!FoodQuality_.Equals(_1.FoodQuality_))
		{
			return false;
		}
		if (KnackCount != _1.KnackCount)
		{
			return false;
		}
		if (DeliciousFoodId != _1.DeliciousFoodId)
		{
			return false;
		}
		if (!NeedSeasoningSequqnce_.Equals(_1.NeedSeasoningSequqnce_))
		{
			return false;
		}
		if (NormalEnergyVal != _1.NormalEnergyVal)
		{
			return false;
		}
		if (SignalGameMaxKnack != _1.SignalGameMaxKnack)
		{
			return false;
		}
		if (MaxKnack != _1.MaxKnack)
		{
			return false;
		}
		if (SolidFoodId != _1.SolidFoodId)
		{
			return false;
		}
		if (Favorability != _1.Favorability)
		{
			return false;
		}
		if (TargetKnackCount != _1.TargetKnackCount)
		{
			return false;
		}
		if (!JammingIngredients_.Equals(_1.JammingIngredients_))
		{
			return false;
		}
		if (!AppearSeasonings_.Equals(_1.AppearSeasonings_))
		{
			return false;
		}
		if (DishNameStrKey != _1.DishNameStrKey)
		{
			return false;
		}
		if (SecretDishDescriptionStrKey != _1.SecretDishDescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		Materials_.WriteTo(_1, _repeated_Materials_codec);
		FoodQuality_.WriteTo(_1, _repeated_FoodQuality_codec);
		if (KnackCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(KnackCount);
		}
		if (DeliciousFoodId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DeliciousFoodId);
		}
		NeedSeasoningSequqnce_.WriteTo(_1, _repeated_NeedSeasoningSequqnce_codec);
		if (NormalEnergyVal != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(NormalEnergyVal);
		}
		if (SignalGameMaxKnack != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SignalGameMaxKnack);
		}
		if (MaxKnack != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(MaxKnack);
		}
		if (SolidFoodId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(SolidFoodId);
		}
		if (Favorability != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(Favorability);
		}
		if (TargetKnackCount != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(TargetKnackCount);
		}
		JammingIngredients_.WriteTo(_1, _repeated_JammingIngredients_codec);
		AppearSeasonings_.WriteTo(_1, _repeated_AppearSeasonings_codec);
		if (DishNameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(DishNameStrKey);
		}
		if (SecretDishDescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(SecretDishDescriptionStrKey);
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
	public void MergeFrom(ConfigDataFoodInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(_1.Materials_);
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
			Materials_.Add(_1.Materials_);
		}
		if (FoodQuality_ == CommonFields.DefaultCount2EnergyVals)
		{
			FoodQuality_ = CommonFields.TempCount2EnergyVals;
			FoodQuality_.Add(_1.FoodQuality_);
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
			FoodQuality_.Add(_1.FoodQuality_);
		}
		if (_1.KnackCount != 0)
		{
			KnackCount = _1.KnackCount;
		}
		if (_1.DeliciousFoodId != 0)
		{
			DeliciousFoodId = _1.DeliciousFoodId;
		}
		if (NeedSeasoningSequqnce_ == CommonFields.DefaultHomeCookingSeasoningTypes)
		{
			NeedSeasoningSequqnce_ = CommonFields.TempHomeCookingSeasoningTypes;
			NeedSeasoningSequqnce_.Add(_1.NeedSeasoningSequqnce_);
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
			NeedSeasoningSequqnce_.Add(_1.NeedSeasoningSequqnce_);
		}
		if (_1.NormalEnergyVal != 0)
		{
			NormalEnergyVal = _1.NormalEnergyVal;
		}
		if (_1.SignalGameMaxKnack != 0)
		{
			SignalGameMaxKnack = _1.SignalGameMaxKnack;
		}
		if (_1.MaxKnack != 0)
		{
			MaxKnack = _1.MaxKnack;
		}
		if (_1.SolidFoodId != 0)
		{
			SolidFoodId = _1.SolidFoodId;
		}
		if (_1.Favorability != 0)
		{
			Favorability = _1.Favorability;
		}
		if (_1.TargetKnackCount != 0)
		{
			TargetKnackCount = _1.TargetKnackCount;
		}
		if (JammingIngredients_ == CommonFields.DefaultInts)
		{
			JammingIngredients_ = CommonFields.TempInts;
			JammingIngredients_.Add(_1.JammingIngredients_);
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
			JammingIngredients_.Add(_1.JammingIngredients_);
		}
		if (AppearSeasonings_ == CommonFields.DefaultHomeCookingSeasoningTypes)
		{
			AppearSeasonings_ = CommonFields.TempHomeCookingSeasoningTypes;
			AppearSeasonings_.Add(_1.AppearSeasonings_);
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
			AppearSeasonings_.Add(_1.AppearSeasonings_);
		}
		if (_1.DishNameStrKey.Length != 0)
		{
			DishNameStrKey = _1.DishNameStrKey;
		}
		if (_1.SecretDishDescriptionStrKey.Length != 0)
		{
			SecretDishDescriptionStrKey = _1.SecretDishDescriptionStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 26u:
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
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
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
				}
				break;
			case 34u:
				if (FoodQuality_ == CommonFields.DefaultCount2EnergyVals)
				{
					FoodQuality_ = CommonFields.TempCount2EnergyVals;
					FoodQuality_.AddEntriesFrom(_1, _repeated_FoodQuality_codec);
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
					FoodQuality_.AddEntriesFrom(_1, _repeated_FoodQuality_codec);
				}
				break;
			case 40u:
				KnackCount = _1.ReadInt32();
				break;
			case 48u:
				DeliciousFoodId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (NeedSeasoningSequqnce_ == CommonFields.DefaultHomeCookingSeasoningTypes)
				{
					NeedSeasoningSequqnce_ = CommonFields.TempHomeCookingSeasoningTypes;
					NeedSeasoningSequqnce_.AddEntriesFrom(_1, _repeated_NeedSeasoningSequqnce_codec);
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
					NeedSeasoningSequqnce_.AddEntriesFrom(_1, _repeated_NeedSeasoningSequqnce_codec);
				}
				break;
			case 64u:
				NormalEnergyVal = _1.ReadInt32();
				break;
			case 72u:
				SignalGameMaxKnack = _1.ReadInt32();
				break;
			case 80u:
				MaxKnack = _1.ReadInt32();
				break;
			case 88u:
				SolidFoodId = _1.ReadInt32();
				break;
			case 96u:
				Favorability = _1.ReadInt32();
				break;
			case 104u:
				TargetKnackCount = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (JammingIngredients_ == CommonFields.DefaultInts)
				{
					JammingIngredients_ = CommonFields.TempInts;
					JammingIngredients_.AddEntriesFrom(_1, _repeated_JammingIngredients_codec);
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
					JammingIngredients_.AddEntriesFrom(_1, _repeated_JammingIngredients_codec);
				}
				break;
			case 120u:
			case 122u:
				if (AppearSeasonings_ == CommonFields.DefaultHomeCookingSeasoningTypes)
				{
					AppearSeasonings_ = CommonFields.TempHomeCookingSeasoningTypes;
					AppearSeasonings_.AddEntriesFrom(_1, _repeated_AppearSeasonings_codec);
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
					AppearSeasonings_.AddEntriesFrom(_1, _repeated_AppearSeasonings_codec);
				}
				break;
			case 130u:
				DishNameStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				SecretDishDescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
