using Azur.Core.MMap;
using Unity.Mathematics;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(4)]
public class StealthElement : BaseElement
{
	private bool m_hitExitStealth;

	private int m_time;

	private float m_transitionTime;

	private float m_exitTransitionTime;

	private bool m_cannotBeSelected;

	private bool m_threatDisabled;

	private bool m_ignoreCollision;

	private bool m_cannotLookAt;

	private bool m_alertDisabled;

	private EStealthType m_stealthType;

	private bool m_inLookAt;

	private int m_percent;

	private int m_remotePercent;

	private bool m_pierceApplied;

	private ConfigStealthElementParamas m_stealthConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_stealthConfig = param.ReadAs<ConfigStealthElementParamas>();
		ParseBase(m_stealthConfig, source, verifyInfo);
		ConfigStealthElementParamas stealthConfig = m_stealthConfig;
		m_hitExitStealth = stealthConfig.hitExitStealth;
		m_stealthType = stealthConfig.stealthType;
		m_time = stealthConfig.time;
		m_transitionTime = stealthConfig.transitionTime;
		m_exitTransitionTime = stealthConfig.exitTransitionTime;
		m_cannotBeSelected = stealthConfig.cannotBeSelected;
		m_threatDisabled = stealthConfig.threatDisabled;
		m_ignoreCollision = stealthConfig.ignoreCollision;
		m_cannotLookAt = stealthConfig.cannotLookAt;
		m_alertDisabled = stealthConfig.alertDisabled;
		m_stealthType = stealthConfig.stealthType;
		m_percent = stealthConfig.percent;
		m_remotePercent = stealthConfig.remotePercent;
		isLasting = true;
		if (m_time == -1)
		{
			forever = true;
		}
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = m_stealthConfig.time / 1000.ToFloat();
	}

	private void OnCommonDamageRecordHandler(DamageRecord record)
	{
		if (m_hitExitStealth && record.damage != 0f)
		{
			free = true;
		}
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		StartStealth();
	}

	public override void Execute()
	{
		base.Execute();
		StartStealth();
	}

	private void StartStealth()
	{
		AliveEntity entity = executor.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.data.controlProperty.AddStealthCounter();
			StealthElementTempData stealthElementTempData = new StealthElementTempData
			{
				transitionTime = m_transitionTime / 1000f,
				exitTransitionTime = m_exitTransitionTime / 1000f,
				stealthType = m_stealthType
			};
			int valueToClamp = ((!isRemote) ? m_percent : m_remotePercent);
			stealthElementTempData.percent = (float)math.clamp(valueToClamp, 0, 100) * 0.01f;
			entity.data.controlProperty.stealthElementTempData = stealthElementTempData;
			if (m_hitExitStealth)
			{
				entity.handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecordHandler);
			}
			if (m_cannotBeSelected)
			{
				ElementUtility.SetCannotBeSelected(executor);
			}
			if (m_ignoreCollision)
			{
				entity.data.SetPierce(value: true);
				m_pierceApplied = true;
			}
			if (m_cannotLookAt)
			{
				entity.data.banishProperty.SetCanBeSelected(b: false);
				m_inLookAt = ElementUtility.SetCanCameraLookAt(executor, canLookAt: false);
			}
			if (m_threatDisabled)
			{
				ElementUtility.SetThreatDisabled(executor, m_threatDisabled);
			}
			if (m_alertDisabled)
			{
				ElementUtility.SetAlertDisabled(executor, m_alertDisabled);
			}
		}
	}

	public override void OnReset()
	{
		AliveEntity entity = executor.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.data.controlProperty.RemoveStealthCounter();
			if (m_hitExitStealth)
			{
				entity.handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecordHandler);
			}
			if (m_pierceApplied)
			{
				entity.data.SetPierce(value: false);
			}
			if (m_cannotLookAt)
			{
				entity.data.banishProperty.SetCanBeSelected(b: true);
				if (m_inLookAt)
				{
					ElementUtility.SetCanCameraLookAt(executor, canLookAt: true);
				}
			}
			if (m_threatDisabled)
			{
				ElementUtility.SetThreatDisabled(executor, !m_threatDisabled);
			}
			if (m_alertDisabled)
			{
				ElementUtility.SetAlertDisabled(executor, !m_alertDisabled);
			}
		}
		m_hitExitStealth = false;
		m_time = 0;
		m_pierceApplied = false;
		base.OnReset();
	}
}
