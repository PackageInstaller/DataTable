using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldEasterEggUIController : UIControllerBase
{
	public struct ItemViewData
	{
		public ConfigDataMajorBattleFieldAnecdoteInfo Info;

		public ConfigDataMajorBattleFieldPerformanceInfo Performance;

		public ItemInfo AnecdoteReward;

		public ItemInfo PerformanceReward;

		public bool Unlocked;

		public bool Claimed;

		public bool StageClaimed;

		public Action Claim;

		public Action Watch;
	}

	private readonly GameObjectPool<MajorBattleFieldEasterEggItemUIController> m_items = new GameObjectPool<MajorBattleFieldEasterEggItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_close;

	[AutoBind("./Root/Detail/LeftPanel/Item/Tittle", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_battleName;

	[AutoBind("./Root/Detail/LeftPanel/Item/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_progress;

	[AutoBind("./Root/Detail/RightPanel/BottomGroup/Scroll View/Viewport/Content/EasterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTemplate;

	[AutoBind("./Root/Detail/RightPanel/BottomGroup/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemContent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_items.Setup(m_itemTemplate, m_itemContent);
		m_itemTemplate.SetActiveSafely(p2: false);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Refresh(string p1, string p2, List<ItemViewData> p3)
	{
		m_battleName.SetTextSafely(p1);
		m_progress.SetTextSafely(p2);
		for (int i = 0; i < p3.Count; i++)
		{
			ItemViewData p4 = p3.get_Item(i);
			m_items.Refresh(i, out var _).Refresh(p4);
		}
		m_items.DeactiveFrom(p3.Count);
	}
}
