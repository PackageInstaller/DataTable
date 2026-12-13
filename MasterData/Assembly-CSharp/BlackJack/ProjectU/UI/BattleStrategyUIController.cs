using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleStrategyUIController : UIControllerBase
{
	private GameObjectPool<BattleSingleStrategyUIController> m_strategyPool = new GameObjectPool<BattleSingleStrategyUIController>();

	public Action ActionOnClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/TransformParent/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_strategyRoot;

	[AutoBind("./Root/TransformParent/Viewport/Content/StrategyGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_strategyProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_strategyPool.Setup(m_strategyProto, m_strategyRoot);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_bGButton.AddClickListener(OnCloseBtnClick);
	}

	public void ShowUI(int _1)
	{
		m_strategyPool.Deactive();
		ConfigDataStrategyInfo configDataStrategyInfo = ConfigDataLoader.Instance.GetConfigDataStrategyInfo(_1);
		if (configDataStrategyInfo != null)
		{
			foreach (int strategy in configDataStrategyInfo.Strategies)
			{
				m_strategyPool.Allocate().FillInfo(strategy);
			}
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose();
		}
	}
}
