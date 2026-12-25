using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoEnergyRecoverRuleInfo : IMessage<ConfigDataFaBaoEnergyRecoverRuleInfo>, IMessage, IEquatable<ConfigDataFaBaoEnergyRecoverRuleInfo>, IDeepCloneable<ConfigDataFaBaoEnergyRecoverRuleInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoEnergyRecoverRuleInfo> _parser = new MessageParser<ConfigDataFaBaoEnergyRecoverRuleInfo>(() => new ConfigDataFaBaoEnergyRecoverRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private FaBaoEnergyRecoverType Type_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_P2_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> P2_ = CommonFields.DefaultInts;

	public const int PointFieldNumber = 6;

	private int Point_;

	public const int CareerFieldNumber = 7;

	private int Career_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoEnergyRecoverRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoEnergyRecoverRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FaBaoEnergyRecoverType Type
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
	public RepeatedField<int> P2 => P2_;

	[DebuggerNonUserCode]
	public int Point
	{
		get
		{
			return Point_;
		}
		set
		{
			Point_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoEnergyRecoverRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoEnergyRecoverRuleInfo(ConfigDataFaBaoEnergyRecoverRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		P1_ = p1.P1_;
		P2_ = p1.P2_.Clone();
		Point_ = p1.Point_;
		Career_ = p1.Career_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoEnergyRecoverRuleInfo Clone()
	{
		return new ConfigDataFaBaoEnergyRecoverRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoEnergyRecoverRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoEnergyRecoverRuleInfo p1)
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
		if (!P2_.Equals(p1.P2_))
		{
			return false;
		}
		if (Point != p1.Point)
		{
			return false;
		}
		if (Career != p1.Career)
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
		if (Type != FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		num ^= P2_.GetHashCode();
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (Career != 0)
		{
			num ^= Career.GetHashCode();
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
		if (Type != FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P1);
		}
		P2_.WriteTo(p1, _repeated_P2_codec);
		if (Point != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Point);
		}
		if (Career != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Career);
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
		if (Type != FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		num += P2_.CalculateSize(_repeated_P2_codec);
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (Career != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Career);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoEnergyRecoverRuleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_None)
		{
			Type = p1.Type;
		}
		if (p1.P1 != 0)
		{
			P1 = p1.P1;
		}
		if (P2_ == CommonFields.DefaultInts)
		{
			P2_ = CommonFields.TempInts;
			P2_.Add(p1.P2_);
			if (P2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P2_.Add(p1.P2_);
		}
		if (p1.Point != 0)
		{
			Point = p1.Point;
		}
		if (p1.Career != 0)
		{
			Career = p1.Career;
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
				Type_ = (FaBaoEnergyRecoverType)p1.ReadEnum();
				break;
			case 32u:
				P1 = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (P2_ == CommonFields.DefaultInts)
				{
					P2_ = CommonFields.TempInts;
					P2_.AddEntriesFrom(p1, _repeated_P2_codec);
					if (P2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P2_.AddEntriesFrom(p1, _repeated_P2_codec);
				}
				break;
			case 48u:
				Point = p1.ReadInt32();
				break;
			case 56u:
				Career = p1.ReadInt32();
				break;
			}
		}
	}
}
