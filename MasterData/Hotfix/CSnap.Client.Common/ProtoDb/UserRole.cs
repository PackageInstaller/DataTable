using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserRole : IMessage<UserRole>, IMessage, IEquatable<UserRole>, IDeepCloneable<UserRole>
{
	private static readonly MessageParser<UserRole> _parser = new MessageParser<UserRole>(() => new UserRole());

	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 1;

	private static readonly FieldCodec<Role> _repeated_roles_codec = FieldCodec.ForMessage(10u, Role.Parser);

	private readonly RepeatedField<Role> roles_ = new RepeatedField<Role>();

	[DebuggerNonUserCode]
	public static MessageParser<UserRole> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RoleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Role> Roles => roles_;

	[DebuggerNonUserCode]
	public UserRole()
	{
	}

	[DebuggerNonUserCode]
	public UserRole(UserRole other)
		: this()
	{
		roles_ = other.roles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserRole Clone()
	{
		return new UserRole(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserRole);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserRole other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roles_.GetHashCode();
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
		roles_.WriteTo(output, _repeated_roles_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roles_.CalculateSize(_repeated_roles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserRole other)
	{
		if (other != null)
		{
			roles_.Add(other.roles_);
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
				roles_.AddEntriesFrom(input, _repeated_roles_codec);
			}
		}
	}
}
