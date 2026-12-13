using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramEntryBtnUICtrl : UIControllerBase
{
	public Action<EightDiagramEntryBtnUICtrl> EventOnClick;

	public ConfigDataEightDiagramLevelInfo m_levelInfo;

	public bool m_isUsed;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ModelShowPanel/TouchImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_touchImage;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleButton;

	[AutoBind("./ModelShowPanel/RawImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rawImage;

	public GameObject AdjustObj => m_rawImage;

	public void ShowView(ConfigDataEightDiagramLevelInfo _1)
	{
		m_levelInfo = _1;
		GameStaticVar.gamePlayer._0024bVd(m_levelInfo.ID);
		int _2 = 0;
		bool flag = EightDiagramUtils.IsLevelPass(_1.ID, ref _2);
		m_panelState.SetToUIStateExtra(flag ? "Clear" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_battleButton.onClick.AddListener(OnClick);
		m_touchImage.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
