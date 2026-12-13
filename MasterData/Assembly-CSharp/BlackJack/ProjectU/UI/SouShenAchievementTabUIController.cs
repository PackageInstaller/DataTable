using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenAchievementTabUIController : UIControllerBase
{
	private int m_tabId;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTextGray;

	[AutoBind("./BJImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./BJImage_Grey/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processTextGray;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public int TabId => m_tabId;

	private event Action<int> EventOnButtonClick;

	public void Init(Action<int> _1)
	{
		EventOnButtonClick = null;
		EventOnButtonClick = _1;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1)
	{
		m_tabId = _1;
		ConfigDataSouShenAchieveTypeInfo configDataSouShenAchieveTypeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAchieveTypeInfo(_1);
		m_nameText.text = configDataSouShenAchieveTypeInfo.Name;
		m_nameTextGray.text = configDataSouShenAchieveTypeInfo.Name;
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			if (component.mDynamicParams == null)
			{
				component.mDynamicParams = new List<string>();
			}
			if (component.mDynamicParams.Count > 0)
			{
				component.mDynamicParams.Clear();
			}
			component.mDynamicParams.Add(_1.ToString());
			component._0024Fpb();
		}
	}

	public void RefreshSelectState(int _1, int _1, int _1)
	{
		m_selectStateCtrl.SetToUIStateExtra((m_tabId == _1) ? "Selected" : "Normal");
		m_processText.text = $"{_1}/{_1}";
		m_processTextGray.text = $"{_1}/{_1}";
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024Fpb();
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_tabId);
		}
	}
}
