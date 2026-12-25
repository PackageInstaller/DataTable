using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenBufInfo : IMessage<ConfigDataSouShenBufInfo>, IMessage, IEquatable<ConfigDataSouShenBufInfo>, IDeepCloneable<ConfigDataSouShenBufInfo>
{
	private static readonly MessageParser<ConfigDataSouShenBufInfo> _parser = new MessageParser<ConfigDataSouShenBufInfo>(() => new ConfigDataSouShenBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufTypeFieldNumber = 3;

	private SouShenBufType BufType_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int P3FieldNumber = 6;

	private int P3_;

	public const int P4FieldNumber = 7;

	private int P4_;

	public const int P5FieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_P5_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> P5_ = CommonFields.DefaultInts;

	public const int P6FieldNumber = 9;

	private int P6_;

	public const int TriggerCondsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_TriggerConds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> TriggerConds_ = CommonFields.DefaultInts;

	public const int TriggerCountFieldNumber = 11;

	private int TriggerCount_;

	public const int DetachCondsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_DetachConds_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> DetachConds_ = CommonFields.DefaultInts;

	public const int ActiveCondsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_ActiveConds_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> ActiveConds_ = CommonFields.DefaultInts;

	public const int IsUniqueFieldNumber = 14;

	private int IsUnique_;

	public const int NameStrKeyFieldNumber = 15;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenBufType BufType
	{
		get
		{
			return BufType_;
		}
		set
		{
			BufType_ = value;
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
	public RepeatedField<int> P5 => P5_;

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
	public RepeatedField<int> TriggerConds => TriggerConds_;

	[DebuggerNonUserCode]
	public int TriggerCount
	{
		get
		{
			return TriggerCount_;
		}
		set
		{
			TriggerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DetachConds => DetachConds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveConds => ActiveConds_;

	[DebuggerNonUserCode]
	public int IsUnique
	{
		get
		{
			return IsUnique_;
		}
		set
		{
			IsUnique_ = value;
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
	public ConfigDataSouShenBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBufInfo(ConfigDataSouShenBufInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufType_ = p1.BufType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		P4_ = p1.P4_;
		P5_ = p1.P5_.Clone();
		P6_ = p1.P6_;
		TriggerConds_ = p1.TriggerConds_.Clone();
		TriggerCount_ = p1.TriggerCount_;
		DetachConds_ = p1.DetachConds_.Clone();
		ActiveConds_ = p1.ActiveConds_.Clone();
		IsUnique_ = p1.IsUnique_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBufInfo Clone()
	{
		return new ConfigDataSouShenBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenBufInfo p1)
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
		if (BufType != p1.BufType)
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
		if (!P5_.Equals(p1.P5_))
		{
			return false;
		}
		if (P6 != p1.P6)
		{
			return false;
		}
		if (!TriggerConds_.Equals(p1.TriggerConds_))
		{
			return false;
		}
		if (TriggerCount != p1.TriggerCount)
		{
			return false;
		}
		if (!DetachConds_.Equals(p1.DetachConds_))
		{
			return false;
		}
		if (!ActiveConds_.Equals(p1.ActiveConds_))
		{
			return false;
		}
		if (IsUnique != p1.IsUnique)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (BufType != SouShenBufType.SouShenBufType_None)
		{
			num ^= BufType.GetHashCode();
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
		num ^= P5_.GetHashCode();
		if (P6 != 0)
		{
			num ^= P6.GetHashCode();
		}
		num ^= TriggerConds_.GetHashCode();
		if (TriggerCount != 0)
		{
			num ^= TriggerCount.GetHashCode();
		}
		num ^= DetachConds_.GetHashCode();
		num ^= ActiveConds_.GetHashCode();
		if (IsUnique != 0)
		{
			num ^= IsUnique.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (BufType != SouShenBufType.SouShenBufType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)BufType);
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
		P5_.WriteTo(p1, _repeated_P5_codec);
		if (P6 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(P6);
		}
		TriggerConds_.WriteTo(p1, _repeated_TriggerConds_codec);
		if (TriggerCount != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(TriggerCount);
		}
		DetachConds_.WriteTo(p1, _repeated_DetachConds_codec);
		ActiveConds_.WriteTo(p1, _repeated_ActiveConds_codec);
		if (IsUnique != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(IsUnique);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(NameStrKey);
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
		if (BufType != SouShenBufType.SouShenBufType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BufType);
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
		num += P5_.CalculateSize(_repeated_P5_codec);
		if (P6 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P6);
		}
		num += TriggerConds_.CalculateSize(_repeated_TriggerConds_codec);
		if (TriggerCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerCount);
		}
		num += DetachConds_.CalculateSize(_repeated_DetachConds_codec);
		num += ActiveConds_.CalculateSize(_repeated_ActiveConds_codec);
		if (IsUnique != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsUnique);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenBufInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BufType != SouShenBufType.SouShenBufType_None)
		{
			BufType = p1.BufType;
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
		if (P5_ == CommonFields.DefaultInts)
		{
			P5_ = CommonFields.TempInts;
			P5_.Add(p1.P5_);
			if (P5_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P5_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P5_.Add(p1.P5_);
		}
		if (p1.P6 != 0)
		{
			P6 = p1.P6;
		}
		if (TriggerConds_ == CommonFields.DefaultInts)
		{
			TriggerConds_ = CommonFields.TempInts;
			TriggerConds_.Add(p1.TriggerConds_);
			if (TriggerConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TriggerConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TriggerConds_.Add(p1.TriggerConds_);
		}
		if (p1.TriggerCount != 0)
		{
			TriggerCount = p1.TriggerCount;
		}
		if (DetachConds_ == CommonFields.DefaultInts)
		{
			DetachConds_ = CommonFields.TempInts;
			DetachConds_.Add(p1.DetachConds_);
			if (DetachConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DetachConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DetachConds_.Add(p1.DetachConds_);
		}
		if (ActiveConds_ == CommonFields.DefaultInts)
		{
			ActiveConds_ = CommonFields.TempInts;
			ActiveConds_.Add(p1.ActiveConds_);
			if (ActiveConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActiveConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActiveConds_.Add(p1.ActiveConds_);
		}
		if (p1.IsUnique != 0)
		{
			IsUnique = p1.IsUnique;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				BufType_ = (SouShenBufType)p1.ReadEnum();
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
			case 66u:
				if (P5_ == CommonFields.DefaultInts)
				{
					P5_ = CommonFields.TempInts;
					P5_.AddEntriesFrom(p1, _repeated_P5_codec);
					if (P5_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P5_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P5_.AddEntriesFrom(p1, _repeated_P5_codec);
				}
				break;
			case 72u:
				P6 = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (TriggerConds_ == CommonFields.DefaultInts)
				{
					TriggerConds_ = CommonFields.TempInts;
					TriggerConds_.AddEntriesFrom(p1, _repeated_TriggerConds_codec);
					if (TriggerConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TriggerConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TriggerConds_.AddEntriesFrom(p1, _repeated_TriggerConds_codec);
				}
				break;
			case 88u:
				TriggerCount = p1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (DetachConds_ == CommonFields.DefaultInts)
				{
					DetachConds_ = CommonFields.TempInts;
					DetachConds_.AddEntriesFrom(p1, _repeated_DetachConds_codec);
					if (DetachConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DetachConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DetachConds_.AddEntriesFrom(p1, _repeated_DetachConds_codec);
				}
				break;
			case 104u:
			case 106u:
				if (ActiveConds_ == CommonFields.DefaultInts)
				{
					ActiveConds_ = CommonFields.TempInts;
					ActiveConds_.AddEntriesFrom(p1, _repeated_ActiveConds_codec);
					if (ActiveConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActiveConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActiveConds_.AddEntriesFrom(p1, _repeated_ActiveConds_codec);
				}
				break;
			case 112u:
				IsUnique = p1.ReadInt32();
				break;
			case 122u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
