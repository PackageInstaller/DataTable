using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTroopRoleShowInfoBase : IMessage<UserTroopRoleShowInfoBase>, IMessage, IEquatable<UserTroopRoleShowInfoBase>, IDeepCloneable<UserTroopRoleShowInfoBase>
{
	private static readonly MessageParser<UserTroopRoleShowInfoBase> _parser = new MessageParser<UserTroopRoleShowInfoBase>(() => new UserTroopRoleShowInfoBase());

	private UnknownFieldSet _unknownFields;

	public const int CfgIdFieldNumber = 1;

	private int cfgId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int StarFieldNumber = 3;

	private int star_;

	public const int RoleSkinFieldNumber = 6;

	private RoleSkinShow roleSkin_;

	public const int WeaponSkinFieldNumber = 7;

	private WeaponSkinShow weaponSkin_;

	public const int SecondaryWeaponSkinFieldNumber = 8;

	private WeaponSkinShow secondaryWeaponSkin_;

	public const int AvatarDecorationWearFieldNumber = 10;

	private static readonly MapField<int, int>.Codec _map_avatarDecorationWear_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 82u);

	private readonly MapField<int, int> avatarDecorationWear_ = new MapField<int, int>();

	public const int TrailingEffectIdFieldNumber = 12;

	private int trailingEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserTroopRoleShowInfoBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RoleSkinShow RoleSkin
	{
		get
		{
			return roleSkin_;
		}
		set
		{
			roleSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WeaponSkinShow WeaponSkin
	{
		get
		{
			return weaponSkin_;
		}
		set
		{
			weaponSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WeaponSkinShow SecondaryWeaponSkin
	{
		get
		{
			return secondaryWeaponSkin_;
		}
		set
		{
			secondaryWeaponSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> AvatarDecorationWear => avatarDecorationWear_;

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
	public UserTroopRoleShowInfoBase()
	{
	}

	[DebuggerNonUserCode]
	public UserTroopRoleShowInfoBase(UserTroopRoleShowInfoBase other)
		: this()
	{
		cfgId_ = other.cfgId_;
		level_ = other.level_;
		star_ = other.star_;
		roleSkin_ = ((other.roleSkin_ != null) ? other.roleSkin_.Clone() : null);
		weaponSkin_ = ((other.weaponSkin_ != null) ? other.weaponSkin_.Clone() : null);
		secondaryWeaponSkin_ = ((other.secondaryWeaponSkin_ != null) ? other.secondaryWeaponSkin_.Clone() : null);
		avatarDecorationWear_ = other.avatarDecorationWear_.Clone();
		trailingEffectId_ = other.trailingEffectId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTroopRoleShowInfoBase Clone()
	{
		return new UserTroopRoleShowInfoBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTroopRoleShowInfoBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTroopRoleShowInfoBase other)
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
		if (!object.Equals(RoleSkin, other.RoleSkin))
		{
			return false;
		}
		if (!object.Equals(WeaponSkin, other.WeaponSkin))
		{
			return false;
		}
		if (!object.Equals(SecondaryWeaponSkin, other.SecondaryWeaponSkin))
		{
			return false;
		}
		if (!AvatarDecorationWear.Equals(other.AvatarDecorationWear))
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
		if (roleSkin_ != null)
		{
			num ^= RoleSkin.GetHashCode();
		}
		if (weaponSkin_ != null)
		{
			num ^= WeaponSkin.GetHashCode();
		}
		if (secondaryWeaponSkin_ != null)
		{
			num ^= SecondaryWeaponSkin.GetHashCode();
		}
		num ^= AvatarDecorationWear.GetHashCode();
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
		if (roleSkin_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(RoleSkin);
		}
		if (weaponSkin_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(WeaponSkin);
		}
		if (secondaryWeaponSkin_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(SecondaryWeaponSkin);
		}
		avatarDecorationWear_.WriteTo(output, _map_avatarDecorationWear_codec);
		if (TrailingEffectId != 0)
		{
			output.WriteRawTag(96);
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
		if (roleSkin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleSkin);
		}
		if (weaponSkin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WeaponSkin);
		}
		if (secondaryWeaponSkin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SecondaryWeaponSkin);
		}
		num += avatarDecorationWear_.CalculateSize(_map_avatarDecorationWear_codec);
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
	public void MergeFrom(UserTroopRoleShowInfoBase other)
	{
		if (other == null)
		{
			return;
		}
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
		if (other.roleSkin_ != null)
		{
			if (roleSkin_ == null)
			{
				RoleSkin = new RoleSkinShow();
			}
			RoleSkin.MergeFrom(other.RoleSkin);
		}
		if (other.weaponSkin_ != null)
		{
			if (weaponSkin_ == null)
			{
				WeaponSkin = new WeaponSkinShow();
			}
			WeaponSkin.MergeFrom(other.WeaponSkin);
		}
		if (other.secondaryWeaponSkin_ != null)
		{
			if (secondaryWeaponSkin_ == null)
			{
				SecondaryWeaponSkin = new WeaponSkinShow();
			}
			SecondaryWeaponSkin.MergeFrom(other.SecondaryWeaponSkin);
		}
		avatarDecorationWear_.Add(other.avatarDecorationWear_);
		if (other.TrailingEffectId != 0)
		{
			TrailingEffectId = other.TrailingEffectId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 50u:
				if (roleSkin_ == null)
				{
					RoleSkin = new RoleSkinShow();
				}
				input.ReadMessage(RoleSkin);
				break;
			case 58u:
				if (weaponSkin_ == null)
				{
					WeaponSkin = new WeaponSkinShow();
				}
				input.ReadMessage(WeaponSkin);
				break;
			case 66u:
				if (secondaryWeaponSkin_ == null)
				{
					SecondaryWeaponSkin = new WeaponSkinShow();
				}
				input.ReadMessage(SecondaryWeaponSkin);
				break;
			case 82u:
				avatarDecorationWear_.AddEntriesFrom(input, _map_avatarDecorationWear_codec);
				break;
			case 96u:
				TrailingEffectId = input.ReadInt32();
				break;
			}
		}
	}
}
