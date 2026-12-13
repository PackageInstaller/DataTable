using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterBreakUITask(string _1) : UITask(typeof(CharacterBreakUITask).Name)
{
	private CharacterBreakUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterBreakUILayer",
			m_layerResPath = ConstDefine.m_characterBreakResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterBreakUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterBreakUIController"),
			m_ctrlName = "CharacterBreakUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterBreakUITask StartTask(UIIntent _1, CharacterInfo _1, int _1, List<PropertyShow> _1, Rarity _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterBreakUITask).Name);
		uIIntentReturnable.SetParam("CharacterInfo", _1);
		uIIntentReturnable.SetParam("PreTalentSkillId", _1);
		uIIntentReturnable.SetParam("PropertyShow", _1);
		uIIntentReturnable.SetParam("Rarity", (int)_1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is CharacterBreakUITask result))
		{
			Debug.LogError("start CharacterBreakUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterBreakUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += CharacterBreakUIController_OnClose;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= CharacterBreakUIController_OnClose;
		}
	}

	private void CharacterBreakUIController_OnClose()
	{
		Stop();
		ReturnPrevUITask();
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		CharacterInfo classParam = uIIntentCustom.GetClassParam<CharacterInfo>("CharacterInfo");
		if (classParam == null)
		{
			Debug.LogError("in CharacterBreakUITask, Character is null ");
			return;
		}
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(classParam.CharId);
		Rarity rarity = staticActor._0024IbC();
		List<PropertyShow> classParam2 = uIIntentCustom.GetClassParam<List<PropertyShow>>("PropertyShow");
		int structParam = uIIntentCustom.GetStructParam<int>("Rarity");
		int structParam2 = uIIntentCustom.GetStructParam<int>("PreTalentSkillId");
		int num = ((staticActor._0024FbC() > 1) ? staticActor._0024FbC() : 2);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			UIUtility.SetGameObjectChildrenActive(m_mainCtrl.m_qualityGroup, 0);
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(num, rarity, (int)rarity > structParam);
			PlayUIProcess(uIProcess, _1: true, delegate
			{
				m_mainCtrl.UpdateDialog();
			});
			PlayUIProcess(m_mainCtrl.CreateStarUIProcess(num), _1: true, delegate
			{
			});
			PlayUIProcess(m_mainCtrl.CreateRaraProcess(rarity, (int)rarity > structParam));
		}
		m_mainCtrl.UpdateView(classParam, structParam2, classParam2);
	}
}
