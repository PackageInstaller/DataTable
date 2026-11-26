using Azur.Core.MMap;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class LockHpElement : BaseElement
{
	private ConfigTLockHpElementParams m_lockHpElementParams;

	private int m_lowPercent;

	private int m_highPercent;

	private bool m_lockTotalHp;

	private int m_lockHpId;

	private const int COMMON_LOCK_HP_ELEMENT_CONFIG_ID = 705283762;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		AliveData aliveData = p_executeData;
		if (aliveData != null)
		{
			if (m_lockHpId > 0)
			{
				aliveData.aliveProperty.RemoveLockHpData(m_lockHpId);
			}
			m_lockHpId = aliveData.aliveProperty.AddLockHpData(m_lowPercent, m_highPercent, m_lockTotalHp);
		}
		base.Execute();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ParseBase(m_lockHpElementParams = param.ReadAs<ConfigTLockHpElementParams>(), source, verifyInfo);
		isLasting = true;
		m_lowPercent = m_lockHpElementParams.hpPercent;
		m_highPercent = m_lockHpElementParams.hpFull;
		m_lockTotalHp = m_lockHpElementParams.lockTotalHp;
		forever = m_lockHpElementParams.duration < 0;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = (float)m_lockHpElementParams.duration / 1000f;
	}

	protected override void OnReset_Internal()
	{
		if (m_lockHpId > 0)
		{
			p_executeData?.aliveProperty.RemoveLockHpData(m_lockHpId);
		}
		m_lockHpId = 0;
		m_lowPercent = 0;
		m_highPercent = 10000;
		m_lockTotalHp = false;
	}

	public void SetLockPercent(int lowPercent, int highPercent, bool lockTotalHp = false)
	{
		m_lowPercent = lowPercent;
		m_highPercent = highPercent;
		m_lockTotalHp = lockTotalHp;
	}

	public static ulong LockHp(int entityId, int lowHpPercent, int highHpPercent = 10000, bool lockTotalHp = false)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null)
		{
			ConfigObject element = SkillConfigManager.GetElement(705283762);
			if (element.TryReadAs<ConfigTLockHpElementParams>().isValidConfig)
			{
				LockHpElement lockHpElement = ClassManager.Get<LockHpElement>();
				lockHpElement.SetExecutor(entity, entity, entity, entity);
				lockHpElement.Parse(element, SkillSourceStruct.s_default, new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem
				});
				lockHpElement.SetLockPercent(lowHpPercent, highHpPercent, lockTotalHp);
				entity.entity.Execute(lockHpElement);
				return lockHpElement.uniqueId;
			}
		}
		return 0uL;
	}
}
