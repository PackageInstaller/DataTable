using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg.common;

namespace CSnap.Client;

public class CardGroupIconItemView : MonoBehaviour, IPoolable
{
	public int id;

	public int idIndex;

	public EBDSlotState State;

	public MonoCardGroupIconItem monoData;

	public DragItemButton dragItemButton;

	private World currentWorld;

	public void Init()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCardGroupIconItem>();
		}
		if (dragItemButton == null)
		{
			dragItemButton = GetComponent<DragItemButton>();
		}
		State = EBDSlotState.Lock;
		currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
	}

	public virtual void ShowItemView(int id, int idIndex)
	{
		Init();
		SetCardGroupIconItemViewState(monoData, isActive: true);
		PassiveSkillGroup passiveSkillGroup = BackpackPanelController._tbPassiveSkillGroup[id];
		monoData.imglight.gameObject.SetActive(value: false);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgcardicon);
		if (!(dragItemButton != null))
		{
			return;
		}
		dragItemButton.canDrag = true;
		Entity entity = PawnUtil.LocalRoleEntity(currentWorld);
		if (entity == null)
		{
			return;
		}
		uint roleid = entity.GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
		dragItemButton.OnDragBegin.RemoveAllListeners();
		dragItemButton.OnDragBegin.AddListener((BaseEventData data) =>
		{
			BackpackPanelController.currentDragItemId = id;
			BackpackPanelController.currentDragItemIdIndex = idIndex;
		});
		dragItemButton.OnDragEnd.RemoveAllListeners();
		dragItemButton.OnDragEnd.AddListener((BaseEventData data) =>
		{
			BackpackPanelController.currentDragItemId = id;
			BackpackPanelController.currentDragItemIdIndex = idIndex;
		});
		dragItemButton.onClick.RemoveAllListeners();
		dragItemButton.onClick.AddListener(() =>
		{
			for (int i = 0; i < BackpackPanelController.cardGroupIconItemViewList.Count; i++)
			{
				BackpackPanelController.cardGroupIconItemViewList.get_Item(i).monoData.imglight.gameObject.SetActive(value: false);
			}
			monoData.imglight.gameObject.SetActive(value: true);
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AttributeDetailsCommonPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("AttributeDetailsCommonPanelController");
			}
			Signals.Get<BDDataInfoSignal>().Dispatch((int)roleid, id);
		});
	}

	private static void SetCardGroupIconItemViewState(MonoCardGroupIconItem monoData, bool isActive)
	{
		monoData.imgbg.gameObject.SetActive(isActive);
		monoData.imgcardicon.gameObject.SetActive(isActive);
		monoData.imgqualitylight.gameObject.SetActive(value: false);
		monoData.maskquality.gameObject.SetActive(value: false);
		monoData.imglockbg.gameObject.SetActive(value: false);
	}

	public void OnSpawn()
	{
		Init();
	}

	public void OnDespawn()
	{
	}
}
