using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserParamOrigin : IMessage<UserParamOrigin>, IMessage, IEquatable<UserParamOrigin>, IDeepCloneable<UserParamOrigin>
{
	private static readonly MessageParser<UserParamOrigin> _parser = new MessageParser<UserParamOrigin>(() => new UserParamOrigin());

	private UnknownFieldSet _unknownFields;

	public const int Origin2ValueFieldNumber = 1;

	private static readonly MapField<int, long>.Codec _map_origin2Value_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 10u);

	private readonly MapField<int, long> origin2Value_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<UserParamOrigin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, long> Origin2Value => origin2Value_;

	[DebuggerNonUserCode]
	public UserParamOrigin()
	{
	}

	[DebuggerNonUserCode]
	public UserParamOrigin(UserParamOrigin other)
		: this()
	{
		origin2Value_ = other.origin2Value_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserParamOrigin Clone()
	{
		return new UserParamOrigin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserParamOrigin);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserParamOrigin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Origin2Value.Equals(other.Origin2Value))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Origin2Value.GetHashCode();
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
		origin2Value_.WriteTo(output, _map_origin2Value_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += origin2Value_.CalculateSize(_map_origin2Value_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserParamOrigin other)
	{
		if (other != null)
		{
			origin2Value_.Add(other.origin2Value_);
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
				origin2Value_.AddEntriesFrom(input, _map_origin2Value_codec);
			}
		}
	}
}
