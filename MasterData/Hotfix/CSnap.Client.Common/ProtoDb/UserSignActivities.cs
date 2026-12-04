using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserSignActivities : IMessage<UserSignActivities>, IMessage, IEquatable<UserSignActivities>, IDeepCloneable<UserSignActivities>
{
	private static readonly MessageParser<UserSignActivities> _parser = new MessageParser<UserSignActivities>(() => new UserSignActivities());

	private UnknownFieldSet _unknownFields;

	public const int SignInfosFieldNumber = 1;

	private static readonly FieldCodec<UserActivitySign> _repeated_signInfos_codec = FieldCodec.ForMessage(10u, UserActivitySign.Parser);

	private readonly RepeatedField<UserActivitySign> signInfos_ = new RepeatedField<UserActivitySign>();

	[DebuggerNonUserCode]
	public static MessageParser<UserSignActivities> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySignReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserActivitySign> SignInfos => signInfos_;

	[DebuggerNonUserCode]
	public UserSignActivities()
	{
	}

	[DebuggerNonUserCode]
	public UserSignActivities(UserSignActivities other)
		: this()
	{
		signInfos_ = other.signInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSignActivities Clone()
	{
		return new UserSignActivities(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSignActivities);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSignActivities other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!signInfos_.Equals(other.signInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= signInfos_.GetHashCode();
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
		signInfos_.WriteTo(output, _repeated_signInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += signInfos_.CalculateSize(_repeated_signInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSignActivities other)
	{
		if (other != null)
		{
			signInfos_.Add(other.signInfos_);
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
				signInfos_.AddEntriesFrom(input, _repeated_signInfos_codec);
			}
		}
	}
}
