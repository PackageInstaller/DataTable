using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneFacilitieFormationInfo : IMessage<ConfigDataBattleSceneFacilitieFormationInfo>, IMessage, IEquatable<ConfigDataBattleSceneFacilitieFormationInfo>, IDeepCloneable<ConfigDataBattleSceneFacilitieFormationInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneFacilitieFormationInfo> _parser = new MessageParser<ConfigDataBattleSceneFacilitieFormationInfo>(() => new ConfigDataBattleSceneFacilitieFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackFacilitieListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AttackFacilitieList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AttackFacilitieList_ = CommonFields.DefaultInts;

	public const int DefendFacilitieListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DefendFacilitieList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DefendFacilitieList_ = CommonFields.DefaultInts;

	public const int AttackAreaForFacilitieFieldNumber = 5;

	private static readonly FieldCodec<GridPosition> _repeated_AttackAreaForFacilitie_codec = FieldCodec.ForMessage(42u, GridPosition.Parser);

	private RepeatedField<GridPosition> AttackAreaForFacilitie_ = CommonFields.DefaultGridPositions;

	public const int DefendAreaForFacilitieFieldNumber = 6;

	private static readonly FieldCodec<GridPosition> _repeated_DefendAreaForFacilitie_codec = FieldCodec.ForMessage(50u, GridPosition.Parser);

	private RepeatedField<GridPosition> DefendAreaForFacilitie_ = CommonFields.DefaultGridPositions;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneFacilitieFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneFacilitieFormationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AttackFacilitieList => AttackFacilitieList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendFacilitieList => DefendFacilitieList_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> AttackAreaForFacilitie => AttackAreaForFacilitie_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> DefendAreaForFacilitie => DefendAreaForFacilitie_;

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneFacilitieFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneFacilitieFormationInfo(ConfigDataBattleSceneFacilitieFormationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AttackFacilitieList_ = _1.AttackFacilitieList_.Clone();
		DefendFacilitieList_ = _1.DefendFacilitieList_.Clone();
		AttackAreaForFacilitie_ = _1.AttackAreaForFacilitie_.Clone();
		DefendAreaForFacilitie_ = _1.DefendAreaForFacilitie_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneFacilitieFormationInfo Clone()
	{
		return new ConfigDataBattleSceneFacilitieFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneFacilitieFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneFacilitieFormationInfo _1)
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
		if (!AttackFacilitieList_.Equals(_1.AttackFacilitieList_))
		{
			return false;
		}
		if (!DefendFacilitieList_.Equals(_1.DefendFacilitieList_))
		{
			return false;
		}
		if (!AttackAreaForFacilitie_.Equals(_1.AttackAreaForFacilitie_))
		{
			return false;
		}
		if (!DefendAreaForFacilitie_.Equals(_1.DefendAreaForFacilitie_))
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
		num ^= AttackFacilitieList_.GetHashCode();
		num ^= DefendFacilitieList_.GetHashCode();
		num ^= AttackAreaForFacilitie_.GetHashCode();
		num ^= DefendAreaForFacilitie_.GetHashCode();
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
		AttackFacilitieList_.WriteTo(_1, _repeated_AttackFacilitieList_codec);
		DefendFacilitieList_.WriteTo(_1, _repeated_DefendFacilitieList_codec);
		AttackAreaForFacilitie_.WriteTo(_1, _repeated_AttackAreaForFacilitie_codec);
		DefendAreaForFacilitie_.WriteTo(_1, _repeated_DefendAreaForFacilitie_codec);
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
		num += AttackFacilitieList_.CalculateSize(_repeated_AttackFacilitieList_codec);
		num += DefendFacilitieList_.CalculateSize(_repeated_DefendFacilitieList_codec);
		num += AttackAreaForFacilitie_.CalculateSize(_repeated_AttackAreaForFacilitie_codec);
		num += DefendAreaForFacilitie_.CalculateSize(_repeated_DefendAreaForFacilitie_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneFacilitieFormationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AttackFacilitieList_ == CommonFields.DefaultInts)
		{
			AttackFacilitieList_ = CommonFields.TempInts;
			AttackFacilitieList_.Add(_1.AttackFacilitieList_);
			if (AttackFacilitieList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackFacilitieList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackFacilitieList_.Add(_1.AttackFacilitieList_);
		}
		if (DefendFacilitieList_ == CommonFields.DefaultInts)
		{
			DefendFacilitieList_ = CommonFields.TempInts;
			DefendFacilitieList_.Add(_1.DefendFacilitieList_);
			if (DefendFacilitieList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendFacilitieList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendFacilitieList_.Add(_1.DefendFacilitieList_);
		}
		if (AttackAreaForFacilitie_ == CommonFields.DefaultGridPositions)
		{
			AttackAreaForFacilitie_ = CommonFields.TempGridPositions;
			AttackAreaForFacilitie_.Add(_1.AttackAreaForFacilitie_);
			if (AttackAreaForFacilitie_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				AttackAreaForFacilitie_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			AttackAreaForFacilitie_.Add(_1.AttackAreaForFacilitie_);
		}
		if (DefendAreaForFacilitie_ == CommonFields.DefaultGridPositions)
		{
			DefendAreaForFacilitie_ = CommonFields.TempGridPositions;
			DefendAreaForFacilitie_.Add(_1.DefendAreaForFacilitie_);
			if (DefendAreaForFacilitie_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				DefendAreaForFacilitie_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			DefendAreaForFacilitie_.Add(_1.DefendAreaForFacilitie_);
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
			case 26u:
				if (AttackFacilitieList_ == CommonFields.DefaultInts)
				{
					AttackFacilitieList_ = CommonFields.TempInts;
					AttackFacilitieList_.AddEntriesFrom(_1, _repeated_AttackFacilitieList_codec);
					if (AttackFacilitieList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackFacilitieList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackFacilitieList_.AddEntriesFrom(_1, _repeated_AttackFacilitieList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DefendFacilitieList_ == CommonFields.DefaultInts)
				{
					DefendFacilitieList_ = CommonFields.TempInts;
					DefendFacilitieList_.AddEntriesFrom(_1, _repeated_DefendFacilitieList_codec);
					if (DefendFacilitieList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendFacilitieList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendFacilitieList_.AddEntriesFrom(_1, _repeated_DefendFacilitieList_codec);
				}
				break;
			case 42u:
				if (AttackAreaForFacilitie_ == CommonFields.DefaultGridPositions)
				{
					AttackAreaForFacilitie_ = CommonFields.TempGridPositions;
					AttackAreaForFacilitie_.AddEntriesFrom(_1, _repeated_AttackAreaForFacilitie_codec);
					if (AttackAreaForFacilitie_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						AttackAreaForFacilitie_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					AttackAreaForFacilitie_.AddEntriesFrom(_1, _repeated_AttackAreaForFacilitie_codec);
				}
				break;
			case 50u:
				if (DefendAreaForFacilitie_ == CommonFields.DefaultGridPositions)
				{
					DefendAreaForFacilitie_ = CommonFields.TempGridPositions;
					DefendAreaForFacilitie_.AddEntriesFrom(_1, _repeated_DefendAreaForFacilitie_codec);
					if (DefendAreaForFacilitie_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						DefendAreaForFacilitie_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					DefendAreaForFacilitie_.AddEntriesFrom(_1, _repeated_DefendAreaForFacilitie_codec);
				}
				break;
			}
		}
	}
}
