using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameTeamShowUITask(string _1) : UITask("BotGameTeamShowUITask")
{
	private const string ParamKeyCollection = "Collection";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameTeamShowResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuTeamShowUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameTeamShowResultSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/Camp_LandScape_ABS/XiaZhu03.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameTeamShowResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameTeamShowUICtrl"),
			m_ctrlName = "BotGameTeamShowUICtrl"
		}
	};

	private BattleResultDataCollection m_collection;

	private BotGameBattleResultContext m_context;

	private BotGameFormationSceneController m_sceneCtrl;

	private BotGameTeamShowUICtrl m_mainCtrl;

	private bool m_hasPlayedEntrance;

	private bool m_isClosing;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameTeamShowUITask StartTask(BattleResultDataCollection _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("BotGameTeamShowUITask");
		uIIntentCustom.SetParam("Collection", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as BotGameTeamShowUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if ((m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume) && m_context != null)
		{
			return m_context.IsValid;
		}
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (CharSimplestInfo formationInfo in m_context.FormationInfos)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((formationInfo.SkinId > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(formationInfo.SkinId) : null);
			if (configDataCharacterShowInfo == null)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(formationInfo.CharId);
				if (configDataCharacterInfo != null)
				{
					configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				}
			}
			if (configDataCharacterShowInfo != null)
			{
				string charSimpleResourcePath = configDataCharacterShowInfo.GetCharSimpleResourcePath();
				if (!string.IsNullOrEmpty(charSimpleResourcePath) && !m_assets.Contains(charSimpleResourcePath))
				{
					m_assets.Add(charSimpleResourcePath);
				}
			}
		}
		return m_assets;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BotGameTeamShowUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_detailButton", OnDetailButtonClick);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "CampConfig");
			if (!(gameObject == null))
			{
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<BotGameFormationSceneController>(gameObject);
				m_sceneCtrl.InitPanel(unitySceneLayer.UnitySceneRootObjs);
			}
		}
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null) && !(m_sceneCtrl == null) && m_context != null)
		{
			bool flag = !m_hasPlayedEntrance;
			m_hasPlayedEntrance = true;
			m_mainCtrl.UpdateView(m_context, m_sceneCtrl, _1: false, flag, flag, () =>
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
			});
		}
	}

	protected override void PostUpdateView()
	{
		LoadingUITask.StopLoadingUITask();
		if (m_hasPlayedEntrance && m_mainCtrl != null)
		{
			m_mainCtrl.BeginEntrance();
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.TickEntrance();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_detailButton", null);
			m_mainCtrl.StopEntrance();
			m_mainCtrl = null;
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.ClearCharacters();
			m_sceneCtrl = null;
		}
		base.ClearAllContextAndRes();
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_collection = _1.GetClassParam<BattleResultDataCollection>("Collection");
			m_context = ((m_collection != null) ? m_collection.botGameBattleResultContext : null);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (m_isClosing)
		{
			return;
		}
		m_isClosing = true;
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
			{
				Stop();
				AssetUtility.Clear();
				if (ResourceManager.Instance != null)
				{
					ResourceManager.Instance.UnloadAllBundle("BotGameTeamShowUITask.OnStop");
					ResourceManager.Instance.UnloadUnusedResourceAll();
				}
				if (CommonUITask.Instance != null)
				{
					CommonUITask.Instance.BattleReturn(m_collection.returnTarget);
				}
			});
		});
	}

	private void OnDetailButtonClick(UIControllerBase _1)
	{
		BotGameDetailDataUITask.StartTask(m_context);
	}
}
