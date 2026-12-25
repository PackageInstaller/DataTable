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
		m_sweepItemPrefab.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int p1, Dictionary<int, ItemInfo> p2, Dictionary<int, List<int>> p3, JiuruTowerType p4)
	{
		m_itemPool.Deactive();
		List<int> list = new List<int>(p3.Keys);
		ConfigDataJiuruTowerInfo tower = JiuRuTowerUtil.GetTowerInfoByTowerType(p4);
		list.Sort((int num, int num2) =>
		{
			bool flag = p1 >= p3.get_Item(num).get_Item(0);
			bool flag2 = p1 >= p3.get_Item(num2).get_Item(0);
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
				return p3.get_Item(num).get_Item(0) - p3.get_Item(num2).get_Item(0);
			}
			int num3 = tower.SweepItemUnlockSortOrder.IndexOf(num);
			int num4 = tower.SweepItemUnlockSortOrder.IndexOf(num2);
			return (num3 != num4) ? (num3 - num4) : (num - num2);
		});
		foreach (int item in list)
		{
			JiuRuTowerSweepItemUIController jiuRuTowerSweepItemUIController = m_itemPool.Allocate(out var p5);
			if (p5)
			{
				jiuRuTowerSweepItemUIController.Init();
				jiuRuTowerSweepItemUIController.EventOnSweepItemClick += OnItemSweepButtonClick;
			}
			jiuRuTowerSweepItemUIController.UpdateItem(p1, p2.get_Item(item), p3.get_Item(item));
		}
	}

	private void OnItemSweepButtonClick(UIControllerBase p1)
	{
		if (EventOnSweepItemClick != null)
		{
			EventOnSweepItemClick(p1);
		}
	}
}
