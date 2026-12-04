using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class Role : IMessage<Role>, IMessage, IEquatable<Role>, IDeepCloneable<Role>
{
	private static readonly MessageParser<Role> _parser = new MessageParser<Role>(() => new Role());

	private UnknownFieldSet _unknownFields;

	public const int GuidFieldNumber = 1;

	private ulong guid_;

	public const int CfgIdFieldNumber = 2;

	private int cfgId_;

	public const int GradeFieldNumber = 3;

	private int grade_;

	public const int GetTimeFieldNumber = 4;

	private long getTime_;

	public const int SkinIdFieldNumber = 5;

	private int skinId_;

	public const int WeaponSkinIdFieldNumber = 6;

	private int weaponSkinId_;

	public const int PassiveSkillIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_passiveSkillIdList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> passiveSkillIdList_ = new RepeatedField<int>();

	public const int BDRedsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_bDReds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> bDReds_ = new RepeatedField<int>();

	public const int IsNewFieldNumber = 9;

	private bool isNew_;

	public const int SecondaryWeaponSkinIdFieldNumber = 10;

	private int secondaryWeaponSkinId_;

	public const int ExpireTimeFieldNumber = 11;

	private long expireTime_;

	public const int LastAddTimeFieldNumber = 12;

	private int lastAddTime_;

	public const int ExperienceCardIdFieldNumber = 13;

	private int experienceCardId_;

	public const int GradeRewardFlagsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_gradeRewardFlags_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> gradeRewardFlags_ = new RepeatedField<int>();

	public const int GradeExpFieldNumber = 16;

	private long gradeExp_;

	public const int DailyAddExpFieldNumber = 17;

	private long dailyAddExp_;

	public const int TrailingEffectIdFieldNumber = 18;

	private int trailingEffectId_;

	public const int AvatarDecorationWearMapFieldNumber = 19;

	private static readonly MapField<int, RoleAvatarDecoration>.Codec _map_avatarDecorationWearMap_codec = new MapField<int, RoleAvatarDecoration>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, RoleAvatarDecoration.Parser), 154u);

	private readonly MapField<int, RoleAvatarDecoration> avatarDecorationWearMap_ = new MapField<int, RoleAvatarDecoration>();

	[DebuggerNonUserCode]
	public static MessageParser<Role> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RoleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Guid
	{
		get
		{
			return guid_;
		}
		set
		{
			guid_ = value;
		}
	}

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
	public long GetTime
	{
		get
		{
			return getTime_;
		}
		set
		{
			getTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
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
	public RepeatedField<int> PassiveSkillIdList => passiveSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BDReds => bDReds_;

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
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
	public long ExpireTime
	{
		get
		{
			return expireTime_;
		}
		set
		{
			expireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastAddTime
	{
		get
		{
			return lastAddTime_;
		}
		set
		{
			lastAddTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExperienceCardId
	{
		get
		{
			return experienceCardId_;
		}
		set
		{
			experienceCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GradeRewardFlags => gradeRewardFlags_;

	[DebuggerNonUserCode]
	public long GradeExp
	{
		get
		{
			return gradeExp_;
		}
		set
		{
			gradeExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long DailyAddExp
	{
		get
		{
			return dailyAddExp_;
		}
		set
		{
			dailyAddExp_ = value;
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
	public MapField<int, RoleAvatarDecoration> AvatarDecorationWearMap => avatarDecorationWearMap_;

	[DebuggerNonUserCode]
	public Role()
	{
	}

	[DebuggerNonUserCode]
	public Role(Role other)
		: this()
	{
		guid_ = other.guid_;
		cfgId_ = other.cfgId_;
		grade_ = other.grade_;
		getTime_ = other.getTime_;
		skinId_ = other.skinId_;
		weaponSkinId_ = other.weaponSkinId_;
		passiveSkillIdList_ = other.passiveSkillIdList_.Clone();
		bDReds_ = other.bDReds_.Clone();
		isNew_ = other.isNew_;
		secondaryWeaponSkinId_ = other.secondaryWeaponSkinId_;
		expireTime_ = other.expireTime_;
		lastAddTime_ = other.lastAddTime_;
		experienceCardId_ = other.experienceCardId_;
		gradeRewardFlags_ = other.gradeRewardFlags_.Clone();
		gradeExp_ = other.gradeExp_;
		dailyAddExp_ = other.dailyAddExp_;
		trailingEffectId_ = other.trailingEffectId_;
		avatarDecorationWearMap_ = other.avatarDecorationWearMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Role Clone()
	{
		return new Role(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Role);
	}

	[DebuggerNonUserCode]
	public bool Equals(Role other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Guid != other.Guid)
		{
			return false;
		}
		if (CfgId != other.CfgId)
		{
			return false;
		}
		if (Grade != other.Grade)
		{
			return false;
		}
		if (GetTime != other.GetTime)
		{
			return false;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (WeaponSkinId != other.WeaponSkinId)
		{
			return false;
		}
		if (!passiveSkillIdList_.Equals(other.passiveSkillIdList_))
		{
			return false;
		}
		if (!bDReds_.Equals(other.bDReds_))
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (SecondaryWeaponSkinId != other.SecondaryWeaponSkinId)
		{
			return false;
		}
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		if (LastAddTime != other.LastAddTime)
		{
			return false;
		}
		if (ExperienceCardId != other.ExperienceCardId)
		{
			return false;
		}
		if (!gradeRewardFlags_.Equals(other.gradeRewardFlags_))
		{
			return false;
		}
		if (GradeExp != other.GradeExp)
		{
			return false;
		}
		if (DailyAddExp != other.DailyAddExp)
		{
			return false;
		}
		if (TrailingEffectId != other.TrailingEffectId)
		{
			return false;
		}
		if (!AvatarDecorationWearMap.Equals(other.AvatarDecorationWearMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
		}
		if (CfgId != 0)
		{
			num ^= CfgId.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (GetTime != 0L)
		{
			num ^= GetTime.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (WeaponSkinId != 0)
		{
			num ^= WeaponSkinId.GetHashCode();
		}
		num ^= passiveSkillIdList_.GetHashCode();
		num ^= bDReds_.GetHashCode();
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (SecondaryWeaponSkinId != 0)
		{
			num ^= SecondaryWeaponSkinId.GetHashCode();
		}
		if (ExpireTime != 0L)
		{
			num ^= ExpireTime.GetHashCode();
		}
		if (LastAddTime != 0)
		{
			num ^= LastAddTime.GetHashCode();
		}
		if (ExperienceCardId != 0)
		{
			num ^= ExperienceCardId.GetHashCode();
		}
		num ^= gradeRewardFlags_.GetHashCode();
		if (GradeExp != 0L)
		{
			num ^= GradeExp.GetHashCode();
		}
		if (DailyAddExp != 0L)
		{
			num ^= DailyAddExp.GetHashCode();
		}
		if (TrailingEffectId != 0)
		{
			num ^= TrailingEffectId.GetHashCode();
		}
		num ^= AvatarDecorationWearMap.GetHashCode();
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
		if (Guid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Guid);
		}
		if (CfgId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(CfgId);
		}
		if (Grade != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Grade);
		}
		if (GetTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(GetTime);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(SkinId);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(WeaponSkinId);
		}
		passiveSkillIdList_.WriteTo(output, _repeated_passiveSkillIdList_codec);
		bDReds_.WriteTo(output, _repeated_bDReds_codec);
		if (IsNew)
		{
			output.WriteRawTag(72);
			output.WriteBool(IsNew);
		}
		if (SecondaryWeaponSkinId != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(SecondaryWeaponSkinId);
		}
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(88);
			output.WriteInt64(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			output.WriteRawTag(96);
			output.WriteInt32(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(ExperienceCardId);
		}
		gradeRewardFlags_.WriteTo(output, _repeated_gradeRewardFlags_codec);
		if (GradeExp != 0L)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt64(GradeExp);
		}
		if (DailyAddExp != 0L)
		{
			output.WriteRawTag(136, 1);
			output.WriteInt64(DailyAddExp);
		}
		if (TrailingEffectId != 0)
		{
			output.WriteRawTag(144, 1);
			output.WriteInt32(TrailingEffectId);
		}
		avatarDecorationWearMap_.WriteTo(output, _map_avatarDecorationWearMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
		}
		if (CfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CfgId);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (GetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GetTime);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (WeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponSkinId);
		}
		num += passiveSkillIdList_.CalculateSize(_repeated_passiveSkillIdList_codec);
		num += bDReds_.CalculateSize(_repeated_bDReds_codec);
		if (IsNew)
		{
			num += 2;
		}
		if (SecondaryWeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondaryWeaponSkinId);
		}
		if (ExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExperienceCardId);
		}
		num += gradeRewardFlags_.CalculateSize(_repeated_gradeRewardFlags_codec);
		if (GradeExp != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(GradeExp);
		}
		if (DailyAddExp != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(DailyAddExp);
		}
		if (TrailingEffectId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TrailingEffectId);
		}
		num += avatarDecorationWearMap_.CalculateSize(_map_avatarDecorationWearMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Role other)
	{
		if (other != null)
		{
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
			}
			if (other.CfgId != 0)
			{
				CfgId = other.CfgId;
			}
			if (other.Grade != 0)
			{
				Grade = other.Grade;
			}
			if (other.GetTime != 0L)
			{
				GetTime = other.GetTime;
			}
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			if (other.WeaponSkinId != 0)
			{
				WeaponSkinId = other.WeaponSkinId;
			}
			passiveSkillIdList_.Add(other.passiveSkillIdList_);
			bDReds_.Add(other.bDReds_);
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.SecondaryWeaponSkinId != 0)
			{
				SecondaryWeaponSkinId = other.SecondaryWeaponSkinId;
			}
			if (other.ExpireTime != 0L)
			{
				ExpireTime = other.ExpireTime;
			}
			if (other.LastAddTime != 0)
			{
				LastAddTime = other.LastAddTime;
			}
			if (other.ExperienceCardId != 0)
			{
				ExperienceCardId = other.ExperienceCardId;
			}
			gradeRewardFlags_.Add(other.gradeRewardFlags_);
			if (other.GradeExp != 0L)
			{
				GradeExp = other.GradeExp;
			}
			if (other.DailyAddExp != 0L)
			{
				DailyAddExp = other.DailyAddExp;
			}
			if (other.TrailingEffectId != 0)
			{
				TrailingEffectId = other.TrailingEffectId;
			}
			avatarDecorationWearMap_.Add(other.avatarDecorationWearMap_);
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
				Guid = input.ReadUInt64();
				break;
			case 16u:
				CfgId = input.ReadInt32();
				break;
			case 24u:
				Grade = input.ReadInt32();
				break;
			case 32u:
				GetTime = input.ReadInt64();
				break;
			case 40u:
				SkinId = input.ReadInt32();
				break;
			case 48u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 56u:
			case 58u:
				passiveSkillIdList_.AddEntriesFrom(input, _repeated_passiveSkillIdList_codec);
				break;
			case 64u:
			case 66u:
				bDReds_.AddEntriesFrom(input, _repeated_bDReds_codec);
				break;
			case 72u:
				IsNew = input.ReadBool();
				break;
			case 80u:
				SecondaryWeaponSkinId = input.ReadInt32();
				break;
			case 88u:
				ExpireTime = input.ReadInt64();
				break;
			case 96u:
				LastAddTime = input.ReadInt32();
				break;
			case 104u:
				ExperienceCardId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				gradeRewardFlags_.AddEntriesFrom(input, _repeated_gradeRewardFlags_codec);
				break;
			case 128u:
				GradeExp = input.ReadInt64();
				break;
			case 136u:
				DailyAddExp = input.ReadInt64();
				break;
			case 144u:
				TrailingEffectId = input.ReadInt32();
				break;
			case 154u:
				avatarDecorationWearMap_.AddEntriesFrom(input, _map_avatarDecorationWearMap_codec);
				break;
			}
		}
	}
}
