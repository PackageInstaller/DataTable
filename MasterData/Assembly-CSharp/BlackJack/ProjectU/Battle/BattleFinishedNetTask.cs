using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleFinishedNetTask : NetWorkTaskBase
{
	protected new int m_result;

	public int result => m_result;

	protected override void OnReLoginSuccess()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024iJd() != BattleType.BattleType_None)
		{
			base.OnReLoginSuccess();
			return;
		}
		ClearOnStopEvent();
		Stop();
		if (CommonUITask.Instance != null)
		{
			BattleStaticVar.achievementBattleSceneId = 0;
			CommonUITask.Instance.EnterCamp();
		}
	}
}
