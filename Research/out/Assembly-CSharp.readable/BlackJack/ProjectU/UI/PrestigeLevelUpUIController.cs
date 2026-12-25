using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PrestigeLevelUpUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/PrestigeLevelGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_preNameText;

	[AutoBind("./Detail/PrestigeLevelGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_postNameText;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Detail/PrestigeLevelGroup/PrestigeNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	public Action actionOnCloseEnd;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
	}

	public void UpdateView(ConfigDataDistrictInfo p1, PrestigeLevel p2, PrestigeLevel p3)
	{
		m_nameText.text = p1.Name;
		m_preNameText.text = GetPrestigeName(p2);
		m_postNameText.text = GetPrestigeName(p3);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_canClick = true;
		});
	}

	private string GetPrestigeName(PrestigeLevel p1)
	{
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (item.Value.PrestigeLevel == p1)
			{
				return item.Value.Name;
			}
		}
		return string.Empty;
	}

	private void OnBtnClicked()
	{
		if (!m_canClick)
		{
			return;
		}
		m_canClick = false;
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}
}
