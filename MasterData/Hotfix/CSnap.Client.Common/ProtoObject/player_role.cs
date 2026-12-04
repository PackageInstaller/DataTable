using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class player_role : IMessage<player_role>, IMessage, IEquatable<player_role>, IDeepCloneable<player_role>
{
	private static readonly MessageParser<player_role> _parser = new MessageParser<player_role>(() => new player_role());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private uint roleId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int AttrFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_attr_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> attr_ = new MapField<int, long>();

	public const int SkillFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_skill_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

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

	public const int AiIdFieldNumber = 11;

	private int aiId_;

	public const int AnimIdFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_animId_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> animId_ = new RepeatedField<int>();

	public const int TrailingEffectIdFieldNumber = 13;

	private int trailingEffectId_;

	public const int AiBdFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_aiBd_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> aiBd_ = new RepeatedField<int>();

	public const int BdGroupIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_bdGroupId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> bdGroupId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<player_role> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsaBattleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint RoleId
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
	public int AiId
	{
		get
		{
			return aiId_;
		}
		set
		{
			aiId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AnimId => animId_;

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
	public RepeatedField<int> AiBd => aiBd_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BdGroupId => bdGroupId_;

	[DebuggerNonUserCode]
	public player_role()
	{
	}

	[DebuggerNonUserCode]
	public player_role(player_role other)
		: this()
	{
		roleId_ = other.roleId_;
		level_ = other.level_;
		attr_ = other.attr_.Clone();
		skill_ = other.skill_.Clone();
		roleSkin_ = ((other.roleSkin_ != null) ? other.roleSkin_.Clone() : null);
		weaponSkin_ = ((other.weaponSkin_ != null) ? other.weaponSkin_.Clone() : null);
		secondaryWeaponSkin_ = ((other.secondaryWeaponSkin_ != null) ? other.secondaryWeaponSkin_.Clone() : null);
		bdIdList_ = other.bdIdList_.Clone();
		avatarDecorationWear_ = other.avatarDecorationWear_.Clone();
		aiId_ = other.aiId_;
		animId_ = other.animId_.Clone();
		trailingEffectId_ = other.trailingEffectId_;
		aiBd_ = other.aiBd_.Clone();
		bdGroupId_ = other.bdGroupId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public player_role Clone()
	{
		return new player_role(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as player_role);
	}

	[DebuggerNonUserCode]
	public bool Equals(player_role other)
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
		if (Level != other.Level)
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
		if (AiId != other.AiId)
		{
			return false;
		}
		if (!animId_.Equals(other.animId_))
		{
			return false;
		}
		if (TrailingEffectId != other.TrailingEffectId)
		{
			return false;
		}
		if (!aiBd_.Equals(other.aiBd_))
		{
			return false;
		}
		if (!bdGroupId_.Equals(other.bdGroupId_))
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (AiId != 0)
		{
			num ^= AiId.GetHashCode();
		}
		num ^= animId_.GetHashCode();
		if (TrailingEffectId != 0)
		{
			num ^= TrailingEffectId.GetHashCode();
		}
		num ^= aiBd_.GetHashCode();
		num ^= bdGroupId_.GetHashCode();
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
			output.WriteUInt32(RoleId);
		}
		if (Level != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Level);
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
		if (AiId != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(AiId);
		}
		animId_.WriteTo(output, _repeated_animId_codec);
		if (TrailingEffectId != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(TrailingEffectId);
		}
		aiBd_.WriteTo(output, _repeated_aiBd_codec);
		bdGroupId_.WriteTo(output, _repeated_bdGroupId_codec);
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
			num += 1 + CodedOutputStream.ComputeUInt32Size(RoleId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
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
		if (AiId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiId);
		}
		num += animId_.CalculateSize(_repeated_animId_codec);
		if (TrailingEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrailingEffectId);
		}
		num += aiBd_.CalculateSize(_repeated_aiBd_codec);
		num += bdGroupId_.CalculateSize(_repeated_bdGroupId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(player_role other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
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
		if (other.AiId != 0)
		{
			AiId = other.AiId;
		}
		animId_.Add(other.animId_);
		if (other.TrailingEffectId != 0)
		{
			TrailingEffectId = other.TrailingEffectId;
		}
		aiBd_.Add(other.aiBd_);
		bdGroupId_.Add(other.bdGroupId_);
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
				RoleId = input.ReadUInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 26u:
				attr_.AddEntriesFrom(input, _map_attr_codec);
				break;
			case 34u:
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
				AiId = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				animId_.AddEntriesFrom(input, _repeated_animId_codec);
				break;
			case 104u:
				TrailingEffectId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				aiBd_.AddEntriesFrom(input, _repeated_aiBd_codec);
				break;
			case 120u:
			case 122u:
				bdGroupId_.AddEntriesFrom(input, _repeated_bdGroupId_codec);
				break;
			}
		}
	}
}
