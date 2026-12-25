using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueTalentUIController : UIControllerBase
{
	private Dictionary<int, List<int>> m_talentDic;

	private CurrencyItemUIController m_currencyCtrl;

	private XiYouRogueTalentTipUIController m_tipCtrl;

	private List<XiYouRogueTalentGroupItemUIController> m_groupItemList = new List<XiYouRogueTalentGroupItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./Root/PopUpPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipRoot;

	[AutoBind("./Root/TalentGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_talentGroupRoot;

	public XiYouRogueTalentTipUIController TipCtrl => m_tipCtrl;

	public event Action<int> EventOnTalentItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_currencyRoot);
		m_tipCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRogueTalentTipUIController>(m_tipRoot);
		m_groupItemList.Clear();
		foreach (GameObject child in m_talentGroupRoot.GetChildren())
		{
			if (child.transform.name.Contains("Group"))
			{
				XiYouRogueTalentGroupItemUIController xiYouRogueTalentGroupItemUIController = GameObjectUtility.AddControllerToGameObject<XiYouRogueTalentGroupItemUIController>(child);
				xiYouRogueTalentGroupItemUIController.EventOnTalentItemClick += OnTalentItemClick;
				m_groupItemList.Add(xiYouRogueTalentGroupItemUIController);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(Dictionary<int, List<int>> p1)
	{
		m_talentDic = p1;
		int num = 0;
		foreach (int key in p1.Keys)
		{
			if (num < m_groupItemList.Count)
			{
				m_groupItemList.get_Item(num).UpdateItem(key, p1.get_Item(key));
			}
			num++;
		}
	}

	public void RefreshPanel(List<int> p1)
	{
		m_currencyCtrl.ShowItem((p1.Count > 0) ? p1.get_Item(0) : 0);
		foreach (XiYouRogueTalentGroupItemUIController groupItem in m_groupItemList)
		{
			groupItem.RefreshItem();
		}
	}

	private void OnTalentItemClick(int p1)
	{
		if (EventOnTalentItemClick != null)
		{
			EventOnTalentItemClick(p1);
		}
	}
}
