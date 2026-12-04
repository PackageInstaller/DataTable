using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetGradeReward : IMessage<CS_GetGradeReward>, IMessage, IEquatable<CS_GetGradeReward>, IDeepCloneable<CS_GetGradeReward>
{
	private static readonly MessageParser<CS_GetGradeReward> _parser = new MessageParser<CS_GetGradeReward>(() => new CS_GetGradeReward());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int GradeIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_gradeIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> gradeIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetGradeReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(11);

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
	public RepeatedField<int> GradeIdList => gradeIdList_;

	[DebuggerNonUserCode]
	public CS_GetGradeReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetGradeReward(CS_GetGradeReward other)
		: this()
	{
		roleId_ = other.roleId_;
		gradeIdList_ = other.gradeIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetGradeReward Clone()
	{
		return new CS_GetGradeReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetGradeReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetGradeReward other)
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
		if (!gradeIdList_.Equals(other.gradeIdList_))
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
		num ^= gradeIdList_.GetHashCode();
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
		gradeIdList_.WriteTo(output, _repeated_gradeIdList_codec);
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
		num += gradeIdList_.CalculateSize(_repeated_gradeIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetGradeReward other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			gradeIdList_.Add(other.gradeIdList_);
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
			case 18u:
				gradeIdList_.AddEntriesFrom(input, _repeated_gradeIdList_codec);
				break;
			}
		}
	}
}
