using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class WorldTowerLayerInfo : IMessage<WorldTowerLayerInfo>, IMessage, IEquatable<WorldTowerLayerInfo>, IDeepCloneable<WorldTowerLayerInfo>
{
	private static readonly MessageParser<WorldTowerLayerInfo> _parser = new MessageParser<WorldTowerLayerInfo>(() => new WorldTowerLayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int MaxGradeFieldNumber = 2;

	private int maxGrade_;

	public const int PassTimeFieldNumber = 3;

	private int passTime_;

	public const int LayerCfgIdFieldNumber = 4;

	private int layerCfgId_;

	public const int TimeFieldNumber = 5;

	private long time_;

	[DebuggerNonUserCode]
	public static MessageParser<WorldTowerLayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxGrade
	{
		get
		{
			return maxGrade_;
		}
		set
		{
			maxGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PassTime
	{
		get
		{
			return passTime_;
		}
		set
		{
			passTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LayerCfgId
	{
		get
		{
			return layerCfgId_;
		}
		set
		{
			layerCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WorldTowerLayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public WorldTowerLayerInfo(WorldTowerLayerInfo other)
		: this()
	{
		userId_ = other.userId_;
		maxGrade_ = other.maxGrade_;
		passTime_ = other.passTime_;
		layerCfgId_ = other.layerCfgId_;
		time_ = other.time_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WorldTowerLayerInfo Clone()
	{
		return new WorldTowerLayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WorldTowerLayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(WorldTowerLayerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (MaxGrade != other.MaxGrade)
		{
			return false;
		}
		if (PassTime != other.PassTime)
		{
			return false;
		}
		if (LayerCfgId != other.LayerCfgId)
		{
			return false;
		}
		if (Time != other.Time)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (MaxGrade != 0)
		{
			num ^= MaxGrade.GetHashCode();
		}
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
		}
		if (LayerCfgId != 0)
		{
			num ^= LayerCfgId.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (MaxGrade != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(MaxGrade);
		}
		if (PassTime != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(PassTime);
		}
		if (LayerCfgId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(LayerCfgId);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(Time);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (MaxGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxGrade);
		}
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (LayerCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LayerCfgId);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WorldTowerLayerInfo other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.MaxGrade != 0)
			{
				MaxGrade = other.MaxGrade;
			}
			if (other.PassTime != 0)
			{
				PassTime = other.PassTime;
			}
			if (other.LayerCfgId != 0)
			{
				LayerCfgId = other.LayerCfgId;
			}
			if (other.Time != 0L)
			{
				Time = other.Time;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				UserId = input.ReadUInt32();
				break;
			case 16u:
				MaxGrade = input.ReadInt32();
				break;
			case 24u:
				PassTime = input.ReadInt32();
				break;
			case 32u:
				LayerCfgId = input.ReadInt32();
				break;
			case 40u:
				Time = input.ReadInt64();
				break;
			}
		}
	}
}
