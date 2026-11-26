using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

public class RemoteAliveSkillSystem : ISystem, IClass, IUpdate, ITransmit
{
	private Dictionary<int, SkillPlayer> m_skills = new Dictionary<int, SkillPlayer>(30);

	private Dictionary<int, SkillPlayer> m_passiveSkills = new Dictionary<int, SkillPlayer>(8);

	private HashSet<int> m_cusPassiveSkills = new HashSet<int>(6);

	private EntityHandle m_entity;

	private AliveData m_data;

	private int m_curSkillId;

	private int m_curSkillSlot;

	private List<int> m_removeSkills = new List<int>(8);

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AliveSkillSyncSystem";

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = entity.entity.data as AliveData;
		if (m_data.skillProperty.skillInitData.attackSkillId > 0)
		{
			SkillProperty.Skill skill = SkillUtility.LoadSkill(m_entity, m_skills, m_data.skillProperty.skillInitData.attackSkillId, ESkillSlotType.Attack, m_data.skillProperty.skillInitData.attackSkillIdLevel);
			m_data.skillProperty.SetSkillBySlot(skill, 1);
		}
		for (int i = 0; i < m_data.skillProperty.skillInitData.skillList.Count; i++)
		{
			SkillBaseData skillBaseData = m_data.skillProperty.skillInitData.skillList.get_Item(i);
			SkillProperty.Skill skill2 = SkillUtility.LoadSkill(m_entity, m_skills, skillBaseData.skillId, (ESkillSlotType)skillBaseData.skillSlot, skillBaseData.skillLevel);
			m_data.skillProperty.SetSkillBySlot(skill2, skillBaseData.skillSlot);
		}
		for (int j = 0; j < m_data.skillProperty.skillInitData.passiveSkillList.Count; j++)
		{
			SkillBaseData skillBaseData2 = m_data.skillProperty.skillInitData.passiveSkillList.get_Item(j);
			LoadPassiveSkill(skillBaseData2.skillId, skillBaseData2.skillLevel);
		}
		for (int k = 0; k < m_data.skillProperty.skillInitData.backupSkillList.Count; k++)
		{
			SkillBaseData skillBaseData3 = m_data.skillProperty.skillInitData.backupSkillList.get_Item(k);
			SkillUtility.LoadSkill(m_entity, m_skills, skillBaseData3.skillId, ESkillSlotType.None, skillBaseData3.skillLevel);
		}
		for (int l = 0; l < m_data.skillProperty.skillInitData.kiBoVersusSkillList.Count; l++)
		{
			SkillBaseData skillBaseData4 = m_data.skillProperty.skillInitData.kiBoVersusSkillList.get_Item(l);
			SkillProperty.Skill skill3 = SkillUtility.LoadSkill(m_entity, m_skills, skillBaseData4.skillId, (ESkillSlotType)skillBaseData4.skillSlot, skillBaseData4.skillLevel);
			m_data.skillProperty.SetSkillBySlot(skill3, skillBaseData4.skillSlot);
		}
		for (int m = 0; m < m_data.skillProperty.skillInitData.popperPartySkillList.Count; m++)
		{
			SkillBaseData skillBaseData5 = m_data.skillProperty.skillInitData.popperPartySkillList.get_Item(m);
			SkillProperty.Skill skill4 = SkillUtility.LoadSkill(m_entity, m_skills, skillBaseData5.skillId, ESkillSlotType.None, skillBaseData5.skillLevel);
			m_data.skillProperty.SetSkillBySlot(skill4, skillBaseData5.skillSlot);
		}
		foreach (KeyValuePair<int, int> weapon in m_data.weaponProperty.weaponList)
		{
			if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(weapon.Key).skillLogicType != 6)
			{
				SkillUtility.LoadSkill(m_entity, m_skills, weapon.Key, ESkillSlotType.None, weapon.Value);
			}
		}
		foreach (int skill5 in m_data.accessoryProperty.skills)
		{
			if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill5).skillLogicType != 6)
			{
				SkillUtility.LoadSkill(m_entity, m_skills, skill5, ESkillSlotType.None);
			}
		}
		if (m_data.entityType == EEntityType.Hero)
		{
			int star = (m_data as HeroData).star;
			if (star > 0)
			{
				TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(m_data.configId, star);
				if (dataByHero != null)
				{
					SkillUtility.LoadSkill(m_entity, m_skills, dataByHero.mainSkill.get_Item(0), ESkillSlotType.None);
				}
			}
		}
		m_entity.GetEntity<AliveEntity>().handler.SkillSyncEventHandler.RegisterSkillStartHandler(OnSkillStart);
		m_entity.GetEntity<AliveEntity>().handler.SkillSyncEventHandler.RegisterSkillStopHandler(OnSkillStop);
	}

	private void OnSkillStop(SkillStopInfo obj)
	{
		if (obj.skillId == 0)
		{
			return;
		}
		if (m_skills.TryGetValue(obj.skillId, out var value))
		{
			value.Stop();
			if (obj.skillId == m_curSkillId)
			{
				OnSkillStop();
			}
			return;
		}
		if (m_cusPassiveSkills.Contains(obj.skillId))
		{
			m_cusPassiveSkills.Remove(obj.skillId);
		}
		if (m_passiveSkills.TryGetValue(obj.skillId, out value))
		{
			value.Stop();
		}
	}

	private void OnSkillStop()
	{
		if (m_data.animator != null)
		{
			m_data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		}
		if (m_entity.GetEntity<AliveEntity>().state != null)
		{
			m_entity.GetEntity<AliveEntity>().state.updateMode = EFsmUpdateMode.EntityUpdate;
		}
		m_data.skillSyncInfo.curSkillLockTargets.Clear();
		m_curSkillId = -1;
		m_curSkillSlot = -1;
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.None);
	}

	private void OnSkillStart(SkillStartInfo skillInfo)
	{
		if (m_skills.TryGetValue(skillInfo.skillId, out var value))
		{
			using (new ProfilerScopeName("OtherAliveSkillSystem.OnSkillStart 1"))
			{
				ulong targetId = skillInfo.targetId;
				if (targetId != 0)
				{
					EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(targetId);
					if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
					{
						m_data.SetLockTarget(aliveEntityByUUID);
					}
					else
					{
						m_data.SetLockTarget(null);
					}
				}
				else
				{
					m_data.SetLockTarget(null);
				}
				m_curSkillId = skillInfo.skillId;
				m_data.skillSyncInfo.skillTargetRecodMap.get_Item(m_curSkillId).OnReset();
				value.Start(skillInfo.skillIndex, CustomBattleVerifyInfo.s_null);
				int slotBySkillID = m_data.skillProperty.GetSlotBySkillID(skillInfo.skillId);
				if (206 == slotBySkillID && KiboDuelAPI.IsInKiBoArena())
				{
					KiBoEntity entity = m_entity.GetEntity<KiBoEntity>();
					if (entity != null)
					{
						AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.KiBoUltraSkillStart, VarList.Get() < m_data.UUID < entity.config.id < m_curSkillId < (m_data.campType == KiboDuelDefine.SelfCamp));
					}
				}
				return;
			}
		}
		if (m_passiveSkills.TryGetValue(skillInfo.skillId, out value))
		{
			value.Start(skillInfo.skillIndex, CustomBattleVerifyInfo.s_null);
			m_cusPassiveSkills.Add(skillInfo.skillId);
		}
	}

	private void LoadPassiveSkill(int skillId, int level = 1)
	{
		if (skillId <= 0)
		{
			return;
		}
		ConfigSkillControlData configSkillControlData = SkillUtility.LoadSkillConfigWithFallback(m_data.skillProperty, skillId, out var configSkillId);
		TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, level);
		if (skillLevel == null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(configSkillId);
			if (data != null && data.parentSkill > 0)
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(data.parentSkill, level);
				if (skillLevel != null)
				{
					level = skillLevel.level;
				}
				else
				{
					skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, 1);
					level = 1;
				}
			}
			else
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, 1);
			}
		}
		if (configSkillControlData != null && skillLevel != null)
		{
			TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillLevel.skillId);
			TDSkillsubLogic data3 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(configSkillId);
			SkillProperty.PassiveSkill skill = SkillUtility.GetSkill<SkillProperty.PassiveSkill>(m_entity, configSkillControlData, data2, data3, 0, skillId, skillId);
			skill.SetLevel(level);
			m_data.skillProperty.skills.Add(skill);
			if (!m_passiveSkills.ContainsKey(skillId))
			{
				SkillPlayer skillPlayer = ClassManager.Get<SkillPlayer>();
				skillPlayer.Initialize(m_entity, configSkillControlData, SkillUpdateType.PassiveSkill, level);
				skill.SetSkillPlayer(skillPlayer);
				skill.SetPassiveSkillState(SkillProperty.PassiveSkill.PassiveSkillState.None);
				m_passiveSkills.Add(skillId, skillPlayer);
			}
			else
			{
				skill.SetSkillPlayer(m_skills.get_Item(skillId));
				skill.SetPassiveSkillState(SkillProperty.PassiveSkill.PassiveSkillState.None);
			}
		}
		else
		{
			_ = skillLevel == null;
			_ = configSkillControlData == null;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	private void UpdateSkill(float deltaTime)
	{
		if (m_entity?.entity.data == null)
		{
			return;
		}
		m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
		m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
		if (m_curSkillId > 0)
		{
			m_skills.get_Item(m_curSkillId).Update(deltaTime);
		}
		if (m_cusPassiveSkills.Count <= 0)
		{
			return;
		}
		foreach (int cusPassiveSkill in m_cusPassiveSkills)
		{
			m_passiveSkills.get_Item(cusPassiveSkill).Update(deltaTime);
		}
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		UpdateSkill(deltaTime);
	}

	public void OnLateUpdate()
	{
		foreach (int cusPassiveSkill in m_cusPassiveSkills)
		{
			_ = cusPassiveSkill;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnReset()
	{
		m_data.skillSyncInfo.SetCurSkillId(-1);
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.None);
		m_data.skillSyncInfo.SetCurFrame(0);
		m_data.skillSyncInfo.SetCurSkillSlot(0);
		m_cusPassiveSkills.Clear();
		m_entity.GetEntity<AliveEntity>().handler.SkillSyncEventHandler.RemoveSkillStartHandle(OnSkillStart);
		m_entity.GetEntity<AliveEntity>().handler.SkillSyncEventHandler.RemoveSkillStopHandler(OnSkillStop);
		foreach (KeyValuePair<int, SkillPlayer> skill in m_skills)
		{
			ClassManager.Free(skill.Value);
		}
		foreach (KeyValuePair<int, SkillPlayer> passiveSkill in m_passiveSkills)
		{
			ClassManager.Free(passiveSkill.Value);
		}
		m_data.skillProperty.ClearSkill();
		m_passiveSkills.Clear();
		m_skills.Clear();
		m_curSkillId = -1;
		m_curSkillSlot = -1;
	}
}
