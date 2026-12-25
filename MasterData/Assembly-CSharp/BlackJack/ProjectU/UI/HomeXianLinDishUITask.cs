using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinDishUITask(string p1) : UITask("HomeXianLinDishUITask")
{
	private Action<int> m_onDishChoose;

	private int m_curDishID;

	private HomeXianLinDishUIController m_mainUICtrl;

	private List<HomeXianLinDishUIController.AutoDishInfo> m_autoDishInfoList = new List<HomeXianLinDishUIController.AutoDishInfo>();

	public const string TaskName = "HomeXianLinDishUITask";

	public const string ParamKey4ChooseDishID = "ChooseDishID";

	public const string ParamKey4EventOnDishChoose = "EventOnDishChoose";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeXianLinDishUILayer",
			m_isUILayer = true,
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuaJingXianLing_ABS/HuaJingXianLingDishUIPrefab.prefab"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "HomeXianLinDishUIController",
			m_attachLayerName = "HomeXianLinDishUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeXianLinDishUIController")
		}
	};

	public static HomeXianLinDishUITask StartUITask(int p1, Action<int> p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("HomeXianLinDishUITask");
		uIIntentCustom.SetParam("ChooseDishID", p1);
		uIIntentCustom.SetParam("EventOnDishChoose", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is HomeXianLinDishUITask result))
		{
			Debug.LogError("start HomeXianLinDishUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		UIEventUnRegisterOnTaskStopOrPause();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as HomeXianLinDishUIController;
			UIEventRegisterOnCtrlInitOrTaskResume();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		IEnumerable allConfigDataHomeTravelFoodFixInfoEx = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFoodFixInfoEx();
		List<int> list = GameStaticVar.gamePlayer._0024Nce();
		foreach (ConfigDataHomeTravelFoodFixInfo item2 in allConfigDataHomeTravelFoodFixInfoEx)
		{
			if (item2.IsAutoFood)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.ID);
				string descLoc = item2.DescLoc;
				string dishName = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
				string dishDesc = ConfigDataUtils._0024Shb(descLoc);
				Sprite sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
				bool isUnlocked = list.Contains(item2.ID);
				HomeXianLinDishUIController.AutoDishInfo item = new HomeXianLinDishUIController.AutoDishInfo
				{
					m_dishID = item2.ID,
					m_dishName = dishName,
					m_dishDesc = dishDesc,
					m_isUnlocked = isUnlocked,
					m_sprite = sprite
				};
				m_autoDishInfoList.Add(item);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_curDishID, m_autoDishInfoList);
	}

	private void UIEventRegisterOnCtrlInitOrTaskResume()
	{
		if ((bool)m_mainUICtrl)
		{
			m_mainUICtrl.EventOnBackButtonClick += OnBackButtonClick;
		}
	}

	private void UIEventUnRegisterOnTaskStopOrPause()
	{
		if ((bool)m_mainUICtrl)
		{
			m_mainUICtrl.EventOnBackButtonClick -= OnBackButtonClick;
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curDishID = uIIntentCustom.GetStructParam<int>("ChooseDishID");
			if (ConfigDataLoader.Instance.GetConfigDataHomeTravelFoodFixInfo(m_curDishID) == null)
			{
				Debug.LogWarning("未找到id为: " + m_curDishID + " 的菜品");
			}
			m_onDishChoose = uIIntentCustom.GetClassParam<Action<int>>("EventOnDishChoose");
		}
	}

	private void OnBackButtonClick()
	{
		if (m_onDishChoose != null)
		{
			m_onDishChoose(m_mainUICtrl.GetCurChooseDishID());
		}
		m_onDishChoose = null;
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}
}
