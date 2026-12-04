using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyRoleBuildPassiveSkillId : IMessage<SC_NotifyRoleBuildPassiveSkillId>, IMessage, IEquatable<SC_NotifyRoleBuildPassiveSkillId>, IDeepCloneable<SC_NotifyRoleBuildPassiveSkillId>
{
	private static readonly MessageParser<SC_NotifyRoleBuildPassiveSkillId> _parser = new MessageParser<SC_NotifyRoleBuildPassiveSkillId>(() => new SC_NotifyRoleBuildPassiveSkillId());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int PassiveSkillIdFieldNumber = 2;

	private int passiveSkillId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyRoleBuildPassiveSkillId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(8);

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
	public int PassiveSkillId
	{
		get
		{
			return passiveSkillId_;
		}
		set
		{
			passiveSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleBuildPassiveSkillId()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleBuildPassiveSkillId(SC_NotifyRoleBuildPassiveSkillId other)
		: this()
	{
		roleId_ = other.roleId_;
		passiveSkillId_ = other.passiveSkillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleBuildPassiveSkillId Clone()
	{
		return new SC_NotifyRoleBuildPassiveSkillId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyRoleBuildPassiveSkillId);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyRoleBuildPassiveSkillId other)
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
		if (PassiveSkillId != other.PassiveSkillId)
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
		if (PassiveSkillId != 0)
		{
			num ^= PassiveSkillId.GetHashCode();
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
		if (PassiveSkillId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(PassiveSkillId);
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
		if (PassiveSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassiveSkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyRoleBuildPassiveSkillId other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.PassiveSkillId != 0)
			{
				PassiveSkillId = other.PassiveSkillId;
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
				PassiveSkillId = input.ReadInt32();
				break;
			}
		}
	}
}
