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

	public string Name => ConfigDataUtils._0024MGb(NameDescStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescDescStrKey);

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

	public string LockDes => ConfigDataUtils._0024MGb(LockDesStrKey);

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

	public string OpenTimeDesc => ConfigDataUtils._0024MGb(OpenTimeDescStrKey);

	public bool IsInOpenTimeRange(DateTime _1)
	{
		if (StartTime <= _1)
		{
			return _1 < EndTime;
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionCopyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionCopyInfo(ConfigDataOldRegionCopyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CopyType_ = _1.CopyType_;
		TypeParam_ = _1.TypeParam_;
		OpenedBgPath_ = _1.OpenedBgPath_;
		IsOpen_ = _1.IsOpen_;
		OpenTime_ = _1.OpenTime_.Clone();
		OpenCondition_ = _1.OpenCondition_.Clone();
		TeamCount_ = _1.TeamCount_;
		LevelList_ = _1.LevelList_.Clone();
		Level_ = _1.Level_;
		PreviewDropId_ = _1.PreviewDropId_;
		NameDescStrKey_ = _1.NameDescStrKey_;
		DescDescStrKey_ = _1.DescDescStrKey_;
		LockDesStrKey_ = _1.LockDesStrKey_;
		OpenTimeDescStrKey_ = _1.OpenTimeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionCopyInfo Clone()
	{
		return new ConfigDataOldRegionCopyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOldRegionCopyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOldRegionCopyInfo _1)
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
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (TypeParam != _1.TypeParam)
		{
			return false;
		}
		if (OpenedBgPath != _1.OpenedBgPath)
		{
			return false;
		}
		if (IsOpen != _1.IsOpen)
		{
			return false;
		}
		if (!OpenTime_.Equals(_1.OpenTime_))
		{
			return false;
		}
		if (!OpenCondition_.Equals(_1.OpenCondition_))
		{
			return false;
		}
		if (TeamCount != _1.TeamCount)
		{
			return false;
		}
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (PreviewDropId != _1.PreviewDropId)
		{
			return false;
		}
		if (NameDescStrKey != _1.NameDescStrKey)
		{
			return false;
		}
		if (DescDescStrKey != _1.DescDescStrKey)
		{
			return false;
		}
		if (LockDesStrKey != _1.LockDesStrKey)
		{
			return false;
		}
		if (OpenTimeDescStrKey != _1.OpenTimeDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CopyType != OldRegionCopyType.OldRegionCopyType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CopyType);
		}
		if (TypeParam != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TypeParam);
		}
		if (OpenedBgPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(OpenedBgPath);
		}
		if (IsOpen)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsOpen);
		}
		OpenTime_.WriteTo(_1, _repeated_OpenTime_codec);
		OpenCondition_.WriteTo(_1, _repeated_OpenCondition_codec);
		if (TeamCount != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TeamCount);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		if (Level != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Level);
		}
		if (PreviewDropId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(PreviewDropId);
		}
		if (NameDescStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameDescStrKey);
		}
		if (DescDescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(DescDescStrKey);
		}
		if (LockDesStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(LockDesStrKey);
		}
		if (OpenTimeDescStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(OpenTimeDescStrKey);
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
	public void MergeFrom(ConfigDataOldRegionCopyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CopyType != OldRegionCopyType.OldRegionCopyType_None)
		{
			CopyType = _1.CopyType;
		}
		if (_1.TypeParam != 0)
		{
			TypeParam = _1.TypeParam;
		}
		if (_1.OpenedBgPath.Length != 0)
		{
			OpenedBgPath = _1.OpenedBgPath;
		}
		if (_1.IsOpen)
		{
			IsOpen = _1.IsOpen;
		}
		if (OpenTime_ == CommonFields.DefaultStrings)
		{
			OpenTime_ = CommonFields.TempStrings;
			OpenTime_.Add(_1.OpenTime_);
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
			OpenTime_.Add(_1.OpenTime_);
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(_1.OpenCondition_);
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
			OpenCondition_.Add(_1.OpenCondition_);
		}
		if (_1.TeamCount != 0)
		{
			TeamCount = _1.TeamCount;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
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
			LevelList_.Add(_1.LevelList_);
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.PreviewDropId != 0)
		{
			PreviewDropId = _1.PreviewDropId;
		}
		if (_1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = _1.NameDescStrKey;
		}
		if (_1.DescDescStrKey.Length != 0)
		{
			DescDescStrKey = _1.DescDescStrKey;
		}
		if (_1.LockDesStrKey.Length != 0)
		{
			LockDesStrKey = _1.LockDesStrKey;
		}
		if (_1.OpenTimeDescStrKey.Length != 0)
		{
			OpenTimeDescStrKey = _1.OpenTimeDescStrKey;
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
				CopyType_ = (OldRegionCopyType)_1.ReadEnum();
				break;
			case 32u:
				TypeParam = _1.ReadInt32();
				break;
			case 42u:
				OpenedBgPath = string.Intern(_1.ReadString());
				break;
			case 48u:
				IsOpen = _1.ReadBool();
				break;
			case 58u:
				if (OpenTime_ == CommonFields.DefaultStrings)
				{
					OpenTime_ = CommonFields.TempStrings;
					OpenTime_.AddEntriesFrom(_1, _repeated_OpenTime_codec);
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
					OpenTime_.AddEntriesFrom(_1, _repeated_OpenTime_codec);
				}
				break;
			case 66u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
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
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
				}
				break;
			case 72u:
				TeamCount = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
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
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 88u:
				Level = _1.ReadInt32();
				break;
			case 96u:
				PreviewDropId = _1.ReadInt32();
				break;
			case 106u:
				NameDescStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				DescDescStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				LockDesStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				OpenTimeDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
