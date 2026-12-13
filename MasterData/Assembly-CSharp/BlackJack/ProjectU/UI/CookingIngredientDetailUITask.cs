using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CookingIngredientDetailUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CookingIngredientDetailUITask).Name);
		uIIntentReturnable.SetParam(s_itemId, _1);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) == null)
		{
			Debug.LogError("CookingIngredientDetailUITask :: StartUITask has failed");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		UIIntentReturnable uIIntentReturnable = _1 as UIIntentReturnable;
		m_itemId = uIIntentReturnable.GetStructParam<int>(s_itemId);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentReturnable uIIntentReturnable = _1 as UIIntentReturnable;
		m_itemId = uIIntentReturnable.GetStructParam<int>(s_itemId);
		return base.OnResume(_1, _1);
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

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnGotoButtonClicked(GetPathData _1)
	{
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
		}
		Pause();
		ItemApproachExtension.StartUITaskByItemApproachData(_1, uIIntent);
	}
}
