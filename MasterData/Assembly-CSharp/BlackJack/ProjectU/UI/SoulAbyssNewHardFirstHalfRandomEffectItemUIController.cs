using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardFirstHalfRandomEffectItemUIController : UIControllerBase
{
	private int m_assistId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private event Action<int, GameObject> EventOnButtonClick;

	public void Init(Action<int, GameObject> _1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = _1;
	}

	public void UpdateItem(int _1, ActorSign _1)
	{
		m_assistId = _1;
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)_1);
		m_icon.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_assistId, gameObject);
		}
	}
}
