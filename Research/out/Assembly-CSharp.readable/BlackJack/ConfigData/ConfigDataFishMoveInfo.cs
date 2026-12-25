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
	public ConfigDataFishMoveInfo(ConfigDataFishMoveInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Energy_ = p1.Energy_;
		SpeedRate_ = p1.SpeedRate_;
		AddSpeedRate_ = p1.AddSpeedRate_;
		EnergyMin_ = p1.EnergyMin_;
		EnergyMax_ = p1.EnergyMax_;
		p1_ = p1.p1_;
		p2_ = p1.p2_;
		MoveType_ = p1.MoveType_;
		TotalTime_ = p1.TotalTime_;
		MoveTime_ = p1.MoveTime_;
		CoolTime_ = p1.CoolTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMoveInfo Clone()
	{
		return new ConfigDataFishMoveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFishMoveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishMoveInfo p1)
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
		if (Energy != p1.Energy)
		{
			return false;
		}
		if (SpeedRate != p1.SpeedRate)
		{
			return false;
		}
		if (AddSpeedRate != p1.AddSpeedRate)
		{
			return false;
		}
		if (EnergyMin != p1.EnergyMin)
		{
			return false;
		}
		if (EnergyMax != p1.EnergyMax)
		{
			return false;
		}
		if (this.p1 != p1.p1)
		{
			return false;
		}
		if (p2 != p1.p2)
		{
			return false;
		}
		if (MoveType != p1.MoveType)
		{
			return false;
		}
		if (TotalTime != p1.TotalTime)
		{
			return false;
		}
		if (MoveTime != p1.MoveTime)
		{
			return false;
		}
		if (CoolTime != p1.CoolTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Energy != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Energy);
		}
		if (SpeedRate != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpeedRate);
		}
		if (AddSpeedRate != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AddSpeedRate);
		}
		if (EnergyMin != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnergyMin);
		}
		if (EnergyMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EnergyMax);
		}
		if (this.p1 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(this.p1);
		}
		if (p2 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(p2);
		}
		if (MoveType != FishMoveType.FishMoveType_Invalid)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)MoveType);
		}
		if (TotalTime != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(TotalTime);
		}
		if (MoveTime != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(MoveTime);
		}
		if (CoolTime != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CoolTime);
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
	public void MergeFrom(ConfigDataFishMoveInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Energy != 0)
			{
				Energy = p1.Energy;
			}
			if (p1.SpeedRate != 0)
			{
				SpeedRate = p1.SpeedRate;
			}
			if (p1.AddSpeedRate != 0)
			{
				AddSpeedRate = p1.AddSpeedRate;
			}
			if (p1.EnergyMin != 0)
			{
				EnergyMin = p1.EnergyMin;
			}
			if (p1.EnergyMax != 0)
			{
				EnergyMax = p1.EnergyMax;
			}
			if (p1.p1 != 0)
			{
				this.p1 = p1.p1;
			}
			if (p1.p2 != 0)
			{
				p2 = p1.p2;
			}
			if (p1.MoveType != FishMoveType.FishMoveType_Invalid)
			{
				MoveType = p1.MoveType;
			}
			if (p1.TotalTime != 0)
			{
				TotalTime = p1.TotalTime;
			}
			if (p1.MoveTime != 0)
			{
				MoveTime = p1.MoveTime;
			}
			if (p1.CoolTime != 0)
			{
				CoolTime = p1.CoolTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Energy = p1.ReadInt32();
				break;
			case 32u:
				SpeedRate = p1.ReadInt32();
				break;
			case 40u:
				AddSpeedRate = p1.ReadInt32();
				break;
			case 48u:
				EnergyMin = p1.ReadInt32();
				break;
			case 56u:
				EnergyMax = p1.ReadInt32();
				break;
			case 64u:
				this.p1 = p1.ReadInt32();
				break;
			case 72u:
				p2 = p1.ReadInt32();
				break;
			case 80u:
				MoveType_ = (FishMoveType)p1.ReadEnum();
				break;
			case 88u:
				TotalTime = p1.ReadInt32();
				break;
			case 96u:
				MoveTime = p1.ReadInt32();
				break;
			case 104u:
				CoolTime = p1.ReadInt32();
				break;
			}
		}
	}
}
