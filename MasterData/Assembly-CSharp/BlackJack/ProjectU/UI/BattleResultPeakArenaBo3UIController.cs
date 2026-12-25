using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaBo3UIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ReplayResult/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./Detail/ReplayResult/ButtonGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmBtn;

	[AutoBind("./Detail/ReplayResult/LeftPlayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPlayerObj;

	[AutoBind("./Detail/ReplayResult/RightPlayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPlayerObj;

	[AutoBind("./Detail/ReplayResult/ButtonGroup/TimeLeftButton/CountDownText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countDownText;

	public Action actionOnConfirmBtnClicked;

	private BattleResultPeakArenaBo3PlayerUIController m_leftPlayerCtrl;

	private BattleResultPeakArenaBo3PlayerUIController m_rightPlayerCtrl;

	private bool m_canClick;

	private bool m_isStartCountDown;

	private DateTime m_tarDateTime;

	private int m_leftSec;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_leftPlayerCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaBo3PlayerUIController>(m_leftPlayerObj);
		m_rightPlayerCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaBo3PlayerUIController>(m_rightPlayerObj);
	}

	protected override void OnStartProcess()
	{
		m_buttonStateCtrl.SetToUIStateExtra("Normal");
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_canClick = true;
		});
	}

	private void OnConfirmBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			if (actionOnConfirmBtnClicked != null)
			{
				actionOnConfirmBtnClicked();
			}
		}
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		BattleResultPlayerInfo p2 = null;
		BattleResultPlayerInfo p3 = null;
		foreach (BattleResultPlayerInfo playerInfo in p1.playerInfoList)
		{
			if (playerInfo.userId == BattleStaticVar.hostUserId)
			{
				p2 = playerInfo;
			}
			else
			{
				p3 = playerInfo;
			}
		}
		m_leftPlayerCtrl.UpdateView(p2);
		m_rightPlayerCtrl.UpdateView(p3);
		m_tarDateTime = p1.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime;
	}

	public void ResetState()
	{
		m_canClick = true;
	}

	public void StartCountDown()
	{
		m_buttonStateCtrl.SetToUIStateExtra("Grey");
		UpdateLeftTime(p1: false);
		m_isStartCountDown = true;
	}

	public void PlayClose()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			End();
		});
	}

	private void UpdateLeftTime(bool p1)
	{
		int b = (int)(m_tarDateTime - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds;
		b = Mathf.Max(0, b);
		if (b != m_leftSec || !p1)
		{
			m_leftSec = b;
			m_countDownText.text = m_leftSec.ToString();
		}
	}

	private void Update()
	{
		if (m_isStartCountDown)
		{
			UpdateLeftTime(p1: true);
		}
	}
}
