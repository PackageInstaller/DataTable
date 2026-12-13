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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(RelicBattleLevelInfo _1, ConfigDataRelicBattleLevelInfo _1)
	{
		m_itemPool.Deactive();
		foreach (int item in _1.BattleAchievement)
		{
			RelicBattleMissionItemUICtrl relicBattleMissionItemUICtrl = m_itemPool.Allocate(out var _2);
			if (_2)
			{
				relicBattleMissionItemUICtrl.ActionOnClick = OnItemClick;
			}
			bool flag = false;
			if (Singleton<BattleManager>.HasInstance)
			{
				foreach (int item2 in Singleton<BattleManager>.Instance.mainBattle._0024GXA())
				{
					if (item2 == item)
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				flag = _1 != null && _1.BattleRecordInfo != null && _1.BattleRecordInfo.CompleteAchIds.Contains(item);
			}
			relicBattleMissionItemUICtrl.UpdateView(item, flag);
		}
	}

	private void OnItemClick(int _1, GameObject _1)
	{
		if (ActionOnItemClick != null)
		{
			ActionOnItemClick(_1, _1);
		}
	}
}
