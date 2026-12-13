using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FormationActorEditorHunLianUIController : UIControllerBase
{
	public Action<int, int, int, int> EventOnSlotCharChange;

	public Action EventOnSlotCharChangeClose;

	private StaticActor m_actor;

	private EquipSeparatorType m_equipType;

	private CharacterDetailDataType m_detailType;

	private List<int> m_formulationList;

	private bool m_isEdit;

	private List<GodDemonChangeJoinSlotCharUIController> m_attackCharList = new List<GodDemonChangeJoinSlotCharUIController>(3);

	private List<GodDemonChangeJoinSlotCharUIController> m_defendCharList = new List<GodDemonChangeJoinSlotCharUIController>(3);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainRootUIController;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_attackSlot1;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_attackSlot2;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_attackSlot3;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ChangeSkillBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_attackChgBtn;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_defenseSlot1;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_defenseSlot2;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_defenseSlot3;

	[AutoBind("./EquipRoot/EquipGroup/Container/ChangeSkillBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_defenseChgBtn;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	protected Transform m_prefabParent;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_prefab;

	protected override void OnBindFiledsCompleted()
	{
		m_attackChgBtn.OnClick.AddListener(() =>
		{
			OpenEditTask(_1: true);
		});
		m_defenseChgBtn.OnClick.AddListener(() =>
		{
			OpenEditTask(_1: false);
		});
		m_attackCharList.Add(InstantSlotObj(m_attackSlot1));
		m_attackCharList.Add(InstantSlotObj(m_attackSlot2));
		m_attackCharList.Add(InstantSlotObj(m_attackSlot3));
		m_defendCharList.Add(InstantSlotObj(m_defenseSlot1));
		m_defendCharList.Add(InstantSlotObj(m_defenseSlot2));
		m_defendCharList.Add(InstantSlotObj(m_defenseSlot3));
	}

	public void ShowInfo(StaticActor _1, EquipSeparatorType _1, CharacterDetailDataType _1, bool _1, List<int> _1)
	{
		m_actor = _1;
		m_equipType = _1;
		m_detailType = _1;
		m_formulationList = _1;
		m_isEdit = _1;
		m_attackChgBtn.SetActiveSafely(_1);
		m_defenseChgBtn.SetActiveSafely(_1);
		UpdateSlotInfo();
	}

	private void UpdateSlotInfo()
	{
		StaticActor actor = m_actor;
		List<int> list = actor._0024deC(_1: true);
		List<int> list2 = actor._0024deC(_1: false);
		for (int i = 0; i < m_attackCharList.Count && i < list.Count; i++)
		{
			GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController = m_attackCharList.get_Item(i);
			int num = list.get_Item(i);
			int num2 = actor?._0024AeC(_1: true, num) ?? 0;
			godDemonChangeJoinSlotCharUIController.UpdateView(actor, num, CustomizedCharacterUIUtility.GetStaticActorPreview(m_detailType, num2) as StaticActor);
			godDemonChangeJoinSlotCharUIController.SetCanEdit(m_isEdit);
		}
		for (int j = 0; j < m_defendCharList.Count && j < list2.Count; j++)
		{
			GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController2 = m_defendCharList.get_Item(j);
			int num3 = list2.get_Item(j);
			int num4 = actor?._0024AeC(_1: false, num3) ?? 0;
			godDemonChangeJoinSlotCharUIController2.UpdateView(actor, num3, CustomizedCharacterUIUtility.GetStaticActorPreview(m_detailType, num4) as StaticActor);
			godDemonChangeJoinSlotCharUIController2.SetCanEdit(m_isEdit);
		}
	}

	private void OpenEditTask(bool _1)
	{
		if (m_isEdit && m_actor != null && GodDemonUIUtil.IsGodDemon(m_actor._0024QeC()))
		{
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)m_actor._0024gbC());
			int num = (_1 ? configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds.get_Item(0) : configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds.get_Item(0));
			GodDemonChangeJoinUITask.StartTask(m_actor, null, new GodDemonChangeJoinIntentData(num, m_equipType, m_detailType, OnSlotCharChange, OnSlotCharChangeClose, m_formulationList, 100));
		}
	}

	private void OnSlotCharChange(int _1, int _1, int _1, int _1)
	{
		if (EventOnSlotCharChange != null)
		{
			EventOnSlotCharChange(_1, _1, _1, _1);
		}
	}

	private void OnSlotCharChangeClose()
	{
		if (EventOnSlotCharChangeClose != null)
		{
			EventOnSlotCharChangeClose();
		}
	}

	private GodDemonChangeJoinSlotCharUIController InstantSlotObj(GameObject _1)
	{
		GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController = GameObjectUtility.AddControllerToGameObject<GodDemonChangeJoinSlotCharUIController>(GameObjectUtility.CloneGameObject(m_prefab, _1.transform).gameObject);
		godDemonChangeJoinSlotCharUIController.EventOnSlotClick = ClickSlot;
		return godDemonChangeJoinSlotCharUIController;
	}

	private void ClickSlot(GodDemonChangeJoinSlotCharUIController _1)
	{
		if (m_isEdit)
		{
			int slotId = _1.SlotId;
			GodDemonChangeJoinUITask.StartTask(m_actor, null, new GodDemonChangeJoinIntentData(slotId, m_equipType, m_detailType, OnSlotCharChange, OnSlotCharChangeClose, m_formulationList, 100));
		}
	}
}
