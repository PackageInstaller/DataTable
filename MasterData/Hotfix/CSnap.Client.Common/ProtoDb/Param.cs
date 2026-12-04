using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class Param : IMessage<Param>, IMessage, IEquatable<Param>, IDeepCloneable<Param>
{
	private static readonly MessageParser<Param> _parser = new MessageParser<Param>(() => new Param());

	private UnknownFieldSet _unknownFields;

	public const int ParamIdFieldNumber = 1;

	private int paramId_;

	public const int ValueFieldNumber = 2;

	private long value_;

	public const int ComposeFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_compose_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> compose_ = new MapField<int, long>();

	public const int BonusFieldNumber = 4;

	private long bonus_;

	[DebuggerNonUserCode]
	public static MessageParser<Param> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ParamId
	{
		get
		{
			return paramId_;
		}
		set
		{
			paramId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Value
	{
		get
		{
			return value_;
		}
		set
		{
			value_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Compose => compose_;

	[DebuggerNonUserCode]
	public long Bonus
	{
		get
		{
			return bonus_;
		}
		set
		{
			bonus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Param()
	{
	}

	[DebuggerNonUserCode]
	public Param(Param other)
		: this()
	{
		paramId_ = other.paramId_;
		value_ = other.value_;
		compose_ = other.compose_.Clone();
		bonus_ = other.bonus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Param Clone()
	{
		return new Param(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Param);
	}

	[DebuggerNonUserCode]
	public bool Equals(Param other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ParamId != other.ParamId)
		{
			return false;
		}
		if (Value != other.Value)
		{
			return false;
		}
		if (!Compose.Equals(other.Compose))
		{
			return false;
		}
		if (Bonus != other.Bonus)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ParamId != 0)
		{
			num ^= ParamId.GetHashCode();
		}
		if (Value != 0L)
		{
			num ^= Value.GetHashCode();
		}
		num ^= Compose.GetHashCode();
		if (Bonus != 0L)
		{
			num ^= Bonus.GetHashCode();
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
		if (ParamId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ParamId);
		}
		if (Value != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(Value);
		}
		compose_.WriteTo(output, _map_compose_codec);
		if (Bonus != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Bonus);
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
		if (ParamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamId);
		}
		if (Value != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Value);
		}
		num += compose_.CalculateSize(_map_compose_codec);
		if (Bonus != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Bonus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Param other)
	{
		if (other != null)
		{
			if (other.ParamId != 0)
			{
				ParamId = other.ParamId;
			}
			if (other.Value != 0L)
			{
				Value = other.Value;
			}
			compose_.Add(other.compose_);
			if (other.Bonus != 0L)
			{
				Bonus = other.Bonus;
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
				ParamId = input.ReadInt32();
				break;
			case 16u:
				Value = input.ReadInt64();
				break;
			case 26u:
				compose_.AddEntriesFrom(input, _map_compose_codec);
				break;
			case 32u:
				Bonus = input.ReadInt64();
				break;
			}
		}
	}
}
