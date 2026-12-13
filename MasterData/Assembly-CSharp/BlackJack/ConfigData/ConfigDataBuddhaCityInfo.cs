using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaCityInfo : IMessage<ConfigDataBuddhaCityInfo>, IMessage, IEquatable<ConfigDataBuddhaCityInfo>, IDeepCloneable<ConfigDataBuddhaCityInfo>
{
	public List<ConfigDataBuddhaLevelGroupInfo> DailyGroups = new List<ConfigDataBuddhaLevelGroupInfo>();

	public List<ConfigDataBuddhaLevelGroupInfo> ChallengeGroups = new List<ConfigDataBuddhaLevelGroupInfo>();

	private static readonly MessageParser<ConfigDataBuddhaCityInfo> _parser = new MessageParser<ConfigDataBuddhaCityInfo>(() => new ConfigDataBuddhaCityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CutInVideoIDFieldNumber = 3;

	private int CutInVideoID_;

	public const int TypeFieldNumber = 4;

	private BuddhaType Type_;

	public const int HardScoreFieldNumber = 5;

	private int HardScore_;

	public const int BuddhaTaskListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BuddhaTaskList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> BuddhaTaskList_ = CommonFields.DefaultInts;

	public const int StoreIDFieldNumber = 7;

	private int StoreID_;

	public const int BuddhaSupportPointItemFieldNumber = 8;

	private int BuddhaSupportPointItem_;

	public const int EquipSeparatorTypeFieldNumber = 9;

	private EquipSeparatorType EquipSeparatorType_;

	public const int AffixEffectGroupFieldNumber = 10;

	private int AffixEffectGroup_;

	public const int PrefabPathFieldNumber = 11;

	private string PrefabPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaCityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaCityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuddhaType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HardScore
	{
		get
		{
			return HardScore_;
		}
		set
		{
			HardScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BuddhaTaskList => BuddhaTaskList_;

	[DebuggerNonUserCode]
	public int StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuddhaSupportPointItem
	{
		get
		{
			return BuddhaSupportPointItem_;
		}
		set
		{
			BuddhaSupportPointItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType EquipSeparatorType
	{
		get
		{
			return EquipSeparatorType_;
		}
		set
		{
			EquipSeparatorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AffixEffectGroup
	{
		get
		{
			return AffixEffectGroup_;
		}
		set
		{
			AffixEffectGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PrefabPath
	{
		get
		{
			return PrefabPath_;
		}
		set
		{
			PrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaCityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaCityInfo(ConfigDataBuddhaCityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CutInVideoID_ = _1.CutInVideoID_;
		Type_ = _1.Type_;
		HardScore_ = _1.HardScore_;
		BuddhaTaskList_ = _1.BuddhaTaskList_.Clone();
		StoreID_ = _1.StoreID_;
		BuddhaSupportPointItem_ = _1.BuddhaSupportPointItem_;
		EquipSeparatorType_ = _1.EquipSeparatorType_;
		AffixEffectGroup_ = _1.AffixEffectGroup_;
		PrefabPath_ = _1.PrefabPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaCityInfo Clone()
	{
		return new ConfigDataBuddhaCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBuddhaCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaCityInfo _1)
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
		if (CutInVideoID != _1.CutInVideoID)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (HardScore != _1.HardScore)
		{
			return false;
		}
		if (!BuddhaTaskList_.Equals(_1.BuddhaTaskList_))
		{
			return false;
		}
		if (StoreID != _1.StoreID)
		{
			return false;
		}
		if (BuddhaSupportPointItem != _1.BuddhaSupportPointItem)
		{
			return false;
		}
		if (EquipSeparatorType != _1.EquipSeparatorType)
		{
			return false;
		}
		if (AffixEffectGroup != _1.AffixEffectGroup)
		{
			return false;
		}
		if (PrefabPath != _1.PrefabPath)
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
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (Type != BuddhaType.BuddhaType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (HardScore != 0)
		{
			num ^= HardScore.GetHashCode();
		}
		num ^= BuddhaTaskList_.GetHashCode();
		if (StoreID != 0)
		{
			num ^= StoreID.GetHashCode();
		}
		if (BuddhaSupportPointItem != 0)
		{
			num ^= BuddhaSupportPointItem.GetHashCode();
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= EquipSeparatorType.GetHashCode();
		}
		if (AffixEffectGroup != 0)
		{
			num ^= AffixEffectGroup.GetHashCode();
		}
		if (PrefabPath.Length != 0)
		{
			num ^= PrefabPath.GetHashCode();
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
		if (CutInVideoID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CutInVideoID);
		}
		if (Type != BuddhaType.BuddhaType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Type);
		}
		if (HardScore != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HardScore);
		}
		BuddhaTaskList_.WriteTo(_1, _repeated_BuddhaTaskList_codec);
		if (StoreID != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StoreID);
		}
		if (BuddhaSupportPointItem != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BuddhaSupportPointItem);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)EquipSeparatorType);
		}
		if (AffixEffectGroup != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(AffixEffectGroup);
		}
		if (PrefabPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(PrefabPath);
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
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (Type != BuddhaType.BuddhaType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (HardScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardScore);
		}
		num += BuddhaTaskList_.CalculateSize(_repeated_BuddhaTaskList_codec);
		if (StoreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreID);
		}
		if (BuddhaSupportPointItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuddhaSupportPointItem);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EquipSeparatorType);
		}
		if (AffixEffectGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffixEffectGroup);
		}
		if (PrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaCityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CutInVideoID != 0)
		{
			CutInVideoID = _1.CutInVideoID;
		}
		if (_1.Type != BuddhaType.BuddhaType_Unknow)
		{
			Type = _1.Type;
		}
		if (_1.HardScore != 0)
		{
			HardScore = _1.HardScore;
		}
		if (BuddhaTaskList_ == CommonFields.DefaultInts)
		{
			BuddhaTaskList_ = CommonFields.TempInts;
			BuddhaTaskList_.Add(_1.BuddhaTaskList_);
			if (BuddhaTaskList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BuddhaTaskList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BuddhaTaskList_.Add(_1.BuddhaTaskList_);
		}
		if (_1.StoreID != 0)
		{
			StoreID = _1.StoreID;
		}
		if (_1.BuddhaSupportPointItem != 0)
		{
			BuddhaSupportPointItem = _1.BuddhaSupportPointItem;
		}
		if (_1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorType = _1.EquipSeparatorType;
		}
		if (_1.AffixEffectGroup != 0)
		{
			AffixEffectGroup = _1.AffixEffectGroup;
		}
		if (_1.PrefabPath.Length != 0)
		{
			PrefabPath = _1.PrefabPath;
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
			case 24u:
				CutInVideoID = _1.ReadInt32();
				break;
			case 32u:
				Type_ = (BuddhaType)_1.ReadEnum();
				break;
			case 40u:
				HardScore = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (BuddhaTaskList_ == CommonFields.DefaultInts)
				{
					BuddhaTaskList_ = CommonFields.TempInts;
					BuddhaTaskList_.AddEntriesFrom(_1, _repeated_BuddhaTaskList_codec);
					if (BuddhaTaskList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BuddhaTaskList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BuddhaTaskList_.AddEntriesFrom(_1, _repeated_BuddhaTaskList_codec);
				}
				break;
			case 56u:
				StoreID = _1.ReadInt32();
				break;
			case 64u:
				BuddhaSupportPointItem = _1.ReadInt32();
				break;
			case 72u:
				EquipSeparatorType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 80u:
				AffixEffectGroup = _1.ReadInt32();
				break;
			case 90u:
				PrefabPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
