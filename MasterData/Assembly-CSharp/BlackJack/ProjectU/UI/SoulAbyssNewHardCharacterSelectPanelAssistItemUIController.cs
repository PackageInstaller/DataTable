using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardCharacterSelectPanelAssistItemUIController : UIControllerBase
{
	private int m_assistId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private event Action<int, GameObject> EventOnButtonClick;

	public void Init(Action<int, GameObject> _1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = _1;
	}

	public void UpdateItem(int _1, bool _1)
	{
		m_assistId = _1;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Active" : "Inactive");
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_assistId, gameObject);
		}
	}
}
