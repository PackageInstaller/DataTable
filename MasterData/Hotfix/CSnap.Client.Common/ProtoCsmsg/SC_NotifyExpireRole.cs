using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyExpireRole : IMessage<SC_NotifyExpireRole>, IMessage, IEquatable<SC_NotifyExpireRole>, IDeepCloneable<SC_NotifyExpireRole>
{
	private static readonly MessageParser<SC_NotifyExpireRole> _parser = new MessageParser<SC_NotifyExpireRole>(() => new SC_NotifyExpireRole());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyExpireRole> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	public SC_NotifyExpireRole()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireRole(SC_NotifyExpireRole other)
		: this()
	{
		roleIds_ = other.roleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireRole Clone()
	{
		return new SC_NotifyExpireRole(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyExpireRole);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyExpireRole other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roleIds_.GetHashCode();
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
		roleIds_.WriteTo(output, _repeated_roleIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyExpireRole other)
	{
		if (other != null)
		{
			roleIds_.Add(other.roleIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				roleIds_.AddEntriesFrom(input, _repeated_roleIds_codec);
			}
		}
	}
}
