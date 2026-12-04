using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using UnityEngine;

namespace cfg.AI;

public sealed class MonsterType : BeanBase
{
	public readonly int Id;

	public readonly string Name;

	public readonly string Desc;

	public readonly Race Race;

	public readonly string PrefabPath;

	public readonly string PrefabPathEnemy;

	public readonly Dictionary<string, string> WeaponMap;

	public readonly Dictionary<string, string> WeaponMapEnemy;

	public readonly int ShaderEffect;

	public readonly string AnimationCurveConfigPath;

	public readonly string AnimationConfigPath;

	public readonly string LeftArmAnimationConfigPath;

	public readonly string RightArmAnimationConfigPath;

	public readonly string NoneArmAnimationConfigPath;

	public readonly string LegAnimationConfigPath;

	public readonly string ExtraAnimationConfigPath;

	public readonly string HeadAnimationConfigPath;

	public readonly int MonsterFormMask;

	public readonly List<int> NormalPartList;

	public readonly int BodyPartConfigIndex;

	public readonly Vector3 Scale;

	public readonly int AgentTypeId;

	public readonly float PrefabYOffset;

	public readonly int HudDisplay;

	public readonly int BattlePosition;

	public readonly List<float> Size;

	public const int __ID__ = 2112108878;

	public MonsterType(ByteBuf _buf)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		Id = _buf.ReadInt();
		Name = _buf.ReadString();
		Desc = _buf.ReadString();
		Race = (Race)_buf.ReadInt();
		PrefabPath = _buf.ReadString();
		PrefabPathEnemy = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		WeaponMap = new Dictionary<string, string>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			string value = _buf.ReadString();
			WeaponMap.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		WeaponMapEnemy = new Dictionary<string, string>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			string key2 = _buf.ReadString();
			string value2 = _buf.ReadString();
			WeaponMapEnemy.Add(key2, value2);
		}
		ShaderEffect = _buf.ReadInt();
		AnimationCurveConfigPath = _buf.ReadString();
		AnimationConfigPath = _buf.ReadString();
		LeftArmAnimationConfigPath = _buf.ReadString();
		RightArmAnimationConfigPath = _buf.ReadString();
		NoneArmAnimationConfigPath = _buf.ReadString();
		LegAnimationConfigPath = _buf.ReadString();
		ExtraAnimationConfigPath = _buf.ReadString();
		HeadAnimationConfigPath = _buf.ReadString();
		MonsterFormMask = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		NormalPartList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item = _buf.ReadInt();
			NormalPartList.Add(item);
		}
		BodyPartConfigIndex = _buf.ReadInt();
		Scale = ExternalTypeUtil.NewVector3(vec3.Deserializevec3(_buf));
		AgentTypeId = _buf.ReadInt();
		PrefabYOffset = _buf.ReadFloat();
		HudDisplay = _buf.ReadInt();
		BattlePosition = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Size = new List<float>(num4);
		for (int l = 0; l < num4; l++)
		{
			float item2 = _buf.ReadFloat();
			Size.Add(item2);
		}
	}

	public static MonsterType DeserializeMonsterType(ByteBuf _buf)
	{
		return new MonsterType(_buf);
	}

	public override int GetTypeId()
	{
		return 2112108878;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		return "{ id:" + Id + ",name:" + Name + ",desc:" + Desc + ",race:" + Race.ToString() + ",prefabPath:" + PrefabPath + ",prefabPathEnemy:" + PrefabPathEnemy + ",weaponMap:" + StringUtil.CollectionToString(WeaponMap) + ",weaponMapEnemy:" + StringUtil.CollectionToString(WeaponMapEnemy) + ",shaderEffect:" + ShaderEffect + ",animationCurveConfigPath:" + AnimationCurveConfigPath + ",animationConfigPath:" + AnimationConfigPath + ",LeftArmAnimationConfigPath:" + LeftArmAnimationConfigPath + ",RightArmAnimationConfigPath:" + RightArmAnimationConfigPath + ",NoneArmAnimationConfigPath:" + NoneArmAnimationConfigPath + ",LegAnimationConfigPath:" + LegAnimationConfigPath + ",ExtraAnimationConfigPath:" + ExtraAnimationConfigPath + ",HeadAnimationConfigPath:" + HeadAnimationConfigPath + ",MonsterFormMask:" + MonsterFormMask + ",NormalPartList:" + StringUtil.CollectionToString(NormalPartList) + ",bodyPartConfigIndex:" + BodyPartConfigIndex + ",scale:" + ((object)Scale/*cast due to constrained. prefix*/).ToString() + ",agentTypeId:" + AgentTypeId + ",prefabYOffset:" + PrefabYOffset + ",HudDisplay:" + HudDisplay + ",battlePosition:" + BattlePosition + ",Size:" + StringUtil.CollectionToString(Size) + ",}";
	}
}
