using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnLockHintUIController : UIControllerBase
{
	private GameObjectPoolIns m_itemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController StateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx BlackBGButton;

	[AutoBind("./Detail/ConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject ConditionGroup;

	[AutoBind("./Detail/ConditionGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject ConditionItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool = new GameObjectPoolIns();
		m_itemPool.Setup(ConditionItem, ConditionGroup);
	}

	public void UpdatView(List<UnLockHintInfo> p1)
	{
		GameObjectUtility.SetGameObjectChildrenActiveCount(ConditionGroup, 0);
		bool p2 = false;
		foreach (UnLockHintInfo item in p1)
		{
			GameObject gameObject = m_itemPool.Allocate(out p2);
			gameObject.GetComponent<CommonUIStateController>().SetToUIStateExtra(item.isUnlock ? "Unlock" : "Lock");
			gameObject.GetComponent<Text>().text = item.strHint;
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(StateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
