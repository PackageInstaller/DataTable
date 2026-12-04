using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class condId2MissId : IMessage<condId2MissId>, IMessage, IEquatable<condId2MissId>, IDeepCloneable<condId2MissId>
{
	private static readonly MessageParser<condId2MissId> _parser = new MessageParser<condId2MissId>(() => new condId2MissId());

	private UnknownFieldSet _unknownFields;

	public const int CondIdMissIdMapFieldNumber = 1;

	private static readonly MapField<int, ulong>.Codec _map_condIdMissIdMap_codec = new MapField<int, ulong>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForUInt64(16u), 10u);

	private readonly MapField<int, ulong> condIdMissIdMap_ = new MapField<int, ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<condId2MissId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ulong> CondIdMissIdMap => condIdMissIdMap_;

	[DebuggerNonUserCode]
	public condId2MissId()
	{
	}

	[DebuggerNonUserCode]
	public condId2MissId(condId2MissId other)
		: this()
	{
		condIdMissIdMap_ = other.condIdMissIdMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public condId2MissId Clone()
	{
		return new condId2MissId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as condId2MissId);
	}

	[DebuggerNonUserCode]
	public bool Equals(condId2MissId other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!CondIdMissIdMap.Equals(other.CondIdMissIdMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CondIdMissIdMap.GetHashCode();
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
		condIdMissIdMap_.WriteTo(output, _map_condIdMissIdMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += condIdMissIdMap_.CalculateSize(_map_condIdMissIdMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(condId2MissId other)
	{
		if (other != null)
		{
			condIdMissIdMap_.Add(other.condIdMissIdMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				condIdMissIdMap_.AddEntriesFrom(input, _map_condIdMissIdMap_codec);
			}
		}
	}
}
