using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationResidentRewardUITask(string _1) : UITask("GDTribulationResidentRewardUITask")
{
	public enum UIType
	{
		GDTribulation,
		BotGame
	}

	private static string ParamKey_EntryId = "EntryId";

	private const string ParamKey_uiType = "0";

	private int m_entryId;

	private GDTribulationResidentRewardUIController m_mainCtrl;

	private BotGameResidentRewardUICtrl m_botGameCtrl;

	private KillEffectUI3DMonsterUIController m_killEffect3DUICtrl;

	private UIType m_uiType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationResidentRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/JuBenUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationResidentRewardEffect3DLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/Monster3DPrefab.prefab",
			m_isUILayer = false
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray
	{
		get
		{
			if (m_uiCtrlDescArray == null)
			{
				UIControllerDesc uIControllerDesc = new UIControllerDesc
				{
					m_attachLayerName = "GDTribulationResidentRewardEffect3DLayer",
					m_attachPath = "./",
					m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.KillEffectUI3DMonsterUIController"),
					m_ctrlName = "KillEffectUI3DMonsterUIController"
				};
				UIControllerDesc uIControllerDesc2 = null;
				switch (m_uiType)
				{
				case UIType.GDTribulation:
					uIControllerDesc2 = new UIControllerDesc
					{
						m_attachLayerName = "GDTribulationResidentRewardUILayer",
						m_attachPath = "./",
						m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationResidentRewardUIController"),
						m_ctrlName = "GDTribulationResidentRewardUIController"
					};
					break;
				case UIType.BotGame:
					uIControllerDesc2 = new UIControllerDesc
					{
						m_attachLayerName = "GDTribulationResidentRewardUILayer",
						m_attachPath = "./",
						m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameResidentRewardUICtrl"),
						m_ctrlName = "BotGameResidentRewardUICtrl"
					};
					break;
				}
				m_uiCtrlDescArray = new UIControllerDesc[2] { uIControllerDesc2, uIControllerDesc };
			}
			return m_uiCtrlDescArray;
		}
	}

	public static GDTribulationResidentRewardUITask StartUITask(int _1, UIIntent _1, Action<bool> _1 = null, UIType _1 = UIType.GDTribulation)
	{
		if (_1 == UIType.GDTribulation)
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
			if (configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsResident)
			{
				_1?.Invoke(obj: false);
				return null;
			}
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "GDTribulationResidentRewardUITask");
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam("0", _1);
		GDTribulationResidentRewardUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as GDTribulationResidentRewardUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationResidentRewardUITask failed.");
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

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
		}
		if (m_botGameCtrl != null)
		{
			m_botGameCtrl.SetButtonClickListener("m_backButton", null);
			m_botGameCtrl.SetButtonClickListener("m_goBtn0", null);
			m_botGameCtrl.SetButtonClickListener("m_goBtn1", null);
		}
		base.OnStop();
	}

	protected override void StartLoadStaticRes()
	{
		if (m_uiType == UIType.BotGame && !LayerDescArray.IsNullOrEmpty())
		{
			LayerDescArray[0].m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/JuBenUIPrefab02.prefab";
		}
		base.StartLoadStaticRes();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			switch (m_uiType)
			{
			case UIType.GDTribulation:
				m_mainCtrl = m_uiCtrlArray[0] as GDTribulationResidentRewardUIController;
				break;
			case UIType.BotGame:
				m_botGameCtrl = m_uiCtrlArray[0] as BotGameResidentRewardUICtrl;
				break;
			}
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
		if (m_botGameCtrl != null)
		{
			m_botGameCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_botGameCtrl.SetButtonClickListener("m_goBtn0", onBetClick);
			m_botGameCtrl.SetButtonClickListener("m_goBtn1", OnBotGameJoinClick);
		}
		m_killEffect3DUICtrl = m_uiCtrlArray[1] as KillEffectUI3DMonsterUIController;
		if (m_killEffect3DUICtrl != null)
		{
			RawImage rawImage = ((m_uiType == UIType.GDTribulation) ? m_mainCtrl.m_rawImage : m_botGameCtrl.m_rawImage);
			m_killEffect3DUICtrl.m_camera.targetTexture = rawImage.texture as RenderTexture;
		}
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		switch (m_uiType)
		{
		case UIType.GDTribulation:
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
			m_mainCtrl.UpdatePanel(m_entryId);
			if (flag)
			{
				m_killEffect3DUICtrl.PlayKillEffect(configDataGDTribulationEntryInfo.KillEffectId, _1: true);
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
			break;
		}
		case UIType.BotGame:
		{
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(m_entryId);
			if (flag)
			{
				m_killEffect3DUICtrl.PlayKillEffect(configDataBotGameEntryInfo.KillEffectId, _1: true);
				PlayUIProcess(m_botGameCtrl.CreateUIProcess(_1: true));
			}
			m_botGameCtrl.UpdateView(configDataBotGameEntryInfo);
			break;
		}
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		UIProcess uIProcess = ((m_uiType == UIType.GDTribulation) ? m_mainCtrl.GetShowOrCloseUIProcess(_1: false) : m_botGameCtrl.CreateUIProcess(_1: false));
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_uiType = uIIntentCustom.GetStructParam<UIType>("0");
		}
	}

	private void onBetClick(UIControllerBase _1)
	{
		BotGameBetListUITask.StartUITask(CurrentIntent, null, (bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	private void OnBotGameJoinClick(UIControllerBase _1)
	{
		if (GameStaticVar.gamePlayer._0024uiD() < GameStaticVar.gamePlayer._0024UiD())
		{
			MessageBox.Show(StringTableId.StringTableId_BotGameJoinMatchConditionTip.GetString(), () =>
			{
			});
			return;
		}
		BotGameFormationUITask.StartUITask(CurrentIntent, _1: true);
		Stop();
	}
}
