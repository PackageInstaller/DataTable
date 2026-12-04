using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserBuffs : IMessage<UserBuffs>, IMessage, IEquatable<UserBuffs>, IDeepCloneable<UserBuffs>
{
	private static readonly MessageParser<UserBuffs> _parser = new MessageParser<UserBuffs>(() => new UserBuffs());

	private UnknownFieldSet _unknownFields;

	public const int BuffsFieldNumber = 1;

	private static readonly FieldCodec<UserBuff> _repeated_buffs_codec = FieldCodec.ForMessage(10u, UserBuff.Parser);

	private readonly RepeatedField<UserBuff> buffs_ = new RepeatedField<UserBuff>();

	[DebuggerNonUserCode]
	public static MessageParser<UserBuffs> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserBuff> Buffs => buffs_;

	[DebuggerNonUserCode]
	public UserBuffs()
	{
	}

	[DebuggerNonUserCode]
	public UserBuffs(UserBuffs other)
		: this()
	{
		buffs_ = other.buffs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBuffs Clone()
	{
		return new UserBuffs(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBuffs);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBuffs other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!buffs_.Equals(other.buffs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= buffs_.GetHashCode();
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
		buffs_.WriteTo(output, _repeated_buffs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += buffs_.CalculateSize(_repeated_buffs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBuffs other)
	{
		if (other != null)
		{
			buffs_.Add(other.buffs_);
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
				buffs_.AddEntriesFrom(input, _repeated_buffs_codec);
			}
		}
	}
}
