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
			EventTriggerDragListener.Get(list.get_Item(j)).onDown = (GameObject gameObject, PointerEventData pointerEventData) =>
			{
				OnInstructionItemClick(0uL, gameObject, pointerEventData, idx);
			};
			EventTriggerDragListener.Get(list.get_Item(j)).onDrag = (GameObject gameObject, PointerEventData pointerEventData) =>
			{
				OnInstructionItemDraging(gameObject, pointerEventData);
			};
			EventTriggerDragListener.Get(list.get_Item(j)).onEndDrag = (GameObject gameObject, PointerEventData pointerEventData) =>
			{
				OnInstructionItemDragEnd(gameObject, pointerEventData);
			};
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close"));
	}

	public void UpdateView()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			List<GuildBattleEntityGroupInfo.EntitySummary> clientEntityList = gamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList;
			for (int i = 0; i < clientEntityList.Count && i < m_itemCtrlLst.Count; i++)
			{
				m_itemCtrlLst.get_Item(i).UpdateView(clientEntityList.get_Item(i));
			}
		}
	}

	public void UpdateView(ulong _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		List<GuildBattleEntityGroupInfo.EntitySummary> clientEntityList = gamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList;
		for (int i = 0; i < clientEntityList.Count && i < m_itemCtrlLst.Count; i++)
		{
			if (m_itemCtrlLst.get_Item(i).GuildId == _1)
			{
				m_itemCtrlLst.get_Item(i).UpdateView(clientEntityList.get_Item(i));
			}
		}
	}

	private void OnInstructionItemClick(ulong _1, GameObject _1, PointerEventData _1, int _1)
	{
		int guildAttackInstruction = GuildBattleMainUIUtil.GetGuildAttackInstruction(_1);
		if (_1 != 0 && guildAttackInstruction <= 0)
		{
			m_validDrag = false;
			return;
		}
		m_validDrag = true;
		if (_1 != 0)
		{
			_1 = guildAttackInstruction;
			GetItemCtrlByGuildId(_1).UpdateInstructionState("None");
		}
		m_switchGuildId = _1;
		m_dragInstruction = _1;
		string guildAttackInstructionStateName = GuildBattleMainUIUtil.GetGuildAttackInstructionStateName(m_dragInstruction);
		Vector3 vector = m_dragRectTrans.transform.parent.InverseTransformPoint(_1.transform.position);
		m_dragRectTrans.anchoredPosition = new Vector2(vector.x, vector.y);
		foreach (GuildBattleAttackInstructionUIItemCtrller item in m_itemCtrlLst)
		{
			item.ShowHighLightState(_1: true);
		}
		m_dragRectTrans.GetComponent<CommonUIStateController>().SetToUIStateExtra(guildAttackInstructionStateName);
	}

	private void OnInstructionItemDraging(GameObject _1, PointerEventData _1)
	{
		if (m_validDrag)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_dragRectTrans.parent.GetComponent<RectTransform>(), _1.position, _1.pressEventCamera, out var localPoint);
			m_dragRectTrans.anchoredPosition = localPoint;
		}
	}

	private void OnInstructionItemDragEnd(GameObject _1, PointerEventData _1)
	{
		if (!m_validDrag)
		{
			return;
		}
		m_validDrag = false;
		m_dragRectTrans.SetActiveSafely(_1: false);
		foreach (GuildBattleAttackInstructionUIItemCtrller item in m_itemCtrlLst)
		{
			item.ShowHighLightState(_1: false);
		}
		GuildBattleMainUIUtil.GetGuildAttackInstructionStateName(m_dragInstruction);
		ulong num = 0uL;
		foreach (GuildBattleAttackInstructionUIItemCtrller item2 in m_itemCtrlLst)
		{
			if (_1.pointerCurrentRaycast.gameObject.transform.IsChildOf(item2.transform))
			{
				num = item2.GuildId;
				break;
			}
		}
		int guildAttackInstruction = GuildBattleMainUIUtil.GetGuildAttackInstruction(num);
		GuildBattleAttackInstructionUIItemCtrller itemCtrlByGuildId = GetItemCtrlByGuildId(num);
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

	private GuildBattleAttackInstructionUIItemCtrller GetItemCtrlByGuildId(ulong _1)
	{
		foreach (GuildBattleAttackInstructionUIItemCtrller item in m_itemCtrlLst)
		{
			if (item.GuildId == _1)
			{
				return item;
			}
		}
		return null;
	}
}
