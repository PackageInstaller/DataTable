using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserParam : IMessage<UserParam>, IMessage, IEquatable<UserParam>, IDeepCloneable<UserParam>
{
	private static readonly MessageParser<UserParam> _parser = new MessageParser<UserParam>(() => new UserParam());

	private UnknownFieldSet _unknownFields;

	public const int ParamFieldNumber = 1;

	private static readonly MapField<int, long>.Codec _map_param_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 10u);

	private readonly MapField<int, long> param_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<UserParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, long> Param => param_;

	[DebuggerNonUserCode]
	public UserParam()
	{
	}

	[DebuggerNonUserCode]
	public UserParam(UserParam other)
		: this()
	{
		param_ = other.param_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserParam Clone()
	{
		return new UserParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Param.Equals(other.Param))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Param.GetHashCode();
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
		param_.WriteTo(output, _map_param_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += param_.CalculateSize(_map_param_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserParam other)
	{
		if (other != null)
		{
			param_.Add(other.param_);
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
				param_.AddEntriesFrom(input, _map_param_codec);
			}
		}
	}
}
