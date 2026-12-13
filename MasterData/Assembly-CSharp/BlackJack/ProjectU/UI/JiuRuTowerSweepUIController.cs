using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSweepUIController : UIControllerBase
{
	private GameObjectPool<JiuRuTowerSweepItemUIController> m_itemPool = new GameObjectPool<JiuRuTowerSweepItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content/PartRoot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepItemPrefab;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepItemRoot;

	public event Action<UIControllerBase> EventOnSweepItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerSweepItemUIController>(m_sweepItemPrefab);
		m_itemPool.Setup(m_sweepItemPrefab, m_sweepItemRoot);
		m_sweepItemPrefab.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, Dictionary<int, ItemInfo> _1, Dictionary<int, List<int>> _1, JiuruTowerType _1)
	{
		m_itemPool.Deactive();
		List<int> list = new List<int>(_1.Keys);
		ConfigDataJiuruTowerInfo tower = JiuRuTowerUtil.GetTowerInfoByTowerType(_1);
		list.Sort((int num, int num2) =>
		{
			bool flag = _1 >= _1.get_Item(num).get_Item(0);
			bool flag2 = _1 >= _1.get_Item(num2).get_Item(0);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (!flag && !flag2)
			{
				return _1.get_Item(num).get_Item(0) - _1.get_Item(num2).get_Item(0);
			}
			int num3 = tower.SweepItemUnlockSortOrder.IndexOf(num);
			int num4 = tower.SweepItemUnlockSortOrder.IndexOf(num2);
			return (num3 != num4) ? (num3 - num4) : (num - num2);
		});
		foreach (int item in list)
		{
			JiuRuTowerSweepItemUIController jiuRuTowerSweepItemUIController = m_itemPool.Allocate(out var _2);
			if (_2)
			{
				jiuRuTowerSweepItemUIController.Init();
				jiuRuTowerSweepItemUIController.EventOnSweepItemClick += OnItemSweepButtonClick;
			}
			jiuRuTowerSweepItemUIController.UpdateItem(_1, _1.get_Item(item), _1.get_Item(item));
		}
	}

	private void OnItemSweepButtonClick(UIControllerBase _1)
	{
		if (EventOnSweepItemClick != null)
		{
			EventOnSweepItemClick(_1);
		}
	}
}
