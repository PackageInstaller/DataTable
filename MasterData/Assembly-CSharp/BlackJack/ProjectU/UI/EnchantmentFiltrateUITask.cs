using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentFiltrateUITask(string _1) : UITask(typeof(EnchantmentFiltrateUITask).Name)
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

	public static EnchantmentFiltrateUITask StartUITask(UIIntent _1, EnchantmentFiltrateInfo _1, List<Type> _1, Action _1)
	{
		if (_1 == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(EnchantmentFiltrateUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EnchantmentFiltrateInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_FiltrateTypeList, _1);
		uIIntentReturnable.SetParam(ParamKey_ActionOnConfirmReturn, _1);
		EnchantmentFiltrateUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as EnchantmentFiltrateUITask;
		if (obj == null)
		{
			Debug.LogError("start EnchantmentFiltrateUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFiltrateTypeEnumButtonClick(Type _1, int _1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnFiltrateTypeEnumButtonClick");
		if (m_filtrateInfo.IsFiltrateTypeSingleChoose(_1))
		{
			if (!m_filtrateInfo.ContainsValue(_1, _1))
			{
				m_filtrateInfo.RemoveValue(_1);
				m_filtrateInfo.AddValue(_1, _1);
			}
		}
		else if (m_filtrateInfo.ContainsValue(_1, _1))
		{
			m_filtrateInfo.RemoveValue(_1, _1);
		}
		else
		{
			m_filtrateInfo.AddValue(_1, _1);
		}
		StartUpdatePipeLine();
	}

	private void OnFiltrateTypeClearButtonClick(Type _1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnFiltrateTypeClearButtonClick");
		m_filtrateInfo.RemoveValue(_1);
		StartUpdatePipeLine();
	}

	private void OnClearButtonClick(UIControllerBase _1)
	{
		Debug.Log("EnchantmentFiltrateUITask.OnClearButtonClick");
		m_filtrateInfo.ClearValue();
		StartUpdatePipeLine();
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
