using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class RoleBaseConfig : BeanBase
{
	public readonly int Id;

	public readonly int Order;

	public readonly int AvatarId;

	public readonly int InitialSkin;

	public readonly int? Name;

	public readonly int ProductId;

	public readonly string Codename;

	public readonly string RoleCameraPrefabName;

	public readonly int DefaultProperty;

	public readonly List<int> GradeProperty;

	public readonly List<int> DefaultSkill;

	public readonly List<int> DefaultAbility;

	public readonly int ShowAbility;

	public readonly int TestBulletID;

	public readonly int CareerName;

	public readonly int RoleMoveConfigID;

	public readonly List<int> InitEquip;

	public readonly int InitEquip2;

	public readonly int GetHitConfigIndex;

	public readonly int BdGroup;

	public readonly int PlayerSoundEffectIndex;

	public readonly int VoiceConfigGroupIndex;

	public readonly Dictionary<int, int> RoleTag;

	public readonly int VaultMoveIndex;

	public readonly Dictionary<int, int> AffectionExtra;

	public readonly bool IfShow;

	public readonly int ObtainNavigate;

	public readonly int TypeOfBD;

	public readonly List<int> BdSetRecommend;

	public readonly int BdCollocationDes;

	public readonly List<int> BdCollocation;

	public readonly string DefaultConfigKey;

	public const int __ID__ = -1992139508;

	public RoleBaseConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Order = _buf.ReadInt();
		AvatarId = _buf.ReadInt();
		InitialSkin = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		ProductId = _buf.ReadInt();
		Codename = _buf.ReadString();
		RoleCameraPrefabName = _buf.ReadString();
		DefaultProperty = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GradeProperty = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GradeProperty.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DefaultSkill = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			DefaultSkill.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		DefaultAbility = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			DefaultAbility.Add(item3);
		}
		ShowAbility = _buf.ReadInt();
		TestBulletID = _buf.ReadInt();
		CareerName = _buf.ReadInt();
		RoleMoveConfigID = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitEquip = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			InitEquip.Add(item4);
		}
		InitEquip2 = _buf.ReadInt();
		GetHitConfigIndex = _buf.ReadInt();
		BdGroup = _buf.ReadInt();
		PlayerSoundEffectIndex = _buf.ReadInt();
		VoiceConfigGroupIndex = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		RoleTag = new Dictionary<int, int>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			RoleTag.Add(key, value);
		}
		VaultMoveIndex = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		AffectionExtra = new Dictionary<int, int>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			AffectionExtra.Add(key2, value2);
		}
		IfShow = _buf.ReadBool();
		ObtainNavigate = _buf.ReadInt();
		TypeOfBD = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		BdSetRecommend = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item5 = _buf.ReadInt();
			BdSetRecommend.Add(item5);
		}
		BdCollocationDes = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		BdCollocation = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item6 = _buf.ReadInt();
			BdCollocation.Add(item6);
		}
		DefaultConfigKey = _buf.ReadString();
	}

	public static RoleBaseConfig DeserializeRoleBaseConfig(ByteBuf _buf)
	{
		return new RoleBaseConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1992139508;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",order:" + Order + ",AvatarId:" + AvatarId + ",InitialSkin:" + InitialSkin + ",name:" + Name + ",productId:" + ProductId + ",codename:" + Codename + ",RoleCameraPrefabName:" + RoleCameraPrefabName + ",defaultProperty:" + DefaultProperty + ",gradeProperty:" + StringUtil.CollectionToString(GradeProperty) + ",defaultSkill:" + StringUtil.CollectionToString(DefaultSkill) + ",defaultAbility:" + StringUtil.CollectionToString(DefaultAbility) + ",showAbility:" + ShowAbility + ",testBulletID:" + TestBulletID + ",careerName:" + CareerName + ",RoleMoveConfigID:" + RoleMoveConfigID + ",initEquip:" + StringUtil.CollectionToString(InitEquip) + ",initEquip2:" + InitEquip2 + ",getHitConfigIndex:" + GetHitConfigIndex + ",BdGroup:" + BdGroup + ",PlayerSoundEffectIndex:" + PlayerSoundEffectIndex + ",VoiceConfigGroupIndex:" + VoiceConfigGroupIndex + ",roleTag:" + StringUtil.CollectionToString(RoleTag) + ",VaultMoveIndex:" + VaultMoveIndex + ",AffectionExtra:" + StringUtil.CollectionToString(AffectionExtra) + ",ifShow:" + IfShow + ",obtainNavigate:" + ObtainNavigate + ",typeOfBD:" + TypeOfBD + ",BdSetRecommend:" + StringUtil.CollectionToString(BdSetRecommend) + ",BdCollocationDes:" + BdCollocationDes + ",BdCollocation:" + StringUtil.CollectionToString(BdCollocation) + ",defaultConfigKey:" + DefaultConfigKey + ",}";
	}
}
