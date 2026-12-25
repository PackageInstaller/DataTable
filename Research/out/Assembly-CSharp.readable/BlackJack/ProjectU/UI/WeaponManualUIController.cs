using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponManualUIController : UIControllerBase
{
	private List<WeaponManualItemUIController> m_itemListCtrl = new List<WeaponManualItemUIController>();

	private List<WeaponManualItemDetailsCtrl> m_itemDetailListCtrl = new List<WeaponManualItemDetailsCtrl>();

	private WeaponInfo m_weaponInfo;

	public WeaponManualItemUIController m_curOpenManualItemCtrl;

	private ComposeLianHuaSuccessUIController m_lianhuaSuccessCtrl;

	private ComposeLianHuaWeaponSuccessUIController m_lianhuaWeaponSuccessCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./LianHuaSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeSuccessStateCtrl;

	[AutoBind("./SoulIntensifyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeWeaponSuccessStateCtrl;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/GodWeaponItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_godWeaponItem;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponItem4Obj;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponItem3Obj;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponItem2Obj;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponItem1Obj;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItemDetails5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailObj5;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItemDetails4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailObj4;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItemDetails3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailObj3;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItemDetails2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailObj2;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content/WeaponItemDetails1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailObj1;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./Detail/DetailGroup/WeaponListScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_panelScrollRect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public event Action<WeaponInfo, BagItem> EventOnRefine;

	public event Action<ItemType, int, int> EventItemApproach;

	public event Action<WeaponInfo> EventOnArtifactShow;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		if (p1)
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Characteri_Weapons_Book_Show");
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(WeaponInfo p1)
	{
		m_weaponInfo = p1;
		_ = m_weaponInfo.Grade;
		List<ConfigDataWeaponGradeInfo> gradeInfos = m_weaponInfo.Config.GradeInfos;
		int p2 = 0;
		for (int i = 0; i < m_itemListCtrl.Count; i++)
		{
			if (i < gradeInfos.Count)
			{
				m_itemListCtrl.get_Item(i).ShowView(gradeInfos.get_Item(i), i, p1, p2);
				p2 = m_weaponInfo.Config.GradeInfos.get_Item(i).NeedRecipeId;
			}
			else
			{
				m_itemListCtrl.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		for (int j = 0; j < m_itemDetailListCtrl.Count; j++)
		{
			m_itemDetailListCtrl.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	public void UpdateDetailMat()
	{
		for (int i = 0; i < m_itemDetailListCtrl.Count; i++)
		{
			if (m_itemDetailListCtrl.get_Item(i).gameObject.activeSelf)
			{
				List<ConfigDataWeaponGradeInfo> gradeInfos = m_weaponInfo.Config.GradeInfos;
				int p = ((i >= 1) ? m_weaponInfo.Config.GradeInfos.get_Item(i - 1).NeedRecipeId : 0);
				m_itemDetailListCtrl.get_Item(i).ShowView(gradeInfos.get_Item(i), i, m_weaponInfo, p);
			}
		}
	}

	public void RefreshPanel(int p1)
	{
		List<ConfigDataWeaponGradeInfo> gradeInfos = m_weaponInfo.Config.GradeInfos;
		int p2 = 0;
		for (int i = 0; i < m_itemListCtrl.Count; i++)
		{
			if (i < gradeInfos.Count)
			{
				m_itemListCtrl.get_Item(i).ShowView(gradeInfos.get_Item(i), i, m_weaponInfo, p2);
				p2 = m_weaponInfo.Config.GradeInfos.get_Item(i).NeedRecipeId;
			}
			else
			{
				m_itemListCtrl.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		p2 = 0;
		for (int j = 0; j < m_itemDetailListCtrl.Count; j++)
		{
			if (m_itemDetailListCtrl.get_Item(j).gameObject.activeSelf)
			{
				m_itemDetailListCtrl.get_Item(j).ShowView(gradeInfos.get_Item(j), j, m_weaponInfo, p2);
				p2 = m_weaponInfo.Config.GradeInfos.get_Item(j).NeedRecipeId;
			}
		}
	}

	public void ShowWeaponSuccess(int p1)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		if (staticActor != null)
		{
			m_lianhuaSuccessCtrl.ShowWeaponSuccess(staticActor, () =>
			{
				m_lianhuaWeaponSuccessCtrl.ShowWeaponSuccess(staticActor);
			});
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[4] { m_weaponItem1Obj, m_weaponItem2Obj, m_weaponItem3Obj, m_weaponItem4Obj };
		for (int i = 0; i < array.Length; i++)
		{
			WeaponManualItemUIController weaponManualItemUIController = GameObjectUtility.AddControllerToGameObject<WeaponManualItemUIController>(array[i]);
			weaponManualItemUIController.EventOnDetail += ItemEventOnDetal;
			m_itemListCtrl.Add(weaponManualItemUIController);
		}
		WeaponManualArtifactItemUIController weaponManualArtifactItemUIController = GameObjectUtility.AddControllerToGameObject<WeaponManualArtifactItemUIController>(m_godWeaponItem);
		weaponManualArtifactItemUIController.EventOnDetail += ItemEventOnDetal;
		m_itemListCtrl.Add(weaponManualArtifactItemUIController);
		array = new GameObject[5] { m_detailObj1, m_detailObj2, m_detailObj3, m_detailObj4, m_detailObj5 };
		for (int i = 0; i < array.Length; i++)
		{
			WeaponManualItemDetailsCtrl weaponManualItemDetailsCtrl = GameObjectUtility.AddControllerToGameObject<WeaponManualItemDetailsCtrl>(array[i]);
			m_itemDetailListCtrl.Add(weaponManualItemDetailsCtrl);
			weaponManualItemDetailsCtrl.EventOnRefine += OnEventOnRefine;
			weaponManualItemDetailsCtrl.EventOnClose += OnManualItemDetailsClose;
			weaponManualItemDetailsCtrl.EventItemApproach += OnItemApproach;
			weaponManualItemDetailsCtrl.EventOnArtifactShow += OnEventOnArtifactShow;
		}
		m_lianhuaSuccessCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaSuccessUIController>(m_composeSuccessStateCtrl.gameObject);
		m_lianhuaWeaponSuccessCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaWeaponSuccessUIController>(m_composeWeaponSuccessStateCtrl.gameObject);
	}

	private void ItemEventOnDetal(ConfigDataWeaponGradeInfo p1, int p2, int p3)
	{
		WeaponManualItemUIController weaponManualItemUIController = m_itemListCtrl.get_Item(p2);
		if (weaponManualItemUIController.IsOpen)
		{
			weaponManualItemUIController.ShowDirection(!weaponManualItemUIController.IsOpen);
			m_itemDetailListCtrl.get_Item(p2).SetActiveSafely(p2: false);
			m_curOpenManualItemCtrl = null;
			return;
		}
		for (int i = 0; i < m_itemListCtrl.Count; i++)
		{
			WeaponManualItemUIController weaponManualItemUIController2 = m_itemListCtrl.get_Item(i);
			if (i != p2)
			{
				weaponManualItemUIController2.ShowDirection(p1: false);
				m_itemDetailListCtrl.get_Item(i).SetActiveSafely(p2: false);
				continue;
			}
			weaponManualItemUIController2.ShowDirection(p1: true);
			m_curOpenManualItemCtrl = weaponManualItemUIController2;
			m_itemDetailListCtrl.get_Item(i).ShowView(p1, p2, m_weaponInfo, p3);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_panelScrollRect.content);
			SetIndexOffSet(p2);
		}
	}

	public void SetIndexOffSet(int p1)
	{
		Vector2 endValue = Vector2.one;
		switch (p1)
		{
		case 0:
			endValue = new Vector2(0f, 1f);
			break;
		case 1:
			endValue = new Vector2(0.5f, 1f);
			break;
		}
		DOTween.To(() => m_panelScrollRect.normalizedPosition, (Vector2 normalizedPosition) =>
		{
			m_panelScrollRect.normalizedPosition = normalizedPosition;
		}, endValue, 0.4f).OnComplete(() =>
		{
		});
	}

	public void HideDetailList()
	{
		foreach (WeaponManualItemDetailsCtrl item in m_itemDetailListCtrl)
		{
			item.SetActiveSafely(p2: false);
		}
	}

	private void OnEventOnRefine(WeaponInfo p1, BagItem p2)
	{
		if (EventOnRefine != null)
		{
			EventOnRefine(p1, p2);
		}
	}

	private void OnManualItemDetailsClose(WeaponManualItemDetailsCtrl p1)
	{
		p1.SetActiveSafely(p2: false);
		int showGrade = p1.ShowGrade;
		m_itemListCtrl.get_Item(showGrade).ShowDirection(p1: false);
	}

	private void OnItemApproach(ItemType p1, int p2, int p3)
	{
		if (EventItemApproach != null)
		{
			EventItemApproach(p1, p2, p3);
		}
	}

	private void OnEventOnArtifactShow(WeaponInfo p1)
	{
		if (EventOnArtifactShow != null)
		{
			EventOnArtifactShow(p1);
		}
	}
}
