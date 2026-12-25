using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassLevelUpUIController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./Detail/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBGButton;

	[AutoBind("./Detail/GetScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/TeamLevelGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_originalLevelText;

	[AutoBind("./Detail/TeamLevelGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLevelText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroupGO;

	[AutoBind("./Detail/ButtonGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardButton;

	[AutoBind("./Detail/ButtonGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_showEndButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_content.transform);
		PrefabControllerCreater.CreateAllControllers(p);
		m_itemPool.Setup(p, m_content);
		p.SetActiveSafely(p2: false);
		m_buttonGroupGO.SetActiveSafely(p2: false);
	}

	public void SetShowEndButtonShowOrHide(bool p1)
	{
		m_showEndButton.SetActiveSafely(p1);
	}

	public UIProcess GetShowOrHideUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close"));
	}

	public UIProcess GetShowEndUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, "ShowEnd"));
	}

	public void SetMainState(bool p1, Action p2)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, (bool flag) =>
		{
			p2();
		});
	}

	public void SetShowEndState(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("ShowEnd", p2: true, p3: false, (bool flag) =>
		{
			p1();
		});
	}

	public void UpdatePanel(int p1, int p2, List<BagItem> p3)
	{
		m_itemPool.Deactive();
		foreach (BagItem item in p3)
		{
			if (item.ItemConfig == null || !item.ItemConfig.DirectUse || ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId).FunType != ItemFunType.ItemFunType_TreasureBox)
			{
				bool p4 = false;
				CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out p4);
				if (p4)
				{
					commonItemIconUIController.RegisterDefaultItemClick();
				}
				commonItemIconUIController.SetItemInfo(item);
			}
		}
		m_originalLevelText.text = p1.ToString();
		m_curLevelText.text = p2.ToString();
	}
}
