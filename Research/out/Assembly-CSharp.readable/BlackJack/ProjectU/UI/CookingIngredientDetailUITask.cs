using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CookingIngredientDetailUITask(string p1) : UITask(p1)
{
	private static readonly string s_itemId = "ItemId";

	private CookingIngredientDetailUIController m_controller;

	private int m_itemId;

	private readonly LayerDesc[] m_descArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeCookingIngredientDetailUILayer",
			m_layerResPath = ConstDefine.m_homeCookingIngredientDetailPrefab
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeCookingIngredientDetailUILayer",
			m_attachPath = "./",
			m_ctrlName = "CookingIngredientDetailUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CookingIngredientDetailUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_descArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CookingIngredientDetailUITask).Name);
		uIIntentReturnable.SetParam(s_itemId, p2);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) == null)
		{
			Debug.LogError("CookingIngredientDetailUITask :: StartUITask has failed");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		UIIntentReturnable uIIntentReturnable = p1 as UIIntentReturnable;
		m_itemId = uIIntentReturnable.GetStructParam<int>(s_itemId);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentReturnable uIIntentReturnable = p1 as UIIntentReturnable;
		m_itemId = uIIntentReturnable.GetStructParam<int>(s_itemId);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as CookingIngredientDetailUIController;
		m_controller.SetButtonClickListener("m_bgBlackButton", OnCloseButtonClicked);
		m_controller.EventOnGoToButtonClicked += OnGotoButtonClicked;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Show"));
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_itemId);
		m_controller.UpdateView(configDataItemInfo);
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnGotoButtonClicked(GetPathData p1)
	{
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
		}
		Pause();
		ItemApproachExtension.StartUITaskByItemApproachData(p1, uIIntent);
	}
}
