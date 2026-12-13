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
	public ConfigDataFlyObjetInfo(ConfigDataFlyObjetInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LaunchCoordinateX_ = _1.LaunchCoordinateX_;
		LaunchCoordinateY_ = _1.LaunchCoordinateY_;
		LaunchCoordinateZ_ = _1.LaunchCoordinateZ_;
		TrajectoryType_ = _1.TrajectoryType_;
		TrajectoryParams_ = _1.TrajectoryParams_.Clone();
		FlyObjetVelocity_ = _1.FlyObjetVelocity_;
		FlyObjetEffect_ = _1.FlyObjetEffect_;
		ReplaceFlyId_ = _1.ReplaceFlyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFlyObjetInfo Clone()
	{
		return new ConfigDataFlyObjetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFlyObjetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFlyObjetInfo _1)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LaunchCoordinateX, _1.LaunchCoordinateX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LaunchCoordinateY, _1.LaunchCoordinateY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LaunchCoordinateZ, _1.LaunchCoordinateZ))
		{
			return false;
		}
		if (TrajectoryType != _1.TrajectoryType)
		{
			return false;
		}
		if (!TrajectoryParams_.Equals(_1.TrajectoryParams_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FlyObjetVelocity, _1.FlyObjetVelocity))
		{
			return false;
		}
		if (FlyObjetEffect != _1.FlyObjetEffect)
		{
			return false;
		}
		if (ReplaceFlyId != _1.ReplaceFlyId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LaunchCoordinateX != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(LaunchCoordinateX);
		}
		if (LaunchCoordinateY != 0f)
		{
			_1.WriteRawTag(37);
			_1.WriteFloat(LaunchCoordinateY);
		}
		if (LaunchCoordinateZ != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(LaunchCoordinateZ);
		}
		if (TrajectoryType != TrajectoryType.TrajectoryType_Unknow)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)TrajectoryType);
		}
		TrajectoryParams_.WriteTo(_1, _repeated_TrajectoryParams_codec);
		if (FlyObjetVelocity != 0f)
		{
			_1.WriteRawTag(69);
			_1.WriteFloat(FlyObjetVelocity);
		}
		if (FlyObjetEffect != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FlyObjetEffect);
		}
		if (ReplaceFlyId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ReplaceFlyId);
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
	public void MergeFrom(ConfigDataFlyObjetInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LaunchCoordinateX != 0f)
		{
			LaunchCoordinateX = _1.LaunchCoordinateX;
		}
		if (_1.LaunchCoordinateY != 0f)
		{
			LaunchCoordinateY = _1.LaunchCoordinateY;
		}
		if (_1.LaunchCoordinateZ != 0f)
		{
			LaunchCoordinateZ = _1.LaunchCoordinateZ;
		}
		if (_1.TrajectoryType != TrajectoryType.TrajectoryType_Unknow)
		{
			TrajectoryType = _1.TrajectoryType;
		}
		if (TrajectoryParams_ == CommonFields.DefaultInts)
		{
			TrajectoryParams_ = CommonFields.TempInts;
			TrajectoryParams_.Add(_1.TrajectoryParams_);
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
			TrajectoryParams_.Add(_1.TrajectoryParams_);
		}
		if (_1.FlyObjetVelocity != 0f)
		{
			FlyObjetVelocity = _1.FlyObjetVelocity;
		}
		if (_1.FlyObjetEffect != 0)
		{
			FlyObjetEffect = _1.FlyObjetEffect;
		}
		if (_1.ReplaceFlyId != 0)
		{
			ReplaceFlyId = _1.ReplaceFlyId;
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
			case 29u:
				LaunchCoordinateX = _1.ReadFloat();
				break;
			case 37u:
				LaunchCoordinateY = _1.ReadFloat();
				break;
			case 45u:
				LaunchCoordinateZ = _1.ReadFloat();
				break;
			case 48u:
				TrajectoryType_ = (TrajectoryType)_1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (TrajectoryParams_ == CommonFields.DefaultInts)
				{
					TrajectoryParams_ = CommonFields.TempInts;
					TrajectoryParams_.AddEntriesFrom(_1, _repeated_TrajectoryParams_codec);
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
					TrajectoryParams_.AddEntriesFrom(_1, _repeated_TrajectoryParams_codec);
				}
				break;
			case 69u:
				FlyObjetVelocity = _1.ReadFloat();
				break;
			case 72u:
				FlyObjetEffect = _1.ReadInt32();
				break;
			case 80u:
				ReplaceFlyId = _1.ReadInt32();
				break;
			}
		}
	}
}
