using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ThinkingData : IMessage<ThinkingData>, IMessage, IEquatable<ThinkingData>, IDeepCloneable<ThinkingData>
{
	private static readonly MessageParser<ThinkingData> _parser = new MessageParser<ThinkingData>(() => new ThinkingData());

	private UnknownFieldSet _unknownFields;

	public const int EventNameFieldNumber = 1;

	private string eventName_ = "";

	public const int UserIdFieldNumber = 2;

	private uint userId_;

	public const int PropertiesFieldNumber = 3;

	private static readonly MapField<string, ThinkingDataType>.Codec _map_properties_codec = new MapField<string, ThinkingDataType>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ThinkingDataType.Parser), 26u);

	private readonly MapField<string, ThinkingDataType> properties_ = new MapField<string, ThinkingDataType>();

	[DebuggerNonUserCode]
	public static MessageParser<ThinkingData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string EventName
	{
		get
		{
			return eventName_;
		}
		set
		{
			eventName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public MapField<string, ThinkingDataType> Properties => properties_;

	[DebuggerNonUserCode]
	public ThinkingData()
	{
	}

	[DebuggerNonUserCode]
	public ThinkingData(ThinkingData other)
		: this()
	{
		eventName_ = other.eventName_;
		userId_ = other.userId_;
		properties_ = other.properties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ThinkingData Clone()
	{
		return new ThinkingData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ThinkingData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ThinkingData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EventName != other.EventName)
		{
			return false;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (!Properties.Equals(other.Properties))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventName.Length != 0)
		{
			num ^= EventName.GetHashCode();
		}
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		num ^= Properties.GetHashCode();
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
		if (EventName.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(EventName);
		}
		if (UserId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(UserId);
		}
		properties_.WriteTo(output, _map_properties_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EventName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EventName);
		}
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		num += properties_.CalculateSize(_map_properties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ThinkingData other)
	{
		if (other != null)
		{
			if (other.EventName.Length != 0)
			{
				EventName = other.EventName;
			}
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			properties_.Add(other.properties_);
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
			case 10u:
				EventName = input.ReadString();
				break;
			case 16u:
				UserId = input.ReadUInt32();
				break;
			case 26u:
				properties_.AddEntriesFrom(input, _map_properties_codec);
				break;
			}
		}
	}
}
