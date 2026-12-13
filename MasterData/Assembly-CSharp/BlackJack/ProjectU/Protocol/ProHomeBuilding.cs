using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeBuilding : IMessage<ProHomeBuilding>, IMessage, IEquatable<ProHomeBuilding>, IDeepCloneable<ProHomeBuilding>
{
	private static readonly MessageParser<ProHomeBuilding> _parser = new MessageParser<ProHomeBuilding>(() => new ProHomeBuilding());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int LevelUpEndTimeFieldNumber = 3;

	private long LevelUpEndTime_;

	public const int BuildingTypeFieldNumber = 4;

	private int BuildingType_;

	public const int PlantInfoFieldNumber = 5;

	private ProHomeBuildingPlantInfo PlantInfo_;

	public const int FlowerPoolInfoFieldNumber = 6;

	private ProFlowerPoolInfo FlowerPoolInfo_;

	public const int CookingInfoFieldNumber = 7;

	private ProCookingInfo CookingInfo_;

	public const int TravelInfoFieldNumber = 8;

	private ProHomeBuildingTravelInfo TravelInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeBuilding> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(278);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LevelUpEndTime
	{
		get
		{
			return LevelUpEndTime_;
		}
		set
		{
			LevelUpEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuildingType
	{
		get
		{
			return BuildingType_;
		}
		set
		{
			BuildingType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingPlantInfo PlantInfo
	{
		get
		{
			return PlantInfo_;
		}
		set
		{
			PlantInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFlowerPoolInfo FlowerPoolInfo
	{
		get
		{
			return FlowerPoolInfo_;
		}
		set
		{
			FlowerPoolInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCookingInfo CookingInfo
	{
		get
		{
			return CookingInfo_;
		}
		set
		{
			CookingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingTravelInfo TravelInfo
	{
		get
		{
			return TravelInfo_;
		}
		set
		{
			TravelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeBuilding()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeBuilding(ProHomeBuilding _1)
		: this()
	{
		Id_ = _1.Id_;
		Level_ = _1.Level_;
		LevelUpEndTime_ = _1.LevelUpEndTime_;
		BuildingType_ = _1.BuildingType_;
		PlantInfo_ = ((_1.PlantInfo_ != null) ? _1.PlantInfo_.Clone() : null);
		FlowerPoolInfo_ = ((_1.FlowerPoolInfo_ != null) ? _1.FlowerPoolInfo_.Clone() : null);
		CookingInfo_ = ((_1.CookingInfo_ != null) ? _1.CookingInfo_.Clone() : null);
		TravelInfo_ = ((_1.TravelInfo_ != null) ? _1.TravelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeBuilding Clone()
	{
		return new ProHomeBuilding(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeBuilding);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeBuilding _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (LevelUpEndTime != _1.LevelUpEndTime)
		{
			return false;
		}
		if (BuildingType != _1.BuildingType)
		{
			return false;
		}
		if (!object.Equals(PlantInfo, _1.PlantInfo))
		{
			return false;
		}
		if (!object.Equals(FlowerPoolInfo, _1.FlowerPoolInfo))
		{
			return false;
		}
		if (!object.Equals(CookingInfo, _1.CookingInfo))
		{
			return false;
		}
		if (!object.Equals(TravelInfo, _1.TravelInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (LevelUpEndTime != 0L)
		{
			num ^= LevelUpEndTime.GetHashCode();
		}
		if (BuildingType != 0)
		{
			num ^= BuildingType.GetHashCode();
		}
		if (PlantInfo_ != null)
		{
			num ^= PlantInfo.GetHashCode();
		}
		if (FlowerPoolInfo_ != null)
		{
			num ^= FlowerPoolInfo.GetHashCode();
		}
		if (CookingInfo_ != null)
		{
			num ^= CookingInfo.GetHashCode();
		}
		if (TravelInfo_ != null)
		{
			num ^= TravelInfo.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (LevelUpEndTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(LevelUpEndTime);
		}
		if (BuildingType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BuildingType);
		}
		if (PlantInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(PlantInfo);
		}
		if (FlowerPoolInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(FlowerPoolInfo);
		}
		if (CookingInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(CookingInfo);
		}
		if (TravelInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(TravelInfo);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (LevelUpEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LevelUpEndTime);
		}
		if (BuildingType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingType);
		}
		if (PlantInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlantInfo);
		}
		if (FlowerPoolInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FlowerPoolInfo);
		}
		if (CookingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CookingInfo);
		}
		if (TravelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TravelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeBuilding _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.LevelUpEndTime != 0L)
		{
			LevelUpEndTime = _1.LevelUpEndTime;
		}
		if (_1.BuildingType != 0)
		{
			BuildingType = _1.BuildingType;
		}
		if (_1.PlantInfo_ != null)
		{
			if (PlantInfo_ == null)
			{
				PlantInfo_ = new ProHomeBuildingPlantInfo();
			}
			PlantInfo.MergeFrom(_1.PlantInfo);
		}
		if (_1.FlowerPoolInfo_ != null)
		{
			if (FlowerPoolInfo_ == null)
			{
				FlowerPoolInfo_ = new ProFlowerPoolInfo();
			}
			FlowerPoolInfo.MergeFrom(_1.FlowerPoolInfo);
		}
		if (_1.CookingInfo_ != null)
		{
			if (CookingInfo_ == null)
			{
				CookingInfo_ = new ProCookingInfo();
			}
			CookingInfo.MergeFrom(_1.CookingInfo);
		}
		if (_1.TravelInfo_ != null)
		{
			if (TravelInfo_ == null)
			{
				TravelInfo_ = new ProHomeBuildingTravelInfo();
			}
			TravelInfo.MergeFrom(_1.TravelInfo);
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
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				LevelUpEndTime = _1.ReadInt64();
				break;
			case 32u:
				BuildingType = _1.ReadInt32();
				break;
			case 42u:
				if (PlantInfo_ == null)
				{
					PlantInfo_ = new ProHomeBuildingPlantInfo();
				}
				_1.ReadMessage(PlantInfo_);
				break;
			case 50u:
				if (FlowerPoolInfo_ == null)
				{
					FlowerPoolInfo_ = new ProFlowerPoolInfo();
				}
				_1.ReadMessage(FlowerPoolInfo_);
				break;
			case 58u:
				if (CookingInfo_ == null)
				{
					CookingInfo_ = new ProCookingInfo();
				}
				_1.ReadMessage(CookingInfo_);
				break;
			case 66u:
				if (TravelInfo_ == null)
				{
					TravelInfo_ = new ProHomeBuildingTravelInfo();
				}
				_1.ReadMessage(TravelInfo_);
				break;
			}
		}
	}
}
