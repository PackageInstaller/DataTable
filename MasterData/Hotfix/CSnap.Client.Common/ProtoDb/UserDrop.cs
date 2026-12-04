using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserDrop : IMessage<UserDrop>, IMessage, IEquatable<UserDrop>, IDeepCloneable<UserDrop>
{
	private static readonly MessageParser<UserDrop> _parser = new MessageParser<UserDrop>(() => new UserDrop());

	private UnknownFieldSet _unknownFields;

	public const int DropId2UnHitCountFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_dropId2UnHitCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> dropId2UnHitCount_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserDrop> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DropReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> DropId2UnHitCount => dropId2UnHitCount_;

	[DebuggerNonUserCode]
	public UserDrop()
	{
	}

	[DebuggerNonUserCode]
	public UserDrop(UserDrop other)
		: this()
	{
		dropId2UnHitCount_ = other.dropId2UnHitCount_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserDrop Clone()
	{
		return new UserDrop(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserDrop);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserDrop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!DropId2UnHitCount.Equals(other.DropId2UnHitCount))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DropId2UnHitCount.GetHashCode();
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
		dropId2UnHitCount_.WriteTo(output, _map_dropId2UnHitCount_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += dropId2UnHitCount_.CalculateSize(_map_dropId2UnHitCount_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserDrop other)
	{
		if (other != null)
		{
			dropId2UnHitCount_.Add(other.dropId2UnHitCount_);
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
				dropId2UnHitCount_.AddEntriesFrom(input, _map_dropId2UnHitCount_codec);
			}
		}
	}
}
