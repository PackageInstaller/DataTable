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

	public void RegisterItemGoToButtonClickEvent(Action<int> p1)
	{
		EventOnGoToButtonClickCallBack = p1;
		m_goToButton.onClick.RemoveListener(OnGoToButtonClick);
		m_goToButton.onClick.AddListener(OnGoToButtonClick);
	}

	protected override void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		if (p4)
		{
			m_progessBar.fillAmount = 1f;
			m_valueText.text = $"<size=40><color=#F19149FF>{p2}</color></size>/{p2}";
			m_getRewardButtonUIState.SetActiveSafely(p2: false);
			m_goToButton.SetActiveSafely(p2: false);
			m_completedUIState.SetActiveSafely(p2: true);
			m_completedUIState.SetToUIStateExtra(UnityEngine.Random.Range(1, 3).ToString());
			return;
		}
		m_progessBar.fillAmount = p1 * 1f / p2;
		m_valueText.text = $"<size=40><color=#F19149FF>{p1}</color></size>/{p2}";
		if (p3)
		{
			m_getRewardButton.SetActiveSafely(p2: true);
			m_getRewardButton.interactable = true;
			m_getRewardButtonUIState.SetToUIStateExtra("Normal");
			m_goToButton.SetActiveSafely(p2: false);
		}
		else if (m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None)
		{
			m_getRewardButton.SetActiveSafely(p2: true);
			m_getRewardButton.interactable = false;
			m_getRewardButtonUIState.SetToUIStateExtra("Grey");
			m_goToButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_getRewardButton.SetActiveSafely(p2: false);
			m_goToButton.SetActiveSafely(p2: true);
		}
		m_completedUIState.SetActiveSafely(p2: false);
	}

	private void OnGoToButtonClick()
	{
		if (m_missionConfigId != 0 && EventOnGoToButtonClickCallBack != null)
		{
			EventOnGoToButtonClickCallBack(m_missionConfigId);
		}
	}
}
