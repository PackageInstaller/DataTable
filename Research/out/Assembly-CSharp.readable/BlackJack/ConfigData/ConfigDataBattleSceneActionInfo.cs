using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneActionInfo : IMessage<ConfigDataBattleSceneActionInfo>, IMessage, IEquatable<ConfigDataBattleSceneActionInfo>, IDeepCloneable<ConfigDataBattleSceneActionInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneActionInfo> _parser = new MessageParser<ConfigDataBattleSceneActionInfo>(() => new ConfigDataBattleSceneActionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int ActionTypeFieldNumber = 4;

	private BattleSceneActionType ActionType_;

	public const int Param1FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Param1_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Param1_ = CommonFields.DefaultInts;

	public const int Param2FieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Param2_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Param2_ = CommonFields.DefaultInts;

	public const int Param3FieldNumber = 7;

	private static readonly FieldCodec<GridPosition> _repeated_Param3_codec = FieldCodec.ForMessage(58u, GridPosition.Parser);

	private RepeatedField<GridPosition> Param3_ = CommonFields.DefaultGridPositions;

	public const int Param4FieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Param4_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Param4_ = CommonFields.DefaultInts;

	public const int Param5FieldNumber = 9;

	private string Param5_ = "";

	public const int Param6FieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_Param6_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> Param6_ = CommonFields.DefaultInts;

	public const int Param7FieldNumber = 11;

	private static readonly FieldCodec<GridPosition> _repeated_Param7_codec = FieldCodec.ForMessage(90u, GridPosition.Parser);

	private RepeatedField<GridPosition> Param7_ = CommonFields.DefaultGridPositions;

	public const int Param8FieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_Param8_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> Param8_ = CommonFields.DefaultInts;

	public const int Param9FieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_Param9_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> Param9_ = CommonFields.DefaultInts;

	public const int Param10FieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_Param10_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> Param10_ = CommonFields.DefaultInts;

	public const int Param11FieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_Param11_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> Param11_ = CommonFields.DefaultInts;

	public const int Param12FieldNumber = 16;

	private int Param12_;

	public const int Param13FieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_Param13_codec = FieldCodec.ForInt32(138u);

	private RepeatedField<int> Param13_ = CommonFields.DefaultInts;

	public const int SkipCondIdFieldNumber = 18;

	private int SkipCondId_;

	public const int ActionSoundNameFieldNumber = 19;

	private string ActionSoundName_ = "";

	public const int Param14FieldNumber = 20;

	private string Param14_ = "";

	public const int Param15FieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_Param15_codec = FieldCodec.ForInt32(170u);

	private RepeatedField<int> Param15_ = CommonFields.DefaultInts;

	public const int Param16FieldNumber = 22;

	private static readonly FieldCodec<GridPosition> _repeated_Param16_codec = FieldCodec.ForMessage(178u, GridPosition.Parser);

	private RepeatedField<GridPosition> Param16_ = CommonFields.DefaultGridPositions;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneActionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneActionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleSceneActionType ActionType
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
	public RepeatedField<int> Param1 => Param1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param2 => Param2_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> Param3 => Param3_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param4 => Param4_;

	[DebuggerNonUserCode]
	public string Param5
	{
		get
		{
			return Param5_;
		}
		set
		{
			Param5_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Param6 => Param6_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> Param7 => Param7_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param8 => Param8_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param9 => Param9_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param10 => Param10_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Param11 => Param11_;

	[DebuggerNonUserCode]
	public int Param12
	{
		get
		{
			return Param12_;
		}
		set
		{
			Param12_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Param13 => Param13_;

	[DebuggerNonUserCode]
	public int SkipCondId
	{
		get
		{
			return SkipCondId_;
		}
		set
		{
			SkipCondId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ActionSoundName
	{
		get
		{
			return ActionSoundName_;
		}
		set
		{
			ActionSoundName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Param14
	{
		get
		{
			return Param14_;
		}
		set
		{
			Param14_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Param15 => Param15_;

	[DebuggerNonUserCode]
	public RepeatedField<GridPosition> Param16 => Param16_;

	public int GetParam1OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(1, p1, p2);
	}

	public int GetParam2OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(2, p1, p2);
	}

	public int GetParam4OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(4, p1, p2);
	}

	public int GetParam6OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(6, p1, p2);
	}

	public int GetParam8OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(8, p1, p2);
	}

	public int GetParam9OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(9, p1, p2);
	}

	public int GetParam10OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(10, p1, p2);
	}

	public int GetParam11OrDefault(int p1, int p2 = 0)
	{
		return GetIntParamOrDefault(11, p1, p2);
	}

	private int GetIntParamOrDefault(int p1, int p2, int p3 = 0)
	{
		IList<int> list = null;
		list = p1 switch
		{
			1 => (IList<int>)Param1, 
			2 => Param2, 
			4 => Param4, 
			6 => Param6, 
			8 => Param8, 
			9 => Param9, 
			10 => Param10, 
			11 => Param11, 
			_ => throw new NotImplementedException(), 
		};
		if (list.Count > p2)
		{
			return list.get_Item(p2);
		}
		return p3;
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionInfo(ConfigDataBattleSceneActionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		ActionType_ = p1.ActionType_;
		Param1_ = p1.Param1_.Clone();
		Param2_ = p1.Param2_.Clone();
		Param3_ = p1.Param3_.Clone();
		Param4_ = p1.Param4_.Clone();
		Param5_ = p1.Param5_;
		Param6_ = p1.Param6_.Clone();
		Param7_ = p1.Param7_.Clone();
		Param8_ = p1.Param8_.Clone();
		Param9_ = p1.Param9_.Clone();
		Param10_ = p1.Param10_.Clone();
		Param11_ = p1.Param11_.Clone();
		Param12_ = p1.Param12_;
		Param13_ = p1.Param13_.Clone();
		SkipCondId_ = p1.SkipCondId_;
		ActionSoundName_ = p1.ActionSoundName_;
		Param14_ = p1.Param14_;
		Param15_ = p1.Param15_.Clone();
		Param16_ = p1.Param16_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionInfo Clone()
	{
		return new ConfigDataBattleSceneActionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleSceneActionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneActionInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (ActionType != p1.ActionType)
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
		if (!Param3_.Equals(p1.Param3_))
		{
			return false;
		}
		if (!Param4_.Equals(p1.Param4_))
		{
			return false;
		}
		if (Param5 != p1.Param5)
		{
			return false;
		}
		if (!Param6_.Equals(p1.Param6_))
		{
			return false;
		}
		if (!Param7_.Equals(p1.Param7_))
		{
			return false;
		}
		if (!Param8_.Equals(p1.Param8_))
		{
			return false;
		}
		if (!Param9_.Equals(p1.Param9_))
		{
			return false;
		}
		if (!Param10_.Equals(p1.Param10_))
		{
			return false;
		}
		if (!Param11_.Equals(p1.Param11_))
		{
			return false;
		}
		if (Param12 != p1.Param12)
		{
			return false;
		}
		if (!Param13_.Equals(p1.Param13_))
		{
			return false;
		}
		if (SkipCondId != p1.SkipCondId)
		{
			return false;
		}
		if (ActionSoundName != p1.ActionSoundName)
		{
			return false;
		}
		if (Param14 != p1.Param14)
		{
			return false;
		}
		if (!Param15_.Equals(p1.Param15_))
		{
			return false;
		}
		if (!Param16_.Equals(p1.Param16_))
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (ActionType != BattleSceneActionType.BattleSceneActionType_None)
		{
			num ^= ActionType.GetHashCode();
		}
		num ^= Param1_.GetHashCode();
		num ^= Param2_.GetHashCode();
		num ^= Param3_.GetHashCode();
		num ^= Param4_.GetHashCode();
		if (Param5.Length != 0)
		{
			num ^= Param5.GetHashCode();
		}
		num ^= Param6_.GetHashCode();
		num ^= Param7_.GetHashCode();
		num ^= Param8_.GetHashCode();
		num ^= Param9_.GetHashCode();
		num ^= Param10_.GetHashCode();
		num ^= Param11_.GetHashCode();
		if (Param12 != 0)
		{
			num ^= Param12.GetHashCode();
		}
		num ^= Param13_.GetHashCode();
		if (SkipCondId != 0)
		{
			num ^= SkipCondId.GetHashCode();
		}
		if (ActionSoundName.Length != 0)
		{
			num ^= ActionSoundName.GetHashCode();
		}
		if (Param14.Length != 0)
		{
			num ^= Param14.GetHashCode();
		}
		num ^= Param15_.GetHashCode();
		num ^= Param16_.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (ActionType != BattleSceneActionType.BattleSceneActionType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ActionType);
		}
		Param1_.WriteTo(p1, _repeated_Param1_codec);
		Param2_.WriteTo(p1, _repeated_Param2_codec);
		Param3_.WriteTo(p1, _repeated_Param3_codec);
		Param4_.WriteTo(p1, _repeated_Param4_codec);
		if (Param5.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Param5);
		}
		Param6_.WriteTo(p1, _repeated_Param6_codec);
		Param7_.WriteTo(p1, _repeated_Param7_codec);
		Param8_.WriteTo(p1, _repeated_Param8_codec);
		Param9_.WriteTo(p1, _repeated_Param9_codec);
		Param10_.WriteTo(p1, _repeated_Param10_codec);
		Param11_.WriteTo(p1, _repeated_Param11_codec);
		if (Param12 != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(Param12);
		}
		Param13_.WriteTo(p1, _repeated_Param13_codec);
		if (SkipCondId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(SkipCondId);
		}
		if (ActionSoundName.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(ActionSoundName);
		}
		if (Param14.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(Param14);
		}
		Param15_.WriteTo(p1, _repeated_Param15_codec);
		Param16_.WriteTo(p1, _repeated_Param16_codec);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (ActionType != BattleSceneActionType.BattleSceneActionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		num += Param1_.CalculateSize(_repeated_Param1_codec);
		num += Param2_.CalculateSize(_repeated_Param2_codec);
		num += Param3_.CalculateSize(_repeated_Param3_codec);
		num += Param4_.CalculateSize(_repeated_Param4_codec);
		if (Param5.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Param5);
		}
		num += Param6_.CalculateSize(_repeated_Param6_codec);
		num += Param7_.CalculateSize(_repeated_Param7_codec);
		num += Param8_.CalculateSize(_repeated_Param8_codec);
		num += Param9_.CalculateSize(_repeated_Param9_codec);
		num += Param10_.CalculateSize(_repeated_Param10_codec);
		num += Param11_.CalculateSize(_repeated_Param11_codec);
		if (Param12 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Param12);
		}
		num += Param13_.CalculateSize(_repeated_Param13_codec);
		if (SkipCondId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkipCondId);
		}
		if (ActionSoundName.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ActionSoundName);
		}
		if (Param14.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Param14);
		}
		num += Param15_.CalculateSize(_repeated_Param15_codec);
		num += Param16_.CalculateSize(_repeated_Param16_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneActionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.ActionType != BattleSceneActionType.BattleSceneActionType_None)
		{
			ActionType = p1.ActionType;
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
		if (p1.Param5.Length != 0)
		{
			Param5 = p1.Param5;
		}
		if (Param6_ == CommonFields.DefaultInts)
		{
			Param6_ = CommonFields.TempInts;
			Param6_.Add(p1.Param6_);
			if (Param6_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param6_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param6_.Add(p1.Param6_);
		}
		if (Param7_ == CommonFields.DefaultGridPositions)
		{
			Param7_ = CommonFields.TempGridPositions;
			Param7_.Add(p1.Param7_);
			if (Param7_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				Param7_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			Param7_.Add(p1.Param7_);
		}
		if (Param8_ == CommonFields.DefaultInts)
		{
			Param8_ = CommonFields.TempInts;
			Param8_.Add(p1.Param8_);
			if (Param8_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param8_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param8_.Add(p1.Param8_);
		}
		if (Param9_ == CommonFields.DefaultInts)
		{
			Param9_ = CommonFields.TempInts;
			Param9_.Add(p1.Param9_);
			if (Param9_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param9_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param9_.Add(p1.Param9_);
		}
		if (Param10_ == CommonFields.DefaultInts)
		{
			Param10_ = CommonFields.TempInts;
			Param10_.Add(p1.Param10_);
			if (Param10_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param10_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param10_.Add(p1.Param10_);
		}
		if (Param11_ == CommonFields.DefaultInts)
		{
			Param11_ = CommonFields.TempInts;
			Param11_.Add(p1.Param11_);
			if (Param11_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param11_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param11_.Add(p1.Param11_);
		}
		if (p1.Param12 != 0)
		{
			Param12 = p1.Param12;
		}
		if (Param13_ == CommonFields.DefaultInts)
		{
			Param13_ = CommonFields.TempInts;
			Param13_.Add(p1.Param13_);
			if (Param13_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param13_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param13_.Add(p1.Param13_);
		}
		if (p1.SkipCondId != 0)
		{
			SkipCondId = p1.SkipCondId;
		}
		if (p1.ActionSoundName.Length != 0)
		{
			ActionSoundName = p1.ActionSoundName;
		}
		if (p1.Param14.Length != 0)
		{
			Param14 = p1.Param14;
		}
		if (Param15_ == CommonFields.DefaultInts)
		{
			Param15_ = CommonFields.TempInts;
			Param15_.Add(p1.Param15_);
			if (Param15_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param15_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param15_.Add(p1.Param15_);
		}
		if (Param16_ == CommonFields.DefaultGridPositions)
		{
			Param16_ = CommonFields.TempGridPositions;
			Param16_.Add(p1.Param16_);
			if (Param16_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				Param16_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			Param16_.Add(p1.Param16_);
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				ActionType_ = (BattleSceneActionType)p1.ReadEnum();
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
			case 58u:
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
			case 64u:
			case 66u:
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
			case 74u:
				Param5 = string.Intern(p1.ReadString());
				break;
			case 80u:
			case 82u:
				if (Param6_ == CommonFields.DefaultInts)
				{
					Param6_ = CommonFields.TempInts;
					Param6_.AddEntriesFrom(p1, _repeated_Param6_codec);
					if (Param6_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param6_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param6_.AddEntriesFrom(p1, _repeated_Param6_codec);
				}
				break;
			case 90u:
				if (Param7_ == CommonFields.DefaultGridPositions)
				{
					Param7_ = CommonFields.TempGridPositions;
					Param7_.AddEntriesFrom(p1, _repeated_Param7_codec);
					if (Param7_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						Param7_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					Param7_.AddEntriesFrom(p1, _repeated_Param7_codec);
				}
				break;
			case 96u:
			case 98u:
				if (Param8_ == CommonFields.DefaultInts)
				{
					Param8_ = CommonFields.TempInts;
					Param8_.AddEntriesFrom(p1, _repeated_Param8_codec);
					if (Param8_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param8_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param8_.AddEntriesFrom(p1, _repeated_Param8_codec);
				}
				break;
			case 104u:
			case 106u:
				if (Param9_ == CommonFields.DefaultInts)
				{
					Param9_ = CommonFields.TempInts;
					Param9_.AddEntriesFrom(p1, _repeated_Param9_codec);
					if (Param9_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param9_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param9_.AddEntriesFrom(p1, _repeated_Param9_codec);
				}
				break;
			case 112u:
			case 114u:
				if (Param10_ == CommonFields.DefaultInts)
				{
					Param10_ = CommonFields.TempInts;
					Param10_.AddEntriesFrom(p1, _repeated_Param10_codec);
					if (Param10_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param10_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param10_.AddEntriesFrom(p1, _repeated_Param10_codec);
				}
				break;
			case 120u:
			case 122u:
				if (Param11_ == CommonFields.DefaultInts)
				{
					Param11_ = CommonFields.TempInts;
					Param11_.AddEntriesFrom(p1, _repeated_Param11_codec);
					if (Param11_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param11_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param11_.AddEntriesFrom(p1, _repeated_Param11_codec);
				}
				break;
			case 128u:
				Param12 = p1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (Param13_ == CommonFields.DefaultInts)
				{
					Param13_ = CommonFields.TempInts;
					Param13_.AddEntriesFrom(p1, _repeated_Param13_codec);
					if (Param13_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param13_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param13_.AddEntriesFrom(p1, _repeated_Param13_codec);
				}
				break;
			case 144u:
				SkipCondId = p1.ReadInt32();
				break;
			case 154u:
				ActionSoundName = string.Intern(p1.ReadString());
				break;
			case 162u:
				Param14 = string.Intern(p1.ReadString());
				break;
			case 168u:
			case 170u:
				if (Param15_ == CommonFields.DefaultInts)
				{
					Param15_ = CommonFields.TempInts;
					Param15_.AddEntriesFrom(p1, _repeated_Param15_codec);
					if (Param15_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param15_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param15_.AddEntriesFrom(p1, _repeated_Param15_codec);
				}
				break;
			case 178u:
				if (Param16_ == CommonFields.DefaultGridPositions)
				{
					Param16_ = CommonFields.TempGridPositions;
					Param16_.AddEntriesFrom(p1, _repeated_Param16_codec);
					if (Param16_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						Param16_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					Param16_.AddEntriesFrom(p1, _repeated_Param16_codec);
				}
				break;
			}
		}
	}
}
