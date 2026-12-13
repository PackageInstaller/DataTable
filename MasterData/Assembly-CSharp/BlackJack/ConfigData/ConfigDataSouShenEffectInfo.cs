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
	public ConfigDataSouShenEffectInfo(ConfigDataSouShenEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EffectType_ = _1.EffectType_;
		TargetTag_ = _1.TargetTag_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		P4_ = _1.P4_;
		P5_ = _1.P5_;
		P6_ = _1.P6_;
		IntParams_ = _1.IntParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenEffectInfo Clone()
	{
		return new ConfigDataSouShenEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenEffectInfo _1)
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
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (TargetTag != _1.TargetTag)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		if (P4 != _1.P4)
		{
			return false;
		}
		if (P5 != _1.P5)
		{
			return false;
		}
		if (P6 != _1.P6)
		{
			return false;
		}
		if (!IntParams_.Equals(_1.IntParams_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (EffectType != SouShenEffectType.SouShenEffectType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EffectType);
		}
		if (TargetTag != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TargetTag);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(P4);
		}
		if (P5 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(P5);
		}
		if (P6 != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(P6);
		}
		IntParams_.WriteTo(_1, _repeated_IntParams_codec);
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
	public void MergeFrom(ConfigDataSouShenEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EffectType != SouShenEffectType.SouShenEffectType_None)
		{
			EffectType = _1.EffectType;
		}
		if (_1.TargetTag != 0)
		{
			TargetTag = _1.TargetTag;
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (_1.P3 != 0)
		{
			P3 = _1.P3;
		}
		if (_1.P4 != 0)
		{
			P4 = _1.P4;
		}
		if (_1.P5 != 0)
		{
			P5 = _1.P5;
		}
		if (_1.P6 != 0)
		{
			P6 = _1.P6;
		}
		if (IntParams_ == CommonFields.DefaultInts)
		{
			IntParams_ = CommonFields.TempInts;
			IntParams_.Add(_1.IntParams_);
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
			IntParams_.Add(_1.IntParams_);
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
				EffectType_ = (SouShenEffectType)_1.ReadEnum();
				break;
			case 32u:
				TargetTag = _1.ReadInt32();
				break;
			case 40u:
				P1 = _1.ReadInt32();
				break;
			case 48u:
				P2 = _1.ReadInt32();
				break;
			case 56u:
				P3 = _1.ReadInt32();
				break;
			case 64u:
				P4 = _1.ReadInt32();
				break;
			case 72u:
				P5 = _1.ReadInt32();
				break;
			case 80u:
				P6 = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (IntParams_ == CommonFields.DefaultInts)
				{
					IntParams_ = CommonFields.TempInts;
					IntParams_.AddEntriesFrom(_1, _repeated_IntParams_codec);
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
					IntParams_.AddEntriesFrom(_1, _repeated_IntParams_codec);
				}
				break;
			}
		}
	}
}
