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

	public void RefreshUI(int _1, int _1, int _1)
	{
		m_scoreValueText.text = _1.ToString();
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemICtrlList, _1, true);
		m_getStateCtrl.SetToUIStateExtra((_1 >= _1) ? "Got" : "Grey");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(m_itemDummy1.transform, null, true, true);
		m_itemICtrlList.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy2.transform, null, true, true);
		m_itemICtrlList.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy3.transform, null, true, true);
		m_itemICtrlList.Add(item);
	}
}
