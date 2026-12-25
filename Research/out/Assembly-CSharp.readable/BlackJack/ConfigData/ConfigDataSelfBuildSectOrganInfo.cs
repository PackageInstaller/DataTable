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

	public string InvokeRangeText => ConfigDataUtils._0024Shb(InvokeRangeTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganInfo(ConfigDataSelfBuildSectOrganInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		DefaultUnlock_ = p1.DefaultUnlock_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		Cost_ = p1.Cost_;
		IsGiantism_ = p1.IsGiantism_;
		DefaultMaxLevel_ = p1.DefaultMaxLevel_;
		DefaultDefenceCount_ = p1.DefaultDefenceCount_;
		Range_ = p1.Range_;
		Icon_ = p1.Icon_;
		IsDynamicInvokeRange_ = p1.IsDynamicInvokeRange_;
		InvokeRangeTextStrKey_ = p1.InvokeRangeTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganInfo Clone()
	{
		return new ConfigDataSelfBuildSectOrganInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectOrganInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectOrganInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (DefaultUnlock != p1.DefaultUnlock)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (Cost != p1.Cost)
		{
			return false;
		}
		if (IsGiantism != p1.IsGiantism)
		{
			return false;
		}
		if (DefaultMaxLevel != p1.DefaultMaxLevel)
		{
			return false;
		}
		if (DefaultDefenceCount != p1.DefaultDefenceCount)
		{
			return false;
		}
		if (Range != p1.Range)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (IsDynamicInvokeRange != p1.IsDynamicInvokeRange)
		{
			return false;
		}
		if (InvokeRangeTextStrKey != p1.InvokeRangeTextStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Type != SBSectOrganType.SBSectOrganType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (DefaultUnlock)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(DefaultUnlock);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (Cost != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Cost);
		}
		if (IsGiantism)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsGiantism);
		}
		if (DefaultMaxLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DefaultMaxLevel);
		}
		if (DefaultDefenceCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DefaultDefenceCount);
		}
		if (Range != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Range);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(Icon);
		}
		if (IsDynamicInvokeRange)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(IsDynamicInvokeRange);
		}
		if (InvokeRangeTextStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(InvokeRangeTextStrKey);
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
	public void MergeFrom(ConfigDataSelfBuildSectOrganInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != SBSectOrganType.SBSectOrganType_None)
		{
			Type = p1.Type;
		}
		if (p1.DefaultUnlock)
		{
			DefaultUnlock = p1.DefaultUnlock;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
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
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (p1.Cost != 0)
		{
			Cost = p1.Cost;
		}
		if (p1.IsGiantism)
		{
			IsGiantism = p1.IsGiantism;
		}
		if (p1.DefaultMaxLevel != 0)
		{
			DefaultMaxLevel = p1.DefaultMaxLevel;
		}
		if (p1.DefaultDefenceCount != 0)
		{
			DefaultDefenceCount = p1.DefaultDefenceCount;
		}
		if (p1.Range != 0)
		{
			Range = p1.Range;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.IsDynamicInvokeRange)
		{
			IsDynamicInvokeRange = p1.IsDynamicInvokeRange;
		}
		if (p1.InvokeRangeTextStrKey.Length != 0)
		{
			InvokeRangeTextStrKey = p1.InvokeRangeTextStrKey;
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
				Type_ = (SBSectOrganType)p1.ReadEnum();
				break;
			case 32u:
				DefaultUnlock = p1.ReadBool();
				break;
			case 42u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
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
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 48u:
				Cost = p1.ReadInt32();
				break;
			case 56u:
				IsGiantism = p1.ReadBool();
				break;
			case 64u:
				DefaultMaxLevel = p1.ReadInt32();
				break;
			case 72u:
				DefaultDefenceCount = p1.ReadInt32();
				break;
			case 80u:
				Range = p1.ReadInt32();
				break;
			case 90u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 96u:
				IsDynamicInvokeRange = p1.ReadBool();
				break;
			case 106u:
				InvokeRangeTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
