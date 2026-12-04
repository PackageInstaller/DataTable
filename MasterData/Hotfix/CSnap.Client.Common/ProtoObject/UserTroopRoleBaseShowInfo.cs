using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTroopRoleBaseShowInfo : IMessage<UserTroopRoleBaseShowInfo>, IMessage, IEquatable<UserTroopRoleBaseShowInfo>, IDeepCloneable<UserTroopRoleBaseShowInfo>
{
	private static readonly MessageParser<UserTroopRoleBaseShowInfo> _parser = new MessageParser<UserTroopRoleBaseShowInfo>(() => new UserTroopRoleBaseShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int CfgIdFieldNumber = 1;

	private int cfgId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int StarFieldNumber = 3;

	private int star_;

	public const int RoleSkinIdFieldNumber = 4;

	private int roleSkinId_;

	public const int WeaponSkinIdFieldNumber = 5;

	private int weaponSkinId_;

	public const int SecondaryWeaponSkinIdFieldNumber = 6;

	private int secondaryWeaponSkinId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserTroopRoleBaseShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CfgId
	{
		get
		{
			return cfgId_;
		}
		set
		{
			cfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return star_;
		}
		set
		{
			star_ = value;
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
	public int SecondaryWeaponSkinId
	{
		get
		{
			return secondaryWeaponSkinId_;
		}
		set
		{
			secondaryWeaponSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroopRoleBaseShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserTroopRoleBaseShowInfo(UserTroopRoleBaseShowInfo other)
		: this()
	{
		cfgId_ = other.cfgId_;
		level_ = other.level_;
		star_ = other.star_;
		roleSkinId_ = other.roleSkinId_;
		weaponSkinId_ = other.weaponSkinId_;
		secondaryWeaponSkinId_ = other.secondaryWeaponSkinId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTroopRoleBaseShowInfo Clone()
	{
		return new UserTroopRoleBaseShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTroopRoleBaseShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTroopRoleBaseShowInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CfgId != other.CfgId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Star != other.Star)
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
		if (SecondaryWeaponSkinId != other.SecondaryWeaponSkinId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CfgId != 0)
		{
			num ^= CfgId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (WeaponSkinId != 0)
		{
			num ^= WeaponSkinId.GetHashCode();
		}
		if (SecondaryWeaponSkinId != 0)
		{
			num ^= SecondaryWeaponSkinId.GetHashCode();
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
		if (CfgId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(CfgId);
		}
		if (Level != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Level);
		}
		if (Star != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Star);
		}
		if (RoleSkinId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(RoleSkinId);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(WeaponSkinId);
		}
		if (SecondaryWeaponSkinId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(SecondaryWeaponSkinId);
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
		if (CfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CfgId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (WeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponSkinId);
		}
		if (SecondaryWeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondaryWeaponSkinId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTroopRoleBaseShowInfo other)
	{
		if (other != null)
		{
			if (other.CfgId != 0)
			{
				CfgId = other.CfgId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Star != 0)
			{
				Star = other.Star;
			}
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			if (other.WeaponSkinId != 0)
			{
				WeaponSkinId = other.WeaponSkinId;
			}
			if (other.SecondaryWeaponSkinId != 0)
			{
				SecondaryWeaponSkinId = other.SecondaryWeaponSkinId;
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
				CfgId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Star = input.ReadInt32();
				break;
			case 32u:
				RoleSkinId = input.ReadInt32();
				break;
			case 40u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 48u:
				SecondaryWeaponSkinId = input.ReadInt32();
				break;
			}
		}
	}
}
