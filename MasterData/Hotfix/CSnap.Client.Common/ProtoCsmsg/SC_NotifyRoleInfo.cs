using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyRoleInfo : IMessage<SC_NotifyRoleInfo>, IMessage, IEquatable<SC_NotifyRoleInfo>, IDeepCloneable<SC_NotifyRoleInfo>
{
	private static readonly MessageParser<SC_NotifyRoleInfo> _parser = new MessageParser<SC_NotifyRoleInfo>(() => new SC_NotifyRoleInfo());

	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 1;

	private static readonly MapField<int, Role>.Codec _map_roles_codec = new MapField<int, Role>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, Role.Parser), 10u);

	private readonly MapField<int, Role> roles_ = new MapField<int, Role>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, Role> Roles => roles_;

	[DebuggerNonUserCode]
	public SC_NotifyRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleInfo(SC_NotifyRoleInfo other)
		: this()
	{
		roles_ = other.roles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleInfo Clone()
	{
		return new SC_NotifyRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyRoleInfo other)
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
	public void MergeFrom(SC_NotifyRoleInfo other)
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
