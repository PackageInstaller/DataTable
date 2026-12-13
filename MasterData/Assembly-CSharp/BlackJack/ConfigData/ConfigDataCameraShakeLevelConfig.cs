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
	public ConfigDataCameraShakeLevelConfig(ConfigDataCameraShakeLevelConfig _1)
		: this()
	{
		ID_ = _1.ID_;
		Disturb_ = _1.Disturb_;
		LifeTime_ = _1.LifeTime_;
		IncludeZ_ = _1.IncludeZ_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeLevelConfig Clone()
	{
		return new ConfigDataCameraShakeLevelConfig(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCameraShakeLevelConfig);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCameraShakeLevelConfig _1)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Disturb, _1.Disturb))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LifeTime, _1.LifeTime))
		{
			return false;
		}
		if (IncludeZ != _1.IncludeZ)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Disturb != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(Disturb);
		}
		if (LifeTime != 0f)
		{
			_1.WriteRawTag(37);
			_1.WriteFloat(LifeTime);
		}
		if (IncludeZ)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IncludeZ);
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
	public void MergeFrom(ConfigDataCameraShakeLevelConfig _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Disturb != 0f)
			{
				Disturb = _1.Disturb;
			}
			if (_1.LifeTime != 0f)
			{
				LifeTime = _1.LifeTime;
			}
			if (_1.IncludeZ)
			{
				IncludeZ = _1.IncludeZ;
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
			case 29u:
				Disturb = _1.ReadFloat();
				break;
			case 37u:
				LifeTime = _1.ReadFloat();
				break;
			case 40u:
				IncludeZ = _1.ReadBool();
				break;
			}
		}
	}
}
