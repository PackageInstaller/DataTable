using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneActionSkipCondInfo : IMessage<ConfigDataBattleSceneActionSkipCondInfo>, IMessage, IEquatable<ConfigDataBattleSceneActionSkipCondInfo>, IDeepCloneable<ConfigDataBattleSceneActionSkipCondInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneActionSkipCondInfo> _parser = new MessageParser<ConfigDataBattleSceneActionSkipCondInfo>(() => new ConfigDataBattleSceneActionSkipCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneActionSkipCondTypeFieldNumber = 3;

	private BattleSceneActionSkipCondType BattleSceneActionSkipCondType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	public const int Param2FieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Param2_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Param2_ = CommonFields.DefaultInts;

	public const int Param3FieldNumber = 6;

	private int Param3_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneActionSkipCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneActionSkipCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleSceneActionSkipCondType BattleSceneActionSkipCondType
	{
		get
		{
			return BattleSceneActionSkipCondType_;
		}
		set
		{
			BattleSceneActionSkipCondType_ = value;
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
	public RepeatedField<int> Param2 => Param2_;

	[DebuggerNonUserCode]
	public int Param3
	{
		get
		{
			return Param3_;
		}
		set
		{
			Param3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionSkipCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionSkipCondInfo(ConfigDataBattleSceneActionSkipCondInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneActionSkipCondType_ = p1.BattleSceneActionSkipCondType_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_.Clone();
		Param3_ = p1.Param3_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionSkipCondInfo Clone()
	{
		return new ConfigDataBattleSceneActionSkipCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleSceneActionSkipCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneActionSkipCondInfo p1)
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
		if (BattleSceneActionSkipCondType != p1.BattleSceneActionSkipCondType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (!Param2_.Equals(p1.Param2_))
		{
			return false;
		}
		if (Param3 != p1.Param3)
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
		if (BattleSceneActionSkipCondType != BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_None)
		{
			num ^= BattleSceneActionSkipCondType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		num ^= Param2_.GetHashCode();
		if (Param3 != 0)
		{
			num ^= Param3.GetHashCode();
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
		if (BattleSceneActionSkipCondType != BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)BattleSceneActionSkipCondType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param1);
		}
		Param2_.WriteTo(p1, _repeated_Param2_codec);
		if (Param3 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Param3);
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
		if (BattleSceneActionSkipCondType != BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BattleSceneActionSkipCondType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		num += Param2_.CalculateSize(_repeated_Param2_codec);
		if (Param3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneActionSkipCondInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BattleSceneActionSkipCondType != BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_None)
		{
			BattleSceneActionSkipCondType = p1.BattleSceneActionSkipCondType;
		}
		if (p1.Param1 != 0)
		{
			Param1 = p1.Param1;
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
		if (p1.Param3 != 0)
		{
			Param3 = p1.Param3;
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
				BattleSceneActionSkipCondType_ = (BattleSceneActionSkipCondType)p1.ReadEnum();
				break;
			case 32u:
				Param1 = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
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
			case 48u:
				Param3 = p1.ReadInt32();
				break;
			}
		}
	}
}
