using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class ReportRoleInfo : IMessage<ReportRoleInfo>, IMessage, IEquatable<ReportRoleInfo>, IDeepCloneable<ReportRoleInfo>
{
	private static readonly MessageParser<ReportRoleInfo> _parser = new MessageParser<ReportRoleInfo>(() => new ReportRoleInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int GradeFieldNumber = 2;

	private int grade_;

	public const int RoleSkinIdFieldNumber = 3;

	private int roleSkinId_;

	public const int WeaponSkinIdFieldNumber = 4;

	private int weaponSkinId_;

	public const int AvatarIdFieldNumber = 5;

	private int avatarId_;

	public const int TrailingEffectIdFieldNumber = 6;

	private int trailingEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<ReportRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReportReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponSkinId
	{
		get
		{
			return weaponSkinId_;
		}
		set
		{
			weaponSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AvatarId
	{
		get
		{
			return avatarId_;
		}
		set
		{
			avatarId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrailingEffectId
	{
		get
		{
			return trailingEffectId_;
		}
		set
		{
			trailingEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReportRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ReportRoleInfo(ReportRoleInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		grade_ = other.grade_;
		roleSkinId_ = other.roleSkinId_;
		weaponSkinId_ = other.weaponSkinId_;
		avatarId_ = other.avatarId_;
		trailingEffectId_ = other.trailingEffectId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReportRoleInfo Clone()
	{
		return new ReportRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ReportRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReportRoleInfo other)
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
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (WeaponSkinId != other.WeaponSkinId)
		{
			return false;
		}
		if (AvatarId != other.AvatarId)
		{
			return false;
		}
		if (TrailingEffectId != other.TrailingEffectId)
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
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (WeaponSkinId != 0)
		{
			num ^= WeaponSkinId.GetHashCode();
		}
		if (AvatarId != 0)
		{
			num ^= AvatarId.GetHashCode();
		}
		if (TrailingEffectId != 0)
		{
			num ^= TrailingEffectId.GetHashCode();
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
		if (RoleSkinId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(RoleSkinId);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(WeaponSkinId);
		}
		if (AvatarId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(AvatarId);
		}
		if (TrailingEffectId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(TrailingEffectId);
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
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (WeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponSkinId);
		}
		if (AvatarId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AvatarId);
		}
		if (TrailingEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrailingEffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReportRoleInfo other)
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
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			if (other.WeaponSkinId != 0)
			{
				WeaponSkinId = other.WeaponSkinId;
			}
			if (other.AvatarId != 0)
			{
				AvatarId = other.AvatarId;
			}
			if (other.TrailingEffectId != 0)
			{
				TrailingEffectId = other.TrailingEffectId;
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
			case 24u:
				RoleSkinId = input.ReadInt32();
				break;
			case 32u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 40u:
				AvatarId = input.ReadInt32();
				break;
			case 48u:
				TrailingEffectId = input.ReadInt32();
				break;
			}
		}
	}
}
