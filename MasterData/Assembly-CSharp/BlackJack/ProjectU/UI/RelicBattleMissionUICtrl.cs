using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleMissionUICtrl : UIControllerBase
{
	private GameObjectPool<RelicBattleMissionItemUICtrl> m_itemPool;

	public Action<int, GameObject> ActionOnItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Root/PanelGroup/EffectDetail/DescScrollView/Viewport/DescGroup/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool = new GameObjectPool<RelicBattleMissionItemUICtrl>();
		m_itemPool.Setup(m_itemPrefab, m_itemPrefab.transform.parent.gameObject);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(RelicBattleLevelInfo p1, ConfigDataRelicBattleLevelInfo p2)
	{
		m_itemPool.Deactive();
		foreach (int item in p2.BattleAchievement)
		{
			RelicBattleMissionItemUICtrl relicBattleMissionItemUICtrl = m_itemPool.Allocate(out var p3);
			if (p3)
			{
				relicBattleMissionItemUICtrl.ActionOnClick = OnItemClick;
			}
			bool p4 = false;
			if (Singleton<BattleManager>.HasInstance)
			{
				foreach (int item2 in Singleton<BattleManager>.Instance.mainBattle._0024AyA())
				{
					if (item2 == item)
					{
						p4 = true;
						break;
					}
				}
			}
			else
			{
				p4 = p1 != null && p1.BattleRecordInfo != null && p1.BattleRecordInfo.CompleteAchIds.Contains(item);
			}
			relicBattleMissionItemUICtrl.UpdateView(item, p4);
		}
	}

	private void OnItemClick(int p1, GameObject p2)
	{
		if (ActionOnItemClick != null)
		{
			ActionOnItemClick(p1, p2);
		}
	}
}
