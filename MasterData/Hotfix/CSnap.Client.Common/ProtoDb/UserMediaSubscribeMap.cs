using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserMediaSubscribeMap : IMessage<UserMediaSubscribeMap>, IMessage, IEquatable<UserMediaSubscribeMap>, IDeepCloneable<UserMediaSubscribeMap>
{
	private static readonly MessageParser<UserMediaSubscribeMap> _parser = new MessageParser<UserMediaSubscribeMap>(() => new UserMediaSubscribeMap());

	private UnknownFieldSet _unknownFields;

	public const int MediaIdMapFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_mediaIdMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> mediaIdMap_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserMediaSubscribeMap> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MediaSubscribeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> MediaIdMap => mediaIdMap_;

	[DebuggerNonUserCode]
	public UserMediaSubscribeMap()
	{
	}

	[DebuggerNonUserCode]
	public UserMediaSubscribeMap(UserMediaSubscribeMap other)
		: this()
	{
		mediaIdMap_ = other.mediaIdMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMediaSubscribeMap Clone()
	{
		return new UserMediaSubscribeMap(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMediaSubscribeMap);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMediaSubscribeMap other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!MediaIdMap.Equals(other.MediaIdMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MediaIdMap.GetHashCode();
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
		mediaIdMap_.WriteTo(output, _map_mediaIdMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += mediaIdMap_.CalculateSize(_map_mediaIdMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserMediaSubscribeMap other)
	{
		if (other != null)
		{
			mediaIdMap_.Add(other.mediaIdMap_);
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
				mediaIdMap_.AddEntriesFrom(input, _map_mediaIdMap_codec);
			}
		}
	}
}
