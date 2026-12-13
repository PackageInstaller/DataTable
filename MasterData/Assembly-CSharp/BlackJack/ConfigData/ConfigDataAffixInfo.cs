using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAffixInfo : IMessage<ConfigDataAffixInfo>, IMessage, IEquatable<ConfigDataAffixInfo>, IDeepCloneable<ConfigDataAffixInfo>
{
	private static readonly MessageParser<ConfigDataAffixInfo> _parser = new MessageParser<ConfigDataAffixInfo>(() => new ConfigDataAffixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private AffixType Type_;

	public const int EffectTypeFieldNumber = 4;

	private AffixEffectType EffectType_;

	public const int EffectTargetFieldNumber = 5;

	private AffixEffectTarget EffectTarget_;

	public const int ParamListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ParamList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ParamList_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int SelectedIconFieldNumber = 8;

	private string SelectedIcon_ = "";

	public const int VisibleFieldNumber = 9;

	private bool Visible_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAffixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAffixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public AffixType Type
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
	public AffixEffectType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AffixEffectTarget EffectTarget
	{
		get
		{
			return EffectTarget_;
		}
		set
		{
			EffectTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ParamList => ParamList_;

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
	public string SelectedIcon
	{
		get
		{
			return SelectedIcon_;
		}
		set
		{
			SelectedIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool Visible
	{
		get
		{
			return Visible_;
		}
		set
		{
			Visible_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAffixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAffixInfo(ConfigDataAffixInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		EffectType_ = _1.EffectType_;
		EffectTarget_ = _1.EffectTarget_;
		ParamList_ = _1.ParamList_.Clone();
		Icon_ = _1.Icon_;
		SelectedIcon_ = _1.SelectedIcon_;
		Visible_ = _1.Visible_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAffixInfo Clone()
	{
		return new ConfigDataAffixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAffixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAffixInfo _1)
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
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (EffectTarget != _1.EffectTarget)
		{
			return false;
		}
		if (!ParamList_.Equals(_1.ParamList_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (SelectedIcon != _1.SelectedIcon)
		{
			return false;
		}
		if (Visible != _1.Visible)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (Type != AffixType.AffixType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (EffectType != AffixEffectType.AffixEffectType_Unknow)
		{
			num ^= EffectType.GetHashCode();
		}
		if (EffectTarget != AffixEffectTarget.AffixEffectTarget_None)
		{
			num ^= EffectTarget.GetHashCode();
		}
		num ^= ParamList_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (SelectedIcon.Length != 0)
		{
			num ^= SelectedIcon.GetHashCode();
		}
		if (Visible)
		{
			num ^= Visible.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (Type != AffixType.AffixType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (EffectType != AffixEffectType.AffixEffectType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)EffectType);
		}
		if (EffectTarget != AffixEffectTarget.AffixEffectTarget_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)EffectTarget);
		}
		ParamList_.WriteTo(_1, _repeated_ParamList_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (SelectedIcon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(SelectedIcon);
		}
		if (Visible)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(Visible);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DescStrKey);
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
		if (Type != AffixType.AffixType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (EffectType != AffixEffectType.AffixEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (EffectTarget != AffixEffectTarget.AffixEffectTarget_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectTarget);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (SelectedIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SelectedIcon);
		}
		if (Visible)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAffixInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != AffixType.AffixType_None)
		{
			Type = _1.Type;
		}
		if (_1.EffectType != AffixEffectType.AffixEffectType_Unknow)
		{
			EffectType = _1.EffectType;
		}
		if (_1.EffectTarget != AffixEffectTarget.AffixEffectTarget_None)
		{
			EffectTarget = _1.EffectTarget;
		}
		if (ParamList_ == CommonFields.DefaultInts)
		{
			ParamList_ = CommonFields.TempInts;
			ParamList_.Add(_1.ParamList_);
			if (ParamList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ParamList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ParamList_.Add(_1.ParamList_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.SelectedIcon.Length != 0)
		{
			SelectedIcon = _1.SelectedIcon;
		}
		if (_1.Visible)
		{
			Visible = _1.Visible;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				Type_ = (AffixType)_1.ReadEnum();
				break;
			case 32u:
				EffectType_ = (AffixEffectType)_1.ReadEnum();
				break;
			case 40u:
				EffectTarget_ = (AffixEffectTarget)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (ParamList_ == CommonFields.DefaultInts)
				{
					ParamList_ = CommonFields.TempInts;
					ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
					if (ParamList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ParamList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
				}
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				SelectedIcon = string.Intern(_1.ReadString());
				break;
			case 72u:
				Visible = _1.ReadBool();
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
