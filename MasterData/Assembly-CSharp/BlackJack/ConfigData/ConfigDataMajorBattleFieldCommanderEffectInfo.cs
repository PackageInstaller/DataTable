using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldCommanderEffectInfo : IMessage<ConfigDataMajorBattleFieldCommanderEffectInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldCommanderEffectInfo>, IDeepCloneable<ConfigDataMajorBattleFieldCommanderEffectInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldCommanderEffectInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldCommanderEffectInfo>(() => new ConfigDataMajorBattleFieldCommanderEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private MajorBattleFieldCommanderEffectType Type_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int P3FieldNumber = 6;

	private int P3_;

	public const int P4FieldNumber = 7;

	private int P4_;

	public const int P5FieldNumber = 8;

	private int P5_;

	public const int UnlockConditionsFieldNumber = 9;

	private static readonly FieldCodec<MajorBattleFieldEventConditionItem> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(74u, MajorBattleFieldEventConditionItem.Parser);

	private RepeatedField<MajorBattleFieldEventConditionItem> UnlockConditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldCommanderEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldCommanderEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MajorBattleFieldCommanderEffectType Type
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
	public RepeatedField<MajorBattleFieldEventConditionItem> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldCommanderEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldCommanderEffectInfo(ConfigDataMajorBattleFieldCommanderEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		P4_ = p1.P4_;
		P5_ = p1.P5_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldCommanderEffectInfo Clone()
	{
		return new ConfigDataMajorBattleFieldCommanderEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldCommanderEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldCommanderEffectInfo p1)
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
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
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
		if (Type != MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_Unknow)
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
		num ^= UnlockConditions_.GetHashCode();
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
		if (Type != MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(P4);
		}
		if (P5 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(P5);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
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
		if (Type != MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_Unknow)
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
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldCommanderEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_Unknow)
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
				Type_ = (MajorBattleFieldCommanderEffectType)p1.ReadEnum();
				break;
			case 32u:
				P1 = p1.ReadInt32();
				break;
			case 40u:
				P2 = p1.ReadInt32();
				break;
			case 48u:
				P3 = p1.ReadInt32();
				break;
			case 56u:
				P4 = p1.ReadInt32();
				break;
			case 64u:
				P5 = p1.ReadInt32();
				break;
			case 74u:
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
			}
		}
	}
}
