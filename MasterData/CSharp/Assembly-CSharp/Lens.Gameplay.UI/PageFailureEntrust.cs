using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureEntrust")]
public class PageFailureEntrust : PageFailureSettlement
{
	private static Action s_restartCallback;

	private static bool s_showJumpParent = true;

	private Action m_restartCallback;

	private bool m_isClick;

	protected override int m_configId => 40001;

	protected override bool m_showExitBtn => true;

	protected override bool m_showRestartBtn => true;

	protected override float m_btnSpacing => -3f;

	protected override Vector2 m_btnOffset => new Vector2(-2.55f, 0f);

	protected override bool m_showJumpParent => s_showJumpParent;

	public override void Created()
	{
		base.Created();
		m_isClick = false;
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.EDoReviveFlowClosePage, OnClosePage);
	}

	protected override void InitPage()
	{
		if (options is PageFailureEntrustParams pageFailureEntrustParams)
		{
			s_restartCallback = pageFailureEntrustParams.restartCallback;
			s_showJumpParent = pageFailureEntrustParams.showJumpParent;
		}
		base.InitPage();
		OnCloseCallback();
		m_restartCallback = s_restartCallback;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EDoReviveFlowClosePage, OnClosePage);
	}

	protected override void OnClickExit()
	{
		if (!m_isClick)
		{
			m_isClick = true;
			SetCloseUI();
			AzurWorld.DungeonMgr.ReqExitDungeon(() =>
			{
				UIManager.Close(name);
			});
		}
	}

	protected override void OnClickRestart()
	{
		if (!m_isClick)
		{
			m_isClick = true;
			SetCloseUI();
			m_restartCallback?.Invoke();
		}
	}

	private void OnClosePage(EPlayerEvent id, VarList args)
	{
		UIManager.Close(name);
	}
}
