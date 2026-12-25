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
	public ProHomeBuilding(ProHomeBuilding p1)
		: this()
	{
		Id_ = p1.Id_;
		Level_ = p1.Level_;
		LevelUpEndTime_ = p1.LevelUpEndTime_;
		BuildingType_ = p1.BuildingType_;
		PlantInfo_ = ((p1.PlantInfo_ != null) ? p1.PlantInfo_.Clone() : null);
		FlowerPoolInfo_ = ((p1.FlowerPoolInfo_ != null) ? p1.FlowerPoolInfo_.Clone() : null);
		CookingInfo_ = ((p1.CookingInfo_ != null) ? p1.CookingInfo_.Clone() : null);
		TravelInfo_ = ((p1.TravelInfo_ != null) ? p1.TravelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeBuilding Clone()
	{
		return new ProHomeBuilding(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeBuilding);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeBuilding p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (LevelUpEndTime != p1.LevelUpEndTime)
		{
			return false;
		}
		if (BuildingType != p1.BuildingType)
		{
			return false;
		}
		if (!object.Equals(PlantInfo, p1.PlantInfo))
		{
			return false;
		}
		if (!object.Equals(FlowerPoolInfo, p1.FlowerPoolInfo))
		{
			return false;
		}
		if (!object.Equals(CookingInfo, p1.CookingInfo))
		{
			return false;
		}
		if (!object.Equals(TravelInfo, p1.TravelInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (LevelUpEndTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(LevelUpEndTime);
		}
		if (BuildingType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BuildingType);
		}
		if (PlantInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(PlantInfo);
		}
		if (FlowerPoolInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(FlowerPoolInfo);
		}
		if (CookingInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(CookingInfo);
		}
		if (TravelInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(TravelInfo);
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
	public void MergeFrom(ProHomeBuilding p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.LevelUpEndTime != 0L)
		{
			LevelUpEndTime = p1.LevelUpEndTime;
		}
		if (p1.BuildingType != 0)
		{
			BuildingType = p1.BuildingType;
		}
		if (p1.PlantInfo_ != null)
		{
			if (PlantInfo_ == null)
			{
				PlantInfo_ = new ProHomeBuildingPlantInfo();
			}
			PlantInfo.MergeFrom(p1.PlantInfo);
		}
		if (p1.FlowerPoolInfo_ != null)
		{
			if (FlowerPoolInfo_ == null)
			{
				FlowerPoolInfo_ = new ProFlowerPoolInfo();
			}
			FlowerPoolInfo.MergeFrom(p1.FlowerPoolInfo);
		}
		if (p1.CookingInfo_ != null)
		{
			if (CookingInfo_ == null)
			{
				CookingInfo_ = new ProCookingInfo();
			}
			CookingInfo.MergeFrom(p1.CookingInfo);
		}
		if (p1.TravelInfo_ != null)
		{
			if (TravelInfo_ == null)
			{
				TravelInfo_ = new ProHomeBuildingTravelInfo();
			}
			TravelInfo.MergeFrom(p1.TravelInfo);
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
			case 8u:
				Id = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				LevelUpEndTime = p1.ReadInt64();
				break;
			case 32u:
				BuildingType = p1.ReadInt32();
				break;
			case 42u:
				if (PlantInfo_ == null)
				{
					PlantInfo_ = new ProHomeBuildingPlantInfo();
				}
				p1.ReadMessage(PlantInfo_);
				break;
			case 50u:
				if (FlowerPoolInfo_ == null)
				{
					FlowerPoolInfo_ = new ProFlowerPoolInfo();
				}
				p1.ReadMessage(FlowerPoolInfo_);
				break;
			case 58u:
				if (CookingInfo_ == null)
				{
					CookingInfo_ = new ProCookingInfo();
				}
				p1.ReadMessage(CookingInfo_);
				break;
			case 66u:
				if (TravelInfo_ == null)
				{
					TravelInfo_ = new ProHomeBuildingTravelInfo();
				}
				p1.ReadMessage(TravelInfo_);
				break;
			}
		}
	}
}
