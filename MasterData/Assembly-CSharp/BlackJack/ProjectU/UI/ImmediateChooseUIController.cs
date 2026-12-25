using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImmediateChooseUIController : UIControllerBase
{
	private StaticActor m_actor;

	private GameObjectPool<ImmediateChooseItemUIController> m_pool = new GameObjectPool<ImmediateChooseItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./MainRoot/Scroll View", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_scrollView;

	[AutoBind("./MainRoot/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./MainRoot/Scroll View/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<StaticActor, BagItem> EventOnLookAt;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Open" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		m_actor = m_playerContext.GamePlayer._0024snD(p1) as StaticActor;
		ShowList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_item1, m_content);
		m_item1.SetActiveSafely(p2: false);
	}

	private void ShowList()
	{
		List<BagItem> list = m_playerContext.GamePlayer._0024miD<BagItem>(ItemType.ItemType_Shenlinjindan).ToList();
		ConfigDataShenlinjindanInfo confSeven = ImmediateGradeUtils.GetLevelShenlinInfo(70);
		if (list.Find((BagItem bagItem) => bagItem.m_itemId == confSeven.ID) == null)
		{
			BagItem item = new BagItem(ItemType.ItemType_Shenlinjindan, confSeven.ID, 0);
			list.Add(item);
		}
		List<BagItem> list2 = new List<BagItem>();
		foreach (BagItem item2 in list)
		{
			ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(item2.m_itemId);
			if (configDataShenlinjindanInfo.UseConditions.Count > 0)
			{
				if (configDataShenlinjindanInfo.IsSpecificForCharacter(m_actor._0024IJC()))
				{
					list2.Add(item2);
				}
				else if (configDataShenlinjindanInfo.IsSpecificForActorSign(m_actor._0024XgC()))
				{
					list2.Add(item2);
				}
			}
			else
			{
				list2.Add(item2);
			}
		}
		list2.Sort(SortItem);
		m_pool.Deactive();
		foreach (BagItem item3 in list2)
		{
			ImmediateChooseItemUIController immediateChooseItemUIController = m_pool.Allocate(out var p);
			immediateChooseItemUIController.ShowItem(m_actor, item3);
			if (p)
			{
				immediateChooseItemUIController.EventOnLookAt += OnEventOnLookAt;
			}
		}
	}

	private int SortItem(BagItem p1, BagItem p2)
	{
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p1.m_itemId);
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo2 = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p2.m_itemId);
		int num = (configDataShenlinjindanInfo.IsSpecificForCharacter(m_actor._0024IJC()) ? 1 : 0);
		int num2 = (configDataShenlinjindanInfo2.IsSpecificForCharacter(m_actor._0024IJC()) ? 1 : 0);
		int num3 = (configDataShenlinjindanInfo.IsSpecificForActorSign(m_actor._0024XgC()) ? 1 : 0);
		int num4 = (configDataShenlinjindanInfo2.IsSpecificForActorSign(m_actor._0024XgC()) ? 1 : 0);
		int num5 = num2 - num;
		if (num5 != 0)
		{
			return num5;
		}
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return configDataShenlinjindanInfo2.CharLevel - configDataShenlinjindanInfo.CharLevel;
	}

	private void OnEventOnLookAt(StaticActor p1, BagItem p2)
	{
		if (EventOnLookAt != null)
		{
			EventOnLookAt(m_actor, p2);
		}
	}
}
