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

	public void UpdateView(int _1, int _1, int _1)
	{
		UpdateIconAndText(m_preLevelIcon, m_preLevelText, _1, _1);
		UpdateIconAndText(m_postLevelIcon, m_postLevelText, _1, _1);
	}

	private void UpdateIconAndText(Image _1, Text _1, int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == _1 && item.Value.Level == _1)
			{
				_1.text = ConfigDataUtils._0024kGb(item.Value.LevelTextStrKey);
				_1.sprite = AssetUtility.GetSprite(item.Value.Icon);
				break;
			}
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_canClick = true;
		});
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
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
