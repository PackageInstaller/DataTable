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

	public void Init(Action<int> p1)
	{
		EventOnButtonClick = null;
		EventOnButtonClick = p1;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_tabId = p1;
		ConfigDataSouShenAchieveTypeInfo configDataSouShenAchieveTypeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAchieveTypeInfo(p1);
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
			component.mDynamicParams.Add(p1.ToString());
			component._0024nPb();
		}
	}

	public void RefreshSelectState(int p1, int p2, int p3)
	{
		m_selectStateCtrl.SetToUIStateExtra((m_tabId == p1) ? "Selected" : "Normal");
		m_processText.text = $"{p2}/{p3}";
		m_processTextGray.text = $"{p2}/{p3}";
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024nPb();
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
