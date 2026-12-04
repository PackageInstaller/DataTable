using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserParam : IMessage<UserParam>, IMessage, IEquatable<UserParam>, IDeepCloneable<UserParam>
{
	private static readonly MessageParser<UserParam> _parser = new MessageParser<UserParam>(() => new UserParam());

	private UnknownFieldSet _unknownFields;

	public const int UserParamsFieldNumber = 2;

	private static readonly FieldCodec<Param> _repeated_userParams_codec = FieldCodec.ForMessage(18u, Param.Parser);

	private readonly RepeatedField<Param> userParams_ = new RepeatedField<Param>();

	[DebuggerNonUserCode]
	public static MessageParser<UserParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Param> UserParams => userParams_;

	[DebuggerNonUserCode]
	public UserParam()
	{
	}

	[DebuggerNonUserCode]
	public UserParam(UserParam other)
		: this()
	{
		userParams_ = other.userParams_.Clone();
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
		if (!userParams_.Equals(other.userParams_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= userParams_.GetHashCode();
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
		userParams_.WriteTo(output, _repeated_userParams_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += userParams_.CalculateSize(_repeated_userParams_codec);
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
			userParams_.Add(other.userParams_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				userParams_.AddEntriesFrom(input, _repeated_userParams_codec);
			}
		}
	}
}
