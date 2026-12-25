using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CreateLifeUIController : UnchartedDailyUIController
{
	private List<CreateLifePropertyUICtrl> m_propertyUICtrls;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_actorWrap;

	[AutoBind("./Char/Image", AutoBindAttribute.InitState.NotInit, false)]
	private ImageActor m_imageActor;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private CommonResourceGroupUIController m_resourceGroupCtrl;

	[AutoBind("./StageListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./StageListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scroll;

	[AutoBind("./CreateTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_teamBtn;

	[AutoBind("./SoulDropView/Group", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_soulScroll;

	[AutoBind("./SoulDropView/Group/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_soulPool;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainButton;

	[AutoBind("./PropertyGroup/Group/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_propertyItem1;

	[AutoBind("./PropertyGroup/Group/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_propertyItem2;

	[AutoBind("./PropertyGroup/Group/Item3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_propertyItem3;

	[AutoBind("./PropertyGroup/Group/Item4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_propertyItem4;

	public Action<CreateLifeSoulItemUIController> actionOnSoulItemClicked;

	public Action<int> ActionOnPropertyClick;

	protected override GameObjectPool itemPool => m_itemPool;

	protected override ScrollRect scroll => m_scroll;

	protected override Button returnBtn => m_returnBtn;

	protected override Button explainBtn => m_explainBtn;

	protected override Button teamBtn => m_teamBtn;

	protected override Button quickBtn => m_mainButton;

	protected override CommonResourceGroupUIController resourceGroupCtrl => m_resourceGroupCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorWrap.Init(m_imageActor);
		m_soulPool.Init(OnSoulPoolInit);
		m_propertyUICtrls = new List<CreateLifePropertyUICtrl>(4);
		m_propertyUICtrls.Add(m_propertyItem1.AddPrefabController<CreateLifePropertyUICtrl>());
		m_propertyUICtrls.Add(m_propertyItem2.AddPrefabController<CreateLifePropertyUICtrl>());
		m_propertyUICtrls.Add(m_propertyItem3.AddPrefabController<CreateLifePropertyUICtrl>());
		m_propertyUICtrls.Add(m_propertyItem4.AddPrefabController<CreateLifePropertyUICtrl>());
		int num = 0;
		foreach (CreateLifePropertyUICtrl propertyUICtrl in m_propertyUICtrls)
		{
			propertyUICtrl.Init(num++);
			propertyUICtrl.ActionOnClick = OnPropertyUIClick;
		}
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateView(int p1, CreateLifeGroupInfo p2)
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_CreateLife);
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		m_actorWrap.SetActor(p2.config.SpineCharId, EFlatActorRootType.CreateLife);
		RefreshItemList(p2, p2: true);
		RefreshResourceGroup();
		RefreshSoulList(p2);
		RefreshPropertyCtrl(p1);
	}

	private void RefreshPropertyCtrl(int p1)
	{
		foreach (CreateLifePropertyUICtrl propertyUICtrl in m_propertyUICtrls)
		{
			propertyUICtrl.UpdateView(p1);
		}
	}

	private void OnSoulPoolInit(GameObjectPool.PoolObjHolder p1)
	{
		CreateLifeSoulItemUIController createLifeSoulItemUIController = GameObjectUtility.AddControllerToGameObject<CreateLifeSoulItemUIController>(p1.obj);
		createLifeSoulItemUIController.actionOnClicked = OnSoulItemClicked;
		p1.AddComponent(createLifeSoulItemUIController);
	}

	private void OnSoulItemClicked(CreateLifeSoulItemUIController p1)
	{
		if (actionOnSoulItemClicked != null)
		{
			actionOnSoulItemClicked(p1);
		}
	}

	private void RefreshSoulList(CreateLifeGroupInfo p1)
	{
		m_soulPool.ReleaseAll();
		foreach (int item in p1.config.SoulGroup)
		{
			int soulSuitId = GetSoulSuitId(item);
			if (soulSuitId >= 0)
			{
				m_soulPool.FetchComponent<CreateLifeSoulItemUIController>().UpdateView(soulSuitId);
			}
		}
		m_soulScroll.horizontalNormalizedPosition = 0f;
	}

	private int GetSoulSuitId(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item.Value.Group == p1)
			{
				return item.Value.ID;
			}
		}
		return -1;
	}

	private void OnPropertyUIClick(int p1)
	{
		if (ActionOnPropertyClick != null)
		{
			ActionOnPropertyClick(p1);
		}
	}

	protected override UnchartedDailyTrainItemUIController AddItemComponent(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<CreateLifeTrainItemUIController>(p1);
	}
}
