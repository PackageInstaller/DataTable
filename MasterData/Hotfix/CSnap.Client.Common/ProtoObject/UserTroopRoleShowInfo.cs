using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTroopRoleShowInfo : IMessage<UserTroopRoleShowInfo>, IMessage, IEquatable<UserTroopRoleShowInfo>, IDeepCloneable<UserTroopRoleShowInfo>
{
	private static readonly MessageParser<UserTroopRoleShowInfo> _parser = new MessageParser<UserTroopRoleShowInfo>(() => new UserTroopRoleShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int CfgIdFieldNumber = 1;

	private int cfgId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int StarFieldNumber = 3;

	private int star_;

	public const int AttrFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_attr_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> attr_ = new MapField<int, long>();

	public const int SkillFieldNumber = 5;

	private static readonly MapField<int, int>.Codec _map_skill_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 42u);

	private readonly MapField<int, int> skill_ = new MapField<int, int>();

	public const int RoleSkinFieldNumber = 6;

	private RoleSkin roleSkin_;

	public const int WeaponSkinFieldNumber = 7;

	private WeaponSkin weaponSkin_;

	public const int SecondaryWeaponSkinFieldNumber = 8;

	private WeaponSkin secondaryWeaponSkin_;

	public const int BdIdListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_bdIdList_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> bdIdList_ = new RepeatedField<int>();

	public const int AvatarDecorationWearFieldNumber = 10;

	private static readonly MapField<int, int>.Codec _map_avatarDecorationWear_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 82u);

	private readonly MapField<int, int> avatarDecorationWear_ = new MapField<int, int>();

	public const int AiBehaviorIdFieldNumber = 11;

	private int aiBehaviorId_;

	public const int TrailingEffectIdFieldNumber = 12;

	private int trailingEffectId_;

	public const int NormalBdFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_normalBd_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> normalBd_ = new RepeatedField<int>();

	public const int BdGroupsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_bdGroups_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> bdGroups_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserTroopRoleShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(1);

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
	public MapField<int, long> Attr => attr_;

	[DebuggerNonUserCode]
	public MapField<int, int> Skill => skill_;

	[DebuggerNonUserCode]
	public RoleSkin RoleSkin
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
	public WeaponSkin WeaponSkin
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
	public WeaponSkin SecondaryWeaponSkin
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
	public RepeatedField<int> BdIdList => bdIdList_;

	[DebuggerNonUserCode]
	public MapField<int, int> AvatarDecorationWear => avatarDecorationWear_;

	[DebuggerNonUserCode]
	public int AiBehaviorId
	{
		get
		{
			return aiBehaviorId_;
		}
		set
		{
			aiBehaviorId_ = value;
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
	public RepeatedField<int> NormalBd => normalBd_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BdGroups => bdGroups_;

	[DebuggerNonUserCode]
	public UserTroopRoleShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserTroopRoleShowInfo(UserTroopRoleShowInfo other)
		: this()
	{
		cfgId_ = other.cfgId_;
		level_ = other.level_;
		star_ = other.star_;
		attr_ = other.attr_.Clone();
		skill_ = other.skill_.Clone();
		roleSkin_ = ((other.roleSkin_ != null) ? other.roleSkin_.Clone() : null);
		weaponSkin_ = ((other.weaponSkin_ != null) ? other.weaponSkin_.Clone() : null);
		secondaryWeaponSkin_ = ((other.secondaryWeaponSkin_ != null) ? other.secondaryWeaponSkin_.Clone() : null);
		bdIdList_ = other.bdIdList_.Clone();
		avatarDecorationWear_ = other.avatarDecorationWear_.Clone();
		aiBehaviorId_ = other.aiBehaviorId_;
		trailingEffectId_ = other.trailingEffectId_;
		normalBd_ = other.normalBd_.Clone();
		bdGroups_ = other.bdGroups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTroopRoleShowInfo Clone()
	{
		return new UserTroopRoleShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTroopRoleShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTroopRoleShowInfo other)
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
		if (!Attr.Equals(other.Attr))
		{
			return false;
		}
		if (!Skill.Equals(other.Skill))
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
		if (!bdIdList_.Equals(other.bdIdList_))
		{
			return false;
		}
		if (!AvatarDecorationWear.Equals(other.AvatarDecorationWear))
		{
			return false;
		}
		if (AiBehaviorId != other.AiBehaviorId)
		{
			return false;
		}
		if (TrailingEffectId != other.TrailingEffectId)
		{
			return false;
		}
		if (!normalBd_.Equals(other.normalBd_))
		{
			return false;
		}
		if (!bdGroups_.Equals(other.bdGroups_))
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
		num ^= Attr.GetHashCode();
		num ^= Skill.GetHashCode();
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
		num ^= bdIdList_.GetHashCode();
		num ^= AvatarDecorationWear.GetHashCode();
		if (AiBehaviorId != 0)
		{
			num ^= AiBehaviorId.GetHashCode();
		}
		if (TrailingEffectId != 0)
		{
			num ^= TrailingEffectId.GetHashCode();
		}
		num ^= normalBd_.GetHashCode();
		num ^= bdGroups_.GetHashCode();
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
		attr_.WriteTo(output, _map_attr_codec);
		skill_.WriteTo(output, _map_skill_codec);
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
		bdIdList_.WriteTo(output, _repeated_bdIdList_codec);
		avatarDecorationWear_.WriteTo(output, _map_avatarDecorationWear_codec);
		if (AiBehaviorId != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(AiBehaviorId);
		}
		if (TrailingEffectId != 0)
		{
			output.WriteRawTag(96);
			output.WriteInt32(TrailingEffectId);
		}
		normalBd_.WriteTo(output, _repeated_normalBd_codec);
		bdGroups_.WriteTo(output, _repeated_bdGroups_codec);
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
		num += attr_.CalculateSize(_map_attr_codec);
		num += skill_.CalculateSize(_map_skill_codec);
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
		num += bdIdList_.CalculateSize(_repeated_bdIdList_codec);
		num += avatarDecorationWear_.CalculateSize(_map_avatarDecorationWear_codec);
		if (AiBehaviorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiBehaviorId);
		}
		if (TrailingEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrailingEffectId);
		}
		num += normalBd_.CalculateSize(_repeated_normalBd_codec);
		num += bdGroups_.CalculateSize(_repeated_bdGroups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTroopRoleShowInfo other)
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
		attr_.Add(other.attr_);
		skill_.Add(other.skill_);
		if (other.roleSkin_ != null)
		{
			if (roleSkin_ == null)
			{
				RoleSkin = new RoleSkin();
			}
			RoleSkin.MergeFrom(other.RoleSkin);
		}
		if (other.weaponSkin_ != null)
		{
			if (weaponSkin_ == null)
			{
				WeaponSkin = new WeaponSkin();
			}
			WeaponSkin.MergeFrom(other.WeaponSkin);
		}
		if (other.secondaryWeaponSkin_ != null)
		{
			if (secondaryWeaponSkin_ == null)
			{
				SecondaryWeaponSkin = new WeaponSkin();
			}
			SecondaryWeaponSkin.MergeFrom(other.SecondaryWeaponSkin);
		}
		bdIdList_.Add(other.bdIdList_);
		avatarDecorationWear_.Add(other.avatarDecorationWear_);
		if (other.AiBehaviorId != 0)
		{
			AiBehaviorId = other.AiBehaviorId;
		}
		if (other.TrailingEffectId != 0)
		{
			TrailingEffectId = other.TrailingEffectId;
		}
		normalBd_.Add(other.normalBd_);
		bdGroups_.Add(other.bdGroups_);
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
			case 34u:
				attr_.AddEntriesFrom(input, _map_attr_codec);
				break;
			case 42u:
				skill_.AddEntriesFrom(input, _map_skill_codec);
				break;
			case 50u:
				if (roleSkin_ == null)
				{
					RoleSkin = new RoleSkin();
				}
				input.ReadMessage(RoleSkin);
				break;
			case 58u:
				if (weaponSkin_ == null)
				{
					WeaponSkin = new WeaponSkin();
				}
				input.ReadMessage(WeaponSkin);
				break;
			case 66u:
				if (secondaryWeaponSkin_ == null)
				{
					SecondaryWeaponSkin = new WeaponSkin();
				}
				input.ReadMessage(SecondaryWeaponSkin);
				break;
			case 72u:
			case 74u:
				bdIdList_.AddEntriesFrom(input, _repeated_bdIdList_codec);
				break;
			case 82u:
				avatarDecorationWear_.AddEntriesFrom(input, _map_avatarDecorationWear_codec);
				break;
			case 88u:
				AiBehaviorId = input.ReadInt32();
				break;
			case 96u:
				TrailingEffectId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				normalBd_.AddEntriesFrom(input, _repeated_normalBd_codec);
				break;
			case 112u:
			case 114u:
				bdGroups_.AddEntriesFrom(input, _repeated_bdGroups_codec);
				break;
			}
		}
	}
}
