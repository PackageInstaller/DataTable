using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankUIAllTipController : UIControllerBase
{
	private GameObjectPool<RelicBattleRankUICharGroupTipController> m_heroPool = new GameObjectPool<RelicBattleRankUICharGroupTipController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charGroupObj;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charGroupRoot;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPool.Setup(m_charGroupObj, m_charGroupRoot);
		m_charGroupObj.SetActiveSafely(p2: false);
		m_backButton.onClick.AddListener(() =>
		{
			ShowOrHidePanel(p1: false, p2: false);
		});
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2);
	}

	public void UpdatePanel(RelicBattleCompletedInfo p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		int p3 = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in p1.RecordInfos)
		{
			m_heroPool.Refresh(p3++, out var _).UpdatePanel(recordInfo, p2, recordInfo.Damage);
		}
		m_heroPool.DeactiveFrom(p3);
	}
}
