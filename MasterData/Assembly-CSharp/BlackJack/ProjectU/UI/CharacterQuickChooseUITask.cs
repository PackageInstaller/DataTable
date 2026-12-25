using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CharacterQuickChooseUITask(string p1) : UITask(typeof(CharacterQuickChooseUITask).Name)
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

	public static CharacterQuickChooseUITask StartUITask(CharQuickType p1, int p2, UIIntent p3, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(CharacterQuickChooseUITask).Name);
		uIIntentReturnable.SetParam("CharQuickType", p1);
		uIIntentReturnable.SetParam("CharId", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as CharacterQuickChooseUITask;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_quickType = uIIntentCustom.GetStructParam<CharQuickType>("CharQuickType");
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
		}
	}

	private void CharChg(CharacterShowInfo p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.QuickChgChar, p1.m_info._0024IJC());
		Pause();
	}
}
