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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_content.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_itemPool.Setup(gameObject, m_content);
		gameObject.SetActiveSafely(_1: false);
		m_buttonGroupGO.SetActiveSafely(_1: false);
	}

	public void SetShowEndButtonShowOrHide(bool _1)
	{
		m_showEndButton.SetActiveSafely(_1);
	}

	public UIProcess GetShowOrHideUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close"));
	}

	public UIProcess GetShowEndUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, "ShowEnd"));
	}

	public void SetMainState(bool _1, Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: true, delegate
		{
			_1();
		});
	}

	public void SetShowEndState(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("ShowEnd", _1: true, _1: false, delegate
		{
			_1();
		});
	}

	public void UpdatePanel(int _1, int _1, List<BagItem> _1)
	{
		m_itemPool.Deactive();
		foreach (BagItem item in _1)
		{
			if (item.ItemConfig == null || !item.ItemConfig.DirectUse || ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId).FunType != ItemFunType.ItemFunType_TreasureBox)
			{
				bool _2 = false;
				CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out _2);
				if (_2)
				{
					commonItemIconUIController.RegisterDefaultItemClick();
				}
				commonItemIconUIController.SetItemInfo(item);
			}
		}
		m_originalLevelText.text = _1.ToString();
		m_curLevelText.text = _1.ToString();
	}
}
