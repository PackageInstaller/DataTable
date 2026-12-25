using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaLevelUpUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail/ArenaLevelGroup/Before/LevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_preLevelIcon;

	[AutoBind("./Detail/ArenaLevelGroup/Before/LevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_preLevelText;

	[AutoBind("./Detail/ArenaLevelGroup/After/LevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_postLevelIcon;

	[AutoBind("./Detail/ArenaLevelGroup/After/LevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_postLevelText;

	public Action actionOnCloseBtnClicked;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
	}

	public void UpdateView(int p1, int p2, int p3)
	{
		UpdateIconAndText(m_preLevelIcon, m_preLevelText, p1, p2);
		UpdateIconAndText(m_postLevelIcon, m_postLevelText, p1, p3);
	}

	private void UpdateIconAndText(Image p1, Text p2, int p3, int p4)
	{
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == p3 && item.Value.Level == p4)
			{
				p2.text = ConfigDataUtils._0024Shb(item.Value.LevelTextStrKey);
				p1.sprite = AssetUtility.GetSprite(item.Value.Icon);
				break;
			}
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_canClick = true;
		});
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			if (actionOnCloseBtnClicked != null)
			{
				actionOnCloseBtnClicked();
			}
		}
	}
}
