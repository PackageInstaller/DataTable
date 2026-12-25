using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardBuffItemUIController : UIControllerBase
{
	private int m_assistId;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private event Action<int, GameObject> EventOnButtonClick;

	public void Init(Action<int, GameObject> p1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = p1;
	}

	public void UpdateItem(int p1)
	{
		m_assistId = p1;
		ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(m_assistId);
		if (configDataAbysslChallengeAchieveAssistInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataAbysslChallengeAchieveAssistInfo.Icon);
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_assistId, gameObject);
		}
	}
}
