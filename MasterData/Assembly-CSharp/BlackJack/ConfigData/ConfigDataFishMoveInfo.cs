using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFishMoveInfo : IMessage<ConfigDataFishMoveInfo>, IMessage, IEquatable<ConfigDataFishMoveInfo>, IDeepCloneable<ConfigDataFishMoveInfo>
{
	private static readonly MessageParser<ConfigDataFishMoveInfo> _parser = new MessageParser<ConfigDataFishMoveInfo>(() => new ConfigDataFishMoveInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EnergyFieldNumber = 3;

	private int Energy_;

	public const int SpeedRateFieldNumber = 4;

	private int SpeedRate_;

	public const int AddSpeedRateFieldNumber = 5;

	private int AddSpeedRate_;

	public const int EnergyMinFieldNumber = 6;

	private int EnergyMin_;

	public const int EnergyMaxFieldNumber = 7;

	private int EnergyMax_;

	public const int p1FieldNumber = 8;

	private int p1_;

	public const int p2FieldNumber = 9;

	private int p2_;

	public const int MoveTypeFieldNumber = 10;

	private FishMoveType MoveType_;

	public const int TotalTimeFieldNumber = 11;

	private int TotalTime_;

	public const int MoveTimeFieldNumber = 12;

	private int MoveTime_;

	public const int CoolTimeFieldNumber = 13;

	private int CoolTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFishMoveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFishMoveInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpeedRate
	{
		get
		{
			return SpeedRate_;
		}
		set
		{
			SpeedRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddSpeedRate
	{
		get
		{
			return AddSpeedRate_;
		}
		set
		{
			AddSpeedRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyMin
	{
		get
		{
			return EnergyMin_;
		}
		set
		{
			EnergyMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyMax
	{
		get
		{
			return EnergyMax_;
		}
		set
		{
			EnergyMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int p1
	{
		get
		{
			return p1_;
		}
		set
		{
			p1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int p2
	{
		get
		{
			return p2_;
		}
		set
		{
			p2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FishMoveType MoveType
	{
		get
		{
			return MoveType_;
		}
		set
		{
			MoveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalTime
	{
		get
		{
			return TotalTime_;
		}
		set
		{
			TotalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MoveTime
	{
		get
		{
			return MoveTime_;
		}
		set
		{
			MoveTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CoolTime
	{
		get
		{
			return CoolTime_;
		}
		set
		{
			CoolTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMoveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMoveInfo(ConfigDataFishMoveInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Energy_ = _1.Energy_;
		SpeedRate_ = _1.SpeedRate_;
		AddSpeedRate_ = _1.AddSpeedRate_;
		EnergyMin_ = _1.EnergyMin_;
		EnergyMax_ = _1.EnergyMax_;
		p1_ = _1.p1_;
		p2_ = _1.p2_;
		MoveType_ = _1.MoveType_;
		TotalTime_ = _1.TotalTime_;
		MoveTime_ = _1.MoveTime_;
		CoolTime_ = _1.CoolTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMoveInfo Clone()
	{
		return new ConfigDataFishMoveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFishMoveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishMoveInfo _1)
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
		if (Energy != _1.Energy)
		{
			return false;
		}
		if (SpeedRate != _1.SpeedRate)
		{
			return false;
		}
		if (AddSpeedRate != _1.AddSpeedRate)
		{
			return false;
		}
		if (EnergyMin != _1.EnergyMin)
		{
			return false;
		}
		if (EnergyMax != _1.EnergyMax)
		{
			return false;
		}
		if (p1 != _1.p1)
		{
			return false;
		}
		if (p2 != _1.p2)
		{
			return false;
		}
		if (MoveType != _1.MoveType)
		{
			return false;
		}
		if (TotalTime != _1.TotalTime)
		{
			return false;
		}
		if (MoveTime != _1.MoveTime)
		{
			return false;
		}
		if (CoolTime != _1.CoolTime)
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
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (SpeedRate != 0)
		{
			num ^= SpeedRate.GetHashCode();
		}
		if (AddSpeedRate != 0)
		{
			num ^= AddSpeedRate.GetHashCode();
		}
		if (EnergyMin != 0)
		{
			num ^= EnergyMin.GetHashCode();
		}
		if (EnergyMax != 0)
		{
			num ^= EnergyMax.GetHashCode();
		}
		if (p1 != 0)
		{
			num ^= p1.GetHashCode();
		}
		if (p2 != 0)
		{
			num ^= p2.GetHashCode();
		}
		if (MoveType != FishMoveType.FishMoveType_Invalid)
		{
			num ^= MoveType.GetHashCode();
		}
		if (TotalTime != 0)
		{
			num ^= TotalTime.GetHashCode();
		}
		if (MoveTime != 0)
		{
			num ^= MoveTime.GetHashCode();
		}
		if (CoolTime != 0)
		{
			num ^= CoolTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Energy != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Energy);
		}
		if (SpeedRate != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SpeedRate);
		}
		if (AddSpeedRate != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AddSpeedRate);
		}
		if (EnergyMin != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EnergyMin);
		}
		if (EnergyMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EnergyMax);
		}
		if (p1 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(p1);
		}
		if (p2 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(p2);
		}
		if (MoveType != FishMoveType.FishMoveType_Invalid)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)MoveType);
		}
		if (TotalTime != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(TotalTime);
		}
		if (MoveTime != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(MoveTime);
		}
		if (CoolTime != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(CoolTime);
		}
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
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (SpeedRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpeedRate);
		}
		if (AddSpeedRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddSpeedRate);
		}
		if (EnergyMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyMin);
		}
		if (EnergyMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyMax);
		}
		if (p1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(p1);
		}
		if (p2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(p2);
		}
		if (MoveType != FishMoveType.FishMoveType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MoveType);
		}
		if (TotalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTime);
		}
		if (MoveTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveTime);
		}
		if (CoolTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoolTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFishMoveInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Energy != 0)
			{
				Energy = _1.Energy;
			}
			if (_1.SpeedRate != 0)
			{
				SpeedRate = _1.SpeedRate;
			}
			if (_1.AddSpeedRate != 0)
			{
				AddSpeedRate = _1.AddSpeedRate;
			}
			if (_1.EnergyMin != 0)
			{
				EnergyMin = _1.EnergyMin;
			}
			if (_1.EnergyMax != 0)
			{
				EnergyMax = _1.EnergyMax;
			}
			if (_1.p1 != 0)
			{
				p1 = _1.p1;
			}
			if (_1.p2 != 0)
			{
				p2 = _1.p2;
			}
			if (_1.MoveType != FishMoveType.FishMoveType_Invalid)
			{
				MoveType = _1.MoveType;
			}
			if (_1.TotalTime != 0)
			{
				TotalTime = _1.TotalTime;
			}
			if (_1.MoveTime != 0)
			{
				MoveTime = _1.MoveTime;
			}
			if (_1.CoolTime != 0)
			{
				CoolTime = _1.CoolTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Energy = _1.ReadInt32();
				break;
			case 32u:
				SpeedRate = _1.ReadInt32();
				break;
			case 40u:
				AddSpeedRate = _1.ReadInt32();
				break;
			case 48u:
				EnergyMin = _1.ReadInt32();
				break;
			case 56u:
				EnergyMax = _1.ReadInt32();
				break;
			case 64u:
				p1 = _1.ReadInt32();
				break;
			case 72u:
				p2 = _1.ReadInt32();
				break;
			case 80u:
				MoveType_ = (FishMoveType)_1.ReadEnum();
				break;
			case 88u:
				TotalTime = _1.ReadInt32();
				break;
			case 96u:
				MoveTime = _1.ReadInt32();
				break;
			case 104u:
				CoolTime = _1.ReadInt32();
				break;
			}
		}
	}
}
