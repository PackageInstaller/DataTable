using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MidAutumnActivityEntryUIController : ActivityEntryUIControllerBase
{
	public List<MidAutumnActivityFuncItemController> m_funItemList = new List<MidAutumnActivityFuncItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./MapRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GoWorldMapButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goWorldMapButton;

	[AutoBind("./MapRoot/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	public event Action<GameFunctionType> EventFunType;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		Refresh();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (ActivityEntryFunDesc item in m_itemFunDesc)
		{
			MidAutumnActivityFuncItemController midAutumnActivityFuncItemController = GameObjectUtility.AddControllerToGameObject<MidAutumnActivityFuncItemController>(item.gameObject);
			midAutumnActivityFuncItemController.ShowItem(item.m_functionType);
			midAutumnActivityFuncItemController.OnClickCb = (Action<GameFunctionType>)Delegate.Combine(midAutumnActivityFuncItemController.OnClickCb, new Action<GameFunctionType>(OnClickCb));
			m_funItemList.Add(midAutumnActivityFuncItemController);
		}
	}

	private void OnClickCb(GameFunctionType p1)
	{
		if (EventFunType != null)
		{
			EventFunType(p1);
		}
	}

	public void Refresh()
	{
		foreach (MidAutumnActivityFuncItemController funItem in m_funItemList)
		{
			funItem.RefreshUI();
		}
	}
}
