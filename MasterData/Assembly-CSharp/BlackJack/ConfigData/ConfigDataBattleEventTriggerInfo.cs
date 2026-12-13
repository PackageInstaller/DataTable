using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleEventTriggerInfo : IMessage<ConfigDataBattleEventTriggerInfo>, IMessage, IEquatable<ConfigDataBattleEventTriggerInfo>, IDeepCloneable<ConfigDataBattleEventTriggerInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public List<ConfigDataSceneActionGroup> TriggerSceneActionGroupList = new List<ConfigDataSceneActionGroup>();

	private static readonly MessageParser<ConfigDataBattleEventTriggerInfo> _parser = new MessageParser<ConfigDataBattleEventTriggerInfo>(() => new ConfigDataBattleEventTriggerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TriggerTypeFieldNumber = 3;

	private BattleEventTriggerType TriggerType_;

	public const int Param1FieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Param1_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Param1_ = CommonFields.DefaultInts;

	public const int Param2FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Param2_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Param2_ = CommonFields.DefaultInts;

	public const int Param3FieldNumber = 6;

	private static readonly FieldCodec<GridPosition> _repeated_Param3_codec = FieldCodec.ForMessage(50u, GridPosition.Parser);

	private RepeatedField<GridPosition> Param3_ = CommonFields.DefaultGridPositions;

	public const int Param4FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Param4_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Param4_ = CommonFields.DefaultInts;

	public const int SceneActionGroupIdLstFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_SceneActionGroupIdLst_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> SceneActionGroupIdLst_ = CommonFields.DefaultInts;

	public const int SceneActionGroupWtLstFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SceneActionGroupWtLst_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> SceneActionGroupWtLst_ = CommonFields.DefaultInts;

	public const int CanRepeatFieldNumber = 10;

	private bool CanRepeat_;

	public const int Param5FieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_Param5_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> Param5_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleEventTriggerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleEventTriggerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleEventTriggerType TriggerType
	{
		get
		{
			return TriggerType_;
		}
		set
		{
			TriggerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Param1 => Param1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param2 => Param2_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> Param3 => Param3_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param4 => Param4_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SceneActionGroupIdLst => SceneActionGroupIdLst_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SceneActionGroupWtLst => SceneActionGroupWtLst_;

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
	public RepeatedField<int> Param5 => Param5_;

	[DebuggerNonUserCode]
	public ConfigDataBattleEventTriggerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleEventTriggerInfo(ConfigDataBattleEventTriggerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TriggerType_ = _1.TriggerType_;
		Param1_ = _1.Param1_.Clone();
		Param2_ = _1.Param2_.Clone();
		Param3_ = _1.Param3_.Clone();
		Param4_ = _1.Param4_.Clone();
		SceneActionGroupIdLst_ = _1.SceneActionGroupIdLst_.Clone();
		SceneActionGroupWtLst_ = _1.SceneActionGroupWtLst_.Clone();
		CanRepeat_ = _1.CanRepeat_;
		Param5_ = _1.Param5_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleEventTriggerInfo Clone()
	{
		return new ConfigDataBattleEventTriggerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleEventTriggerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleEventTriggerInfo _1)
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
		if (TriggerType != _1.TriggerType)
		{
			return false;
		}
		if (!Param1_.Equals(_1.Param1_))
		{
			return false;
		}
		if (!Param2_.Equals(_1.Param2_))
		{
			return false;
		}
		if (!Param3_.Equals(_1.Param3_))
		{
			return false;
		}
		if (!Param4_.Equals(_1.Param4_))
		{
			return false;
		}
		if (!SceneActionGroupIdLst_.Equals(_1.SceneActionGroupIdLst_))
		{
			return false;
		}
		if (!SceneActionGroupWtLst_.Equals(_1.SceneActionGroupWtLst_))
		{
			return false;
		}
		if (CanRepeat != _1.CanRepeat)
		{
			return false;
		}
		if (!Param5_.Equals(_1.Param5_))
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
		if (TriggerType != BattleEventTriggerType.BattleEventTriggerType_None)
		{
			num ^= TriggerType.GetHashCode();
		}
		num ^= Param1_.GetHashCode();
		num ^= Param2_.GetHashCode();
		num ^= Param3_.GetHashCode();
		num ^= Param4_.GetHashCode();
		num ^= SceneActionGroupIdLst_.GetHashCode();
		num ^= SceneActionGroupWtLst_.GetHashCode();
		if (CanRepeat)
		{
			num ^= CanRepeat.GetHashCode();
		}
		num ^= Param5_.GetHashCode();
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
		if (TriggerType != BattleEventTriggerType.BattleEventTriggerType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TriggerType);
		}
		Param1_.WriteTo(_1, _repeated_Param1_codec);
		Param2_.WriteTo(_1, _repeated_Param2_codec);
		Param3_.WriteTo(_1, _repeated_Param3_codec);
		Param4_.WriteTo(_1, _repeated_Param4_codec);
		SceneActionGroupIdLst_.WriteTo(_1, _repeated_SceneActionGroupIdLst_codec);
		SceneActionGroupWtLst_.WriteTo(_1, _repeated_SceneActionGroupWtLst_codec);
		if (CanRepeat)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(CanRepeat);
		}
		Param5_.WriteTo(_1, _repeated_Param5_codec);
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
		if (TriggerType != BattleEventTriggerType.BattleEventTriggerType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerType);
		}
		num += Param1_.CalculateSize(_repeated_Param1_codec);
		num += Param2_.CalculateSize(_repeated_Param2_codec);
		num += Param3_.CalculateSize(_repeated_Param3_codec);
		num += Param4_.CalculateSize(_repeated_Param4_codec);
		num += SceneActionGroupIdLst_.CalculateSize(_repeated_SceneActionGroupIdLst_codec);
		num += SceneActionGroupWtLst_.CalculateSize(_repeated_SceneActionGroupWtLst_codec);
		if (CanRepeat)
		{
			num += 2;
		}
		num += Param5_.CalculateSize(_repeated_Param5_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleEventTriggerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TriggerType != BattleEventTriggerType.BattleEventTriggerType_None)
		{
			TriggerType = _1.TriggerType;
		}
		if (Param1_ == CommonFields.DefaultInts)
		{
			Param1_ = CommonFields.TempInts;
			Param1_.Add(_1.Param1_);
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
			Param1_.Add(_1.Param1_);
		}
		if (Param2_ == CommonFields.DefaultInts)
		{
			Param2_ = CommonFields.TempInts;
			Param2_.Add(_1.Param2_);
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
			Param2_.Add(_1.Param2_);
		}
		if (Param3_ == CommonFields.DefaultGridPositions)
		{
			Param3_ = CommonFields.TempGridPositions;
			Param3_.Add(_1.Param3_);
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
			Param3_.Add(_1.Param3_);
		}
		if (Param4_ == CommonFields.DefaultInts)
		{
			Param4_ = CommonFields.TempInts;
			Param4_.Add(_1.Param4_);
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
			Param4_.Add(_1.Param4_);
		}
		if (SceneActionGroupIdLst_ == CommonFields.DefaultInts)
		{
			SceneActionGroupIdLst_ = CommonFields.TempInts;
			SceneActionGroupIdLst_.Add(_1.SceneActionGroupIdLst_);
			if (SceneActionGroupIdLst_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SceneActionGroupIdLst_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SceneActionGroupIdLst_.Add(_1.SceneActionGroupIdLst_);
		}
		if (SceneActionGroupWtLst_ == CommonFields.DefaultInts)
		{
			SceneActionGroupWtLst_ = CommonFields.TempInts;
			SceneActionGroupWtLst_.Add(_1.SceneActionGroupWtLst_);
			if (SceneActionGroupWtLst_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SceneActionGroupWtLst_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SceneActionGroupWtLst_.Add(_1.SceneActionGroupWtLst_);
		}
		if (_1.CanRepeat)
		{
			CanRepeat = _1.CanRepeat;
		}
		if (Param5_ == CommonFields.DefaultInts)
		{
			Param5_ = CommonFields.TempInts;
			Param5_.Add(_1.Param5_);
			if (Param5_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param5_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param5_.Add(_1.Param5_);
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
				TriggerType_ = (BattleEventTriggerType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Param1_ == CommonFields.DefaultInts)
				{
					Param1_ = CommonFields.TempInts;
					Param1_.AddEntriesFrom(_1, _repeated_Param1_codec);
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
					Param1_.AddEntriesFrom(_1, _repeated_Param1_codec);
				}
				break;
			case 40u:
			case 42u:
				if (Param2_ == CommonFields.DefaultInts)
				{
					Param2_ = CommonFields.TempInts;
					Param2_.AddEntriesFrom(_1, _repeated_Param2_codec);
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
					Param2_.AddEntriesFrom(_1, _repeated_Param2_codec);
				}
				break;
			case 50u:
				if (Param3_ == CommonFields.DefaultGridPositions)
				{
					Param3_ = CommonFields.TempGridPositions;
					Param3_.AddEntriesFrom(_1, _repeated_Param3_codec);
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
					Param3_.AddEntriesFrom(_1, _repeated_Param3_codec);
				}
				break;
			case 56u:
			case 58u:
				if (Param4_ == CommonFields.DefaultInts)
				{
					Param4_ = CommonFields.TempInts;
					Param4_.AddEntriesFrom(_1, _repeated_Param4_codec);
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
					Param4_.AddEntriesFrom(_1, _repeated_Param4_codec);
				}
				break;
			case 64u:
			case 66u:
				if (SceneActionGroupIdLst_ == CommonFields.DefaultInts)
				{
					SceneActionGroupIdLst_ = CommonFields.TempInts;
					SceneActionGroupIdLst_.AddEntriesFrom(_1, _repeated_SceneActionGroupIdLst_codec);
					if (SceneActionGroupIdLst_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SceneActionGroupIdLst_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SceneActionGroupIdLst_.AddEntriesFrom(_1, _repeated_SceneActionGroupIdLst_codec);
				}
				break;
			case 72u:
			case 74u:
				if (SceneActionGroupWtLst_ == CommonFields.DefaultInts)
				{
					SceneActionGroupWtLst_ = CommonFields.TempInts;
					SceneActionGroupWtLst_.AddEntriesFrom(_1, _repeated_SceneActionGroupWtLst_codec);
					if (SceneActionGroupWtLst_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SceneActionGroupWtLst_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SceneActionGroupWtLst_.AddEntriesFrom(_1, _repeated_SceneActionGroupWtLst_codec);
				}
				break;
			case 80u:
				CanRepeat = _1.ReadBool();
				break;
			case 88u:
			case 90u:
				if (Param5_ == CommonFields.DefaultInts)
				{
					Param5_ = CommonFields.TempInts;
					Param5_.AddEntriesFrom(_1, _repeated_Param5_codec);
					if (Param5_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param5_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param5_.AddEntriesFrom(_1, _repeated_Param5_codec);
				}
				break;
			}
		}
	}
}
