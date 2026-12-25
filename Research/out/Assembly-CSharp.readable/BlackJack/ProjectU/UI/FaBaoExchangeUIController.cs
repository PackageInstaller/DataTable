using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoExchangeUIController : UIControllerBase
{
	public GameObjectPool<FaBaoExchangeItemUICtrl> m_itemLst = new GameObjectPool<FaBaoExchangeItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/RecoveryGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/RecoveryGroup/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/BuyGroup/AmountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	[AutoBind("./Detail/BuyGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_useButton;

	[AutoBind("./Detail/BuyGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		ShowList();
		UpdateBottom();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemLst.Setup(m_item, m_itemGroup);
		m_item.SetActiveSafely(p2: false);
	}

	private void OnItemChg()
	{
		UpdateBottom();
	}

	private void ShowList()
	{
		foreach (KeyValuePair<int, ConfigDataFaBaoLinbaoFragmentExchangeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoLinbaoFragmentExchangeInfo())
		{
			bool p = false;
			FaBaoExchangeItemUICtrl faBaoExchangeItemUICtrl = m_itemLst.Allocate(out p);
			if (p)
			{
				faBaoExchangeItemUICtrl.EventOnItemChg = OnItemChg;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Value.ID);
			faBaoExchangeItemUICtrl.ShowItem(configDataItemInfo, item.Value);
		}
	}

	private void UpdateBottom()
	{
		int num = 0;
		foreach (FaBaoExchangeItemUICtrl item in m_itemLst.GetList())
		{
			if (item.m_count > 0 && item.gameObject.activeSelf)
			{
				num += item.m_exchangeConf.ExchangeNum * item.m_count;
			}
		}
		m_valueText.text = num.ToString();
	}
}
