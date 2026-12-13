using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramItemUICtrl : UIControllerBase
{
	public ConfigDataBattleAssistInfo m_assistInfo;

	public bool m_isUsed;

	public Action<EightDiagramItemUICtrl> EventOnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	public void ShowView(ConfigDataBattleAssistInfo _1, bool _1 = false)
	{
		m_assistInfo = _1;
		m_isUsed = _1;
		m_panelState.SetToUIStateExtra(_1 ? "Used" : "Normal");
		m_iconImage.sprite = AssetUtility.GetSprite(_1.Icon);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
