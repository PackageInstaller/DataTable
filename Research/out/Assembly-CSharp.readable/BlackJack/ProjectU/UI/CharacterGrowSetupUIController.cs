using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterGrowSetupUIController : UIControllerBase
{
	public GameObjectPool<CharacterGrowSetupItemUIController> m_itemPool = new GameObjectPool<CharacterGrowSetupItemUIController>();

	public List<GameFunctionType> m_funcList = new List<GameFunctionType>();

	public StaticActor m_staticActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGButton;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollView;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listItem;

	[AutoBind("./Detail/Toggle1/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeAllBtn;

	[AutoBind("./Detail/Toggle1/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_closeAllStateCtrl;

	[AutoBind("./Detail/Toggle2/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ignoreBtn;

	[AutoBind("./Detail/Toggle2/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ignoreStateCtrl;

	[AutoBind("./Detail/Toggle2/Toggle/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ignoreSelectObj;

	public UIProcess CreateShowPanelState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StaticActor p1)
	{
		m_staticActor = p1;
		bool flag = CharacterUtil.IsCharRedPointAllBtnClose();
		bool flag2 = CharacterUtil.IsCharRedPointCloseByAllBtnLocalData(p1._0024IJC());
		m_ignoreBtn.interactable = flag;
		m_ignoreSelectObj.SetActiveSafely(!flag2);
		m_closeAllStateCtrl.SetToUIStateExtra(flag ? "Select" : "Unselect");
		CommonUIStateController ignoreStateCtrl = m_ignoreStateCtrl;
		string p2;
		if (flag)
		{
			p2 = (flag2 ? "Unselect" : "Select");
		}
		else
		{
			p2 = "Grey";
		}
		ignoreStateCtrl.SetToUIStateExtra(p2);
		UpdateList();
	}

	private void UpdateList()
	{
		m_itemPool.Deactive();
		foreach (GameFunctionType func in m_funcList)
		{
			bool p = false;
			CharacterGrowSetupItemUIController characterGrowSetupItemUIController = m_itemPool.Allocate(out p);
			if (p)
			{
				characterGrowSetupItemUIController.EventOnItemClick += OnItemClick;
			}
			characterGrowSetupItemUIController.ShowItem(m_staticActor, func);
		}
	}

	private void OnItemClick(StaticActor p1, GameFunctionType p2, bool p3)
	{
		if (UIUtility.CheckFunctionOpen(p2))
		{
			CharacterUtil.SetCharGameFuncSel(p1, p2, !p3);
			UpdateList();
			CharacterUtil.UpdateShowRedPoint(p1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_listItem, m_content);
		m_listItem.SetActiveSafely(p2: false);
		m_funcList.Add(GameFunctionType.GameFunctionType_CharacterCompose);
		m_funcList.Add(GameFunctionType.GameFunctionType_InnerPower);
		m_funcList.Add(GameFunctionType.GameFunctionType_WeaponEnhance);
		m_funcList.Add(GameFunctionType.GameFunctionType_EquipEnhance);
		m_funcList.Add(GameFunctionType.GameFunctionType_SoulStarUp);
		m_funcList.Add(GameFunctionType.GameFunctionType_EquipEnhantment);
		m_funcList.Add(GameFunctionType.GameFunctionType_DivineWeapon);
	}
}
