using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoDescUIController : UIControllerBase
{
	private FaBaoDescUIItemController m_itemCtrl;

	private FaBaoDescUIItemController m_nextItemCtrl;

	private int m_nextIndex;

	private int m_curIndex;

	private List<ConfigDataFaBaoCarry> m_confLst = new List<ConfigDataFaBaoCarry>();

	private FaBaoActor m_faBaoActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./MagicPanel/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBG;

	[AutoBind("./MagicPanel/PanelGroup/Detail/TopDetail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./MagicPanel/PanelGroup/Detail/BottomDetail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./MagicPanel/PanelGroup/Detail/BottomDetail/LeftArrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonLeft;

	[AutoBind("./MagicPanel/PanelGroup/Detail/BottomDetail/RightArrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonRight;

	[AutoBind("./MagicPanel/PanelGroup/Detail/TopDetail/NewImprove", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newImprove;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		int carryId = GameStaticVar.gamePlayer._0024cRd();
		ConfigDataFaBaoCarry configDataFaBaoCarry = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(carryId);
		m_itemCtrl.ShowItem(configDataFaBaoCarry, 0, 0, _1: true);
		m_curIndex = m_confLst.FindIndex((ConfigDataFaBaoCarry configDataFaBaoCarry2) => configDataFaBaoCarry2.CarryId == carryId);
		m_nextIndex = m_curIndex + 1;
		if (m_curIndex >= m_confLst.Count - 1)
		{
			m_nextItemCtrl.SetActiveSafely(_1: false);
		}
		UpdateNextCtrl();
		m_newImprove.SetActiveSafely(FaBaoUtility.GetFabaoNewCarryId() != carryId && FaBaoUtility.GetFabaoNewCarryId() != 0);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoDescUIItemController>(m_item1);
		m_nextItemCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoDescUIItemController>(m_item2);
		m_buttonLeft.onClick.AddListener(OnLeftCb);
		m_buttonRight.onClick.AddListener(OnRightCb);
		foreach (KeyValuePair<int, ConfigDataFaBaoCarryProcessInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoCarryProcessInfo())
		{
			m_confLst.Add(ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(item.Key));
		}
	}

	private void UpdateNextCtrl()
	{
		ConfigDataFaBaoCarry valueSafely = m_confLst.GetValueSafely(m_nextIndex);
		if (valueSafely != null)
		{
			m_nextItemCtrl.ShowItem(valueSafely, 0, 0);
		}
		UpdateArr();
	}

	private void UpdateArr()
	{
		Debug.LogWarning("m_nextIndex is " + m_nextIndex + "  m_confLst.Count is " + m_confLst.Count);
		m_buttonLeft.SetActiveSafely(m_nextIndex > 1);
		m_buttonRight.SetActiveSafely(m_nextIndex < m_confLst.Count - 1);
	}

	protected void OnLeftCb()
	{
		if (m_nextIndex > 0)
		{
			m_nextIndex--;
			UpdateNextCtrl();
		}
	}

	private void OnRightCb()
	{
		if (m_nextIndex < m_confLst.Count - 1)
		{
			m_nextIndex++;
			UpdateNextCtrl();
		}
	}
}
