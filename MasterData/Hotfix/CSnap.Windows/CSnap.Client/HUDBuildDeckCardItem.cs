using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class HUDBuildDeckCardItem : AUIItemView
{
	public MonoHUDBuildDeckCardItem monoData;

	public Animation anim;

	public DragItemButton dragItemButton;

	public DragGrid dragItem;

	private TbPassiveSkillGroup _tbPassiveSkillGroup;

	private bool itemIsUsed;

	public bool success;

	private GameObject fxTrans;

	public int currentDragItemId;

	public int currentIndex;

	protected override void OnInit()
	{
		monoData = GetComponent<MonoHUDBuildDeckCardItem>();
		anim = GetComponent<Animation>();
		dragItemButton = GetComponent<DragItemButton>();
		dragItemButton._parentTrans = BuildDeckWindowController.dragItemParentTrans;
		dragItem = GetComponent<DragGrid>();
		fxTrans = transform.FindDeepChildByName("Fx_Group").gameObject;
		Tables tables = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (_tbPassiveSkillGroup == null)
		{
			_tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		}
	}

	protected override void OnOpen()
	{
		Signals.Get<BuildDeckCardItemInfoSignal>().AddListener(RefreshBuildDeckCardItemState);
	}

	protected override void OnClose()
	{
		Signals.Get<BuildDeckCardItemInfoSignal>().RemoveListener(RefreshBuildDeckCardItemState);
	}

	private void RefreshBuildDeckCardItemState(int id, bool canReplace, bool BDGrooveListChanged)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		if (canReplace)
		{
			if (entity.GetComponent<PlayerBDDataComponent>().BDGrooveList.Contains(currentDragItemId))
			{
				monoData.goActive.gameObject.SetActive(value: true);
			}
		}
		else if (monoData.goActive.gameObject.activeSelf)
		{
			monoData.goActive.gameObject.SetActive(value: false);
		}
	}

	public virtual void ShowItemView(int id, bool unLock, bool isSwitchOn, bool isUsed, bool isNew = false)
	{
		UIUtils.SetActive(monoData.goRoot, flag: true);
		dragItem.OnDragExit.RemoveAllListeners();
		dragItem.OnDragEnter.RemoveAllListeners();
		dragItem.OnDragInto.RemoveAllListeners();
		success = false;
		if (monoData == null)
		{
			Init();
		}
		itemIsUsed = isUsed;
		if (fxTrans.activeSelf)
		{
			fxTrans.SetActive(value: false);
		}
		if (GameModeUtils.IsPVEMode(MonoSingleton<UIViewManager>.Instance.GetWorld()))
		{
			dragItemButton.OnDragBegin.RemoveAllListeners();
			dragItemButton.OnDragEnd.RemoveAllListeners();
			if (currentDragItemId >= 0)
			{
				dragItemButton.canDrag = true;
				dragItemButton.OnDragBegin.AddListener(DragBegin);
				dragItemButton.OnDragEnd.AddListener(DragEnd);
			}
			else
			{
				dragItemButton.canDrag = false;
			}
			if (unLock)
			{
				dragItem.triggerDragExit = true;
				dragItem.OnDragExit.AddListener(DragBDNoActive);
				dragItem.OnDragEnter.AddListener(DragBDActive);
				dragItem.OnDragInto.AddListener(DragBDLogic);
			}
		}
		switch (id)
		{
		case -1:
			dragItemButton.canDrag = false;
			monoData.goLock.gameObject.SetActive(value: true);
			monoData.goNormal.gameObject.SetActive(value: false);
			monoData.goEmpty.gameObject.SetActive(value: false);
			monoData.goDetail.gameObject.SetActive(value: false);
			monoData.goActive.gameObject.SetActive(value: false);
			monoData.transTag.gameObject.SetActive(value: false);
			monoData.goLossFunc.gameObject.SetActive(value: false);
			return;
		case 0:
			dragItemButton.canDrag = false;
			monoData.goEmpty.gameObject.SetActive(value: true);
			monoData.goNormal.gameObject.SetActive(value: false);
			monoData.goLock.gameObject.SetActive(value: false);
			monoData.goDetail.gameObject.SetActive(value: false);
			monoData.goActive.gameObject.SetActive(value: false);
			monoData.transTag.gameObject.SetActive(value: false);
			monoData.goLossFunc.gameObject.SetActive(value: false);
			return;
		}
		monoData.transTag.gameObject.SetActive(isNew);
		if (monoData.goLock.gameObject.activeSelf)
		{
			monoData.goLock.gameObject.SetActive(value: false);
		}
		if (monoData.goEmpty.gameObject.activeSelf)
		{
			monoData.goEmpty.gameObject.SetActive(value: false);
		}
		if (!monoData.goNormal.gameObject.activeSelf)
		{
			monoData.goNormal.gameObject.SetActive(value: true);
		}
		if (monoData.goLossFunc.gameObject.activeSelf)
		{
			monoData.goLossFunc.gameObject.SetActive(value: false);
		}
		currentDragItemId = id;
		PassiveSkillGroup passiveSkillGroup = _tbPassiveSkillGroup[id];
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		if (currentDragItemId > 0 && entity.GetComponent<PlayerBDDataComponent>().BDGrooveList.Contains(currentDragItemId) && anim.clip.name.Equals("Ani_BuildDeckCardItem_Normal") && !isSwitchOn)
		{
			anim.clip = anim.GetClip("Ani_BuildDeckCardItem_Activate");
			anim.Play();
		}
		uint playerRoleId = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld()).GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
		BuildDeckCardIconItem component = monoData.goNormal.transform.FindDeepChildByName("BuildDeckCardIconItem").GetComponent<BuildDeckCardIconItem>();
		component.Init();
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, component.monoData.imgIcon);
		int num = passiveSkillGroup.GradeLevel - 1;
		string text = "Ani_BuildDeckCardItem_";
		Animation component2 = transform.FindDeepChildByName("content").GetComponent<Animation>();
		component2.clip = component2.GetClip(text + num);
		component2.Play();
		string text2 = "Ani_BuildDeckCardIconItem_";
		Animation component3 = component.GetComponent<Animation>();
		component3.clip = component3.GetClip(text2 + num);
		component3.Play();
		string value;
		if (passiveSkillGroup.SkillGroupName.Keys.Contains((int)playerRoleId))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item((int)playerRoleId), out value);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item(0), out value);
		}
		monoData.txtCardName.SetText(value);
		monoData.txtCardNameDetail.SetText(value);
		if (!isSwitchOn)
		{
			if (!fxTrans.activeSelf)
			{
				fxTrans.SetActive(value: true);
			}
			monoData.goNormal.gameObject.SetActive(value: true);
			monoData.goDetail.gameObject.SetActive(value: false);
			string value2;
			if (passiveSkillGroup.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item((int)playerRoleId), out value2);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(0), out value2);
			}
			monoData.txtDes.SetText(value2);
			return;
		}
		if (fxTrans.activeSelf)
		{
			fxTrans.SetActive(value: false);
		}
		monoData.goNormal.gameObject.SetActive(value: false);
		monoData.goDetail.gameObject.SetActive(value: true);
		string value3;
		if (passiveSkillGroup.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
		{
			if (passiveSkillGroup.SkillGroupDetailedDescribe.ContainsKey((int)playerRoleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item((int)playerRoleId), out value3);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0), out value3);
			}
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0), out value3);
		}
		monoData.txtDesDetail.SetText(value3);
	}

	private void DragBegin(BaseEventData arg0)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		if (entity.GetComponent<PlayerBDDataComponent>().BDGrooveList.Contains(currentDragItemId))
		{
			if (fxTrans.activeSelf)
			{
				fxTrans.SetActive(value: false);
			}
			monoData.goNormal.SetActive(value: false);
			monoData.goEmpty.SetActive(value: true);
			Signals.Get<OnBeginDragBDSignal>().Dispatch(currentDragItemId, arg2: true);
		}
		else
		{
			Signals.Get<OnBeginDragBDSignal>().Dispatch(currentDragItemId, arg2: false);
		}
	}

	private void DragEnd(BaseEventData arg0)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		if (entity.GetComponent<PlayerBDDataComponent>().BDGrooveList.Contains(currentDragItemId) && !success)
		{
			if (!monoData.goDetail.activeSelf)
			{
				monoData.goNormal.SetActive(value: true);
			}
			monoData.goEmpty.SetActive(value: false);
		}
		Signals.Get<OnEndDragBDSignal>().Dispatch();
	}

	[Obsolete("BDWarehouseList")]
	private void DragBDActive(GameObject go)
	{
	}

	private void DragBDNoActive(GameObject go)
	{
		if (go.GetComponent<HUDBuildDeckCardItem>().currentDragItemId != currentDragItemId)
		{
			monoData.goActive.SetActive(value: false);
		}
	}

	private void DragBDLogic(GameObject go)
	{
		HUDBuildDeckCardItem component = go.GetComponent<HUDBuildDeckCardItem>();
		if (component.currentDragItemId == currentDragItemId)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent>();
		List<int> list = CollectionPool<List<int>, int>.Get();
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		list.AddRange(component2.BDGrooveList);
		if (list2.Contains(component.currentDragItemId) && (!list2.Contains(currentDragItemId) || currentDragItemId == 0))
		{
			list.set_Item(currentIndex, component.currentDragItemId);
			if (currentDragItemId == 0)
			{
				list2.Remove(component.currentDragItemId);
			}
			else
			{
				int index = list2.IndexOf(component.currentDragItemId);
				list2.set_Item(index, currentDragItemId);
			}
			BuildDeckWindowController.SetDB(list, list2, component.currentDragItemId);
		}
	}
}
