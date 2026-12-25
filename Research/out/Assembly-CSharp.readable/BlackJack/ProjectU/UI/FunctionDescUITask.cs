using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.Events;

namespace BlackJack.ProjectU.UI;

public class FunctionDescUITask(string p1) : UITask(typeof(FunctionDescUITask).Name)
{
	private enum ShowEnum
	{
		Function,
		OperationActivity,
		CardDesc
	}

	private FunctionDescUIController m_controller;

	private const string m_functionType = "functionType";

	private const string m_operationDescInfo = "operationDescInfo";

	private const string m_cardDesc = "cardDesc";

	private const string m_cardDescClickEvent = "cardDescClickEvent";

	private const string m_showType = "showType";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FunctionDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/DescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FunctionDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FunctionDescUIController"),
			m_ctrlName = "FunctionDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FunctionDescUITask StartTask(GameFunctionType p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FunctionDescUITask).Name);
		uIIntentCustom.SetParam("functionType", p1);
		uIIntentCustom.SetParam("showType", ShowEnum.Function);
		return UIManager.Instance.StartUITask(uIIntentCustom) as FunctionDescUITask;
	}

	public static FunctionDescUITask StartTask(ConfigDataOperationalActivityDescription p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FunctionDescUITask).Name);
		uIIntentCustom.SetParam("operationDescInfo", p1);
		uIIntentCustom.SetParam("showType", ShowEnum.OperationActivity);
		return UIManager.Instance.StartUITask(uIIntentCustom) as FunctionDescUITask;
	}

	public static FunctionDescUITask StartTask(ConfigDataCardContentDescription p1, UnityAction<string, string> p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FunctionDescUITask).Name);
		uIIntentCustom.SetParam("cardDesc", p1);
		uIIntentCustom.SetParam("cardDescClickEvent", p2);
		uIIntentCustom.SetParam("showType", ShowEnum.CardDesc);
		return UIManager.Instance.StartUITask(uIIntentCustom) as FunctionDescUITask;
	}

	public static ConfigDataExplainDescription GetFunctionExplainConfig(GameFunctionType p1)
	{
		foreach (KeyValuePair<int, ConfigDataExplainDescription> item in ConfigDataLoader.Instance.GetAllConfigDataExplainDescription())
		{
			if (item.Value.GameFunctionType == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		Singleton<EventManager>.Instance._0024wob(EventID.GuideGraphicShowEnd, OnGraphicShowEnd);
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideGraphicShowEnd, OnGraphicShowEnd);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		Singleton<EventManager>.Instance._0024wob(EventID.GuideGraphicShowEnd, OnGraphicShowEnd);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideGraphicShowEnd, OnGraphicShowEnd);
		base.OnStop();
		if (m_controller != null)
		{
			m_controller.SetButtonClickListener("m_blackBGButton", null);
			m_controller.SetButtonClickListener("m_graphicButton", null);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as FunctionDescUIController;
		if (m_controller != null)
		{
			m_controller.SetButtonClickListener("m_blackBGButton", (UIControllerBase p1) =>
			{
				CloseTask();
			});
			m_controller.SetButtonClickListener("m_graphicButton", OnGuideGraphicButtonClick);
		}
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		switch (uIIntentCustom.GetStructParam<ShowEnum>("showType"))
		{
		case ShowEnum.Function:
		{
			GameFunctionType structParam = uIIntentCustom.GetStructParam<GameFunctionType>("functionType");
			m_controller.UpdatView(structParam);
			break;
		}
		case ShowEnum.OperationActivity:
		{
			ConfigDataOperationalActivityDescription classParam3 = uIIntentCustom.GetClassParam<ConfigDataOperationalActivityDescription>("operationDescInfo");
			m_controller.UpdatView(classParam3);
			break;
		}
		case ShowEnum.CardDesc:
		{
			ConfigDataCardContentDescription classParam = uIIntentCustom.GetClassParam<ConfigDataCardContentDescription>("cardDesc");
			UnityAction<string, string> classParam2 = uIIntentCustom.GetClassParam<UnityAction<string, string>>("cardDescClickEvent");
			m_controller.UpdateView(classParam, classParam2);
			break;
		}
		}
	}

	private void OnGuideGraphicButtonClick(UIControllerBase p1)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		ShowEnum structParam = uIIntentCustom.GetStructParam<ShowEnum>("showType");
		List<int> list = new List<int>();
		switch (structParam)
		{
		case ShowEnum.Function:
		{
			ConfigDataExplainDescription functionExplainConfig = GetFunctionExplainConfig(uIIntentCustom.GetStructParam<GameFunctionType>("functionType"));
			list.AddRange(functionExplainConfig.GuideGraphicIdList);
			break;
		}
		case ShowEnum.OperationActivity:
		{
			ConfigDataOperationalActivityDescription classParam = uIIntentCustom.GetClassParam<ConfigDataOperationalActivityDescription>("operationDescInfo");
			list.AddRange(classParam.GuideGraphicIdList);
			break;
		}
		}
		if (list.Count != 0)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.GuideGraphicShow, list);
			PlayUIProcess(m_controller.CreateUIProcess());
		}
	}

	private void CloseTask()
	{
		PlayUIProcess(m_controller.CreateUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}

	private void OnGraphicShowEnd()
	{
		StartUpdatePipeLine();
	}
}
