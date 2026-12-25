using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleWinConditionInfo : IMessage<ConfigDataBattleWinConditionInfo>, IMessage, IEquatable<ConfigDataBattleWinConditionInfo>, IDeepCloneable<ConfigDataBattleWinConditionInfo>
{
	private static readonly MessageParser<ConfigDataBattleWinConditionInfo> _parser = new MessageParser<ConfigDataBattleWinConditionInfo>(() => new ConfigDataBattleWinConditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WinConditionTypeFieldNumber = 3;

	private BattleWinConditionType WinConditionType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	public const int Param2FieldNumber = 5;

	private int Param2_;

	public const int Param3FieldNumber = 6;

	private static readonly FieldCodec<GridPosition> _repeated_Param3_codec = FieldCodec.ForMessage(50u, GridPosition.Parser);

	private RepeatedField<GridPosition> Param3_ = CommonFields.DefaultGridPositions;

	public const int Param4FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Param4_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Param4_ = CommonFields.DefaultInts;

	public const int PartialWinFieldNumber = 8;

	private int PartialWin_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleWinConditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleWinConditionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleWinConditionType WinConditionType
	{
		get
		{
			return WinConditionType_;
		}
		set
		{
			WinConditionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> Param3 => Param3_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param4 => Param4_;

	[DebuggerNonUserCode]
	public int PartialWin
	{
		get
		{
			return PartialWin_;
		}
		set
		{
			PartialWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleWinConditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleWinConditionInfo(ConfigDataBattleWinConditionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		WinConditionType_ = p1.WinConditionType_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		Param3_ = p1.Param3_.Clone();
		Param4_ = p1.Param4_.Clone();
		PartialWin_ = p1.PartialWin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleWinConditionInfo Clone()
	{
		return new ConfigDataBattleWinConditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleWinConditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleWinConditionInfo p1)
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
		if (WinConditionType != p1.WinConditionType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		if (!Param3_.Equals(p1.Param3_))
		{
			return false;
		}
		if (!Param4_.Equals(p1.Param4_))
		{
			return false;
		}
		if (PartialWin != p1.PartialWin)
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
		if (WinConditionType != BattleWinConditionType.BattleWinConditionType_None)
		{
			num ^= WinConditionType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		num ^= Param3_.GetHashCode();
		num ^= Param4_.GetHashCode();
		if (PartialWin != 0)
		{
			num ^= PartialWin.GetHashCode();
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
		if (WinConditionType != BattleWinConditionType.BattleWinConditionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)WinConditionType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Param2);
		}
		Param3_.WriteTo(p1, _repeated_Param3_codec);
		Param4_.WriteTo(p1, _repeated_Param4_codec);
		if (PartialWin != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PartialWin);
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
		if (WinConditionType != BattleWinConditionType.BattleWinConditionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WinConditionType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		num += Param3_.CalculateSize(_repeated_Param3_codec);
		num += Param4_.CalculateSize(_repeated_Param4_codec);
		if (PartialWin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartialWin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleWinConditionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.WinConditionType != BattleWinConditionType.BattleWinConditionType_None)
		{
			WinConditionType = p1.WinConditionType;
		}
		if (p1.Param1 != 0)
		{
			Param1 = p1.Param1;
		}
		if (p1.Param2 != 0)
		{
			Param2 = p1.Param2;
		}
		if (Param3_ == CommonFields.DefaultGridPositions)
		{
			Param3_ = CommonFields.TempGridPositions;
			Param3_.Add(p1.Param3_);
			if (Param3_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				Param3_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			Param3_.Add(p1.Param3_);
		}
		if (Param4_ == CommonFields.DefaultInts)
		{
			Param4_ = CommonFields.TempInts;
			Param4_.Add(p1.Param4_);
			if (Param4_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param4_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param4_.Add(p1.Param4_);
		}
		if (p1.PartialWin != 0)
		{
			PartialWin = p1.PartialWin;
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
				WinConditionType_ = (BattleWinConditionType)p1.ReadEnum();
				break;
			case 32u:
				Param1 = p1.ReadInt32();
				break;
			case 40u:
				Param2 = p1.ReadInt32();
				break;
			case 50u:
				if (Param3_ == CommonFields.DefaultGridPositions)
				{
					Param3_ = CommonFields.TempGridPositions;
					Param3_.AddEntriesFrom(p1, _repeated_Param3_codec);
					if (Param3_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						Param3_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					Param3_.AddEntriesFrom(p1, _repeated_Param3_codec);
				}
				break;
			case 56u:
			case 58u:
				if (Param4_ == CommonFields.DefaultInts)
				{
					Param4_ = CommonFields.TempInts;
					Param4_.AddEntriesFrom(p1, _repeated_Param4_codec);
					if (Param4_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param4_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param4_.AddEntriesFrom(p1, _repeated_Param4_codec);
				}
				break;
			case 64u:
				PartialWin = p1.ReadInt32();
				break;
			}
		}
	}
}
