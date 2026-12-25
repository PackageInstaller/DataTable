using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenEffectInfo : IMessage<ConfigDataSouShenEffectInfo>, IMessage, IEquatable<ConfigDataSouShenEffectInfo>, IDeepCloneable<ConfigDataSouShenEffectInfo>
{
	private static readonly MessageParser<ConfigDataSouShenEffectInfo> _parser = new MessageParser<ConfigDataSouShenEffectInfo>(() => new ConfigDataSouShenEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectTypeFieldNumber = 3;

	private SouShenEffectType EffectType_;

	public const int TargetTagFieldNumber = 4;

	private int TargetTag_;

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

	public const int P6FieldNumber = 10;

	private int P6_;

	public const int IntParamsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_IntParams_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> IntParams_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenEffectType EffectType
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
	public int TargetTag
	{
		get
		{
			return TargetTag_;
		}
		set
		{
			TargetTag_ = value;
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
	public int P6
	{
		get
		{
			return P6_;
		}
		set
		{
			P6_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IntParams => IntParams_;

	[DebuggerNonUserCode]
	public ConfigDataSouShenEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenEffectInfo(ConfigDataSouShenEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectType_ = p1.EffectType_;
		TargetTag_ = p1.TargetTag_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		P4_ = p1.P4_;
		P5_ = p1.P5_;
		P6_ = p1.P6_;
		IntParams_ = p1.IntParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenEffectInfo Clone()
	{
		return new ConfigDataSouShenEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenEffectInfo p1)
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
		if (EffectType != p1.EffectType)
		{
			return false;
		}
		if (TargetTag != p1.TargetTag)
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
		if (P6 != p1.P6)
		{
			return false;
		}
		if (!IntParams_.Equals(p1.IntParams_))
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
		if (EffectType != SouShenEffectType.SouShenEffectType_None)
		{
			num ^= EffectType.GetHashCode();
		}
		if (TargetTag != 0)
		{
			num ^= TargetTag.GetHashCode();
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
		if (P6 != 0)
		{
			num ^= P6.GetHashCode();
		}
		num ^= IntParams_.GetHashCode();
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
		if (EffectType != SouShenEffectType.SouShenEffectType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EffectType);
		}
		if (TargetTag != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TargetTag);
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
		if (P6 != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(P6);
		}
		IntParams_.WriteTo(p1, _repeated_IntParams_codec);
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
		if (EffectType != SouShenEffectType.SouShenEffectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (TargetTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetTag);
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
		if (P6 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P6);
		}
		num += IntParams_.CalculateSize(_repeated_IntParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EffectType != SouShenEffectType.SouShenEffectType_None)
		{
			EffectType = p1.EffectType;
		}
		if (p1.TargetTag != 0)
		{
			TargetTag = p1.TargetTag;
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
		if (p1.P6 != 0)
		{
			P6 = p1.P6;
		}
		if (IntParams_ == CommonFields.DefaultInts)
		{
			IntParams_ = CommonFields.TempInts;
			IntParams_.Add(p1.IntParams_);
			if (IntParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				IntParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			IntParams_.Add(p1.IntParams_);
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
				EffectType_ = (SouShenEffectType)p1.ReadEnum();
				break;
			case 32u:
				TargetTag = p1.ReadInt32();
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
			case 80u:
				P6 = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (IntParams_ == CommonFields.DefaultInts)
				{
					IntParams_ = CommonFields.TempInts;
					IntParams_.AddEntriesFrom(p1, _repeated_IntParams_codec);
					if (IntParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						IntParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					IntParams_.AddEntriesFrom(p1, _repeated_IntParams_codec);
				}
				break;
			}
		}
	}
}
