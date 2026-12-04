using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class WorldTowerLayerInfo : IMessage<WorldTowerLayerInfo>, IMessage, IEquatable<WorldTowerLayerInfo>, IDeepCloneable<WorldTowerLayerInfo>
{
	private static readonly MessageParser<WorldTowerLayerInfo> _parser = new MessageParser<WorldTowerLayerInfo>(() => new WorldTowerLayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseShowFieldNumber = 1;

	private UserBaseSimpleShow baseShow_;

	public const int MaxGradeFieldNumber = 2;

	private int maxGrade_;

	public const int PassTimeFieldNumber = 3;

	private int passTime_;

	public const int LayerCfgIdFieldNumber = 4;

	private int layerCfgId_;

	[DebuggerNonUserCode]
	public static MessageParser<WorldTowerLayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBaseSimpleShow BaseShow
	{
		get
		{
			return baseShow_;
		}
		set
		{
			baseShow_ = value;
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
	public WorldTowerLayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public WorldTowerLayerInfo(WorldTowerLayerInfo other)
		: this()
	{
		baseShow_ = ((other.baseShow_ != null) ? other.baseShow_.Clone() : null);
		maxGrade_ = other.maxGrade_;
		passTime_ = other.passTime_;
		layerCfgId_ = other.layerCfgId_;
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
		if (!object.Equals(BaseShow, other.BaseShow))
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (baseShow_ != null)
		{
			num ^= BaseShow.GetHashCode();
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
		if (baseShow_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(BaseShow);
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (baseShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseShow);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WorldTowerLayerInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.baseShow_ != null)
		{
			if (baseShow_ == null)
			{
				BaseShow = new UserBaseSimpleShow();
			}
			BaseShow.MergeFrom(other.BaseShow);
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
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (baseShow_ == null)
				{
					BaseShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(BaseShow);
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
			}
		}
	}
}
