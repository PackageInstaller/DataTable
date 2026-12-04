using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class CS_CancelAvatarDecorationRed : IMessage<CS_CancelAvatarDecorationRed>, IMessage, IEquatable<CS_CancelAvatarDecorationRed>, IDeepCloneable<CS_CancelAvatarDecorationRed>
{
	private static readonly MessageParser<CS_CancelAvatarDecorationRed> _parser = new MessageParser<CS_CancelAvatarDecorationRed>(() => new CS_CancelAvatarDecorationRed());

	private UnknownFieldSet _unknownFields;

	public const int AvatarDecorationIdMapFieldNumber = 1;

	private static readonly MapField<int, ArrayInt32>.Codec _map_avatarDecorationIdMap_codec = new MapField<int, ArrayInt32>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ArrayInt32.Parser), 10u);

	private readonly MapField<int, ArrayInt32> avatarDecorationIdMap_ = new MapField<int, ArrayInt32>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_CancelAvatarDecorationRed> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ArrayInt32> AvatarDecorationIdMap => avatarDecorationIdMap_;

	[DebuggerNonUserCode]
	public CS_CancelAvatarDecorationRed()
	{
	}

	[DebuggerNonUserCode]
	public CS_CancelAvatarDecorationRed(CS_CancelAvatarDecorationRed other)
		: this()
	{
		avatarDecorationIdMap_ = other.avatarDecorationIdMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_CancelAvatarDecorationRed Clone()
	{
		return new CS_CancelAvatarDecorationRed(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_CancelAvatarDecorationRed);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_CancelAvatarDecorationRed other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!AvatarDecorationIdMap.Equals(other.AvatarDecorationIdMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AvatarDecorationIdMap.GetHashCode();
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
		avatarDecorationIdMap_.WriteTo(output, _map_avatarDecorationIdMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += avatarDecorationIdMap_.CalculateSize(_map_avatarDecorationIdMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_CancelAvatarDecorationRed other)
	{
		if (other != null)
		{
			avatarDecorationIdMap_.Add(other.avatarDecorationIdMap_);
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
				avatarDecorationIdMap_.AddEntriesFrom(input, _map_avatarDecorationIdMap_codec);
			}
		}
	}
}
