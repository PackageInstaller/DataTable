using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackInstructionUIController : UIControllerBase
{
	public Action<ulong, int> EventOnSetInstruction;

	private List<GuildBattleAttackInstructionUIItemCtrller> m_itemCtrlLst = new List<GuildBattleAttackInstructionUIItemCtrller>(4);

	private ulong m_switchGuildId;

	private int m_dragInstruction;

	private bool m_validDrag;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/AllGodCarGroup/GodCarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemy1;

	[AutoBind("./Detail/AllGodCarGroup/GodCarGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemy2;

	[AutoBind("./Detail/AllGodCarGroup/GodCarGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemy3;

	[AutoBind("./Detail/AllGodCarGroup/GodCarGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemy4;

	[AutoBind("./Detail/LowerGroup/Item1/InstructionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_priority;

	[AutoBind("./Detail/LowerGroup/Item2/InstructionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_free;

	[AutoBind("./Detail/LowerGroup/Item3/InstructionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_atLast;

	[AutoBind("./Detail/LowerGroup/Item4/InstructionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_friend;

	[AutoBind("./Detail/DragGroup", AutoBindAttribute.InitState.Inactive, false)]
	public RectTransform m_dragRectTrans;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrlLst.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleAttackInstructionUIItemCtrller>(m_enemy1));
		m_itemCtrlLst.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleAttackInstructionUIItemCtrller>(m_enemy2));
		m_itemCtrlLst.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleAttackInstructionUIItemCtrller>(m_enemy3));
		m_itemCtrlLst.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleAttackInstructionUIItemCtrller>(m_enemy4));
		for (int i = 0; i < m_itemCtrlLst.Count; i++)
		{
			m_itemCtrlLst.get_Item(i).EventOnAttackInstructionClickDown = OnInstructionItemClick;
			m_itemCtrlLst.get_Item(i).EventOnAttackInstructionDraging = OnInstructionItemDraging;
			m_itemCtrlLst.get_Item(i).EventOnAttackInstructionDragEnd = OnInstructionItemDragEnd;
		}
		List<GameObject> list = new List<GameObject>(4);
		list.Add(m_priority);
		list.Add(m_free);
		list.Add(m_atLast);
		list.Add(m_friend);
		for (int j = 0; j < list.Count; j++)
		{
			int idx = j + 1;
			EventTriggerDragListener.Get(list.get_Item(j)).onDown = (GameObject p1, PointerEventData p2) =>
			{
				OnInstructionItemClick(0uL, p1, p2, idx);
			};
			EventTriggerDragListener.Get(list.get_Item(j)).onDrag = (GameObject p1, PointerEventData p2) =>
			{
				OnInstructionItemDraging(p1, p2);
			};
			EventTriggerDragListener.Get(list.get_Item(j)).onEndDrag = (GameObject p1, PointerEventData p2) =>
			{
				OnInstructionItemDragEnd(p1, p2);
			};
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close"));
	}

	public void UpdateView()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			List<GuildBattleEntityGroupInfo.EntitySummary> clientEntityList = gamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList;
			for (int i = 0; i < clientEntityList.Count && i < m_itemCtrlLst.Count; i++)
			{
				m_itemCtrlLst.get_Item(i).UpdateView(clientEntityList.get_Item(i));
			}
		}
	}

	public void UpdateView(ulong p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		List<GuildBattleEntityGroupInfo.EntitySummary> clientEntityList = gamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList;
		for (int i = 0; i < clientEntityList.Count && i < m_itemCtrlLst.Count; i++)
		{
			if (m_itemCtrlLst.get_Item(i).GuildId == p1)
			{
				m_itemCtrlLst.get_Item(i).UpdateView(clientEntityList.get_Item(i));
			}
		}
	}

	private void OnInstructionItemClick(ulong p1, GameObject p2, PointerEventData p3, int p4)
	{
		int guildAttackInstruction = GuildBattleMainUIUtil.GetGuildAttackInstruction(p1);
		if (p1 != 0 && guildAttackInstruction <= 0)
		{
			m_validDrag = false;
			return;
		}
		m_validDrag = true;
		if (p1 != 0)
		{
			p4 = guildAttackInstruction;
			GetItemCtrlByGuildId(p1).UpdateInstructionState("None");
		}
		m_switchGuildId = p1;
		m_dragInstruction = p4;
		string guildAttackInstructionStateName = GuildBattleMainUIUtil.GetGuildAttackInstructionStateName(m_dragInstruction);
		Vector3 vector = m_dragRectTrans.transform.parent.InverseTransformPoint(p2.transform.position);
		m_dragRectTrans.anchoredPosition = new Vector2(vector.x, vector.y);
		foreach (GuildBattleAttackInstructionUIItemCtrller item in m_itemCtrlLst)
		{
			item.ShowHighLightState(p1: true);
		}
		m_dragRectTrans.GetComponent<CommonUIStateController>().SetToUIStateExtra(guildAttackInstructionStateName);
	}

	private void OnInstructionItemDraging(GameObject p1, PointerEventData p2)
	{
		if (m_validDrag)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_dragRectTrans.parent.GetComponent<RectTransform>(), p2.position, p2.pressEventCamera, out var localPoint);
			m_dragRectTrans.anchoredPosition = localPoint;
		}
	}

	private void OnInstructionItemDragEnd(GameObject p1, PointerEventData p2)
	{
		if (!m_validDrag)
		{
			return;
		}
		m_validDrag = false;
		m_dragRectTrans.SetActiveSafely(p2: false);
		foreach (GuildBattleAttackInstructionUIItemCtrller item in m_itemCtrlLst)
		{
			item.ShowHighLightState(p1: false);
		}
		GuildBattleMainUIUtil.GetGuildAttackInstructionStateName(m_dragInstruction);
		ulong p3 = 0uL;
		foreach (GuildBattleAttackInstructionUIItemCtrller item2 in m_itemCtrlLst)
		{
			if (p2.pointerCurrentRaycast.gameObject.transform.IsChildOf(item2.transform))
			{
				p3 = item2.GuildId;
				break;
			}
		}
		int guildAttackInstruction = GuildBattleMainUIUtil.GetGuildAttackInstruction(p3);
		GuildBattleAttackInstructionUIItemCtrller itemCtrlByGuildId = GetItemCtrlByGuildId(p3);
		if (null != itemCtrlByGuildId && EventOnSetInstruction != null)
		{
			EventOnSetInstruction(itemCtrlByGuildId.GuildId, m_dragInstruction);
		}
		GuildBattleAttackInstructionUIItemCtrller itemCtrlByGuildId2 = GetItemCtrlByGuildId(m_switchGuildId);
		if (null != itemCtrlByGuildId2 && EventOnSetInstruction != null)
		{
			EventOnSetInstruction(itemCtrlByGuildId2.GuildId, guildAttackInstruction);
		}
	}

	private GuildBattleAttackInstructionUIItemCtrller GetItemCtrlByGuildId(ulong p1)
	{
		foreach (GuildBattleAttackInstructionUIItemCtrller item in m_itemCtrlLst)
		{
			if (item.GuildId == p1)
			{
				return item;
			}
		}
		return null;
	}
}
