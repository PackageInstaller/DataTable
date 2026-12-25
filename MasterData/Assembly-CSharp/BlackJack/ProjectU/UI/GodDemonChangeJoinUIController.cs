using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GodDemonChangeJoinUIController : UIControllerBase
{
	public Action<int, int> EventOnChangeCharJoin;

	private CharacterDialogUIController m_dialogUICtrl;

	private int m_lastSelectCharId;

	private List<GodDemonChangeJoinSlotCharUIController> m_attackCharList = new List<GodDemonChangeJoinSlotCharUIController>(3);

	private List<GodDemonChangeJoinSlotCharUIController> m_defendCharList = new List<GodDemonChangeJoinSlotCharUIController>(3);

	private List<Text> m_attackRatioList = new List<Text>(6);

	private List<Text> m_defenseRatioList = new List<Text>(6);

	private List<int> m_attackRatioValues = new List<int>(6);

	private List<int> m_defenseRatioValues = new List<int>(6);

	private List<ActorSign> m_ratioList = new List<ActorSign>(6);

	private List<CommonUIStateController> m_filterStateCtrlList = new List<CommonUIStateController>(7);

	private List<int> m_charIdList = new List<int>();

	private List<int> m_formationList;

	private StaticActor m_actor;

	private CharacterDetailDataType m_charType;

	private ActorSign m_filterSign;

	private int m_editSlotId;

	private bool m_isEditAttack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Detail/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Detail/Dialog", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_dialog;

	[AutoBind("./Detail/RightPanel/HunLianGroup/EquipRoot/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Detail/RightPanel/HunLianGroup/EquipRoot/WeaponGroup/StoneContainer", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_attackParent;

	[AutoBind("./Detail/RightPanel/HunLianGroup/EquipRoot/EquipGroup/StoneContainer", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_defenseParent;

	[AutoBind("./Detail/RightPanel/ArmyGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_ratioParent;

	[AutoBind("./Detail/RightPanel/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroListStateCtrl;

	[AutoBind("./Detail/RightPanel/HeroGroup/ArmyGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterBtnParent;

	[AutoBind("./Detail/RightPanel/HeroGroup/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_charPool;

	[AutoBind("./Detail/RightPanel/HeroGroup/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_charScroll;

	[AutoBind("./Detail/RightPanel/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabParent;

	[AutoBind("./Detail/RightPanel/Prefab/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabSlot;

	[AutoBind("./Detail/RightPanel/Prefab/HeroItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabChar;

	private GodDemonChangeJoinCharController LastSelectCharCtrl
	{
		get
		{
			for (int i = 0; i < m_charScroll.content.transform.childCount; i++)
			{
				GodDemonChangeJoinCharController component = m_charScroll.content.transform.GetChild(i).GetComponent<GodDemonChangeJoinCharController>();
				if (null != component && component.Actor._0024IJC() == m_lastSelectCharId)
				{
					return component;
				}
			}
			return null;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		m_heroWrap.Init(null);
		m_heroWrap.actionOnClick = OnSpineClick;
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialog);
		for (int i = 0; i < m_attackParent.childCount; i++)
		{
			GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController = InstantSlotObj(m_attackParent.GetChild(i));
			m_attackCharList.Add(godDemonChangeJoinSlotCharUIController);
			godDemonChangeJoinSlotCharUIController.EventOnSlotClick = ClickSlot;
		}
		for (int j = 0; j < m_defenseParent.childCount; j++)
		{
			GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController2 = InstantSlotObj(m_defenseParent.GetChild(j));
			m_defendCharList.Add(godDemonChangeJoinSlotCharUIController2);
			godDemonChangeJoinSlotCharUIController2.EventOnSlotClick = ClickSlot;
		}
		for (int k = 0; k < m_ratioParent.childCount; k++)
		{
			Transform child = m_ratioParent.GetChild(k);
			Text component = child.Find("ValueText1").GetComponent<Text>();
			Text component2 = child.Find("ValueText2").GetComponent<Text>();
			component.text = string.Empty;
			component2.text = string.Empty;
			m_attackRatioList.Add(component);
			m_defenseRatioList.Add(component2);
			m_attackRatioValues.Add(int.MaxValue);
			m_defenseRatioValues.Add(int.MaxValue);
		}
		m_ratioList.Add(ActorSign.ActorSign_Fire);
		m_ratioList.Add(ActorSign.ActorSign_Ice);
		m_ratioList.Add(ActorSign.ActorSign_Electricity);
		m_ratioList.Add(ActorSign.ActorSign_Light);
		m_ratioList.Add(ActorSign.ActorSign_Dusk);
		m_ratioList.Add(ActorSign.ActorSign_Shadow);
		for (int l = 0; l < m_filterBtnParent.childCount; l++)
		{
			int idx = l;
			Transform child2 = m_filterBtnParent.GetChild(l);
			m_filterStateCtrlList.Add(child2.GetComponent<CommonUIStateController>());
			child2.GetComponent<Button>().onClick.AddListener(() =>
			{
				OnFilterBtnClick(idx);
			});
		}
		m_charPool.CreatePools();
		m_charPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
	}

	private GodDemonChangeJoinSlotCharUIController InstantSlotObj(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<GodDemonChangeJoinSlotCharUIController>(GameObjectUtility.CloneGameObject(m_prefabSlot, p1).gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close"));
	}

	public void PlaySlotAni(int p1)
	{
		if (m_actor == null || p1 <= 0)
		{
			return;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = ActorSignCareerCtrl.Get(m_propertyDummy);
		int slotCharSlotId = GodDemonUIUtil.GetSlotCharSlotId(m_actor, p1);
		if (slotCharSlotId > 0)
		{
			if (GodDemonUIUtil.IsAttackSlot(m_actor._0024XgC(), slotCharSlotId))
			{
				actorSignCareerCtrl.m_shenmoUpAniState.SetToUIStateExtra("Show");
			}
			else
			{
				actorSignCareerCtrl.m_shenmoDownAniState.SetToUIStateExtra("Show");
			}
		}
	}

	public void UpdateView(StaticActor p1, int p2, CharacterDetailDataType p3, bool p4, List<int> p5)
	{
		if (p1 != null)
		{
			m_actor = p1;
			m_charType = p3;
			bool p6 = SetEditorSlot(p2) | p4;
			if (p4)
			{
				m_lastSelectCharId = 0;
				m_formationList = p5;
				UpdateSpine(p1);
				UpdateDialog(p1._0024Qmd());
			}
			ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
			UpdateRatioTexts();
			UpdateSlotInfo();
			UpdateRightPanelDown(p6);
		}
	}

	private void UpdateRightPanelDown(bool p1)
	{
		UpdateCharList(p1);
		UpdateFilterBtnState();
	}

	private void UpdateSpine(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024JJC();
			m_heroWrap.SetActor(p2, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
			m_heroWrap.SetNormalColor();
			m_heroWrap.Stop(0f);
			m_heroWrap.SetParticleActive(p1: true);
		}
	}

	private void UpdateDialog(ConfigDataCharacterInfo p1)
	{
		if (p1 != null)
		{
			m_dialogUICtrl.StopPerformace();
			m_dialogUICtrl.InitDialog(p1.CharacterShowId, CharacterDialogUIController.DialogShowState.OverView, m_heroWrap);
		}
	}

	private void UpdateRatioTexts()
	{
		StaticActor actor = m_actor;
		for (int i = 0; i < m_ratioList.Count; i++)
		{
			Text text = m_attackRatioList.get_Item(i);
			Text text2 = m_defenseRatioList.get_Item(i);
			ActorSign actorSign = m_ratioList.get_Item(i);
			ActorSign attackSlotAddSignRestraint = GodDemonUIUtil.GetAttackSlotAddSignRestraint(actor);
			int attackValue = GodDemonUIUtil.GetAttackValue(actor, actorSign, m_formationList);
			if (m_attackRatioValues.get_Item(i) != attackValue)
			{
				m_attackRatioValues.set_Item(i, attackValue);
				string p;
				if (attackSlotAddSignRestraint == actorSign)
				{
					p = "#83FF58FF";
				}
				else
				{
					p = ((attackValue < 0) ? "#E06042FF" : "#FFFFFFFF");
				}
				text.text = UIUtility.AddColorTag(GodDemonUIUtil.GetPercentValue(attackValue), p);
			}
			ActorSign defenseSlotAddSignRestriant = GodDemonUIUtil.GetDefenseSlotAddSignRestriant(actor);
			int attackValue2 = GodDemonUIUtil.GetAttackValue(actorSign, actor, m_formationList);
			if (m_defenseRatioValues.get_Item(i) != attackValue2)
			{
				m_defenseRatioValues.set_Item(i, attackValue2);
				string p2;
				if (defenseSlotAddSignRestriant == actorSign)
				{
					p2 = "#83FF58FF";
				}
				else
				{
					p2 = ((attackValue2 < 0) ? "#E06042FF" : "#FFFFFFFF");
				}
				text2.text = UIUtility.AddColorTag(GodDemonUIUtil.GetPercentValue(attackValue2), p2);
			}
		}
	}

	private void UpdateSlotInfo()
	{
		StaticActor actor = m_actor;
		List<int> list = actor._0024UjC(p1: true);
		List<int> list2 = actor._0024UjC(p1: false);
		for (int i = 0; i < m_attackCharList.Count && i < list.Count; i++)
		{
			GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController = m_attackCharList.get_Item(i);
			int p = list.get_Item(i);
			godDemonChangeJoinSlotCharUIController.UpdateView(actor, p, CustomizedCharacterUIUtility.GetStaticActorPreview(p2: actor?._0024sjC(p1: true, p) ?? 0, p1: m_charType) as StaticActor);
			godDemonChangeJoinSlotCharUIController.Select(m_isEditAttack);
		}
		for (int j = 0; j < m_defendCharList.Count && j < list2.Count; j++)
		{
			GodDemonChangeJoinSlotCharUIController godDemonChangeJoinSlotCharUIController2 = m_defendCharList.get_Item(j);
			int p2 = list2.get_Item(j);
			godDemonChangeJoinSlotCharUIController2.UpdateView(actor, p2, CustomizedCharacterUIUtility.GetStaticActorPreview(p2: actor?._0024sjC(p1: false, p2) ?? 0, p1: m_charType) as StaticActor);
			godDemonChangeJoinSlotCharUIController2.Select(!m_isEditAttack);
		}
	}

	private void UpdateFilterBtnState()
	{
		for (int i = 0; i < m_filterStateCtrlList.Count; i++)
		{
			ActorSign filterBtnSignByIndex = GetFilterBtnSignByIndex(i);
			bool flag = GodDemonUIUtil.IsValidSlotSign(m_actor, filterBtnSignByIndex, m_isEditAttack);
			flag |= i == 0;
			bool flag2 = filterBtnSignByIndex == m_filterSign;
			CommonUIStateController commonUIStateController = m_filterStateCtrlList.get_Item(i);
			string p;
			if (flag2)
			{
				p = "Normal";
			}
			else
			{
				p = (flag ? "Gray" : "Lock");
			}
			commonUIStateController.SetToUIStateExtra(p);
		}
	}

	private void UpdateCharList(bool p1)
	{
		UpdateCharIdList();
		m_heroListStateCtrl.SetToUIStateExtra((m_charIdList.Count > 0) ? "Normal" : "None");
		if (m_charIdList.Count > 0)
		{
			p1 |= m_charScroll.StartItemIndex > m_charIdList.Count - 1;
			int p2 = ((!p1) ? m_charScroll.StartItemIndex : 0);
			float verticalNormalizedPosition = m_charScroll.verticalNormalizedPosition;
			m_charScroll.totalCount = m_charIdList.Count;
			m_charScroll.RefillCells(p2, p1);
			if (!p1)
			{
				m_charScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
	}

	private void UpdateCharIdList()
	{
		m_charIdList.Clear();
		foreach (IStaticActor item in CustomizedCharacterUIUtility.GetStaticActorsPreview(m_charType))
		{
			StaticActor staticActor = item as StaticActor;
			if ((m_filterSign == ActorSign.ActorSign_Unknow || m_filterSign == staticActor._0024XgC()) && GodDemonUIUtil.IsValidSlotSign(m_actor, staticActor._0024XgC(), m_isEditAttack) && IsSlotValid(staticActor))
			{
				m_charIdList.Add(staticActor._0024IJC());
			}
		}
		Comparison<int> comparison = (int p1, int p2) =>
		{
			StaticActor staticActor2 = CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, p1) as StaticActor;
			StaticActor staticActor3 = CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, p2) as StaticActor;
			int rarityId = CharacterUtil.GetRarityId(staticActor2);
			int rarityId2 = CharacterUtil.GetRarityId(staticActor3);
			if (staticActor2._0024xgC() != staticActor3._0024xgC())
			{
				return staticActor3._0024xgC() - staticActor2._0024xgC();
			}
			if (staticActor2._0024WgC() != staticActor3._0024WgC())
			{
				return staticActor3._0024WgC() - staticActor2._0024WgC();
			}
			return (rarityId != rarityId2) ? (rarityId2 - rarityId) : (p1 - p2);
		};
		m_charIdList.Sort(comparison);
	}

	private bool IsSlotValid(StaticActor p1)
	{
		foreach (KeyValuePair<int, ConfigDataGodDemonLinkSlotRatioInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGodDemonLinkSlotRatioInfo())
		{
			if (item.Value.Rarity == p1._0024aGC() && item.Value.Star <= p1._0024xgC())
			{
				return true;
			}
		}
		return false;
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GodDemonChangeJoinCharController godDemonChangeJoinCharController = GameObjectUtility.AddControllerToGameObject<GodDemonChangeJoinCharController>(p2);
		godDemonChangeJoinCharController.Init(godDemonChangeJoinCharController);
		godDemonChangeJoinCharController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(godDemonChangeJoinCharController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnCharUIItemNeedFill));
		godDemonChangeJoinCharController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(godDemonChangeJoinCharController.EventOnUIItemClick, new Action<UIControllerBase>(OnCharUIItemClick));
	}

	private void OnCharUIItemClick(UIControllerBase p1)
	{
		GodDemonChangeJoinCharController godDemonChangeJoinCharController = p1 as GodDemonChangeJoinCharController;
		GodDemonChangeJoinCharController lastSelectCharCtrl = LastSelectCharCtrl;
		if (lastSelectCharCtrl != godDemonChangeJoinCharController && lastSelectCharCtrl != null)
		{
			lastSelectCharCtrl.Select(p1: false);
		}
		godDemonChangeJoinCharController.Select(p1: true);
		m_lastSelectCharId = godDemonChangeJoinCharController.Actor._0024IJC();
		ChangeCharJoint(godDemonChangeJoinCharController.Actor._0024IJC());
	}

	private void OnCharUIItemNeedFill(UIControllerBase p1)
	{
		GodDemonChangeJoinCharController godDemonChangeJoinCharController = p1 as GodDemonChangeJoinCharController;
		if (godDemonChangeJoinCharController.ItemIndex < m_charIdList.Count)
		{
			int p2 = m_charIdList.get_Item(godDemonChangeJoinCharController.ItemIndex);
			godDemonChangeJoinCharController.UpdateView(CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, p2) as StaticActor, m_charType);
			godDemonChangeJoinCharController.Select(godDemonChangeJoinCharController.Actor._0024IJC() == m_lastSelectCharId);
		}
	}

	private void OnSpineClick(FlatActorWrap p1)
	{
		m_dialogUICtrl.PlayOneRandomPerformance();
	}

	private void ClickSlot(GodDemonChangeJoinSlotCharUIController p1)
	{
		bool isEditAttack = m_isEditAttack;
		bool p2 = SetEditorSlot(p1.SlotId);
		for (int i = 0; i < m_attackCharList.Count; i++)
		{
			m_attackCharList.get_Item(i).Select(m_isEditAttack);
		}
		for (int j = 0; j < m_defendCharList.Count; j++)
		{
			m_defendCharList.get_Item(j).Select(!m_isEditAttack);
		}
		bool flag = isEditAttack != m_isEditAttack;
		int num = m_actor._0024sjC(GodDemonUIUtil.IsAttackSlot(m_actor._0024XgC(), m_editSlotId), m_editSlotId);
		if (!flag && num > 0)
		{
			ChangeCharJoint(0);
		}
		else
		{
			UpdateRightPanelDown(p2);
		}
	}

	private void OnFilterBtnClick(int p1)
	{
		ActorSign filterBtnSignByIndex = GetFilterBtnSignByIndex(p1);
		if (GodDemonUIUtil.IsValidSlotSign(m_actor, filterBtnSignByIndex, m_isEditAttack))
		{
			m_filterSign = filterBtnSignByIndex;
			UpdateRightPanelDown(p1: false);
		}
	}

	private ActorSign GetFilterBtnSignByIndex(int p1)
	{
		if (p1 != 0)
		{
			return m_ratioList.get_Item(p1 - 1);
		}
		return ActorSign.ActorSign_Unknow;
	}

	private void ChangeCharJoint(int p1)
	{
		if (EventOnChangeCharJoin != null)
		{
			EventOnChangeCharJoin(m_editSlotId, p1);
		}
	}

	private bool SetEditorSlot(int p1)
	{
		m_editSlotId = p1;
		m_isEditAttack = GodDemonUIUtil.IsAttackSlot(m_actor._0024XgC(), m_editSlotId);
		ActorSign filterSign = m_filterSign;
		m_filterSign = (m_isEditAttack ? GodDemonUIUtil.GetAttackSlotAddSign(m_actor) : GodDemonUIUtil.GetDefenseSlotAddSign(m_actor));
		return filterSign != m_filterSign;
	}
}
