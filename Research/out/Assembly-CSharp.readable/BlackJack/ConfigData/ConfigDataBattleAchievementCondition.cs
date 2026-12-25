using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleAchievementCondition : IMessage<ConfigDataBattleAchievementCondition>, IMessage, IEquatable<ConfigDataBattleAchievementCondition>, IDeepCloneable<ConfigDataBattleAchievementCondition>
{
	private static readonly MessageParser<ConfigDataBattleAchievementCondition> _parser = new MessageParser<ConfigDataBattleAchievementCondition>(() => new ConfigDataBattleAchievementCondition());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditionTypeFieldNumber = 3;

	private BattleAchievementConditionType ConditionType_;

	public const int ConditionParam1FieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ConditionParam1_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ConditionParam1_ = CommonFields.DefaultInts;

	public const int ConditionParam2FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ConditionParam2_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ConditionParam2_ = CommonFields.DefaultInts;

	public const int ConditionParam3FieldNumber = 6;

	private static readonly FieldCodec<GridPosition> _repeated_ConditionParam3_codec = FieldCodec.ForMessage(50u, GridPosition.Parser);

	private RepeatedField<GridPosition> ConditionParam3_ = CommonFields.DefaultGridPositions;

	public const int ConditionParam4FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ConditionParam4_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ConditionParam4_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleAchievementCondition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleAchievementConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleAchievementConditionType ConditionType
	{
		get
		{
			return ConditionType_;
		}
		set
		{
			ConditionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ConditionParam1 => ConditionParam1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ConditionParam2 => ConditionParam2_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> ConditionParam3 => ConditionParam3_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ConditionParam4 => ConditionParam4_;

	[DebuggerNonUserCode]
	public ConfigDataBattleAchievementCondition()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAchievementCondition(ConfigDataBattleAchievementCondition p1)
		: this()
	{
		ID_ = p1.ID_;
		ConditionType_ = p1.ConditionType_;
		ConditionParam1_ = p1.ConditionParam1_.Clone();
		ConditionParam2_ = p1.ConditionParam2_.Clone();
		ConditionParam3_ = p1.ConditionParam3_.Clone();
		ConditionParam4_ = p1.ConditionParam4_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAchievementCondition Clone()
	{
		return new ConfigDataBattleAchievementCondition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleAchievementCondition);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAchievementCondition p1)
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
		if (ConditionType != p1.ConditionType)
		{
			return false;
		}
		if (!ConditionParam1_.Equals(p1.ConditionParam1_))
		{
			return false;
		}
		if (!ConditionParam2_.Equals(p1.ConditionParam2_))
		{
			return false;
		}
		if (!ConditionParam3_.Equals(p1.ConditionParam3_))
		{
			return false;
		}
		if (!ConditionParam4_.Equals(p1.ConditionParam4_))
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
		if (ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_None)
		{
			num ^= ConditionType.GetHashCode();
		}
		num ^= ConditionParam1_.GetHashCode();
		num ^= ConditionParam2_.GetHashCode();
		num ^= ConditionParam3_.GetHashCode();
		num ^= ConditionParam4_.GetHashCode();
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
		if (ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ConditionType);
		}
		ConditionParam1_.WriteTo(p1, _repeated_ConditionParam1_codec);
		ConditionParam2_.WriteTo(p1, _repeated_ConditionParam2_codec);
		ConditionParam3_.WriteTo(p1, _repeated_ConditionParam3_codec);
		ConditionParam4_.WriteTo(p1, _repeated_ConditionParam4_codec);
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
		if (ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ConditionType);
		}
		num += ConditionParam1_.CalculateSize(_repeated_ConditionParam1_codec);
		num += ConditionParam2_.CalculateSize(_repeated_ConditionParam2_codec);
		num += ConditionParam3_.CalculateSize(_repeated_ConditionParam3_codec);
		num += ConditionParam4_.CalculateSize(_repeated_ConditionParam4_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleAchievementCondition p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_None)
		{
			ConditionType = p1.ConditionType;
		}
		if (ConditionParam1_ == CommonFields.DefaultInts)
		{
			ConditionParam1_ = CommonFields.TempInts;
			ConditionParam1_.Add(p1.ConditionParam1_);
			if (ConditionParam1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ConditionParam1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ConditionParam1_.Add(p1.ConditionParam1_);
		}
		if (ConditionParam2_ == CommonFields.DefaultInts)
		{
			ConditionParam2_ = CommonFields.TempInts;
			ConditionParam2_.Add(p1.ConditionParam2_);
			if (ConditionParam2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ConditionParam2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ConditionParam2_.Add(p1.ConditionParam2_);
		}
		if (ConditionParam3_ == CommonFields.DefaultGridPositions)
		{
			ConditionParam3_ = CommonFields.TempGridPositions;
			ConditionParam3_.Add(p1.ConditionParam3_);
			if (ConditionParam3_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				ConditionParam3_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			ConditionParam3_.Add(p1.ConditionParam3_);
		}
		if (ConditionParam4_ == CommonFields.DefaultInts)
		{
			ConditionParam4_ = CommonFields.TempInts;
			ConditionParam4_.Add(p1.ConditionParam4_);
			if (ConditionParam4_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ConditionParam4_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ConditionParam4_.Add(p1.ConditionParam4_);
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
				ConditionType_ = (BattleAchievementConditionType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ConditionParam1_ == CommonFields.DefaultInts)
				{
					ConditionParam1_ = CommonFields.TempInts;
					ConditionParam1_.AddEntriesFrom(p1, _repeated_ConditionParam1_codec);
					if (ConditionParam1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ConditionParam1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ConditionParam1_.AddEntriesFrom(p1, _repeated_ConditionParam1_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ConditionParam2_ == CommonFields.DefaultInts)
				{
					ConditionParam2_ = CommonFields.TempInts;
					ConditionParam2_.AddEntriesFrom(p1, _repeated_ConditionParam2_codec);
					if (ConditionParam2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ConditionParam2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ConditionParam2_.AddEntriesFrom(p1, _repeated_ConditionParam2_codec);
				}
				break;
			case 50u:
				if (ConditionParam3_ == CommonFields.DefaultGridPositions)
				{
					ConditionParam3_ = CommonFields.TempGridPositions;
					ConditionParam3_.AddEntriesFrom(p1, _repeated_ConditionParam3_codec);
					if (ConditionParam3_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						ConditionParam3_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					ConditionParam3_.AddEntriesFrom(p1, _repeated_ConditionParam3_codec);
				}
				break;
			case 56u:
			case 58u:
				if (ConditionParam4_ == CommonFields.DefaultInts)
				{
					ConditionParam4_ = CommonFields.TempInts;
					ConditionParam4_.AddEntriesFrom(p1, _repeated_ConditionParam4_codec);
					if (ConditionParam4_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ConditionParam4_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ConditionParam4_.AddEntriesFrom(p1, _repeated_ConditionParam4_codec);
				}
				break;
			}
		}
	}
}
