using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRemindUIController : UIControllerBase
{
	private IEnumerable<GuildMemberInfo> m_memberLst;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/RemindAllButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_remindAllBtn;

	[AutoBind("./Detail/BattleRemind", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_battleReplayPool;

	[AutoBind("./Detail/BattleRemind", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_battleReplayVertical;

	public event Action<GuildMemberInfo> EventOnRemindBtnClick;

	public event Action<string> EventOnPlayerItemBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<GuildBattleRemindBattleItemController>(m_battleReplayPool.poolInfo[0].prefab);
		m_battleReplayPool.CreatePools();
		m_battleReplayPool.EventOnPoolObjectCreated += OnRemindPoolObjectCreated;
		SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
	}

	public void UpdateRemindView(IEnumerable<GuildMemberInfo> _1, bool _1 = true)
	{
		m_memberLst = _1;
		int num = _1?.Count() ?? 0;
		if (!_1 && num > 0)
		{
			Vector2 normalizedPosition = m_battleReplayVertical.normalizedPosition;
			int num2 = ((m_battleReplayVertical.StartItemIndex < num - 1) ? m_battleReplayVertical.StartItemIndex : 0);
			m_battleReplayVertical.RefillCells(num2, _1: false);
			m_battleReplayVertical.normalizedPosition = normalizedPosition;
		}
		else
		{
			m_battleReplayVertical.totalCount = num;
			m_battleReplayVertical.RefillCells();
		}
		m_remindAllBtn.interactable = GuildBattleReportUITask.CanRemindAll();
		m_remindAllBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra((!m_remindAllBtn.interactable) ? "Grey" : "Normal");
	}

	private void OnRemindPoolObjectCreated(string _1, GameObject _1)
	{
		GuildBattleRemindBattleItemController component = _1.GetComponent<GuildBattleRemindBattleItemController>();
		component.Init();
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnRemindItemNeedFill));
	}

	private void OnRemindItemNeedFill(UIControllerBase _1)
	{
		int num = ((m_memberLst != null) ? m_memberLst.Count() : 0);
		GuildBattleRemindBattleItemController guildBattleRemindBattleItemController = _1 as GuildBattleRemindBattleItemController;
		if (num > guildBattleRemindBattleItemController.ItemIndex)
		{
			guildBattleRemindBattleItemController.UpdateView(m_memberLst.ElementAt(guildBattleRemindBattleItemController.ItemIndex), OnBattleReminBtnClick, OnPlayerItemBtnClick);
		}
	}

	private void OnBattleReminBtnClick(GuildMemberInfo _1)
	{
		if (EventOnRemindBtnClick != null)
		{
			EventOnRemindBtnClick(_1);
		}
	}

	private void OnPlayerItemBtnClick(string _1)
	{
		if (EventOnPlayerItemBtnClick != null)
		{
			EventOnPlayerItemBtnClick(_1);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", false, false);
	}
}
