using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MissionItemUIController : MissionItemUIBase
{
	protected Action<int> EventOnGoToButtonClickCallBack;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goToButton;

	public void RegisterItemGoToButtonClickEvent(Action<int> _1)
	{
		EventOnGoToButtonClickCallBack = _1;
		m_goToButton.onClick.RemoveListener(OnGoToButtonClick);
		m_goToButton.onClick.AddListener(OnGoToButtonClick);
	}

	protected override void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		if (_1)
		{
			m_progessBar.fillAmount = 1f;
			m_valueText.text = $"<size=40><color=#F19149FF>{_1}</color></size>/{_1}";
			m_getRewardButtonUIState.SetActiveSafely(_1: false);
			m_goToButton.SetActiveSafely(_1: false);
			m_completedUIState.SetActiveSafely(_1: true);
			m_completedUIState.SetToUIStateExtra(UnityEngine.Random.Range(1, 3).ToString());
			return;
		}
		m_progessBar.fillAmount = _1 * 1f / _1;
		m_valueText.text = $"<size=40><color=#F19149FF>{_1}</color></size>/{_1}";
		if (_1)
		{
			m_getRewardButton.SetActiveSafely(_1: true);
			m_getRewardButton.interactable = true;
			m_getRewardButtonUIState.SetToUIStateExtra("Normal");
			m_goToButton.SetActiveSafely(_1: false);
		}
		else if (m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None)
		{
			m_getRewardButton.SetActiveSafely(_1: true);
			m_getRewardButton.interactable = false;
			m_getRewardButtonUIState.SetToUIStateExtra("Grey");
			m_goToButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_getRewardButton.SetActiveSafely(_1: false);
			m_goToButton.SetActiveSafely(_1: true);
		}
		m_completedUIState.SetActiveSafely(_1: false);
	}

	private void OnGoToButtonClick()
	{
		if (m_missionConfigId != 0 && EventOnGoToButtonClickCallBack != null)
		{
			EventOnGoToButtonClickCallBack(m_missionConfigId);
		}
	}
}
