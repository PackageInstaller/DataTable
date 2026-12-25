using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCameraShakeLevelConfig : IMessage<ConfigDataCameraShakeLevelConfig>, IMessage, IEquatable<ConfigDataCameraShakeLevelConfig>, IDeepCloneable<ConfigDataCameraShakeLevelConfig>
{
	private static readonly MessageParser<ConfigDataCameraShakeLevelConfig> _parser = new MessageParser<ConfigDataCameraShakeLevelConfig>(() => new ConfigDataCameraShakeLevelConfig());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DisturbFieldNumber = 3;

	private float Disturb_;

	public const int LifeTimeFieldNumber = 4;

	private float LifeTime_;

	public const int IncludeZFieldNumber = 5;

	private bool IncludeZ_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCameraShakeLevelConfig> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCameraShakeLevelConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public float Disturb
	{
		get
		{
			return Disturb_;
		}
		set
		{
			Disturb_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float LifeTime
	{
		get
		{
			return LifeTime_;
		}
		set
		{
			LifeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IncludeZ
	{
		get
		{
			return IncludeZ_;
		}
		set
		{
			IncludeZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeLevelConfig()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeLevelConfig(ConfigDataCameraShakeLevelConfig p1)
		: this()
	{
		ID_ = p1.ID_;
		Disturb_ = p1.Disturb_;
		LifeTime_ = p1.LifeTime_;
		IncludeZ_ = p1.IncludeZ_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeLevelConfig Clone()
	{
		return new ConfigDataCameraShakeLevelConfig(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCameraShakeLevelConfig);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCameraShakeLevelConfig p1)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Disturb, p1.Disturb))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LifeTime, p1.LifeTime))
		{
			return false;
		}
		if (IncludeZ != p1.IncludeZ)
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
		if (Disturb != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Disturb);
		}
		if (LifeTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LifeTime);
		}
		if (IncludeZ)
		{
			num ^= IncludeZ.GetHashCode();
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
		if (Disturb != 0f)
		{
			p1.WriteRawTag(29);
			p1.WriteFloat(Disturb);
		}
		if (LifeTime != 0f)
		{
			p1.WriteRawTag(37);
			p1.WriteFloat(LifeTime);
		}
		if (IncludeZ)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IncludeZ);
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
		if (Disturb != 0f)
		{
			num += 5;
		}
		if (LifeTime != 0f)
		{
			num += 5;
		}
		if (IncludeZ)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCameraShakeLevelConfig p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Disturb != 0f)
			{
				Disturb = p1.Disturb;
			}
			if (p1.LifeTime != 0f)
			{
				LifeTime = p1.LifeTime;
			}
			if (p1.IncludeZ)
			{
				IncludeZ = p1.IncludeZ;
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
			case 29u:
				Disturb = p1.ReadFloat();
				break;
			case 37u:
				LifeTime = p1.ReadFloat();
				break;
			case 40u:
				IncludeZ = p1.ReadBool();
				break;
			}
		}
	}
}
