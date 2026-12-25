using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactNewQuestUITask(string p1) : UITask(typeof(ArtifactNewQuestUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactNewQuestUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponNewTaskUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactNewQuestUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactNewQuestUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactNewQuestUIController")
		}
	};

	private ArtifactNewQuestUIController m_mainCtrl;

	private int m_charId;

	private int m_achId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactNewQuestUITask StartUITask(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArtifactNewQuestUITask).Name);
		uIIntentCustom.SetParam("CharId", p1);
		uIIntentCustom.SetParam("AchId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ArtifactNewQuestUITask result))
		{
			Debug.LogError("start ArtifactUpgradeTipUITask error! ");
			return null;
		}
		return result;
	}

	public static bool IsActive()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(ArtifactNewQuestUITask).Name);
		if (uITaskBase == null)
		{
			return false;
		}
		return uITaskBase.State == TaskState.Running;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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
		m_mainCtrl = m_uiCtrlArray[0] as ArtifactNewQuestUIController;
		_ = m_mainCtrl != null;
		UIUtility.SetLayerProperty(MainLayer, 151);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, (UIProcess p1, bool p2) =>
			{
				ProcessEnd();
			});
		}
		m_mainCtrl.UpdateView(m_charId, m_achId);
	}

	private void ProcessEnd()
	{
		if (Singleton<FunctionAchTipManager>.Instance.GetDivineWeaponAchList().Count == 0)
		{
			Stop();
			return;
		}
		NotificationMessage notificationMessage = Singleton<FunctionAchTipManager>.Instance.GetDivineWeaponAchList().get_Item(0);
		m_charId = (int)notificationMessage.MessageParams.get_Item(0);
		m_achId = (int)notificationMessage.MessageParams.get_Item(1);
		UpdateView();
		Singleton<FunctionAchTipManager>.Instance.RemoveIndexDivineWeaponAchList(0);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_charId = p1.GetStructParam<int>("CharId");
			m_achId = p1.GetStructParam<int>("AchId");
		}
	}
}
