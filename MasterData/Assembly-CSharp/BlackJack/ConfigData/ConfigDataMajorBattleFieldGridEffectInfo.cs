using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldGridEffectInfo : IMessage<ConfigDataMajorBattleFieldGridEffectInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldGridEffectInfo>, IDeepCloneable<ConfigDataMajorBattleFieldGridEffectInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldGridEffectInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldGridEffectInfo>(() => new ConfigDataMajorBattleFieldGridEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RemarkFieldNumber = 3;

	private string Remark_ = "";

	public const int TypeFieldNumber = 4;

	private MajorBattleFieldGridEffectType Type_;

	public const int P1FieldNumber = 5;

	private int P1_;

	public const int P2FieldNumber = 6;

	private int P2_;

	public const int P3FieldNumber = 7;

	private int P3_;

	public const int P4FieldNumber = 8;

	private int P4_;

	public const int P5FieldNumber = 9;

	private int P5_;

	public const int ConditionsFieldNumber = 10;

	private static readonly FieldCodec<MajorBattleFieldEventConditionItem> _repeated_Conditions_codec = FieldCodec.ForMessage(82u, MajorBattleFieldEventConditionItem.Parser);

	private RepeatedField<MajorBattleFieldEventConditionItem> Conditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;

	public const int IsDynamicFieldNumber = 11;

	private bool IsDynamic_;

	public const int UnlockConditionsFieldNumber = 12;

	private static readonly FieldCodec<MajorBattleFieldEventConditionItem> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(98u, MajorBattleFieldEventConditionItem.Parser);

	private RepeatedField<MajorBattleFieldEventConditionItem> UnlockConditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;

	public const int IconFieldNumber = 13;

	private string Icon_ = "";

	public const int VisibleFieldNumber = 14;

	private bool Visible_;

	public const int NameStrKeyFieldNumber = 15;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 16;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldGridEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldGridEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Remark
	{
		get
		{
			return Remark_;
		}
		set
		{
			Remark_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldGridEffectType Type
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
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P4
	{
		get
		{
			return P4_;
		}
		set
		{
			P4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P5
	{
		get
		{
			return P5_;
		}
		set
		{
			P5_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MajorBattleFieldEventConditionItem> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public bool IsDynamic
	{
		get
		{
			return IsDynamic_;
		}
		set
		{
			IsDynamic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MajorBattleFieldEventConditionItem> UnlockConditions => UnlockConditions_;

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
	public ConfigDataMajorBattleFieldGridEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldGridEffectInfo(ConfigDataMajorBattleFieldGridEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Remark_ = p1.Remark_;
		Type_ = p1.Type_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		P4_ = p1.P4_;
		P5_ = p1.P5_;
		Conditions_ = p1.Conditions_.Clone();
		IsDynamic_ = p1.IsDynamic_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		Icon_ = p1.Icon_;
		Visible_ = p1.Visible_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldGridEffectInfo Clone()
	{
		return new ConfigDataMajorBattleFieldGridEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldGridEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldGridEffectInfo p1)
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
		if (Remark != p1.Remark)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		if (P3 != p1.P3)
		{
			return false;
		}
		if (P4 != p1.P4)
		{
			return false;
		}
		if (P5 != p1.P5)
		{
			return false;
		}
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (IsDynamic != p1.IsDynamic)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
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
		if (Remark.Length != 0)
		{
			num ^= Remark.GetHashCode();
		}
		if (Type != MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
		}
		if (P4 != 0)
		{
			num ^= P4.GetHashCode();
		}
		if (P5 != 0)
		{
			num ^= P5.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		if (IsDynamic)
		{
			num ^= IsDynamic.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Remark.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Remark);
		}
		if (Type != MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Type);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(P4);
		}
		if (P5 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(P5);
		}
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		if (IsDynamic)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsDynamic);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(Icon);
		}
		if (Visible)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(Visible);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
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
		if (Remark.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Remark);
		}
		if (Type != MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (P4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P4);
		}
		if (P5 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P5);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (IsDynamic)
		{
			num += 2;
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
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
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldGridEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Remark.Length != 0)
		{
			Remark = p1.Remark;
		}
		if (p1.Type != MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_Unknow)
		{
			Type = p1.Type;
		}
		if (p1.P1 != 0)
		{
			P1 = p1.P1;
		}
		if (p1.P2 != 0)
		{
			P2 = p1.P2;
		}
		if (p1.P3 != 0)
		{
			P3 = p1.P3;
		}
		if (p1.P4 != 0)
		{
			P4 = p1.P4;
		}
		if (p1.P5 != 0)
		{
			P5 = p1.P5;
		}
		if (Conditions_ == CommonFields.DefaultMajorBattleFieldEventConditionItems)
		{
			Conditions_ = CommonFields.TempMajorBattleFieldEventConditionItems;
			Conditions_.Add(p1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;
			}
		}
		else
		{
			Conditions_.Add(p1.Conditions_);
		}
		if (p1.IsDynamic)
		{
			IsDynamic = p1.IsDynamic;
		}
		if (UnlockConditions_ == CommonFields.DefaultMajorBattleFieldEventConditionItems)
		{
			UnlockConditions_ = CommonFields.TempMajorBattleFieldEventConditionItems;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Visible)
		{
			Visible = p1.Visible;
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
			case 26u:
				Remark = string.Intern(p1.ReadString());
				break;
			case 32u:
				Type_ = (MajorBattleFieldGridEffectType)p1.ReadEnum();
				break;
			case 40u:
				P1 = p1.ReadInt32();
				break;
			case 48u:
				P2 = p1.ReadInt32();
				break;
			case 56u:
				P3 = p1.ReadInt32();
				break;
			case 64u:
				P4 = p1.ReadInt32();
				break;
			case 72u:
				P5 = p1.ReadInt32();
				break;
			case 82u:
				if (Conditions_ == CommonFields.DefaultMajorBattleFieldEventConditionItems)
				{
					Conditions_ = CommonFields.TempMajorBattleFieldEventConditionItems;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 88u:
				IsDynamic = p1.ReadBool();
				break;
			case 98u:
				if (UnlockConditions_ == CommonFields.DefaultMajorBattleFieldEventConditionItems)
				{
					UnlockConditions_ = CommonFields.TempMajorBattleFieldEventConditionItems;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 106u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 112u:
				Visible = p1.ReadBool();
				break;
			case 122u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
