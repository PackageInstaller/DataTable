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

	public void UpdateView(ConfigDataDistrictInfo _1, PrestigeLevel _1, PrestigeLevel _1)
	{
		m_nameText.text = _1.Name;
		m_preNameText.text = GetPrestigeName(_1);
		m_postNameText.text = GetPrestigeName(_1);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_canClick = true;
		});
	}

	private string GetPrestigeName(PrestigeLevel _1)
	{
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (item.Value.PrestigeLevel == _1)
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
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}
}
