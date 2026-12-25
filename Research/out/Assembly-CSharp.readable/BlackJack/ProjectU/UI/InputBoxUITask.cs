using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class InputBoxUITask(string p1) : UITask(typeof(InputBoxUITask).Name)
{
	private InputBoxUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "InputBoxLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SoulTipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "InputBoxLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.InputBoxUICtrl"),
			m_ctrlName = "InputBoxUICtrl"
		}
	};

	private Action<string> m_actionOnEnd;

	public string m_strName = "";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static InputBoxUITask StartTask(string p1, Action<string> p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(InputBoxUITask).Name);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		uIIntentCustom.SetParam("initName", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is InputBoxUITask result))
		{
			Debug.LogError("start InputBoxUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_actionOnEnd = (p1 as UIIntentCustom).GetClassParam<Action<string>>("actionOnEnd");
		m_strName = (p1 as UIIntentCustom).GetClassParam<string>("initName");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_actionOnEnd = (p1 as UIIntentCustom).GetClassParam<Action<string>>("actionOnEnd");
		m_strName = (p1 as UIIntentCustom).GetClassParam<string>("initName");
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as InputBoxUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonCb);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCancelButtonCb);
			m_mainCtrl.SetButtonClickListener("m_closeBKButton", OnCancelButtonCb);
		}
		RegisterListener();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnregisterListener();
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.m_inputName.text = m_strName;
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
	}

	public void OnCancelButtonCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(null);
		}
	}

	public void OnConfirmButtonCb(UIControllerBase p1)
	{
		string text = m_mainCtrl.m_inputName.text;
		text = CommonUtility.FilterUnvalidChar(text);
		if (string.IsNullOrEmpty(text))
		{
			CommonUtility.ShowErrorCodeStringInfo(9007);
			return;
		}
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SoulPlanNameLengthUpperLimit);
		if (text.Length > num)
		{
			CommonUtility.ShowErrorCodeStringInfo(9009);
			return;
		}
		if (Singleton<SensitiveWordManager>.Instance._0024QDb("", text))
		{
			CommonUtility.ShowErrorCodeStringInfo(9008);
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(text);
		}
	}
}
