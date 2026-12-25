using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaBo3WatchUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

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

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_leftPlayerCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaBo3PlayerUIController>(m_leftPlayerObj);
		m_rightPlayerCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaBo3PlayerUIController>(m_rightPlayerObj);
	}

	protected override void OnStartProcess()
	{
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
		BattleResultPlayerInfo valueSafely = p1.playerInfoList.GetValueSafely(0);
		BattleResultPlayerInfo valueSafely2 = p1.playerInfoList.GetValueSafely(1);
		m_leftPlayerCtrl.UpdateView(valueSafely);
		m_rightPlayerCtrl.UpdateView(valueSafely2);
	}

	public void ResetState()
	{
		m_canClick = true;
	}

	public void PlayClose()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			End();
		});
	}
}
