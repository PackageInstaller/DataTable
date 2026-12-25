using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterEvaluateUIController : UIControllerBase
{
	public UIItemList<CharacterEvaluateItemUIController> m_itemList = new UIItemList<CharacterEvaluateItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/HeroScrollView/Viewport/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group;

	[AutoBind("./Detail/HeroScrollView/Viewport/HeroGroup/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<int> EventOnClickActor;

	public event Action<int> EventOnActorGrowup;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(List<int> p1)
	{
		m_itemList.ClearItem();
		bool p2 = !BattleStaticVar.isTeamUpMode;
		for (int i = 0; i < p1.Count; i++)
		{
			IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(p1.get_Item(i));
			if (staticActor != null)
			{
				CharacterEvaluateItemUIController characterEvaluateItemUIController = m_itemList.CreateItem();
				characterEvaluateItemUIController.ShowView(staticActor, p2);
				int actorID = staticActor._0024IJC();
				characterEvaluateItemUIController.EventOnClick = () =>
				{
					OnClickActor(actorID);
				};
				characterEvaluateItemUIController.EventOnGrowup = () =>
				{
					OnEventActorGrowup(actorID);
				};
			}
		}
	}

	public void OnClickActor(int p1)
	{
		if (EventOnClickActor != null)
		{
			EventOnClickActor(p1);
		}
	}

	private void OnEventActorGrowup(int p1)
	{
		if (EventOnActorGrowup != null)
		{
			EventOnActorGrowup(p1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(OnCloseCb);
		m_itemList.Create(m_group, m_group.transform, m_item, 10);
	}

	public void OnCloseCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
