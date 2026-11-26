using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaknessPointToBreakSystem : BaseManualUpdateSystem
{
	private EntityHandle m_entityHandle;

	private float m_lastFrameWeaknessPoint;

	private bool m_isCanBreak;

	private List<int> m_weaknessPoints;

	private int m_breakPoint;

	private float m_weaknessPointMax;

	private int m_curWeaknessPointIdx;

	private float m_coolDownTime;

	private float m_coolDownTimeConfig;

	private Dictionary<int, int> m_weaknessPointIdxToCount;

	public override string className { get; set; } = "WeaknessPointToBreakSystem";

	private MonsterEntity m_entity => m_entityHandle?.GetEntity<MonsterEntity>();

	public override bool isUpdateFrameAble { get; }

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_isCanBreak = m_entity.data.config.isCanBreak;
		m_lastFrameWeaknessPoint = 0f;
		m_curWeaknessPointIdx = -1;
		if (m_isCanBreak)
		{
			m_coolDownTimeConfig = (float)TDGameTable.QueryInt(ConstType.PET_BREAKSKILL_TIMER) / 1000f;
			m_breakPoint = m_entity.data.config.breakPoint;
			m_weaknessPoints = m_entity.data.config.kinsAtkPoint;
		}
		m_weaknessPointMax = m_entity.data.aliveProperty.weaknessPointMax;
		m_coolDownTime = 0f;
		m_entity.handler.onCommonDamageRecordHandler.Add(OnJointStrikeSKil);
		if (m_weaknessPointIdxToCount == null)
		{
			m_weaknessPointIdxToCount = new Dictionary<int, int>();
		}
		else
		{
			m_weaknessPointIdxToCount.Clear();
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_isCanBreak)
		{
			return;
		}
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			UpdateServerBigJointStrikeWindow();
			UpdateServerJointStrikeWindow();
			return;
		}
		bool flag = false;
		float weaknessPoint = m_entity.data.aliveProperty.weaknessPoint;
		float num = (float)m_breakPoint / 10000f * m_weaknessPointMax;
		if (weaknessPoint <= num)
		{
			flag = true;
		}
		else
		{
			if (!Mathf.Approximately(weaknessPoint, m_lastFrameWeaknessPoint))
			{
				List<int> weaknessPoints = m_weaknessPoints;
				if (weaknessPoints != null && weaknessPoints.Count > 0)
				{
					for (int num2 = m_weaknessPoints.Count - 1; num2 >= 0; num2--)
					{
						float num3 = (float)m_weaknessPoints.get_Item(num2) / 10000f;
						float num4 = m_weaknessPointMax * num3;
						if (m_lastFrameWeaknessPoint > num4 && weaknessPoint <= num4)
						{
							m_curWeaknessPointIdx = m_weaknessPoints.Count - 1 - num2;
							m_coolDownTime = m_coolDownTimeConfig;
							break;
						}
					}
				}
			}
			if (m_coolDownTime > 0f)
			{
				m_coolDownTime -= deltaTime;
			}
		}
		m_lastFrameWeaknessPoint = weaknessPoint;
		m_entity.data.IsWeaknessPointBreak = flag;
		if (flag)
		{
			m_entity.data.WeaknessPointIdx = -1;
			m_entity.data.WeaknessIdxCoolDownTime = 0f;
			m_weaknessPointIdxToCount?.Clear();
		}
		else
		{
			m_entity.data.WeaknessIdxCoolDownTime = Mathf.Max(0f, m_coolDownTime);
			m_entity.data.WeaknessPointIdx = m_curWeaknessPointIdx;
		}
	}

	private void UpdateServerBigJointStrikeWindow()
	{
		AliveProperty aliveProperty = m_entity.data.aliveProperty;
		float weaknessPoint = aliveProperty.weaknessPoint;
		float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(201);
		float num = (float)m_breakPoint / 10000f * battlePropertyCurrentValue;
		m_entity.data.IsWeaknessPointBreak = battlePropertyCurrentValue > 0f && weaknessPoint > 0f && weaknessPoint <= num && !m_entity.data.controlProperty.inWeakState;
	}

	private void UpdateServerJointStrikeWindow()
	{
		ulong serverCoolDownEndTime = m_entity.data.ServerCoolDownEndTime;
		if (m_curWeaknessPointIdx < 0 || serverCoolDownEndTime == 0L || TimeUtility.NowMillisecond >= (double)serverCoolDownEndTime)
		{
			ClearServerJointStrikeWindow();
			return;
		}
		m_coolDownTime = (float)(((double)serverCoolDownEndTime - TimeUtility.NowMillisecond) / 1000.0);
		m_entity.data.WeaknessPointIdx = m_curWeaknessPointIdx;
		m_entity.data.WeaknessIdxCoolDownTime = m_coolDownTime;
	}

	public void TeamCombineAttackTimerBegin(uint index, ulong begin, ulong end)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && index != 0)
		{
			int num = (int)(index - 1);
			if (m_curWeaknessPointIdx != num || m_entity.data.ServerCoolDownEndTime != end)
			{
				m_entity.data.IsReleaseJointStrike = false;
				m_entity.data.IsJointStrikeRequesting = false;
			}
			m_curWeaknessPointIdx = num;
			m_entity.data.ServerCoolDownEndTime = end;
			UpdateServerJointStrikeWindow();
		}
	}

	public void TeamCombineAttackTimerEnd()
	{
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			ClearServerJointStrikeWindow();
		}
	}

	public void RestoreServerJointStrikeWindow(int weaknessPointIdx, ulong end, bool isReleased)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			m_entity.data.IsReleaseJointStrike = isReleased;
			m_entity.data.IsJointStrikeRequesting = false;
			if (weaknessPointIdx < 0 || end == 0L || TimeUtility.NowMillisecond >= (double)end)
			{
				ClearServerJointStrikeWindow();
				return;
			}
			m_curWeaknessPointIdx = weaknessPointIdx;
			m_entity.data.ServerCoolDownEndTime = end;
			UpdateServerJointStrikeWindow();
		}
	}

	private void ClearServerJointStrikeWindow()
	{
		m_curWeaknessPointIdx = -1;
		m_coolDownTime = 0f;
		m_entity.data.ServerCoolDownEndTime = 0uL;
		m_entity.data.WeaknessPointIdx = -1;
		m_entity.data.WeaknessIdxCoolDownTime = 0f;
		m_entity.data.IsJointStrikeRequesting = false;
	}

	public override bool CheckDirty()
	{
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	private void OnJointStrikeSKil(DamageRecord element)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			return;
		}
		using ConfigInterfaceHandle configInterfaceHandle = SkillConfigManager.GetElement(element.elementId).ReadAsInterface();
		if (!configInterfaceHandle.isValid || !configInterfaceHandle.TryAs<ConfigTDamageElementParams>().useOneBreak || !m_entity.data.IsJointStrikeSkillLocked || m_entity.data.WeaknessPointIdx < 0)
		{
			return;
		}
		bool flag = true;
		if (m_weaknessPointIdxToCount.TryGetValue(m_entity.data.WeaknessPointIdx, out var value))
		{
			if (value >= 1)
			{
				flag = false;
			}
		}
		else
		{
			m_weaknessPointIdxToCount.Add(m_entity.data.WeaknessPointIdx, 1);
		}
		if (flag)
		{
			m_entity.Transmit(ETransmitType.EnterLittleWeakState, null);
		}
		m_coolDownTime = 0f;
		m_entity.data.WeaknessIdxCoolDownTime = m_coolDownTime;
	}

	public override void OnReset()
	{
		m_lastFrameWeaknessPoint = 0f;
		m_coolDownTime = 0f;
		m_entity.handler.onCommonDamageRecordHandler.Remove(OnJointStrikeSKil);
		m_weaknessPointIdxToCount?.Clear();
		base.OnReset();
	}
}
