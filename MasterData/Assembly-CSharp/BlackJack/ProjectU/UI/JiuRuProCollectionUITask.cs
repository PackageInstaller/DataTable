using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JiuRuProCollectionUITask(string p1) : UITask(typeof(JiuRuProCollectionUITask).Name)
{
	private JiuRuProCollectionUICtrl m_mainCtrl;

	private SkillDescUIController m_skillDescCtrl;

	public JiuRuProCollectionPanelType m_panelType;

	private const string m_panelTypeKey = "PanelTypeKey";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuProCollectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaBookOB61UIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "JiuRuTowerBossSkillDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/HuanhaiSkillDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuProCollectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuProCollectionUICtrl"),
			m_ctrlName = "JiuRuProCollectionUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerBossSkillDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SkillDescUIController"),
			m_ctrlName = "SkillDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JiuRuProCollectionUITask StartUITask(JiuRuProCollectionPanelType p1 = JiuRuProCollectionPanelType.Affix)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("JiuRuProCollectionUITask");
		uIIntentCustom.SetParam("PanelTypeKey", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is JiuRuProCollectionUITask result))
		{
			Debug.LogError("start JiuRuProCollectionUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(JiuRuProCollectionUITask).Name, p2: false) is JiuRuProCollectionUITask jiuRuProCollectionUITask)
		{
			jiuRuProCollectionUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_panelType = uIIntentCustom.GetStructParam<JiuRuProCollectionPanelType>("PanelTypeKey");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_mainCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
		m_mainCtrl.EventOnPanelTypeChange -= OnPanelTypeChange;
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("JiuRuProCollectionUITask UpdateView m_mainCtrl = null");
		}
		else if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
			m_mainCtrl.UpdateView(m_panelType);
		}
		else
		{
			m_mainCtrl.UpdateView(m_panelType);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as JiuRuProCollectionUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.m_panelType = m_panelType;
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_mainCtrl.EventOnPanelTypeChange += OnPanelTypeChange;
			m_mainCtrl.SetEventOnBossBtnClick(OnBossDetailButtonClick);
		}
		if (m_uiCtrlArray.Length != 0)
		{
			m_skillDescCtrl = m_uiCtrlArray[1] as SkillDescUIController;
		}
		if (m_skillDescCtrl != null)
		{
			m_skillDescCtrl.EventOnSkillDescCloseBtnClick += OnBossDetailSkillPanelClose;
		}
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}

	private void OnPanelTypeChange(JiuRuProCollectionPanelType p1)
	{
		if (m_panelType != p1)
		{
			m_panelType = p1;
			m_mainCtrl.UpdateView(m_panelType);
		}
	}

	private void OnBossDetailButtonClick(int p1)
	{
		if (p1 != -1)
		{
			SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 1) ? m_layerArray[1] : null);
			if (sceneLayerBase != null && sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
			m_skillDescCtrl.SkillDescUpdateAndShow(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1), p2: true, p3: false);
		}
	}

	private void OnBossDetailSkillPanelClose()
	{
		SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 1) ? m_layerArray[1] : null);
		if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(sceneLayerBase);
		}
	}
}
