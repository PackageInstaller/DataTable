using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureRogue")]
public class PageFailureRogue : PageFailureSettlement
{
	private RogueLikeDungeon m_dungeon;

	private bool m_isOnClose;

	private bool m_isRetryChallenge;

	private bool m_isOnEnd;

	protected override int m_configId => 10001;

	protected override bool m_showJumpParent => false;

	protected override bool m_showExitBtn => true;

	protected override bool m_showRestartBtn => true;

	protected override int m_exitConfigId => 61;

	protected override int m_restartConfigId => 65;

	protected override void InitPage()
	{
		base.InitPage();
		m_dungeon = options as RogueLikeDungeon;
		if (m_dungeon != null)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_ChallengeFailed");
		}
	}

	protected override void OnClickExit()
	{
		if (!m_isOnEnd && !m_isRetryChallenge)
		{
			SetCloseUI();
			m_isOnEnd = true;
			AzurWorld.rogueMgr.netReq.ReqRogueQuit((int errorCode, object msgData) =>
			{
				UIManager.Close(name);
			});
		}
	}

	protected override void OnClickRestart()
	{
		if (!m_isRetryChallenge && !m_isOnEnd)
		{
			SetCloseUI();
			m_isRetryChallenge = true;
			m_dungeon.beforeInsideRestart?.Invoke();
			AzurWorld.rogueMgr.netReq.ReqRogueChallengeAgain((int errorCode, object msgData) =>
			{
				m_dungeon.onInsideRestartRespondReceived?.Invoke(errorCode, msgData);
			});
			UIManager.Close(name);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
