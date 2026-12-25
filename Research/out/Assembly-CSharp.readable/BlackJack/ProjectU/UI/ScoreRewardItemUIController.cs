using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScoreRewardItemUIController : UIControllerBase
{
	private readonly List<CommonItemIconUIController> m_itemICtrlList = new List<CommonItemIconUIController>();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummyGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummyGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getStateCtrl;

	[AutoBind("./ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	public void RefreshUI(int p1, int p2, int p3)
	{
		m_scoreValueText.text = p2.ToString();
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemICtrlList, p1, p3: true);
		m_getStateCtrl.SetToUIStateExtra((p3 >= p2) ? "Got" : "Grey");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(m_itemDummy1.transform, null, p3: true, p4: true);
		m_itemICtrlList.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy2.transform, null, p3: true, p4: true);
		m_itemICtrlList.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy3.transform, null, p3: true, p4: true);
		m_itemICtrlList.Add(item);
	}
}
