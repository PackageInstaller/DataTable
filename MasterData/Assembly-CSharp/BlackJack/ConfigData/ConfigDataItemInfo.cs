using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataItemInfo : IMessage<ConfigDataItemInfo>, IMessage, IEquatable<ConfigDataItemInfo>, IDeepCloneable<ConfigDataItemInfo>
{
	private static readonly MessageParser<ConfigDataItemInfo> _parser = new MessageParser<ConfigDataItemInfo>(() => new ConfigDataItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int RarityFieldNumber = 4;

	private Rarity Rarity_;

	public const int ItemTypeFieldNumber = 5;

	private ItemType ItemType_;

	public const int DropGroupFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_DropGroup_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> DropGroup_ = CommonFields.DefaultInts;

	public const int StackableFieldNumber = 7;

	private bool Stackable_;

	public const int StackNumFieldNumber = 8;

	private int StackNum_;

	public const int DirectUseFieldNumber = 9;

	private bool DirectUse_;

	public const int UseConditionFieldNumber = 10;

	private static readonly FieldCodec<ConditionInfo> _repeated_UseCondition_codec = FieldCodec.ForMessage(82u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UseCondition_ = CommonFields.DefaultConditionInfos;

	public const int FunTypeFieldNumber = 11;

	private ItemFunType FunType_;

	public const int FunParamsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_FunParams_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> FunParams_ = CommonFields.DefaultInts;

	public const int HiddenFieldNumber = 13;

	private bool Hidden_;

	public const int GetPathListFieldNumber = 14;

	private static readonly FieldCodec<GetPathData> _repeated_GetPathList_codec = FieldCodec.ForMessage(114u, GetPathData.Parser);

	private RepeatedField<GetPathData> GetPathList_ = CommonFields.DefaultGetPathDatas;

	public const int ItemIconFieldNumber = 15;

	private string ItemIcon_ = "";

	public const int QATestFieldNumber = 16;

	private int QATest_;

	public const int BagMaxCountFieldNumber = 17;

	private int BagMaxCount_;

	public const int SpecialTagIconFieldNumber = 18;

	private string SpecialTagIcon_ = "";

	public const int RewardSortIndexFieldNumber = 19;

	private int RewardSortIndex_;

	public const int BoxInfoFieldNumber = 20;

	private int BoxInfo_;

	public const int ItemNameStrKeyFieldNumber = 21;

	private string ItemNameStrKey_ = "";

	public const int ItemDescStrKeyFieldNumber = 22;

	private string ItemDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ItemType ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DropGroup => DropGroup_;

	[DebuggerNonUserCode]
	public bool Stackable
	{
		get
		{
			return Stackable_;
		}
		set
		{
			Stackable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StackNum
	{
		get
		{
			return StackNum_;
		}
		set
		{
			StackNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DirectUse
	{
		get
		{
			return DirectUse_;
		}
		set
		{
			DirectUse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UseCondition => UseCondition_;

	[DebuggerNonUserCode]
	public ItemFunType FunType
	{
		get
		{
			return FunType_;
		}
		set
		{
			FunType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FunParams => FunParams_;

	[DebuggerNonUserCode]
	public bool Hidden
	{
		get
		{
			return Hidden_;
		}
		set
		{
			Hidden_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GetPathData> GetPathList => GetPathList_;

	[DebuggerNonUserCode]
	public string ItemIcon
	{
		get
		{
			return ItemIcon_;
		}
		set
		{
			ItemIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int QATest
	{
		get
		{
			return QATest_;
		}
		set
		{
			QATest_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BagMaxCount
	{
		get
		{
			return BagMaxCount_;
		}
		set
		{
			BagMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SpecialTagIcon
	{
		get
		{
			return SpecialTagIcon_;
		}
		set
		{
			SpecialTagIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int RewardSortIndex
	{
		get
		{
			return RewardSortIndex_;
		}
		set
		{
			RewardSortIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BoxInfo
	{
		get
		{
			return BoxInfo_;
		}
		set
		{
			BoxInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ItemNameStrKey
	{
		get
		{
			return ItemNameStrKey_;
		}
		set
		{
			ItemNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ItemName => ConfigDataUtils._0024MGb(ItemNameStrKey);

	[DebuggerNonUserCode]
	public string ItemDescStrKey
	{
		get
		{
			return ItemDescStrKey_;
		}
		set
		{
			ItemDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ItemDesc => ConfigDataUtils._0024MGb(ItemDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataItemInfo(ConfigDataItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		Rarity_ = _1.Rarity_;
		ItemType_ = _1.ItemType_;
		DropGroup_ = _1.DropGroup_.Clone();
		Stackable_ = _1.Stackable_;
		StackNum_ = _1.StackNum_;
		DirectUse_ = _1.DirectUse_;
		UseCondition_ = _1.UseCondition_.Clone();
		FunType_ = _1.FunType_;
		FunParams_ = _1.FunParams_.Clone();
		Hidden_ = _1.Hidden_;
		GetPathList_ = _1.GetPathList_.Clone();
		ItemIcon_ = _1.ItemIcon_;
		QATest_ = _1.QATest_;
		BagMaxCount_ = _1.BagMaxCount_;
		SpecialTagIcon_ = _1.SpecialTagIcon_;
		RewardSortIndex_ = _1.RewardSortIndex_;
		BoxInfo_ = _1.BoxInfo_;
		ItemNameStrKey_ = _1.ItemNameStrKey_;
		ItemDescStrKey_ = _1.ItemDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataItemInfo Clone()
	{
		return new ConfigDataItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataItemInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (!DropGroup_.Equals(_1.DropGroup_))
		{
			return false;
		}
		if (Stackable != _1.Stackable)
		{
			return false;
		}
		if (StackNum != _1.StackNum)
		{
			return false;
		}
		if (DirectUse != _1.DirectUse)
		{
			return false;
		}
		if (!UseCondition_.Equals(_1.UseCondition_))
		{
			return false;
		}
		if (FunType != _1.FunType)
		{
			return false;
		}
		if (!FunParams_.Equals(_1.FunParams_))
		{
			return false;
		}
		if (Hidden != _1.Hidden)
		{
			return false;
		}
		if (!GetPathList_.Equals(_1.GetPathList_))
		{
			return false;
		}
		if (ItemIcon != _1.ItemIcon)
		{
			return false;
		}
		if (QATest != _1.QATest)
		{
			return false;
		}
		if (BagMaxCount != _1.BagMaxCount)
		{
			return false;
		}
		if (SpecialTagIcon != _1.SpecialTagIcon)
		{
			return false;
		}
		if (RewardSortIndex != _1.RewardSortIndex)
		{
			return false;
		}
		if (BoxInfo != _1.BoxInfo)
		{
			return false;
		}
		if (ItemNameStrKey != _1.ItemNameStrKey)
		{
			return false;
		}
		if (ItemDescStrKey != _1.ItemDescStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num ^= ItemType.GetHashCode();
		}
		num ^= DropGroup_.GetHashCode();
		if (Stackable)
		{
			num ^= Stackable.GetHashCode();
		}
		if (StackNum != 0)
		{
			num ^= StackNum.GetHashCode();
		}
		if (DirectUse)
		{
			num ^= DirectUse.GetHashCode();
		}
		num ^= UseCondition_.GetHashCode();
		if (FunType != ItemFunType.ItemFunType_None)
		{
			num ^= FunType.GetHashCode();
		}
		num ^= FunParams_.GetHashCode();
		if (Hidden)
		{
			num ^= Hidden.GetHashCode();
		}
		num ^= GetPathList_.GetHashCode();
		if (ItemIcon.Length != 0)
		{
			num ^= ItemIcon.GetHashCode();
		}
		if (QATest != 0)
		{
			num ^= QATest.GetHashCode();
		}
		if (BagMaxCount != 0)
		{
			num ^= BagMaxCount.GetHashCode();
		}
		if (SpecialTagIcon.Length != 0)
		{
			num ^= SpecialTagIcon.GetHashCode();
		}
		if (RewardSortIndex != 0)
		{
			num ^= RewardSortIndex.GetHashCode();
		}
		if (BoxInfo != 0)
		{
			num ^= BoxInfo.GetHashCode();
		}
		if (ItemNameStrKey.Length != 0)
		{
			num ^= ItemNameStrKey.GetHashCode();
		}
		if (ItemDescStrKey.Length != 0)
		{
			num ^= ItemDescStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Rarity);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)ItemType);
		}
		DropGroup_.WriteTo(_1, _repeated_DropGroup_codec);
		if (Stackable)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(Stackable);
		}
		if (StackNum != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(StackNum);
		}
		if (DirectUse)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(DirectUse);
		}
		UseCondition_.WriteTo(_1, _repeated_UseCondition_codec);
		if (FunType != ItemFunType.ItemFunType_None)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)FunType);
		}
		FunParams_.WriteTo(_1, _repeated_FunParams_codec);
		if (Hidden)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(Hidden);
		}
		GetPathList_.WriteTo(_1, _repeated_GetPathList_codec);
		if (ItemIcon.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ItemIcon);
		}
		if (QATest != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(QATest);
		}
		if (BagMaxCount != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(BagMaxCount);
		}
		if (SpecialTagIcon.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(SpecialTagIcon);
		}
		if (RewardSortIndex != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(RewardSortIndex);
		}
		if (BoxInfo != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(BoxInfo);
		}
		if (ItemNameStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(ItemNameStrKey);
		}
		if (ItemDescStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(ItemDescStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		num += DropGroup_.CalculateSize(_repeated_DropGroup_codec);
		if (Stackable)
		{
			num += 2;
		}
		if (StackNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackNum);
		}
		if (DirectUse)
		{
			num += 2;
		}
		num += UseCondition_.CalculateSize(_repeated_UseCondition_codec);
		if (FunType != ItemFunType.ItemFunType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FunType);
		}
		num += FunParams_.CalculateSize(_repeated_FunParams_codec);
		if (Hidden)
		{
			num += 2;
		}
		num += GetPathList_.CalculateSize(_repeated_GetPathList_codec);
		if (ItemIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemIcon);
		}
		if (QATest != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(QATest);
		}
		if (BagMaxCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BagMaxCount);
		}
		if (SpecialTagIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SpecialTagIcon);
		}
		if (RewardSortIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RewardSortIndex);
		}
		if (BoxInfo != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BoxInfo);
		}
		if (ItemNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ItemNameStrKey);
		}
		if (ItemDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ItemDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (_1.ItemType != ItemType.ItemType_Unknow)
		{
			ItemType = _1.ItemType;
		}
		if (DropGroup_ == CommonFields.DefaultInts)
		{
			DropGroup_ = CommonFields.TempInts;
			DropGroup_.Add(_1.DropGroup_);
			if (DropGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropGroup_.Add(_1.DropGroup_);
		}
		if (_1.Stackable)
		{
			Stackable = _1.Stackable;
		}
		if (_1.StackNum != 0)
		{
			StackNum = _1.StackNum;
		}
		if (_1.DirectUse)
		{
			DirectUse = _1.DirectUse;
		}
		if (UseCondition_ == CommonFields.DefaultConditionInfos)
		{
			UseCondition_ = CommonFields.TempConditionInfos;
			UseCondition_.Add(_1.UseCondition_);
			if (UseCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UseCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UseCondition_.Add(_1.UseCondition_);
		}
		if (_1.FunType != ItemFunType.ItemFunType_None)
		{
			FunType = _1.FunType;
		}
		if (FunParams_ == CommonFields.DefaultInts)
		{
			FunParams_ = CommonFields.TempInts;
			FunParams_.Add(_1.FunParams_);
			if (FunParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FunParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FunParams_.Add(_1.FunParams_);
		}
		if (_1.Hidden)
		{
			Hidden = _1.Hidden;
		}
		if (GetPathList_ == CommonFields.DefaultGetPathDatas)
		{
			GetPathList_ = CommonFields.TempGetPathDatas;
			GetPathList_.Add(_1.GetPathList_);
			if (GetPathList_.Count != 0)
			{
				CommonFields.TempGetPathDatas = new RepeatedField<GetPathData>();
			}
			else
			{
				GetPathList_ = CommonFields.DefaultGetPathDatas;
			}
		}
		else
		{
			GetPathList_.Add(_1.GetPathList_);
		}
		if (_1.ItemIcon.Length != 0)
		{
			ItemIcon = _1.ItemIcon;
		}
		if (_1.QATest != 0)
		{
			QATest = _1.QATest;
		}
		if (_1.BagMaxCount != 0)
		{
			BagMaxCount = _1.BagMaxCount;
		}
		if (_1.SpecialTagIcon.Length != 0)
		{
			SpecialTagIcon = _1.SpecialTagIcon;
		}
		if (_1.RewardSortIndex != 0)
		{
			RewardSortIndex = _1.RewardSortIndex;
		}
		if (_1.BoxInfo != 0)
		{
			BoxInfo = _1.BoxInfo;
		}
		if (_1.ItemNameStrKey.Length != 0)
		{
			ItemNameStrKey = _1.ItemNameStrKey;
		}
		if (_1.ItemDescStrKey.Length != 0)
		{
			ItemDescStrKey = _1.ItemDescStrKey;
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 40u:
				ItemType_ = (ItemType)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (DropGroup_ == CommonFields.DefaultInts)
				{
					DropGroup_ = CommonFields.TempInts;
					DropGroup_.AddEntriesFrom(_1, _repeated_DropGroup_codec);
					if (DropGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropGroup_.AddEntriesFrom(_1, _repeated_DropGroup_codec);
				}
				break;
			case 56u:
				Stackable = _1.ReadBool();
				break;
			case 64u:
				StackNum = _1.ReadInt32();
				break;
			case 72u:
				DirectUse = _1.ReadBool();
				break;
			case 82u:
				if (UseCondition_ == CommonFields.DefaultConditionInfos)
				{
					UseCondition_ = CommonFields.TempConditionInfos;
					UseCondition_.AddEntriesFrom(_1, _repeated_UseCondition_codec);
					if (UseCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UseCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UseCondition_.AddEntriesFrom(_1, _repeated_UseCondition_codec);
				}
				break;
			case 88u:
				FunType_ = (ItemFunType)_1.ReadEnum();
				break;
			case 96u:
			case 98u:
				if (FunParams_ == CommonFields.DefaultInts)
				{
					FunParams_ = CommonFields.TempInts;
					FunParams_.AddEntriesFrom(_1, _repeated_FunParams_codec);
					if (FunParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FunParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FunParams_.AddEntriesFrom(_1, _repeated_FunParams_codec);
				}
				break;
			case 104u:
				Hidden = _1.ReadBool();
				break;
			case 114u:
				if (GetPathList_ == CommonFields.DefaultGetPathDatas)
				{
					GetPathList_ = CommonFields.TempGetPathDatas;
					GetPathList_.AddEntriesFrom(_1, _repeated_GetPathList_codec);
					if (GetPathList_.Count != 0)
					{
						CommonFields.TempGetPathDatas = new RepeatedField<GetPathData>();
					}
					else
					{
						GetPathList_ = CommonFields.DefaultGetPathDatas;
					}
				}
				else
				{
					GetPathList_.AddEntriesFrom(_1, _repeated_GetPathList_codec);
				}
				break;
			case 122u:
				ItemIcon = string.Intern(_1.ReadString());
				break;
			case 128u:
				QATest = _1.ReadInt32();
				break;
			case 136u:
				BagMaxCount = _1.ReadInt32();
				break;
			case 146u:
				SpecialTagIcon = string.Intern(_1.ReadString());
				break;
			case 152u:
				RewardSortIndex = _1.ReadInt32();
				break;
			case 160u:
				BoxInfo = _1.ReadInt32();
				break;
			case 170u:
				ItemNameStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				ItemDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
