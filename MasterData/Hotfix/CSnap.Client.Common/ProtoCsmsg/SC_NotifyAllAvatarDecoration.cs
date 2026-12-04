using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllAvatarDecoration : IMessage<SC_NotifyAllAvatarDecoration>, IMessage, IEquatable<SC_NotifyAllAvatarDecoration>, IDeepCloneable<SC_NotifyAllAvatarDecoration>
{
	private static readonly MessageParser<SC_NotifyAllAvatarDecoration> _parser = new MessageParser<SC_NotifyAllAvatarDecoration>(() => new SC_NotifyAllAvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int AvatarDecorationMapFieldNumber = 1;

	private static readonly MapField<int, AvatarDecorationList>.Codec _map_avatarDecorationMap_codec = new MapField<int, AvatarDecorationList>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, AvatarDecorationList.Parser), 10u);

	private readonly MapField<int, AvatarDecorationList> avatarDecorationMap_ = new MapField<int, AvatarDecorationList>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllAvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, AvatarDecorationList> AvatarDecorationMap => avatarDecorationMap_;

	[DebuggerNonUserCode]
	public SC_NotifyAllAvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllAvatarDecoration(SC_NotifyAllAvatarDecoration other)
		: this()
	{
		avatarDecorationMap_ = other.avatarDecorationMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllAvatarDecoration Clone()
	{
		return new SC_NotifyAllAvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllAvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllAvatarDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!AvatarDecorationMap.Equals(other.AvatarDecorationMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AvatarDecorationMap.GetHashCode();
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
		avatarDecorationMap_.WriteTo(output, _map_avatarDecorationMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += avatarDecorationMap_.CalculateSize(_map_avatarDecorationMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAllAvatarDecoration other)
	{
		if (other != null)
		{
			avatarDecorationMap_.Add(other.avatarDecorationMap_);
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
				avatarDecorationMap_.AddEntriesFrom(input, _map_avatarDecorationMap_codec);
			}
		}
	}
}
