using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GetRoleBuildPassiveSkillIdList : IMessage<SC_GetRoleBuildPassiveSkillIdList>, IMessage, IEquatable<SC_GetRoleBuildPassiveSkillIdList>, IDeepCloneable<SC_GetRoleBuildPassiveSkillIdList>
{
	private static readonly MessageParser<SC_GetRoleBuildPassiveSkillIdList> _parser = new MessageParser<SC_GetRoleBuildPassiveSkillIdList>(() => new SC_GetRoleBuildPassiveSkillIdList());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int RoleIdFieldNumber = 2;

	private int roleId_;

	public const int PassiveSkillIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_passiveSkillIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> passiveSkillIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetRoleBuildPassiveSkillIdList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(7);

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
	public RepeatedField<int> PassiveSkillIdList => passiveSkillIdList_;

	[DebuggerNonUserCode]
	public SC_GetRoleBuildPassiveSkillIdList()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetRoleBuildPassiveSkillIdList(SC_GetRoleBuildPassiveSkillIdList other)
		: this()
	{
		errorCode_ = other.errorCode_;
		roleId_ = other.roleId_;
		passiveSkillIdList_ = other.passiveSkillIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetRoleBuildPassiveSkillIdList Clone()
	{
		return new SC_GetRoleBuildPassiveSkillIdList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetRoleBuildPassiveSkillIdList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetRoleBuildPassiveSkillIdList other)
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
		if (!passiveSkillIdList_.Equals(other.passiveSkillIdList_))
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
		num ^= passiveSkillIdList_.GetHashCode();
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
		passiveSkillIdList_.WriteTo(output, _repeated_passiveSkillIdList_codec);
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
		num += passiveSkillIdList_.CalculateSize(_repeated_passiveSkillIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetRoleBuildPassiveSkillIdList other)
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
			passiveSkillIdList_.Add(other.passiveSkillIdList_);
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
			case 26u:
				passiveSkillIdList_.AddEntriesFrom(input, _repeated_passiveSkillIdList_codec);
				break;
			}
		}
	}
}
