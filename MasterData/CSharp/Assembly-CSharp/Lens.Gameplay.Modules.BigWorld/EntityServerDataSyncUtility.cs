using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityServerDataSyncUtility
{
	private static Dictionary<int, AttrInfo> attrDic = new Dictionary<int, AttrInfo>();

	private static List<int> skillIdCheck = new List<int>();

	private static List<int> needRemoveSkills = new List<int>();

	private static List<int> popperSkillIdCheck = new List<int>();

	private static List<int> needRemovePopperSkills = new List<int>();

	private static List<int> needRemoveElementSkills = new List<int>();

	private static List<InjectData.SkillInfo> needChangeLevelElementSkills = new List<InjectData.SkillInfo>();

	public static void SyncPetAndMountAttrDatas(ulong guid, List<AttrInfo> datas, Dictionary<int, int> skillLevels = null)
	{
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			AliveEntity aliveEntity = allPet?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.UUID == guid && (!(aliveEntity is PetEntity petEntity) || petEntity.data.PetType != 3))
			{
				SyncAttrDatas(aliveEntity.data.entityId, datas);
				if (skillLevels != null)
				{
					SyncServerSkillLevel(aliveEntity.data.entityId, skillLevels);
				}
			}
		}
	}

	public static void SyncAttrDatas(int entityId, List<AttrInfo> datas)
	{
		AliveEntity entity = EntityManager.GetEntity(entityId).GetEntity<AliveEntity>();
		if (entity != null)
		{
			attrDic.Clear();
			for (int i = 0; i < datas.Count; i++)
			{
				attrDic.Add(datas.get_Item(i).id, datas.get_Item(i));
			}
			entity.data.SyncServerBaseData(attrDic);
			attrDic.Clear();
		}
	}

	public static void SyncServerSkillLevel(int entityId, Dictionary<int, int> skillLevel)
	{
		AliveEntity entity = EntityManager.GetEntity(entityId).GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in skillLevel)
		{
			entity.data.skillProperty.GetSkill(item.Key, ignoreMapped: true)?.SetLevel(item.Value);
		}
	}

	public static void SyncServerSkillLevel(int entityId, List<InjectData.SkillInfo> skillInfo)
	{
		AliveEntity entity = EntityManager.GetEntity(entityId).GetEntity<AliveEntity>();
		if (entity == null || skillInfo == null)
		{
			return;
		}
		if (AzurWorld.popperPartyMgr.IsInPopperPary())
		{
			popperSkillIdCheck.Clear();
			needRemovePopperSkills.Clear();
			foreach (InjectData.SkillInfo item in skillInfo)
			{
				if (item.type != 8)
				{
					continue;
				}
				SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(item.skillId, ignoreMapped: true);
				popperSkillIdCheck.Add(item.skillId);
				if (skill != null)
				{
					using AcquireSkillTransmitArgs acquireSkillTransmitArgs = ClassManager.Get<AcquireSkillTransmitArgs>();
					acquireSkillTransmitArgs.skillId = item.skillId;
					acquireSkillTransmitArgs.slot = item.skillSlot;
					acquireSkillTransmitArgs.level = item.level;
					entity.Transmit(ETransmitType.AcquireSkill, acquireSkillTransmitArgs);
				}
				else
				{
					Debug.LogError($"未加载技能:{item.skillSlot} {item.skillId}");
				}
			}
			if (entity.data.skillProperty.skills != null)
			{
				foreach (SkillProperty.Skill skill3 in entity.data.skillProperty.skills)
				{
					if (!popperSkillIdCheck.Contains(skill3.id))
					{
						needRemovePopperSkills.Add(skill3.id);
					}
				}
			}
			foreach (int needRemoveSkill in needRemoveSkills)
			{
				DiscardSkillTransmitArgs discardSkillTransmitArgs = ClassManager.Get<DiscardSkillTransmitArgs>();
				discardSkillTransmitArgs.skillId = needRemoveSkill;
				entity.Transmit(ETransmitType.DiscardSkill, discardSkillTransmitArgs);
				discardSkillTransmitArgs.Free();
			}
			popperSkillIdCheck.Clear();
			needRemovePopperSkills.Clear();
			return;
		}
		skillIdCheck.Clear();
		needRemoveSkills.Clear();
		needRemoveElementSkills.Clear();
		needChangeLevelElementSkills.Clear();
		foreach (InjectData.SkillInfo item2 in skillInfo)
		{
			SkillProperty.Skill skill2 = entity.data.skillProperty.GetSkill(item2.skillId, ignoreMapped: true);
			skillIdCheck.Add(item2.skillId);
			if (skill2 != null)
			{
				if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(item2.skillId).skillLogicType == 6)
				{
					if (item2.level != skill2.skillLevel)
					{
						needRemoveElementSkills.Add(item2.skillId);
						needRemoveSkills.Add(item2.skillId);
						needChangeLevelElementSkills.Add(item2);
					}
				}
				else
				{
					skill2.SetLevel(item2.level);
				}
			}
			else
			{
				SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
				skillTransmitArgs.skillId = item2.skillId;
				skillTransmitArgs.slot = item2.skillSlot;
				skillTransmitArgs.level = item2.level;
				entity.Transmit(ETransmitType.UnlockLoadSkill, skillTransmitArgs);
				skillTransmitArgs.Free();
			}
		}
		if (entity.data.skillProperty.skills != null)
		{
			foreach (SkillProperty.Skill skill4 in entity.data.skillProperty.skills)
			{
				if (!skillIdCheck.Contains(skill4.id) && !popperSkillIdCheck.Contains(skill4.id) && !entity.data.skillProperty.IsDynamicSkill(skill4.id))
				{
					needRemoveSkills.Add(skill4.id);
					if (skill4.config.skillTag != null && skill4.config.skillTag.Contains(202))
					{
						needRemoveElementSkills.Add(skill4.id);
					}
				}
			}
		}
		foreach (int needRemoveSkill2 in needRemoveSkills)
		{
			SkillTransmitArgs skillTransmitArgs2 = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs2.skillId = needRemoveSkill2;
			entity.Transmit(ETransmitType.RemoveLoadedSkill, skillTransmitArgs2);
			skillTransmitArgs2.Free();
		}
		if (needRemoveElementSkills.Count > 0)
		{
			entity.data.elementProperty.RemoveSkillElement(needRemoveElementSkills);
		}
		if (needChangeLevelElementSkills.Count > 0)
		{
			foreach (InjectData.SkillInfo needChangeLevelElementSkill in needChangeLevelElementSkills)
			{
				SkillTransmitArgs skillTransmitArgs3 = ClassManager.Get<SkillTransmitArgs>();
				skillTransmitArgs3.skillId = needChangeLevelElementSkill.skillId;
				skillTransmitArgs3.slot = needChangeLevelElementSkill.skillSlot;
				skillTransmitArgs3.level = needChangeLevelElementSkill.level;
				entity.Transmit(ETransmitType.UnlockLoadSkill, skillTransmitArgs3);
				skillTransmitArgs3.Free();
			}
		}
		skillIdCheck.Clear();
		needRemoveSkills.Clear();
		needRemoveElementSkills.Clear();
		needChangeLevelElementSkills.Clear();
	}
}
