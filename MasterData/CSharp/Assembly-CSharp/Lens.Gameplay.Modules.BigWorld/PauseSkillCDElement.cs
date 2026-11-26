using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class PauseSkillCDElement : BaseElement
{
	private ConfigTPauseSkillCDElementParams m_pauseSkillCDConfig;

	private bool m_pauseApplied;

	public override void Execute()
	{
		base.Execute();
		ApplyPause();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		ParseBase(m_pauseSkillCDConfig = param.ReadAs<ConfigTPauseSkillCDElementParams>(), source, verifyInf);
		isLasting = true;
		forever = m_pauseSkillCDConfig.duration < 0;
		m_pauseApplied = false;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = (float)m_pauseSkillCDConfig.duration / 1000f;
	}

	protected override void OnReset_Internal()
	{
		RestorePause();
	}

	private void ApplyPause()
	{
		if (!m_pauseApplied)
		{
			SkillProperty skillProperty = p_executeData?.skillProperty;
			if (skillProperty != null)
			{
				skillProperty.AddSkillCDPause();
				m_pauseApplied = true;
			}
		}
	}

	private void RestorePause()
	{
		if (m_pauseApplied)
		{
			p_executeData?.skillProperty?.RemoveSkillCDPause();
			m_pauseApplied = false;
		}
	}
}
