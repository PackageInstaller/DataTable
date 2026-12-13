using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterFiltrateUITask(string _1) : UITask(typeof(CharacterFiltrateUITask).Name)
{
	private static string ParamKey_CharFiltrateInfo = "CharFiltrateInfo";

	private static string ParamKey_FiltrateTypeList = "FiltrateTypeList";

	private static string ParamKey_ActionOnConfirmReturn = "ActionOnReturn";

	private CharacterFiltrateUIController m_mainCtrl;

	private CharFiltrateInfo m_outFiltrateInfo;

	private CharFiltrateInfo m_filtrateInfo = new CharFiltrateInfo();

	private List<Type> m_filtrateTypeList;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterFiltrateUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/FilterCommonPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterFiltrateUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterFiltrateUIController"),
			m_ctrlName = "CharacterFiltrateUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnConfirmReturn;

	public static CharacterFiltrateUITask StartUITask(UIIntent _1, CharFiltrateInfo _1, List<Type> _1, Action _1)
	{
		if (_1 == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterFiltrateUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CharFiltrateInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_FiltrateTypeList, _1);
		uIIntentReturnable.SetParam(ParamKey_ActionOnConfirmReturn, _1);
		CharacterFiltrateUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as CharacterFiltrateUITask;
		if (obj == null)
		{
			Debug.LogError("start CharacterFiltrateUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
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
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CharacterFiltrateUIController;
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
		Debug.Log("CharacterFiltrateUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void OnFiltrateTypeEnumButtonClick(Type _1, int _1)
	{
		Debug.Log("CharacterFiltrateUITask.OnFiltrateTypeEnumButtonClick");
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
		Debug.Log("CharacterFiltrateUITask.OnFiltrateTypeClearButtonClick");
		m_filtrateInfo.RemoveValue(_1);
		StartUpdatePipeLine();
	}

	private void OnClearButtonClick(UIControllerBase _1)
	{
		Debug.Log("CharacterFiltrateUITask.OnFiltrateTypeEnumButtonClick");
		m_filtrateInfo.ClearValue();
		StartUpdatePipeLine();
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Debug.Log("CharacterFiltrateUITask.OnConfirmButtonClick");
		m_outFiltrateInfo.Copy(m_filtrateInfo);
		if (EventOnConfirmReturn != null)
		{
			EventOnConfirmReturn();
			EventOnConfirmReturn = null;
		}
		OnBackButtonClick(null);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_outFiltrateInfo = uIIntentCustom.GetClassParam<CharFiltrateInfo>(ParamKey_CharFiltrateInfo);
			m_filtrateInfo.Copy(m_outFiltrateInfo);
			m_filtrateTypeList = uIIntentCustom.GetClassParam<List<Type>>(ParamKey_FiltrateTypeList);
			if (m_filtrateTypeList == null)
			{
				m_filtrateTypeList = new List<Type>();
			}
			EventOnConfirmReturn = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnConfirmReturn);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
