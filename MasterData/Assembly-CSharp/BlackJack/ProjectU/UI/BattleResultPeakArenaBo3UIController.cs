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
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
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

	public void UpdateView(BattleResultDataCollection _1)
	{
		BattleResultPlayerInfo battleResultPlayerInfo = null;
		BattleResultPlayerInfo battleResultPlayerInfo2 = null;
		foreach (BattleResultPlayerInfo playerInfo in _1.playerInfoList)
		{
			if (playerInfo.userId == BattleStaticVar.hostUserId)
			{
				battleResultPlayerInfo = playerInfo;
			}
			else
			{
				battleResultPlayerInfo2 = playerInfo;
			}
		}
		m_leftPlayerCtrl.UpdateView(battleResultPlayerInfo);
		m_rightPlayerCtrl.UpdateView(battleResultPlayerInfo2);
		m_tarDateTime = _1.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime;
	}

	public void ResetState()
	{
		m_canClick = true;
	}

	public void StartCountDown()
	{
		m_buttonStateCtrl.SetToUIStateExtra("Grey");
		UpdateLeftTime(_1: false);
		m_isStartCountDown = true;
	}

	public void PlayClose()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			End();
		});
	}

	private void UpdateLeftTime(bool _1)
	{
		int b = (int)(m_tarDateTime - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds;
		b = Mathf.Max(0, b);
		if (b != m_leftSec || !_1)
		{
			m_leftSec = b;
			m_countDownText.text = m_leftSec.ToString();
		}
	}

	private void Update()
	{
		if (m_isStartCountDown)
		{
			UpdateLeftTime(_1: true);
		}
	}
}
