using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectOrganInfo : IMessage<ConfigDataSelfBuildSectOrganInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectOrganInfo>, IDeepCloneable<ConfigDataSelfBuildSectOrganInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectOrganInfo> _parser = new MessageParser<ConfigDataSelfBuildSectOrganInfo>(() => new ConfigDataSelfBuildSectOrganInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private SBSectOrganType Type_;

	public const int DefaultUnlockFieldNumber = 4;

	private bool DefaultUnlock_;

	public const int UnlockConditionsFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int CostFieldNumber = 6;

	private int Cost_;

	public const int IsGiantismFieldNumber = 7;

	private bool IsGiantism_;

	public const int DefaultMaxLevelFieldNumber = 8;

	private int DefaultMaxLevel_;

	public const int DefaultDefenceCountFieldNumber = 9;

	private int DefaultDefenceCount_;

	public const int RangeFieldNumber = 10;

	private int Range_;

	public const int IconFieldNumber = 11;

	private string Icon_ = "";

	public const int IsDynamicInvokeRangeFieldNumber = 12;

	private bool IsDynamicInvokeRange_;

	public const int InvokeRangeTextStrKeyFieldNumber = 13;

	private string InvokeRangeTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectOrganInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectOrganInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SBSectOrganType Type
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
	public bool DefaultUnlock
	{
		get
		{
			return DefaultUnlock_;
		}
		set
		{
			DefaultUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public int Cost
	{
		get
		{
			return Cost_;
		}
		set
		{
			Cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGiantism
	{
		get
		{
			return IsGiantism_;
		}
		set
		{
			IsGiantism_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultMaxLevel
	{
		get
		{
			return DefaultMaxLevel_;
		}
		set
		{
			DefaultMaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultDefenceCount
	{
		get
		{
			return DefaultDefenceCount_;
		}
		set
		{
			DefaultDefenceCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Range
	{
		get
		{
			return Range_;
		}
		set
		{
			Range_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsDynamicInvokeRange
	{
		get
		{
			return IsDynamicInvokeRange_;
		}
		set
		{
			IsDynamicInvokeRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string InvokeRangeTextStrKey
	{
		get
		{
			return InvokeRangeTextStrKey_;
		}
		set
		{
			InvokeRangeTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string InvokeRangeText => ConfigDataUtils._0024MGb(InvokeRangeTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganInfo(ConfigDataSelfBuildSectOrganInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		DefaultUnlock_ = _1.DefaultUnlock_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		Cost_ = _1.Cost_;
		IsGiantism_ = _1.IsGiantism_;
		DefaultMaxLevel_ = _1.DefaultMaxLevel_;
		DefaultDefenceCount_ = _1.DefaultDefenceCount_;
		Range_ = _1.Range_;
		Icon_ = _1.Icon_;
		IsDynamicInvokeRange_ = _1.IsDynamicInvokeRange_;
		InvokeRangeTextStrKey_ = _1.InvokeRangeTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganInfo Clone()
	{
		return new ConfigDataSelfBuildSectOrganInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectOrganInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectOrganInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (DefaultUnlock != _1.DefaultUnlock)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (Cost != _1.Cost)
		{
			return false;
		}
		if (IsGiantism != _1.IsGiantism)
		{
			return false;
		}
		if (DefaultMaxLevel != _1.DefaultMaxLevel)
		{
			return false;
		}
		if (DefaultDefenceCount != _1.DefaultDefenceCount)
		{
			return false;
		}
		if (Range != _1.Range)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (IsDynamicInvokeRange != _1.IsDynamicInvokeRange)
		{
			return false;
		}
		if (InvokeRangeTextStrKey != _1.InvokeRangeTextStrKey)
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
		if (Type != SBSectOrganType.SBSectOrganType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (DefaultUnlock)
		{
			num ^= DefaultUnlock.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		if (IsGiantism)
		{
			num ^= IsGiantism.GetHashCode();
		}
		if (DefaultMaxLevel != 0)
		{
			num ^= DefaultMaxLevel.GetHashCode();
		}
		if (DefaultDefenceCount != 0)
		{
			num ^= DefaultDefenceCount.GetHashCode();
		}
		if (Range != 0)
		{
			num ^= Range.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (IsDynamicInvokeRange)
		{
			num ^= IsDynamicInvokeRange.GetHashCode();
		}
		if (InvokeRangeTextStrKey.Length != 0)
		{
			num ^= InvokeRangeTextStrKey.GetHashCode();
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
		if (Type != SBSectOrganType.SBSectOrganType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (DefaultUnlock)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(DefaultUnlock);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		if (Cost != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Cost);
		}
		if (IsGiantism)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsGiantism);
		}
		if (DefaultMaxLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DefaultMaxLevel);
		}
		if (DefaultDefenceCount != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DefaultDefenceCount);
		}
		if (Range != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Range);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Icon);
		}
		if (IsDynamicInvokeRange)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(IsDynamicInvokeRange);
		}
		if (InvokeRangeTextStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(InvokeRangeTextStrKey);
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
		if (Type != SBSectOrganType.SBSectOrganType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (DefaultUnlock)
		{
			num += 2;
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (IsGiantism)
		{
			num += 2;
		}
		if (DefaultMaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultMaxLevel);
		}
		if (DefaultDefenceCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultDefenceCount);
		}
		if (Range != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Range);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (IsDynamicInvokeRange)
		{
			num += 2;
		}
		if (InvokeRangeTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InvokeRangeTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectOrganInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != SBSectOrganType.SBSectOrganType_None)
		{
			Type = _1.Type;
		}
		if (_1.DefaultUnlock)
		{
			DefaultUnlock = _1.DefaultUnlock;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (_1.Cost != 0)
		{
			Cost = _1.Cost;
		}
		if (_1.IsGiantism)
		{
			IsGiantism = _1.IsGiantism;
		}
		if (_1.DefaultMaxLevel != 0)
		{
			DefaultMaxLevel = _1.DefaultMaxLevel;
		}
		if (_1.DefaultDefenceCount != 0)
		{
			DefaultDefenceCount = _1.DefaultDefenceCount;
		}
		if (_1.Range != 0)
		{
			Range = _1.Range;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.IsDynamicInvokeRange)
		{
			IsDynamicInvokeRange = _1.IsDynamicInvokeRange;
		}
		if (_1.InvokeRangeTextStrKey.Length != 0)
		{
			InvokeRangeTextStrKey = _1.InvokeRangeTextStrKey;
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
				Type_ = (SBSectOrganType)_1.ReadEnum();
				break;
			case 32u:
				DefaultUnlock = _1.ReadBool();
				break;
			case 42u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 48u:
				Cost = _1.ReadInt32();
				break;
			case 56u:
				IsGiantism = _1.ReadBool();
				break;
			case 64u:
				DefaultMaxLevel = _1.ReadInt32();
				break;
			case 72u:
				DefaultDefenceCount = _1.ReadInt32();
				break;
			case 80u:
				Range = _1.ReadInt32();
				break;
			case 90u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 96u:
				IsDynamicInvokeRange = _1.ReadBool();
				break;
			case 106u:
				InvokeRangeTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
