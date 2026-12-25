using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleStatCondInfo : IMessage<ConfigDataBattleStatCondInfo>, IMessage, IEquatable<ConfigDataBattleStatCondInfo>, IDeepCloneable<ConfigDataBattleStatCondInfo>
{
	private static readonly MessageParser<ConfigDataBattleStatCondInfo> _parser = new MessageParser<ConfigDataBattleStatCondInfo>(() => new ConfigDataBattleStatCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditonTypeFieldNumber = 3;

	private BattleStatCondType ConditonType_;

	public const int P1FieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_P1_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> P1_ = CommonFields.DefaultInts;

	public const int P2FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_P2_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> P2_ = CommonFields.DefaultInts;

	public const int P3FieldNumber = 6;

	private static readonly FieldCodec<GridPosition> _repeated_P3_codec = FieldCodec.ForMessage(50u, GridPosition.Parser);

	private RepeatedField<GridPosition> P3_ = CommonFields.DefaultGridPositions;

	public const int CanRepeatFieldNumber = 7;

	private bool CanRepeat_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleStatCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleStatCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleStatCondType ConditonType
	{
		get
		{
			return ConditonType_;
		}
		set
		{
			ConditonType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> P1 => P1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> P2 => P2_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> P3 => P3_;

	[DebuggerNonUserCode]
	public bool CanRepeat
	{
		get
		{
			return CanRepeat_;
		}
		set
		{
			CanRepeat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStatCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStatCondInfo(ConfigDataBattleStatCondInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ConditonType_ = p1.ConditonType_;
		P1_ = p1.P1_.Clone();
		P2_ = p1.P2_.Clone();
		P3_ = p1.P3_.Clone();
		CanRepeat_ = p1.CanRepeat_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStatCondInfo Clone()
	{
		return new ConfigDataBattleStatCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleStatCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleStatCondInfo p1)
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
		if (ConditonType != p1.ConditonType)
		{
			return false;
		}
		if (!P1_.Equals(p1.P1_))
		{
			return false;
		}
		if (!P2_.Equals(p1.P2_))
		{
			return false;
		}
		if (!P3_.Equals(p1.P3_))
		{
			return false;
		}
		if (CanRepeat != p1.CanRepeat)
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
		if (ConditonType != BattleStatCondType.BattleStatCondType_None)
		{
			num ^= ConditonType.GetHashCode();
		}
		num ^= P1_.GetHashCode();
		num ^= P2_.GetHashCode();
		num ^= P3_.GetHashCode();
		if (CanRepeat)
		{
			num ^= CanRepeat.GetHashCode();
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
		if (ConditonType != BattleStatCondType.BattleStatCondType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ConditonType);
		}
		P1_.WriteTo(p1, _repeated_P1_codec);
		P2_.WriteTo(p1, _repeated_P2_codec);
		P3_.WriteTo(p1, _repeated_P3_codec);
		if (CanRepeat)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(CanRepeat);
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
		if (ConditonType != BattleStatCondType.BattleStatCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ConditonType);
		}
		num += P1_.CalculateSize(_repeated_P1_codec);
		num += P2_.CalculateSize(_repeated_P2_codec);
		num += P3_.CalculateSize(_repeated_P3_codec);
		if (CanRepeat)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleStatCondInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ConditonType != BattleStatCondType.BattleStatCondType_None)
		{
			ConditonType = p1.ConditonType;
		}
		if (P1_ == CommonFields.DefaultInts)
		{
			P1_ = CommonFields.TempInts;
			P1_.Add(p1.P1_);
			if (P1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P1_.Add(p1.P1_);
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
		if (P3_ == CommonFields.DefaultGridPositions)
		{
			P3_ = CommonFields.TempGridPositions;
			P3_.Add(p1.P3_);
			if (P3_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				P3_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			P3_.Add(p1.P3_);
		}
		if (p1.CanRepeat)
		{
			CanRepeat = p1.CanRepeat;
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
				ConditonType_ = (BattleStatCondType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (P1_ == CommonFields.DefaultInts)
				{
					P1_ = CommonFields.TempInts;
					P1_.AddEntriesFrom(p1, _repeated_P1_codec);
					if (P1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P1_.AddEntriesFrom(p1, _repeated_P1_codec);
				}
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
			case 50u:
				if (P3_ == CommonFields.DefaultGridPositions)
				{
					P3_ = CommonFields.TempGridPositions;
					P3_.AddEntriesFrom(p1, _repeated_P3_codec);
					if (P3_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						P3_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					P3_.AddEntriesFrom(p1, _repeated_P3_codec);
				}
				break;
			case 56u:
				CanRepeat = p1.ReadBool();
				break;
			}
		}
	}
}
