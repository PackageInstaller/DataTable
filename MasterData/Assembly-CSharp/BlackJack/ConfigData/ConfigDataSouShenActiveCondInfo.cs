using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenActiveCondInfo : IMessage<ConfigDataSouShenActiveCondInfo>, IMessage, IEquatable<ConfigDataSouShenActiveCondInfo>, IDeepCloneable<ConfigDataSouShenActiveCondInfo>
{
	private static readonly MessageParser<ConfigDataSouShenActiveCondInfo> _parser = new MessageParser<ConfigDataSouShenActiveCondInfo>(() => new ConfigDataSouShenActiveCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActiveCondTypeFieldNumber = 3;

	private SouShenActiveCondType ActiveCondType_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int P3FieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_P3_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> P3_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenActiveCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenActiveCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenActiveCondType ActiveCondType
	{
		get
		{
			return ActiveCondType_;
		}
		set
		{
			ActiveCondType_ = value;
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
	public RepeatedField<int> P3 => P3_;

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveCondInfo(ConfigDataSouShenActiveCondInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActiveCondType_ = p1.ActiveCondType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveCondInfo Clone()
	{
		return new ConfigDataSouShenActiveCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenActiveCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenActiveCondInfo p1)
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
		if (ActiveCondType != p1.ActiveCondType)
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
		if (!P3_.Equals(p1.P3_))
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
		if (ActiveCondType != SouShenActiveCondType.SouShenActiveCondType_None)
		{
			num ^= ActiveCondType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		num ^= P3_.GetHashCode();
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
		if (ActiveCondType != SouShenActiveCondType.SouShenActiveCondType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActiveCondType);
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
		P3_.WriteTo(p1, _repeated_P3_codec);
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
		if (ActiveCondType != SouShenActiveCondType.SouShenActiveCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActiveCondType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		num += P3_.CalculateSize(_repeated_P3_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenActiveCondInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActiveCondType != SouShenActiveCondType.SouShenActiveCondType_None)
		{
			ActiveCondType = p1.ActiveCondType;
		}
		if (p1.P1 != 0)
		{
			P1 = p1.P1;
		}
		if (p1.P2 != 0)
		{
			P2 = p1.P2;
		}
		if (P3_ == CommonFields.DefaultInts)
		{
			P3_ = CommonFields.TempInts;
			P3_.Add(p1.P3_);
			if (P3_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P3_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P3_.Add(p1.P3_);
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
				ActiveCondType_ = (SouShenActiveCondType)p1.ReadEnum();
				break;
			case 32u:
				P1 = p1.ReadInt32();
				break;
			case 40u:
				P2 = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (P3_ == CommonFields.DefaultInts)
				{
					P3_ = CommonFields.TempInts;
					P3_.AddEntriesFrom(p1, _repeated_P3_codec);
					if (P3_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P3_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P3_.AddEntriesFrom(p1, _repeated_P3_codec);
				}
				break;
			}
		}
	}
}
