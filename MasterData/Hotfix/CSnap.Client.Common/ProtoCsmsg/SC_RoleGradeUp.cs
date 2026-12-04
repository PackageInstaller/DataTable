using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RoleGradeUp : IMessage<SC_RoleGradeUp>, IMessage, IEquatable<SC_RoleGradeUp>, IDeepCloneable<SC_RoleGradeUp>
{
	private static readonly MessageParser<SC_RoleGradeUp> _parser = new MessageParser<SC_RoleGradeUp>(() => new SC_RoleGradeUp());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int RoleIdFieldNumber = 2;

	private int roleId_;

	public const int BeforeGradeFieldNumber = 3;

	private int beforeGrade_;

	public const int AfterGradeFieldNumber = 4;

	private int afterGrade_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_RoleGradeUp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public int BeforeGrade
	{
		get
		{
			return beforeGrade_;
		}
		set
		{
			beforeGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AfterGrade
	{
		get
		{
			return afterGrade_;
		}
		set
		{
			afterGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_RoleGradeUp()
	{
	}

	[DebuggerNonUserCode]
	public SC_RoleGradeUp(SC_RoleGradeUp other)
		: this()
	{
		errorCode_ = other.errorCode_;
		roleId_ = other.roleId_;
		beforeGrade_ = other.beforeGrade_;
		afterGrade_ = other.afterGrade_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RoleGradeUp Clone()
	{
		return new SC_RoleGradeUp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RoleGradeUp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RoleGradeUp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (BeforeGrade != other.BeforeGrade)
		{
			return false;
		}
		if (AfterGrade != other.AfterGrade)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (BeforeGrade != 0)
		{
			num ^= BeforeGrade.GetHashCode();
		}
		if (AfterGrade != 0)
		{
			num ^= AfterGrade.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoleId);
		}
		if (BeforeGrade != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(BeforeGrade);
		}
		if (AfterGrade != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(AfterGrade);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (BeforeGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeforeGrade);
		}
		if (AfterGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterGrade);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RoleGradeUp other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.BeforeGrade != 0)
			{
				BeforeGrade = other.BeforeGrade;
			}
			if (other.AfterGrade != 0)
			{
				AfterGrade = other.AfterGrade;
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				RoleId = input.ReadInt32();
				break;
			case 24u:
				BeforeGrade = input.ReadInt32();
				break;
			case 32u:
				AfterGrade = input.ReadInt32();
				break;
			}
		}
	}
}
