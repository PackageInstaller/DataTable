using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_RoleGradeUp : IMessage<CS_RoleGradeUp>, IMessage, IEquatable<CS_RoleGradeUp>, IDeepCloneable<CS_RoleGradeUp>
{
	private static readonly MessageParser<CS_RoleGradeUp> _parser = new MessageParser<CS_RoleGradeUp>(() => new CS_RoleGradeUp());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int GradeFieldNumber = 2;

	private int grade_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_RoleGradeUp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return grade_;
		}
		set
		{
			grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_RoleGradeUp()
	{
	}

	[DebuggerNonUserCode]
	public CS_RoleGradeUp(CS_RoleGradeUp other)
		: this()
	{
		roleId_ = other.roleId_;
		grade_ = other.grade_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_RoleGradeUp Clone()
	{
		return new CS_RoleGradeUp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_RoleGradeUp);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_RoleGradeUp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (Grade != other.Grade)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoleId);
		}
		if (Grade != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Grade);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_RoleGradeUp other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Grade != 0)
			{
				Grade = other.Grade;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				RoleId = input.ReadInt32();
				break;
			case 16u:
				Grade = input.ReadInt32();
				break;
			}
		}
	}
}
