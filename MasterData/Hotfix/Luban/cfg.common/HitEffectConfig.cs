using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using UnityEngine;

namespace cfg.common;

public sealed class HitEffectConfig : BeanBase
{
	public readonly int Id;

	public readonly Dictionary<int, int> NoArmorHitTagMap;

	public readonly Dictionary<int, int> ArmorHitTagMap;

	public readonly Dictionary<int, int> NoArmorHitGroupMap;

	public readonly Dictionary<int, int> ArmorHitGroupEffect;

	public readonly int BreakArmorEffectIndex1P;

	public readonly int BreakArmorEffectIndex3P;

	public readonly string ArmorEffectSocketName;

	public readonly Dictionary<int, string> BodyPartDestroyedSocketMap;

	public readonly Dictionary<int, int> BodyPartDestroyedEffectIndexMap;

	public readonly string CollapseLoopingEffectSocket;

	public readonly int CollapseLoopingEffectIndex;

	public readonly Dictionary<int, string> BodyPartPendingDestroyedLoopingEffectSocketMap;

	public readonly Dictionary<int, int> BodyPartPendingDestroyedLoopingEffectIndexMap;

	public readonly Dictionary<int, string> BodyPartDestroyedLoopingEffectSocketMap;

	public readonly Dictionary<int, int> BodyPartDestroyedLoopingEffectIndexMap;

	public readonly int DeathEffectIndex1P;

	public readonly int DeathEffectIndex3P;

	public readonly int WeaknessDeathEffectIndex1P;

	public readonly int WeaknessDeathEffectIndex3P;

	public readonly string DeathEffectSocketName;

	public readonly Vector3 DeathEffectScale;

	public readonly Vector3 WeaknessDeathEffectScale;

	public readonly float DeathEffectDelay;

	public readonly float DeathDissolveDelay;

	public readonly float DeathDissolveDuration;

	public readonly bool DeathEffectWillBeCoveredByWeaponSkin;

	public const int __ID__ = -296901309;

	public HitEffectConfig(ByteBuf _buf)
	{
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		NoArmorHitTagMap = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			NoArmorHitTagMap.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ArmorHitTagMap = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			ArmorHitTagMap.Add(key2, value2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		NoArmorHitGroupMap = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			NoArmorHitGroupMap.Add(key3, value3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ArmorHitGroupEffect = new Dictionary<int, int>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key4 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			ArmorHitGroupEffect.Add(key4, value4);
		}
		BreakArmorEffectIndex1P = _buf.ReadInt();
		BreakArmorEffectIndex3P = _buf.ReadInt();
		ArmorEffectSocketName = _buf.ReadString();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		BodyPartDestroyedSocketMap = new Dictionary<int, string>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			int key5 = _buf.ReadInt();
			string value5 = _buf.ReadString();
			BodyPartDestroyedSocketMap.Add(key5, value5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		BodyPartDestroyedEffectIndexMap = new Dictionary<int, int>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			int key6 = _buf.ReadInt();
			int value6 = _buf.ReadInt();
			BodyPartDestroyedEffectIndexMap.Add(key6, value6);
		}
		CollapseLoopingEffectSocket = _buf.ReadString();
		CollapseLoopingEffectIndex = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		BodyPartPendingDestroyedLoopingEffectSocketMap = new Dictionary<int, string>(num7 * 3 / 2);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int key7 = _buf.ReadInt();
			string value7 = _buf.ReadString();
			BodyPartPendingDestroyedLoopingEffectSocketMap.Add(key7, value7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		BodyPartPendingDestroyedLoopingEffectIndexMap = new Dictionary<int, int>(num9 * 3 / 2);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int key8 = _buf.ReadInt();
			int value8 = _buf.ReadInt();
			BodyPartPendingDestroyedLoopingEffectIndexMap.Add(key8, value8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		BodyPartDestroyedLoopingEffectSocketMap = new Dictionary<int, string>(num11 * 3 / 2);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int key9 = _buf.ReadInt();
			string value9 = _buf.ReadString();
			BodyPartDestroyedLoopingEffectSocketMap.Add(key9, value9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		BodyPartDestroyedLoopingEffectIndexMap = new Dictionary<int, int>(num13 * 3 / 2);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int key10 = _buf.ReadInt();
			int value10 = _buf.ReadInt();
			BodyPartDestroyedLoopingEffectIndexMap.Add(key10, value10);
		}
		DeathEffectIndex1P = _buf.ReadInt();
		DeathEffectIndex3P = _buf.ReadInt();
		WeaknessDeathEffectIndex1P = _buf.ReadInt();
		WeaknessDeathEffectIndex3P = _buf.ReadInt();
		DeathEffectSocketName = _buf.ReadString();
		DeathEffectScale = ExternalTypeUtil.NewVector3(vec3.Deserializevec3(_buf));
		WeaknessDeathEffectScale = ExternalTypeUtil.NewVector3(vec3.Deserializevec3(_buf));
		DeathEffectDelay = _buf.ReadFloat();
		DeathDissolveDelay = _buf.ReadFloat();
		DeathDissolveDuration = _buf.ReadFloat();
		DeathEffectWillBeCoveredByWeaponSkin = _buf.ReadBool();
	}

	public static HitEffectConfig DeserializeHitEffectConfig(ByteBuf _buf)
	{
		return new HitEffectConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -296901309;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		return "{ id:" + Id + ",noArmorHitTagMap:" + StringUtil.CollectionToString(NoArmorHitTagMap) + ",armorHitTagMap:" + StringUtil.CollectionToString(ArmorHitTagMap) + ",noArmorHitGroupMap:" + StringUtil.CollectionToString(NoArmorHitGroupMap) + ",armorHitGroupEffect:" + StringUtil.CollectionToString(ArmorHitGroupEffect) + ",breakArmorEffectIndex1P:" + BreakArmorEffectIndex1P + ",breakArmorEffectIndex3P:" + BreakArmorEffectIndex3P + ",armorEffectSocketName:" + ArmorEffectSocketName + ",bodyPartDestroyedSocketMap:" + StringUtil.CollectionToString(BodyPartDestroyedSocketMap) + ",bodyPartDestroyedEffectIndexMap:" + StringUtil.CollectionToString(BodyPartDestroyedEffectIndexMap) + ",collapseLoopingEffectSocket:" + CollapseLoopingEffectSocket + ",collapseLoopingEffectIndex:" + CollapseLoopingEffectIndex + ",bodyPartPendingDestroyedLoopingEffectSocketMap:" + StringUtil.CollectionToString(BodyPartPendingDestroyedLoopingEffectSocketMap) + ",bodyPartPendingDestroyedLoopingEffectIndexMap:" + StringUtil.CollectionToString(BodyPartPendingDestroyedLoopingEffectIndexMap) + ",bodyPartDestroyedLoopingEffectSocketMap:" + StringUtil.CollectionToString(BodyPartDestroyedLoopingEffectSocketMap) + ",bodyPartDestroyedLoopingEffectIndexMap:" + StringUtil.CollectionToString(BodyPartDestroyedLoopingEffectIndexMap) + ",deathEffectIndex1P:" + DeathEffectIndex1P + ",deathEffectIndex3P:" + DeathEffectIndex3P + ",weaknessDeathEffectIndex1P:" + WeaknessDeathEffectIndex1P + ",weaknessDeathEffectIndex3P:" + WeaknessDeathEffectIndex3P + ",deathEffectSocketName:" + DeathEffectSocketName + ",deathEffectScale:" + ((object)DeathEffectScale/*cast due to constrained. prefix*/).ToString() + ",weaknessDeathEffectScale:" + ((object)WeaknessDeathEffectScale/*cast due to constrained. prefix*/).ToString() + ",deathEffectDelay:" + DeathEffectDelay + ",deathDissolveDelay:" + DeathDissolveDelay + ",deathDissolveDuration:" + DeathDissolveDuration + ",deathEffectWillBeCoveredByWeaponSkin:" + DeathEffectWillBeCoveredByWeaponSkin + ",}";
	}
}
