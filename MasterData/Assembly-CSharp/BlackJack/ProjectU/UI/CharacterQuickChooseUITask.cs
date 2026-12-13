using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CharacterQuickChooseUITask(string _1) : UITask(typeof(CharacterQuickChooseUITask).Name)
{
	public enum CharQuickType
	{
		Destiny,
		Inner,
		Artifact
	}

	private CharacterQuickChooseUIController m_mainCtrl;

	private CharQuickType m_quickType;

	private int m_charId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterQuickChooseUI",
			m_layerResPath = ConstDefine.m_bagFullTipResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterQuickChooseUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterQuickChooseUIController"),
			m_ctrlName = "CharacterQuickChooseUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterQuickChooseUITask StartUITask(CharQuickType _1, int _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterQuickChooseUITask).Name);
		uIIntentReturnable.SetParam("CharQuickType", _1);
		uIIntentReturnable.SetParam("CharId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as CharacterQuickChooseUITask;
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

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_coveredButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CharacterQuickChooseUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_coveredButton", OnCoveredButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_quickType, m_charId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_quickType = uIIntentCustom.GetStructParam<CharQuickType>("CharQuickType");
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
		}
	}

	private void CharChg(CharacterShowInfo _1)
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.QuickChgChar, _1.m_info._0024MIC());
		Pause();
	}
}
