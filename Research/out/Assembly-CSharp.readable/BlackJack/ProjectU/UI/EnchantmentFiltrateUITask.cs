using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentFiltrateUITask(string p1) : UITask(typeof(EnchantmentFiltrateUITask).Name)
{
	private EnchantmentFiltrateUIController m_mainCtrl;

	private EnchantmentFiltrateInfo m_outFiltrateInfo;

	private EnchantmentFiltrateInfo m_filtrateInfo = new EnchantmentFiltrateInfo();

	private List<Type> m_filtrateTypeList;

	private static string ParamKey_EnchantmentFiltrateInfo = "EnchantmentFiltrateInfo";

	private static string ParamKey_FiltrateTypeList = "FiltrateTypeList";

	private static string ParamKey_ActionOnConfirmReturn = "ActionOnReturn";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EnchantmentFiltrateUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinYanPuPrefab_ABS/FilterPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EnchantmentFiltrateUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EnchantmentFiltrateUIController"),
			m_ctrlName = "EnchantmentFiltrateUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnConfirmReturn;

	public static EnchantmentFiltrateUITask StartUITask(UIIntent p1, EnchantmentFiltrateInfo p2, List<Type> p3, Action p4)
	{
		if (p2 == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(EnchantmentFiltrateUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EnchantmentFiltrateInfo, p2);
		uIIntentReturnable.SetParam(ParamKey_FiltrateTypeList, p3);
		uIIntentReturnable.SetParam(ParamKey_ActionOnConfirmReturn, p4);
		EnchantmentFiltrateUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as EnchantmentFiltrateUITask;
		if (obj == null)
		{
			Debug.LogError("start EnchantmentFiltrateUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_clearButton", null);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.EventOnEnumButtonClick -= OnFiltrateTypeEnumButtonClick;
			m_mainCtrl.EventOnTypeClearButtonClick -= OnFiltrateTypeClearButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as EnchantmentFiltrateUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_clearButton", OnClearButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.EventOnEnumButtonClick += OnFiltrateTypeEnumButtonClick;
			m_mainCtrl.EventOnTypeClearButtonClick += OnFiltrateTypeClearButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_filtrateInfo, m_filtrateTypeList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFiltrateTypeEnumButtonClick(Type p1, int p2)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnFiltrateTypeEnumButtonClick");
		if (m_filtrateInfo.IsFiltrateTypeSingleChoose(p1))
		{
			if (!m_filtrateInfo.ContainsValue(p1, p2))
			{
				m_filtrateInfo.RemoveValue(p1);
				m_filtrateInfo.AddValue(p1, p2);
			}
		}
		else if (m_filtrateInfo.ContainsValue(p1, p2))
		{
			m_filtrateInfo.RemoveValue(p1, p2);
		}
		else
		{
			m_filtrateInfo.AddValue(p1, p2);
		}
		StartUpdatePipeLine();
	}

	private void OnFiltrateTypeClearButtonClick(Type p1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnFiltrateTypeClearButtonClick");
		m_filtrateInfo.RemoveValue(p1);
		StartUpdatePipeLine();
	}

	private void OnClearButtonClick(UIControllerBase p1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnClearButtonClick");
		m_filtrateInfo.ClearValue();
		StartUpdatePipeLine();
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnConfirmButtonClick");
		m_outFiltrateInfo.Copy(m_filtrateInfo);
		OnBackButtonClick(null);
		if (EventOnConfirmReturn != null)
		{
			EventOnConfirmReturn();
			EventOnConfirmReturn = null;
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_outFiltrateInfo = uIIntentCustom.GetClassParam<EnchantmentFiltrateInfo>(ParamKey_EnchantmentFiltrateInfo);
			m_filtrateInfo.Copy(m_outFiltrateInfo);
			m_filtrateTypeList = uIIntentCustom.GetClassParam<List<Type>>(ParamKey_FiltrateTypeList);
			if (m_filtrateTypeList == null)
			{
				m_filtrateTypeList = new List<Type>();
			}
			EventOnConfirmReturn = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnConfirmReturn);
			uIIntentCustom.RemoveParam(ParamKey_ActionOnConfirmReturn);
		}
	}
}
