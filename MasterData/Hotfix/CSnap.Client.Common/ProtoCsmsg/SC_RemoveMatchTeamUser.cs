using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RemoveMatchTeamUser : IMessage<SC_RemoveMatchTeamUser>, IMessage, IEquatable<SC_RemoveMatchTeamUser>, IDeepCloneable<SC_RemoveMatchTeamUser>
{
	private static readonly MessageParser<SC_RemoveMatchTeamUser> _parser = new MessageParser<SC_RemoveMatchTeamUser>(() => new SC_RemoveMatchTeamUser());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_RemoveMatchTeamUser> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_RemoveMatchTeamUser()
	{
	}

	[DebuggerNonUserCode]
	public SC_RemoveMatchTeamUser(SC_RemoveMatchTeamUser other)
		: this()
	{
		userId_ = other.userId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RemoveMatchTeamUser Clone()
	{
		return new SC_RemoveMatchTeamUser(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RemoveMatchTeamUser);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RemoveMatchTeamUser other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RemoveMatchTeamUser other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				UserId = input.ReadUInt32();
			}
		}
	}
}
