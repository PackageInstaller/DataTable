using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFlyObjetInfo : IMessage<ConfigDataFlyObjetInfo>, IMessage, IEquatable<ConfigDataFlyObjetInfo>, IDeepCloneable<ConfigDataFlyObjetInfo>
{
	private static readonly MessageParser<ConfigDataFlyObjetInfo> _parser = new MessageParser<ConfigDataFlyObjetInfo>(() => new ConfigDataFlyObjetInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LaunchCoordinateXFieldNumber = 3;

	private float LaunchCoordinateX_;

	public const int LaunchCoordinateYFieldNumber = 4;

	private float LaunchCoordinateY_;

	public const int LaunchCoordinateZFieldNumber = 5;

	private float LaunchCoordinateZ_;

	public const int TrajectoryTypeFieldNumber = 6;

	private TrajectoryType TrajectoryType_;

	public const int TrajectoryParamsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_TrajectoryParams_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> TrajectoryParams_ = CommonFields.DefaultInts;

	public const int FlyObjetVelocityFieldNumber = 8;

	private float FlyObjetVelocity_;

	public const int FlyObjetEffectFieldNumber = 9;

	private int FlyObjetEffect_;

	public const int ReplaceFlyIdFieldNumber = 10;

	private int ReplaceFlyId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFlyObjetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFlyObjetInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public float LaunchCoordinateX
	{
		get
		{
			return LaunchCoordinateX_;
		}
		set
		{
			LaunchCoordinateX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float LaunchCoordinateY
	{
		get
		{
			return LaunchCoordinateY_;
		}
		set
		{
			LaunchCoordinateY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float LaunchCoordinateZ
	{
		get
		{
			return LaunchCoordinateZ_;
		}
		set
		{
			LaunchCoordinateZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TrajectoryType TrajectoryType
	{
		get
		{
			return TrajectoryType_;
		}
		set
		{
			TrajectoryType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TrajectoryParams => TrajectoryParams_;

	[DebuggerNonUserCode]
	public float FlyObjetVelocity
	{
		get
		{
			return FlyObjetVelocity_;
		}
		set
		{
			FlyObjetVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FlyObjetEffect
	{
		get
		{
			return FlyObjetEffect_;
		}
		set
		{
			FlyObjetEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReplaceFlyId
	{
		get
		{
			return ReplaceFlyId_;
		}
		set
		{
			ReplaceFlyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFlyObjetInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFlyObjetInfo(ConfigDataFlyObjetInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LaunchCoordinateX_ = p1.LaunchCoordinateX_;
		LaunchCoordinateY_ = p1.LaunchCoordinateY_;
		LaunchCoordinateZ_ = p1.LaunchCoordinateZ_;
		TrajectoryType_ = p1.TrajectoryType_;
		TrajectoryParams_ = p1.TrajectoryParams_.Clone();
		FlyObjetVelocity_ = p1.FlyObjetVelocity_;
		FlyObjetEffect_ = p1.FlyObjetEffect_;
		ReplaceFlyId_ = p1.ReplaceFlyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFlyObjetInfo Clone()
	{
		return new ConfigDataFlyObjetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFlyObjetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFlyObjetInfo p1)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LaunchCoordinateX, p1.LaunchCoordinateX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LaunchCoordinateY, p1.LaunchCoordinateY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LaunchCoordinateZ, p1.LaunchCoordinateZ))
		{
			return false;
		}
		if (TrajectoryType != p1.TrajectoryType)
		{
			return false;
		}
		if (!TrajectoryParams_.Equals(p1.TrajectoryParams_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FlyObjetVelocity, p1.FlyObjetVelocity))
		{
			return false;
		}
		if (FlyObjetEffect != p1.FlyObjetEffect)
		{
			return false;
		}
		if (ReplaceFlyId != p1.ReplaceFlyId)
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
		if (LaunchCoordinateX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LaunchCoordinateX);
		}
		if (LaunchCoordinateY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LaunchCoordinateY);
		}
		if (LaunchCoordinateZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LaunchCoordinateZ);
		}
		if (TrajectoryType != TrajectoryType.TrajectoryType_Unknow)
		{
			num ^= TrajectoryType.GetHashCode();
		}
		num ^= TrajectoryParams_.GetHashCode();
		if (FlyObjetVelocity != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FlyObjetVelocity);
		}
		if (FlyObjetEffect != 0)
		{
			num ^= FlyObjetEffect.GetHashCode();
		}
		if (ReplaceFlyId != 0)
		{
			num ^= ReplaceFlyId.GetHashCode();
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
		if (LaunchCoordinateX != 0f)
		{
			p1.WriteRawTag(29);
			p1.WriteFloat(LaunchCoordinateX);
		}
		if (LaunchCoordinateY != 0f)
		{
			p1.WriteRawTag(37);
			p1.WriteFloat(LaunchCoordinateY);
		}
		if (LaunchCoordinateZ != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(LaunchCoordinateZ);
		}
		if (TrajectoryType != TrajectoryType.TrajectoryType_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)TrajectoryType);
		}
		TrajectoryParams_.WriteTo(p1, _repeated_TrajectoryParams_codec);
		if (FlyObjetVelocity != 0f)
		{
			p1.WriteRawTag(69);
			p1.WriteFloat(FlyObjetVelocity);
		}
		if (FlyObjetEffect != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FlyObjetEffect);
		}
		if (ReplaceFlyId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ReplaceFlyId);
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
		if (LaunchCoordinateX != 0f)
		{
			num += 5;
		}
		if (LaunchCoordinateY != 0f)
		{
			num += 5;
		}
		if (LaunchCoordinateZ != 0f)
		{
			num += 5;
		}
		if (TrajectoryType != TrajectoryType.TrajectoryType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TrajectoryType);
		}
		num += TrajectoryParams_.CalculateSize(_repeated_TrajectoryParams_codec);
		if (FlyObjetVelocity != 0f)
		{
			num += 5;
		}
		if (FlyObjetEffect != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlyObjetEffect);
		}
		if (ReplaceFlyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceFlyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFlyObjetInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LaunchCoordinateX != 0f)
		{
			LaunchCoordinateX = p1.LaunchCoordinateX;
		}
		if (p1.LaunchCoordinateY != 0f)
		{
			LaunchCoordinateY = p1.LaunchCoordinateY;
		}
		if (p1.LaunchCoordinateZ != 0f)
		{
			LaunchCoordinateZ = p1.LaunchCoordinateZ;
		}
		if (p1.TrajectoryType != TrajectoryType.TrajectoryType_Unknow)
		{
			TrajectoryType = p1.TrajectoryType;
		}
		if (TrajectoryParams_ == CommonFields.DefaultInts)
		{
			TrajectoryParams_ = CommonFields.TempInts;
			TrajectoryParams_.Add(p1.TrajectoryParams_);
			if (TrajectoryParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TrajectoryParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TrajectoryParams_.Add(p1.TrajectoryParams_);
		}
		if (p1.FlyObjetVelocity != 0f)
		{
			FlyObjetVelocity = p1.FlyObjetVelocity;
		}
		if (p1.FlyObjetEffect != 0)
		{
			FlyObjetEffect = p1.FlyObjetEffect;
		}
		if (p1.ReplaceFlyId != 0)
		{
			ReplaceFlyId = p1.ReplaceFlyId;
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
			case 29u:
				LaunchCoordinateX = p1.ReadFloat();
				break;
			case 37u:
				LaunchCoordinateY = p1.ReadFloat();
				break;
			case 45u:
				LaunchCoordinateZ = p1.ReadFloat();
				break;
			case 48u:
				TrajectoryType_ = (TrajectoryType)p1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (TrajectoryParams_ == CommonFields.DefaultInts)
				{
					TrajectoryParams_ = CommonFields.TempInts;
					TrajectoryParams_.AddEntriesFrom(p1, _repeated_TrajectoryParams_codec);
					if (TrajectoryParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TrajectoryParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TrajectoryParams_.AddEntriesFrom(p1, _repeated_TrajectoryParams_codec);
				}
				break;
			case 69u:
				FlyObjetVelocity = p1.ReadFloat();
				break;
			case 72u:
				FlyObjetEffect = p1.ReadInt32();
				break;
			case 80u:
				ReplaceFlyId = p1.ReadInt32();
				break;
			}
		}
	}
}
