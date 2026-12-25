using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleAssistItemUIController : UIControllerBase
{
	private ConfigDataBattleAssistInfo m_battleAssistInfo;

	private Action<int> OnAssistItemClick;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_toggle;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIStateController;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_selectImage;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_toggle", OnAssistItemButtonClick);
	}

	public void UpdateInfo(ConfigDataBattleAssistInfo p1, Action<int> p2, bool p3, bool p4)
	{
		m_battleAssistInfo = p1;
		OnAssistItemClick = p2;
		m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(m_battleAssistInfo.Icon);
		m_mainUIStateController.SetToUIStateExtra(p4 ? "Normal" : "Dark");
		if (BattleStaticVar.battleType == BattleType.BattleType_EightDiagram)
		{
			m_state.SetToUIStateExtra("EightDiagram", p2: true);
		}
		else
		{
			m_state.SetToUIStateExtra("Normal", p2: true);
		}
		ShowOrHide(p3);
	}

	public void ShowOrHide(bool p1, bool p2 = false)
	{
		if (!p1 || m_battleAssistInfo != null)
		{
			m_selectImage.SetActiveSafely(p2: false);
			m_mainUIStateController.SetActiveSafely(p1);
		}
	}

	public void Hide()
	{
		m_selectImage.SetActiveSafely(p2: false);
		m_mainUIStateController.SetActiveSafely(p2: false);
		m_battleAssistInfo = null;
	}

	private void OnAssistItemButtonClick(UIControllerBase p1, bool p2)
	{
		m_selectImage.SetActiveSafely(p2);
		if (p2 && OnAssistItemClick != null)
		{
			OnAssistItemClick(m_battleAssistInfo.ID);
		}
	}
}
