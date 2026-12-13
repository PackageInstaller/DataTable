using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigParams : IMessage<ConfigParams>, IMessage, IEquatable<ConfigParams>, IDeepCloneable<ConfigParams>
{
	private static readonly MessageParser<ConfigParams> _parser = new MessageParser<ConfigParams>(() => new ConfigParams());

	private UnknownFieldSet _unknownFields;

	public const int ScaleFieldNumber = 1;

	private float Scale_;

	public const int DisturbFieldNumber = 2;

	private float Disturb_;

	public const int LifeTimeFieldNumber = 3;

	private float LifeTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigParams> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(61);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public float Scale
	{
		get
		{
			return Scale_;
		}
		set
		{
			Scale_ = value;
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
	public ConfigParams()
	{
	}

	[DebuggerNonUserCode]
	public ConfigParams(ConfigParams _1)
		: this()
	{
		Scale_ = _1.Scale_;
		Disturb_ = _1.Disturb_;
		LifeTime_ = _1.LifeTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigParams Clone()
	{
		return new ConfigParams(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigParams);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigParams _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, _1.Scale))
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
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Scale != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Scale);
		}
		if (Disturb != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Disturb);
		}
		if (LifeTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LifeTime);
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
		if (Scale != 0f)
		{
			_1.WriteRawTag(13);
			_1.WriteFloat(Scale);
		}
		if (Disturb != 0f)
		{
			_1.WriteRawTag(21);
			_1.WriteFloat(Disturb);
		}
		if (LifeTime != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(LifeTime);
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
		if (Scale != 0f)
		{
			num += 5;
		}
		if (Disturb != 0f)
		{
			num += 5;
		}
		if (LifeTime != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigParams _1)
	{
		if (_1 != null)
		{
			if (_1.Scale != 0f)
			{
				Scale = _1.Scale;
			}
			if (_1.Disturb != 0f)
			{
				Disturb = _1.Disturb;
			}
			if (_1.LifeTime != 0f)
			{
				LifeTime = _1.LifeTime;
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
			case 13u:
				Scale = _1.ReadFloat();
				break;
			case 21u:
				Disturb = _1.ReadFloat();
				break;
			case 29u:
				LifeTime = _1.ReadFloat();
				break;
			}
		}
	}
}
