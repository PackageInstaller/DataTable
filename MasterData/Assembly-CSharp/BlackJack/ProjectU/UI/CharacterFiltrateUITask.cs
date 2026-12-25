using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterFiltrateUITask(string p1) : UITask(typeof(CharacterFiltrateUITask).Name)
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

	public static CharacterFiltrateUITask StartUITask(UIIntent p1, CharFiltrateInfo p2, List<Type> p3, Action p4)
	{
		if (p2 == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CharacterFiltrateUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CharFiltrateInfo, p2);
		uIIntentReturnable.SetParam(ParamKey_FiltrateTypeList, p3);
		uIIntentReturnable.SetParam(ParamKey_ActionOnConfirmReturn, p4);
		CharacterFiltrateUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as CharacterFiltrateUITask;
		if (obj == null)
		{
			Debug.LogError("start CharacterFiltrateUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CharacterFiltrateUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void OnFiltrateTypeEnumButtonClick(Type p1, int p2)
	{
		Debug.Log("CharacterFiltrateUITask.OnFiltrateTypeEnumButtonClick");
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
		Debug.Log("CharacterFiltrateUITask.OnFiltrateTypeClearButtonClick");
		m_filtrateInfo.RemoveValue(p1);
		StartUpdatePipeLine();
	}

	private void OnClearButtonClick(UIControllerBase p1)
	{
		Debug.Log("CharacterFiltrateUITask.OnFiltrateTypeEnumButtonClick");
		m_filtrateInfo.ClearValue();
		StartUpdatePipeLine();
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
