using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenBattlePlayerCardActionInfo : IMessage<ConfigDataSouShenBattlePlayerCardActionInfo>, IMessage, IEquatable<ConfigDataSouShenBattlePlayerCardActionInfo>, IDeepCloneable<ConfigDataSouShenBattlePlayerCardActionInfo>
{
	private static readonly MessageParser<ConfigDataSouShenBattlePlayerCardActionInfo> _parser = new MessageParser<ConfigDataSouShenBattlePlayerCardActionInfo>(() => new ConfigDataSouShenBattlePlayerCardActionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActionTypeFieldNumber = 3;

	private SouShenBattlePlayerCardActionType ActionType_;

	public const int PosParamFieldNumber = 4;

	private static readonly FieldCodec<GridPosition> _repeated_PosParam_codec = FieldCodec.ForMessage(34u, GridPosition.Parser);

	private RepeatedField<GridPosition> PosParam_ = CommonFields.DefaultGridPositions;

	public const int Param1FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Param1_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Param1_ = CommonFields.DefaultInts;

	public const int Param2FieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Param2_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Param2_ = CommonFields.DefaultInts;

	public const int PosSelectTypeFieldNumber = 7;

	private SouShenCardEffectSelectType PosSelectType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenBattlePlayerCardActionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenBattlePlayerCardActionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenBattlePlayerCardActionType ActionType
	{
		get
		{
			return ActionType_;
		}
		set
		{
			ActionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> PosParam => PosParam_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param1 => Param1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param2 => Param2_;

	[DebuggerNonUserCode]
	public SouShenCardEffectSelectType PosSelectType
	{
		get
		{
			return PosSelectType_;
		}
		set
		{
			PosSelectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBattlePlayerCardActionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBattlePlayerCardActionInfo(ConfigDataSouShenBattlePlayerCardActionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActionType_ = p1.ActionType_;
		PosParam_ = p1.PosParam_.Clone();
		Param1_ = p1.Param1_.Clone();
		Param2_ = p1.Param2_.Clone();
		PosSelectType_ = p1.PosSelectType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBattlePlayerCardActionInfo Clone()
	{
		return new ConfigDataSouShenBattlePlayerCardActionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenBattlePlayerCardActionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenBattlePlayerCardActionInfo p1)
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
		if (ActionType != p1.ActionType)
		{
			return false;
		}
		if (!PosParam_.Equals(p1.PosParam_))
		{
			return false;
		}
		if (!Param1_.Equals(p1.Param1_))
		{
			return false;
		}
		if (!Param2_.Equals(p1.Param2_))
		{
			return false;
		}
		if (PosSelectType != p1.PosSelectType)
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
		if (ActionType != SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_None)
		{
			num ^= ActionType.GetHashCode();
		}
		num ^= PosParam_.GetHashCode();
		num ^= Param1_.GetHashCode();
		num ^= Param2_.GetHashCode();
		if (PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			num ^= PosSelectType.GetHashCode();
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
		if (ActionType != SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActionType);
		}
		PosParam_.WriteTo(p1, _repeated_PosParam_codec);
		Param1_.WriteTo(p1, _repeated_Param1_codec);
		Param2_.WriteTo(p1, _repeated_Param2_codec);
		if (PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)PosSelectType);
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
		if (ActionType != SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		num += PosParam_.CalculateSize(_repeated_PosParam_codec);
		num += Param1_.CalculateSize(_repeated_Param1_codec);
		num += Param2_.CalculateSize(_repeated_Param2_codec);
		if (PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PosSelectType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenBattlePlayerCardActionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActionType != SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_None)
		{
			ActionType = p1.ActionType;
		}
		if (PosParam_ == CommonFields.DefaultGridPositions)
		{
			PosParam_ = CommonFields.TempGridPositions;
			PosParam_.Add(p1.PosParam_);
			if (PosParam_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				PosParam_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			PosParam_.Add(p1.PosParam_);
		}
		if (Param1_ == CommonFields.DefaultInts)
		{
			Param1_ = CommonFields.TempInts;
			Param1_.Add(p1.Param1_);
			if (Param1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param1_.Add(p1.Param1_);
		}
		if (Param2_ == CommonFields.DefaultInts)
		{
			Param2_ = CommonFields.TempInts;
			Param2_.Add(p1.Param2_);
			if (Param2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param2_.Add(p1.Param2_);
		}
		if (p1.PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			PosSelectType = p1.PosSelectType;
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
				ActionType_ = (SouShenBattlePlayerCardActionType)p1.ReadEnum();
				break;
			case 34u:
				if (PosParam_ == CommonFields.DefaultGridPositions)
				{
					PosParam_ = CommonFields.TempGridPositions;
					PosParam_.AddEntriesFrom(p1, _repeated_PosParam_codec);
					if (PosParam_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						PosParam_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					PosParam_.AddEntriesFrom(p1, _repeated_PosParam_codec);
				}
				break;
			case 40u:
			case 42u:
				if (Param1_ == CommonFields.DefaultInts)
				{
					Param1_ = CommonFields.TempInts;
					Param1_.AddEntriesFrom(p1, _repeated_Param1_codec);
					if (Param1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param1_.AddEntriesFrom(p1, _repeated_Param1_codec);
				}
				break;
			case 48u:
			case 50u:
				if (Param2_ == CommonFields.DefaultInts)
				{
					Param2_ = CommonFields.TempInts;
					Param2_.AddEntriesFrom(p1, _repeated_Param2_codec);
					if (Param2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param2_.AddEntriesFrom(p1, _repeated_Param2_codec);
				}
				break;
			case 56u:
				PosSelectType_ = (SouShenCardEffectSelectType)p1.ReadEnum();
				break;
			}
		}
	}
}
