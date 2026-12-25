using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOldRegionCopyInfo : IMessage<ConfigDataOldRegionCopyInfo>, IMessage, IEquatable<ConfigDataOldRegionCopyInfo>, IDeepCloneable<ConfigDataOldRegionCopyInfo>
{
	public List<ConfigDataOldRegionLevelInfo> m_levelInfo = new List<ConfigDataOldRegionLevelInfo>();

	public ConfigDataOldRegionInfo m_oldRegionInfo;

	private static readonly MessageParser<ConfigDataOldRegionCopyInfo> _parser = new MessageParser<ConfigDataOldRegionCopyInfo>(() => new ConfigDataOldRegionCopyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CopyTypeFieldNumber = 3;

	private OldRegionCopyType CopyType_;

	public const int TypeParamFieldNumber = 4;

	private int TypeParam_;

	public const int OpenedBgPathFieldNumber = 5;

	private string OpenedBgPath_ = "";

	public const int IsOpenFieldNumber = 6;

	private bool IsOpen_;

	public const int OpenTimeFieldNumber = 7;

	private static readonly FieldCodec<string> _repeated_OpenTime_codec = FieldCodec.ForString(58u);

	private RepeatedField<string> OpenTime_ = CommonFields.DefaultStrings;

	public const int OpenConditionFieldNumber = 8;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(66u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int TeamCountFieldNumber = 9;

	private int TeamCount_;

	public const int LevelListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int LevelFieldNumber = 11;

	private int Level_;

	public const int PreviewDropIdFieldNumber = 12;

	private int PreviewDropId_;

	public const int NameDescStrKeyFieldNumber = 13;

	private string NameDescStrKey_ = "";

	public const int DescDescStrKeyFieldNumber = 14;

	private string DescDescStrKey_ = "";

	public const int LockDesStrKeyFieldNumber = 15;

	private string LockDesStrKey_ = "";

	public const int OpenTimeDescStrKeyFieldNumber = 16;

	private string OpenTimeDescStrKey_ = "";

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOldRegionCopyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOldRegionCopyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public OldRegionCopyType CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TypeParam
	{
		get
		{
			return TypeParam_;
		}
		set
		{
			TypeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string OpenedBgPath
	{
		get
		{
			return OpenedBgPath_;
		}
		set
		{
			OpenedBgPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsOpen
	{
		get
		{
			return IsOpen_;
		}
		set
		{
			IsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> OpenTime => OpenTime_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public int TeamCount
	{
		get
		{
			return TeamCount_;
		}
		set
		{
			TeamCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreviewDropId
	{
		get
		{
			return PreviewDropId_;
		}
		set
		{
			PreviewDropId_ = value;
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

	public string Name => ConfigDataUtils._0024Shb(NameDescStrKey);

	[DebuggerNonUserCode]
	public string DescDescStrKey
	{
		get
		{
			return DescDescStrKey_;
		}
		set
		{
			DescDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescDescStrKey);

	[DebuggerNonUserCode]
	public string LockDesStrKey
	{
		get
		{
			return LockDesStrKey_;
		}
		set
		{
			LockDesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LockDes => ConfigDataUtils._0024Shb(LockDesStrKey);

	[DebuggerNonUserCode]
	public string OpenTimeDescStrKey
	{
		get
		{
			return OpenTimeDescStrKey_;
		}
		set
		{
			OpenTimeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string OpenTimeDesc => ConfigDataUtils._0024Shb(OpenTimeDescStrKey);

	public bool IsInOpenTimeRange(DateTime p1)
	{
		if (StartTime <= p1)
		{
			return p1 < EndTime;
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionCopyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionCopyInfo(ConfigDataOldRegionCopyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CopyType_ = p1.CopyType_;
		TypeParam_ = p1.TypeParam_;
		OpenedBgPath_ = p1.OpenedBgPath_;
		IsOpen_ = p1.IsOpen_;
		OpenTime_ = p1.OpenTime_.Clone();
		OpenCondition_ = p1.OpenCondition_.Clone();
		TeamCount_ = p1.TeamCount_;
		LevelList_ = p1.LevelList_.Clone();
		Level_ = p1.Level_;
		PreviewDropId_ = p1.PreviewDropId_;
		NameDescStrKey_ = p1.NameDescStrKey_;
		DescDescStrKey_ = p1.DescDescStrKey_;
		LockDesStrKey_ = p1.LockDesStrKey_;
		OpenTimeDescStrKey_ = p1.OpenTimeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionCopyInfo Clone()
	{
		return new ConfigDataOldRegionCopyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOldRegionCopyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOldRegionCopyInfo p1)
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
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (TypeParam != p1.TypeParam)
		{
			return false;
		}
		if (OpenedBgPath != p1.OpenedBgPath)
		{
			return false;
		}
		if (IsOpen != p1.IsOpen)
		{
			return false;
		}
		if (!OpenTime_.Equals(p1.OpenTime_))
		{
			return false;
		}
		if (!OpenCondition_.Equals(p1.OpenCondition_))
		{
			return false;
		}
		if (TeamCount != p1.TeamCount)
		{
			return false;
		}
		if (!LevelList_.Equals(p1.LevelList_))
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (PreviewDropId != p1.PreviewDropId)
		{
			return false;
		}
		if (NameDescStrKey != p1.NameDescStrKey)
		{
			return false;
		}
		if (DescDescStrKey != p1.DescDescStrKey)
		{
			return false;
		}
		if (LockDesStrKey != p1.LockDesStrKey)
		{
			return false;
		}
		if (OpenTimeDescStrKey != p1.OpenTimeDescStrKey)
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
		if (CopyType != OldRegionCopyType.OldRegionCopyType_None)
		{
			num ^= CopyType.GetHashCode();
		}
		if (TypeParam != 0)
		{
			num ^= TypeParam.GetHashCode();
		}
		if (OpenedBgPath.Length != 0)
		{
			num ^= OpenedBgPath.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		num ^= OpenTime_.GetHashCode();
		num ^= OpenCondition_.GetHashCode();
		if (TeamCount != 0)
		{
			num ^= TeamCount.GetHashCode();
		}
		num ^= LevelList_.GetHashCode();
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (PreviewDropId != 0)
		{
			num ^= PreviewDropId.GetHashCode();
		}
		if (NameDescStrKey.Length != 0)
		{
			num ^= NameDescStrKey.GetHashCode();
		}
		if (DescDescStrKey.Length != 0)
		{
			num ^= DescDescStrKey.GetHashCode();
		}
		if (LockDesStrKey.Length != 0)
		{
			num ^= LockDesStrKey.GetHashCode();
		}
		if (OpenTimeDescStrKey.Length != 0)
		{
			num ^= OpenTimeDescStrKey.GetHashCode();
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
		if (CopyType != OldRegionCopyType.OldRegionCopyType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CopyType);
		}
		if (TypeParam != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TypeParam);
		}
		if (OpenedBgPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(OpenedBgPath);
		}
		if (IsOpen)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsOpen);
		}
		OpenTime_.WriteTo(p1, _repeated_OpenTime_codec);
		OpenCondition_.WriteTo(p1, _repeated_OpenCondition_codec);
		if (TeamCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TeamCount);
		}
		LevelList_.WriteTo(p1, _repeated_LevelList_codec);
		if (Level != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Level);
		}
		if (PreviewDropId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(PreviewDropId);
		}
		if (NameDescStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameDescStrKey);
		}
		if (DescDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DescDescStrKey);
		}
		if (LockDesStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(LockDesStrKey);
		}
		if (OpenTimeDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(OpenTimeDescStrKey);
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
		if (CopyType != OldRegionCopyType.OldRegionCopyType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CopyType);
		}
		if (TypeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeParam);
		}
		if (OpenedBgPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpenedBgPath);
		}
		if (IsOpen)
		{
			num += 2;
		}
		num += OpenTime_.CalculateSize(_repeated_OpenTime_codec);
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		if (TeamCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamCount);
		}
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (PreviewDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreviewDropId);
		}
		if (NameDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameDescStrKey);
		}
		if (DescDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescDescStrKey);
		}
		if (LockDesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LockDesStrKey);
		}
		if (OpenTimeDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OpenTimeDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOldRegionCopyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CopyType != OldRegionCopyType.OldRegionCopyType_None)
		{
			CopyType = p1.CopyType;
		}
		if (p1.TypeParam != 0)
		{
			TypeParam = p1.TypeParam;
		}
		if (p1.OpenedBgPath.Length != 0)
		{
			OpenedBgPath = p1.OpenedBgPath;
		}
		if (p1.IsOpen)
		{
			IsOpen = p1.IsOpen;
		}
		if (OpenTime_ == CommonFields.DefaultStrings)
		{
			OpenTime_ = CommonFields.TempStrings;
			OpenTime_.Add(p1.OpenTime_);
			if (OpenTime_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				OpenTime_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			OpenTime_.Add(p1.OpenTime_);
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(p1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(p1.OpenCondition_);
		}
		if (p1.TeamCount != 0)
		{
			TeamCount = p1.TeamCount;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(p1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(p1.LevelList_);
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.PreviewDropId != 0)
		{
			PreviewDropId = p1.PreviewDropId;
		}
		if (p1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = p1.NameDescStrKey;
		}
		if (p1.DescDescStrKey.Length != 0)
		{
			DescDescStrKey = p1.DescDescStrKey;
		}
		if (p1.LockDesStrKey.Length != 0)
		{
			LockDesStrKey = p1.LockDesStrKey;
		}
		if (p1.OpenTimeDescStrKey.Length != 0)
		{
			OpenTimeDescStrKey = p1.OpenTimeDescStrKey;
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
				CopyType_ = (OldRegionCopyType)p1.ReadEnum();
				break;
			case 32u:
				TypeParam = p1.ReadInt32();
				break;
			case 42u:
				OpenedBgPath = string.Intern(p1.ReadString());
				break;
			case 48u:
				IsOpen = p1.ReadBool();
				break;
			case 58u:
				if (OpenTime_ == CommonFields.DefaultStrings)
				{
					OpenTime_ = CommonFields.TempStrings;
					OpenTime_.AddEntriesFrom(p1, _repeated_OpenTime_codec);
					if (OpenTime_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						OpenTime_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					OpenTime_.AddEntriesFrom(p1, _repeated_OpenTime_codec);
				}
				break;
			case 66u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
				}
				break;
			case 72u:
				TeamCount = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
				}
				break;
			case 88u:
				Level = p1.ReadInt32();
				break;
			case 96u:
				PreviewDropId = p1.ReadInt32();
				break;
			case 106u:
				NameDescStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				DescDescStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				LockDesStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				OpenTimeDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
