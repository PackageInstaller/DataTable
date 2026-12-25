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
	public ConfigDataBuddhaCityInfo(ConfigDataBuddhaCityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CutInVideoID_ = p1.CutInVideoID_;
		Type_ = p1.Type_;
		HardScore_ = p1.HardScore_;
		BuddhaTaskList_ = p1.BuddhaTaskList_.Clone();
		StoreID_ = p1.StoreID_;
		BuddhaSupportPointItem_ = p1.BuddhaSupportPointItem_;
		EquipSeparatorType_ = p1.EquipSeparatorType_;
		AffixEffectGroup_ = p1.AffixEffectGroup_;
		PrefabPath_ = p1.PrefabPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaCityInfo Clone()
	{
		return new ConfigDataBuddhaCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaCityInfo p1)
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
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (HardScore != p1.HardScore)
		{
			return false;
		}
		if (!BuddhaTaskList_.Equals(p1.BuddhaTaskList_))
		{
			return false;
		}
		if (StoreID != p1.StoreID)
		{
			return false;
		}
		if (BuddhaSupportPointItem != p1.BuddhaSupportPointItem)
		{
			return false;
		}
		if (EquipSeparatorType != p1.EquipSeparatorType)
		{
			return false;
		}
		if (AffixEffectGroup != p1.AffixEffectGroup)
		{
			return false;
		}
		if (PrefabPath != p1.PrefabPath)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CutInVideoID);
		}
		if (Type != BuddhaType.BuddhaType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Type);
		}
		if (HardScore != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HardScore);
		}
		BuddhaTaskList_.WriteTo(p1, _repeated_BuddhaTaskList_codec);
		if (StoreID != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(StoreID);
		}
		if (BuddhaSupportPointItem != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BuddhaSupportPointItem);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)EquipSeparatorType);
		}
		if (AffixEffectGroup != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(AffixEffectGroup);
		}
		if (PrefabPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(PrefabPath);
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
	public void MergeFrom(ConfigDataBuddhaCityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CutInVideoID != 0)
		{
			CutInVideoID = p1.CutInVideoID;
		}
		if (p1.Type != BuddhaType.BuddhaType_Unknow)
		{
			Type = p1.Type;
		}
		if (p1.HardScore != 0)
		{
			HardScore = p1.HardScore;
		}
		if (BuddhaTaskList_ == CommonFields.DefaultInts)
		{
			BuddhaTaskList_ = CommonFields.TempInts;
			BuddhaTaskList_.Add(p1.BuddhaTaskList_);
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
			BuddhaTaskList_.Add(p1.BuddhaTaskList_);
		}
		if (p1.StoreID != 0)
		{
			StoreID = p1.StoreID;
		}
		if (p1.BuddhaSupportPointItem != 0)
		{
			BuddhaSupportPointItem = p1.BuddhaSupportPointItem;
		}
		if (p1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorType = p1.EquipSeparatorType;
		}
		if (p1.AffixEffectGroup != 0)
		{
			AffixEffectGroup = p1.AffixEffectGroup;
		}
		if (p1.PrefabPath.Length != 0)
		{
			PrefabPath = p1.PrefabPath;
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
				CutInVideoID = p1.ReadInt32();
				break;
			case 32u:
				Type_ = (BuddhaType)p1.ReadEnum();
				break;
			case 40u:
				HardScore = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (BuddhaTaskList_ == CommonFields.DefaultInts)
				{
					BuddhaTaskList_ = CommonFields.TempInts;
					BuddhaTaskList_.AddEntriesFrom(p1, _repeated_BuddhaTaskList_codec);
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
					BuddhaTaskList_.AddEntriesFrom(p1, _repeated_BuddhaTaskList_codec);
				}
				break;
			case 56u:
				StoreID = p1.ReadInt32();
				break;
			case 64u:
				BuddhaSupportPointItem = p1.ReadInt32();
				break;
			case 72u:
				EquipSeparatorType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 80u:
				AffixEffectGroup = p1.ReadInt32();
				break;
			case 90u:
				PrefabPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
