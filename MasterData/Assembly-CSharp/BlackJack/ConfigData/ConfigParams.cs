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
	public ConfigParams(ConfigParams p1)
		: this()
	{
		Scale_ = p1.Scale_;
		Disturb_ = p1.Disturb_;
		LifeTime_ = p1.LifeTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigParams Clone()
	{
		return new ConfigParams(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigParams);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigParams p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, p1.Scale))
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
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Scale != 0f)
		{
			p1.WriteRawTag(13);
			p1.WriteFloat(Scale);
		}
		if (Disturb != 0f)
		{
			p1.WriteRawTag(21);
			p1.WriteFloat(Disturb);
		}
		if (LifeTime != 0f)
		{
			p1.WriteRawTag(29);
			p1.WriteFloat(LifeTime);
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
	public void MergeFrom(ConfigParams p1)
	{
		if (p1 != null)
		{
			if (p1.Scale != 0f)
			{
				Scale = p1.Scale;
			}
			if (p1.Disturb != 0f)
			{
				Disturb = p1.Disturb;
			}
			if (p1.LifeTime != 0f)
			{
				LifeTime = p1.LifeTime;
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
			case 13u:
				Scale = p1.ReadFloat();
				break;
			case 21u:
				Disturb = p1.ReadFloat();
				break;
			case 29u:
				LifeTime = p1.ReadFloat();
				break;
			}
		}
	}
}
