using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruCompanionAffixInfo : IMessage<ConfigDataJiuruCompanionAffixInfo>, IMessage, IEquatable<ConfigDataJiuruCompanionAffixInfo>, IDeepCloneable<ConfigDataJiuruCompanionAffixInfo>
{
	private static readonly MessageParser<ConfigDataJiuruCompanionAffixInfo> _parser = new MessageParser<ConfigDataJiuruCompanionAffixInfo>(() => new ConfigDataJiuruCompanionAffixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private AffixType Type_;

	public const int EffectTargetFieldNumber = 4;

	private AffixEffectTarget EffectTarget_;

	public const int ParamListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ParamList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ParamList_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int VisibleFieldNumber = 7;

	private bool Visible_;

	public const int EnterTypeFieldNumber = 8;

	private JiuruCompanionEnterType EnterType_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruCompanionAffixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruCompanionAffixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JiuruCompanionEnterType EnterType
	{
		get
		{
			return EnterType_;
		}
		set
		{
			EnterType_ = value;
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionAffixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionAffixInfo(ConfigDataJiuruCompanionAffixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		EffectTarget_ = p1.EffectTarget_;
		ParamList_ = p1.ParamList_.Clone();
		Icon_ = p1.Icon_;
		Visible_ = p1.Visible_;
		EnterType_ = p1.EnterType_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionAffixInfo Clone()
	{
		return new ConfigDataJiuruCompanionAffixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuruCompanionAffixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruCompanionAffixInfo p1)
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
		if (EffectTarget != p1.EffectTarget)
		{
			return false;
		}
		if (!ParamList_.Equals(p1.ParamList_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Visible != p1.Visible)
		{
			return false;
		}
		if (EnterType != p1.EnterType)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (Type != AffixType.AffixType_None)
		{
			num ^= Type.GetHashCode();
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
		if (Visible)
		{
			num ^= Visible.GetHashCode();
		}
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			num ^= EnterType.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Type != AffixType.AffixType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (EffectTarget != AffixEffectTarget.AffixEffectTarget_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)EffectTarget);
		}
		ParamList_.WriteTo(p1, _repeated_ParamList_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (Visible)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(Visible);
		}
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)EnterType);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DescStrKey);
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
		if (Type != AffixType.AffixType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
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
		if (Visible)
		{
			num += 2;
		}
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EnterType);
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
	public void MergeFrom(ConfigDataJiuruCompanionAffixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != AffixType.AffixType_None)
		{
			Type = p1.Type;
		}
		if (p1.EffectTarget != AffixEffectTarget.AffixEffectTarget_None)
		{
			EffectTarget = p1.EffectTarget;
		}
		if (ParamList_ == CommonFields.DefaultInts)
		{
			ParamList_ = CommonFields.TempInts;
			ParamList_.Add(p1.ParamList_);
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
			ParamList_.Add(p1.ParamList_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Visible)
		{
			Visible = p1.Visible;
		}
		if (p1.EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			EnterType = p1.EnterType;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				Type_ = (AffixType)p1.ReadEnum();
				break;
			case 32u:
				EffectTarget_ = (AffixEffectTarget)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (ParamList_ == CommonFields.DefaultInts)
				{
					ParamList_ = CommonFields.TempInts;
					ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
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
					ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
				}
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 56u:
				Visible = p1.ReadBool();
				break;
			case 64u:
				EnterType_ = (JiuruCompanionEnterType)p1.ReadEnum();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
