using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultContinueBattleUIController : UIControllerBase
{
	[AutoBind("./Detail/ContinueBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_continueToggle;

	[AutoBind("./Detail/BattleAgainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_againBtn;

	[AutoBind("./Detail/CountDown", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_countDownRoot;

	[AutoBind("./Detail/CountDown/CountText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	public Action actionOnContinue;

	private bool m_isStartCountDown;

	private float m_leftTime;

	private int m_leftSec;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_continueToggle.Initlize();
		m_continueToggle.actionOnToggleChanged = OnContinueToggleChanged;
		m_continueToggle.SetToggle(Singleton<BattleManager>.Instance.IsActiveContinuousBattle, p2: false);
		m_againBtn.onClick.AddListener(OnAgainBtnClicked);
	}

	private void OnContinueToggleChanged(bool p1)
	{
		Singleton<BattleManager>.Instance.IsActiveContinuousBattle = p1;
		m_countDownRoot.SetActiveSafely(p1);
		if (p1)
		{
			m_leftTime = (float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ContinuousBattleCountDownDuration) / 1000f;
			m_isStartCountDown = true;
			SetLeftSecText(m_leftTime, p2: false);
		}
		else
		{
			m_isStartCountDown = false;
		}
	}

	private void OnAgainBtnClicked()
	{
		NotifyContinue();
	}

	public void ResetState()
	{
		m_continueToggle.SetToggle(p1: false, p2: false);
	}

	private void Update()
	{
		if (m_isStartCountDown)
		{
			m_leftTime -= Time.deltaTime;
			SetLeftSecText(m_leftTime, p2: true);
			if (m_leftTime < 0f)
			{
				m_isStartCountDown = false;
				NotifyContinue();
			}
		}
	}

	private void NotifyContinue()
	{
		if (actionOnContinue != null)
		{
			actionOnContinue();
		}
	}

	private void SetLeftSecText(float p1, bool p2)
	{
		int num = Mathf.CeilToInt(p1);
		if (num != m_leftSec || !p2)
		{
			m_leftSec = num;
			m_countText.text = num.ToString();
		}
	}
}
