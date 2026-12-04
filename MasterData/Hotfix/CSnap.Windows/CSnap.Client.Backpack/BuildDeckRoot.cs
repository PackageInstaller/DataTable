using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client.Backpack;

public class BuildDeckRoot : AUIItemView
{
	private const int CommonBDSlotNum = 8;

	public Action<bool, int, int> ClickBDSlotCallback;

	public MonoBuildDeckRoot monoData;

	private List<RoleBDDataItem> m_roleBdList;

	private List<NewBDCardIconItem> m_commonBdList;

	private World m_world;

	private uint m_playerEntityId;

	private PlayerBDDataComponent m_bdDataComponent;

	private int m_newGroovyBdIndex;

	private List<uint> m_roleBaseIds;

	private bool cur_selectRoleBd;

	private int cur_selectIndex = -1;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBuildDeckRoot>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity != null)
		{
			m_playerEntityId = entity.ID;
			m_bdDataComponent = entity.GetComponent<PlayerBDDataComponent, Game>();
			Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
			AddCompListener();
			InitRoleBD();
			InitNormalBD();
			RefreshRoleBD();
			RefreshNormalBD();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
		RemoveCompListener();
		ChangeSelect(isRole: false, -1);
	}

	private void AddCompListener()
	{
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_RoleBDGrooveList.AddOnRepListener(onRoleBDGrooveRefresh);
			m_bdDataComponent.OnRep_BDGrooveList.AddOnRepListener(onBDGrooveRefresh);
		}
	}

	private void RemoveCompListener()
	{
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_RoleBDGrooveList.RemoveOnRepListener(onRoleBDGrooveRefresh);
			m_bdDataComponent.OnRep_BDGrooveList.RemoveOnRepListener(onBDGrooveRefresh);
		}
	}

	public void ClearSelect()
	{
		ChangeSelect(isRole: false, -1);
	}

	private void InitRoleBD()
	{
		if (m_roleBdList == null)
		{
			m_roleBdList = CollectionPool<List<RoleBDDataItem>, RoleBDDataItem>.Get();
			for (int i = 0; i < m_bdDataComponent.RoleBDGrooveList.Count; i++)
			{
				int index = i;
				RoleBDDataItem componentInChildren = monoData.listSpBD.AddListItem().transform.GetComponentInChildren<RoleBDDataItem>();
				componentInChildren.OnClickCallback = () =>
				{
					OnClickRoleBDSlot(index);
				};
				m_roleBdList.Add(componentInChildren);
			}
		}
		m_roleBaseIds = CollectionPool<List<uint>, uint>.Get();
		PlayerRoleConfigComponent playerRoleConfigComponent = PawnUtil.LocalPlayerEntity(m_world)?.GetComponent<PlayerRoleConfigComponent, Game>();
		if (playerRoleConfigComponent == null || playerRoleConfigComponent.RoleDatas.Count <= 0)
		{
			return;
		}
		for (int num = 0; num < m_roleBdList.Count; num++)
		{
			uint num2 = 0u;
			if (playerRoleConfigComponent.RoleDatas.Count > num)
			{
				num2 = playerRoleConfigComponent.RoleDatas.get_Item(num).RoleId;
			}
			m_roleBaseIds.Add(num2);
			m_roleBdList.get_Item(num).SetRoleId(num, (int)num2);
		}
	}

	private void RefreshRoleBD()
	{
		VersionList<int> roleBDGrooveList = m_bdDataComponent.RoleBDGrooveList;
		for (int i = 0; i < roleBDGrooveList.Count; i++)
		{
			m_roleBdList.get_Item(i).ShowItem(roleBDGrooveList.get_Item(i));
		}
	}

	private void InitNormalBD()
	{
		if (m_commonBdList != null)
		{
			return;
		}
		m_commonBdList = CollectionPool<List<NewBDCardIconItem>, NewBDCardIconItem>.Get();
		for (int i = 0; i < 8; i++)
		{
			int index = i;
			GameObject gameObject = monoData.listNormalBD.AddListItem();
			gameObject.GetComponent<UIButton>().onClick.AddListener(() =>
			{
				OnClickNormalBDSlot(index);
			});
			NewBDCardIconItem componentInChildren = gameObject.transform.GetComponentInChildren<NewBDCardIconItem>();
			componentInChildren.Init();
			m_commonBdList.Add(componentInChildren);
		}
	}

	private void RefreshNormalBD()
	{
		VersionList<int> bDGrooveList = m_bdDataComponent.BDGrooveList;
		for (int i = 0; i < m_commonBdList.Count; i++)
		{
			if (bDGrooveList.Count > i && bDGrooveList.get_Item(i) > 0)
			{
				UIUtils.SetActive(m_commonBdList.get_Item(i).gameObject, flag: true);
				m_commonBdList.get_Item(i).ShowItemView(bDGrooveList.get_Item(i), m_newGroovyBdIndex == i);
			}
			else
			{
				UIUtils.SetActive(m_commonBdList.get_Item(i).gameObject, flag: false);
			}
		}
		m_newGroovyBdIndex = -1;
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			RemoveCompListener();
			m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_playerEntityId = entity.ID;
				m_bdDataComponent = entity.GetComponent<PlayerBDDataComponent, Game>();
				AddCompListener();
				RefreshRoleBD();
				RefreshNormalBD();
			}
		}
	}

	private void onRoleBDGrooveRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		RefreshRoleBD();
	}

	private void onBDGrooveRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		for (int i = math.max(0, m_newGroovyBdIndex); i < newValue.Count; i++)
		{
			int num = ((oldValue.Count > i) ? oldValue.get_Item(i) : 0);
			if (newValue.get_Item(i) > 0 && num <= 0)
			{
				m_newGroovyBdIndex = i;
				break;
			}
		}
		RefreshNormalBD();
	}

	private void OnClickRoleBDSlot(int index)
	{
		int num = 0;
		if (m_bdDataComponent != null && m_bdDataComponent.RoleBDGrooveList.Count > index)
		{
			num = m_bdDataComponent.RoleBDGrooveList.get_Item(index);
		}
		if (num > 0)
		{
			ChangeSelect(isRole: true, index);
			ClickBDSlotCallback?.Invoke(arg1: true, index, num);
		}
	}

	private void OnClickNormalBDSlot(int index)
	{
		int num = 0;
		if (m_bdDataComponent != null && m_bdDataComponent.BDGrooveList.Count > index)
		{
			num = m_bdDataComponent.BDGrooveList.get_Item(index);
		}
		if (num > 0)
		{
			ChangeSelect(isRole: false, index);
			ClickBDSlotCallback?.Invoke(arg1: false, index, num);
		}
	}

	public void ChangeSelect(bool isRole, int index)
	{
		if (cur_selectIndex >= 0)
		{
			SetSelectStat(cur_selectRoleBd, cur_selectIndex, isSelect: false);
		}
		cur_selectRoleBd = isRole;
		cur_selectIndex = index;
		if (index >= 0)
		{
			SetSelectStat(cur_selectRoleBd, cur_selectIndex, isSelect: true);
		}
	}

	private void SetSelectStat(bool isRole, int index, bool isSelect)
	{
		if (isRole)
		{
			m_roleBdList.get_Item(index).SetSelect(isSelect);
		}
		else
		{
			m_commonBdList.get_Item(index).SetSelect(isSelect);
		}
	}
}
