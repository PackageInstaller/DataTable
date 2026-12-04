using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyALLRoleInfo : IMessage<SC_NotifyALLRoleInfo>, IMessage, IEquatable<SC_NotifyALLRoleInfo>, IDeepCloneable<SC_NotifyALLRoleInfo>
{
	private static readonly MessageParser<SC_NotifyALLRoleInfo> _parser = new MessageParser<SC_NotifyALLRoleInfo>(() => new SC_NotifyALLRoleInfo());

	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 1;

	private static readonly MapField<int, Role>.Codec _map_roles_codec = new MapField<int, Role>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, Role.Parser), 10u);

	private readonly MapField<int, Role> roles_ = new MapField<int, Role>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyALLRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, Role> Roles => roles_;

	[DebuggerNonUserCode]
	public SC_NotifyALLRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyALLRoleInfo(SC_NotifyALLRoleInfo other)
		: this()
	{
		roles_ = other.roles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyALLRoleInfo Clone()
	{
		return new SC_NotifyALLRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyALLRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyALLRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Roles.Equals(other.Roles))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Roles.GetHashCode();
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
		roles_.WriteTo(output, _map_roles_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roles_.CalculateSize(_map_roles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyALLRoleInfo other)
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
				roles_.AddEntriesFrom(input, _map_roles_codec);
			}
		}
	}
}
