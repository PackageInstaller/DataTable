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
		m_charGroupObj.SetActiveSafely(_1: false);
		m_backButton.onClick.AddListener(() =>
		{
			ShowOrHidePanel(false, false);
		});
	}

	public void ShowOrHidePanel(bool _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1);
	}

	public void UpdatePanel(RelicBattleCompletedInfo _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in _1.RecordInfos)
		{
			m_heroPool.Refresh(num++, out var _).UpdatePanel(recordInfo, _1, recordInfo.Damage);
		}
		m_heroPool.DeactiveFrom(num);
	}
}
