using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class StartNextWaveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		if (isInstant)
		{
			End();
		}
		else if (!(m_actionProcess is ActionProcessStartNextWave { m_wave: var wave, m_isBoss: var isBoss }))
		{
			End();
		}
		else
		{
			BattleCtriditionalStyleWarningUITask.StartTask(wave, isBoss, End);
		}
	}
}
