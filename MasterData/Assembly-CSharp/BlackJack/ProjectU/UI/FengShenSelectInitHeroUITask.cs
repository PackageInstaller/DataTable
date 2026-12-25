using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectInitHeroUITask(string p1) : UITask(p1)
{
	private int m_leftChiefId;

	private int m_rightChiefId;

	private bool m_isLeftLocked;

	private bool m_isRightLocked;

	private FengShenSelectInitHeroUIController m_mainCtrl;

	private FengShenConfirmInitHeroUIController m_confirmCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FengShenSelectInitHeroUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenSelectHeroUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FengShenConfirmInitHeroUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenChuZhanUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenSelectInitHeroUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenSelectInitHeroUIController"),
			m_ctrlName = "FengShenSelectInitHeroUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenConfirmInitHeroUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenConfirmInitHeroUIController"),
			m_ctrlName = "FengShenConfirmInitHeroUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, string p3 = "")
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FengShenSelectInitHeroUITask).Name);
			uIIntentReturnable.SetParam("tag", p3);
			uIIntentReturnable.SetParam("layer", 0);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if ((m_currIntent as UIIntentCustom).GetStructParam<int>("layer") == 0)
		{
			SceneManager.Instance.PushLayer(m_layerArray[0]);
		}
		else
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as FengShenSelectInitHeroUIController;
		m_confirmCtrl = m_uiCtrlArray[1] as FengShenConfirmInitHeroUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_taskButton", OnTaskButtonClick);
			m_mainCtrl.SetButtonClickListener("m_leftDetailBtn", OnLeftRoundInfoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rightDetailBtn", OnRightRoundInfoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_leftHeroDetailBtn", OnLeftHeroDetailBtnClick);
			m_mainCtrl.SetButtonClickListener("m_rightHeroDetailBtn", OnRightHeroDetailBtnClick);
			m_mainCtrl.SetButtonClickListener("m_leftSelectBtn", OnLeftHeroSelectBtnClick);
			m_mainCtrl.SetButtonClickListener("m_rightSelectBtn", OnRightHeroSelectBtnClick);
		}
		if (m_confirmCtrl != null)
		{
			m_confirmCtrl.SetButtonClickListener("m_backButton", OnCloseConfirmBtnClick);
			m_confirmCtrl.SetButtonClickListener("m_taskButton", OnTaskButtonClick);
			m_confirmCtrl.SetButtonClickListener("m_battleButton", OnConfirmBtnClick);
			m_confirmCtrl.SetButtonClickListener("m_leftHeroDetailBtn", OnLeftHeroDetailBtnClick);
			m_confirmCtrl.SetButtonClickListener("m_rightHeroDetailBtn", OnRightHeroDetailBtnClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo();
			if (entryInfo != null && entryInfo.OptionalChiefs.Count >= 2)
			{
				m_leftChiefId = entryInfo.OptionalChiefs.get_Item(0);
				m_rightChiefId = entryInfo.OptionalChiefs.get_Item(1);
				int chiefNextRoundId = FengShenGameUtil.GetChiefNextRoundId(m_leftChiefId);
				int chiefNextRoundId2 = FengShenGameUtil.GetChiefNextRoundId(m_rightChiefId);
				ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(chiefNextRoundId);
				ConfigDataFengShenRoundInfo configDataFengShenRoundInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(chiefNextRoundId2);
				m_isLeftLocked = !GameStaticVar.gamePlayer._0024cQD(configDataFengShenRoundInfo.UnlockConditions, out var p);
				m_isRightLocked = !GameStaticVar.gamePlayer._0024cQD(configDataFengShenRoundInfo2.UnlockConditions, out p);
			}
		}
	}

	protected override void UpdateView()
	{
		ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo();
		if (entryInfo != null && entryInfo.OptionalChiefs.Count >= 2)
		{
			m_mainCtrl.UpdatePanel(entryInfo.StartRoundId, m_leftChiefId, m_isLeftLocked, m_rightChiefId, m_isRightLocked);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnTaskButtonClick(UIControllerBase p1)
	{
		FengShenMissionUITask.StartUITask(m_currIntent, () =>
		{
			m_mainCtrl.UpdateRedMark();
			m_confirmCtrl.UpdateRedMark();
		}, null, null, p5: true);
	}

	private void OnLeftRoundInfoButtonClick(UIControllerBase p1)
	{
		FengShenRoundInfoUITask.StartUITask(m_currIntent, m_leftChiefId);
	}

	private void OnRightRoundInfoButtonClick(UIControllerBase p1)
	{
		FengShenRoundInfoUITask.StartUITask(m_currIntent, m_rightChiefId);
	}

	private void OnLeftHeroDetailBtnClick(UIControllerBase p1)
	{
		IStaticActor previewStaticActor = FengShenGameUtil.GetPreviewStaticActor(m_leftChiefId);
		FengShenHeroDetailUITask.StartUITask(m_currIntent, previewStaticActor, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnRightHeroDetailBtnClick(UIControllerBase p1)
	{
		IStaticActor previewStaticActor = FengShenGameUtil.GetPreviewStaticActor(m_rightChiefId);
		FengShenHeroDetailUITask.StartUITask(m_currIntent, previewStaticActor, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnLeftHeroSelectBtnClick(UIControllerBase p1)
	{
		if (!m_isLeftLocked)
		{
			OpenDetailPanel(m_leftChiefId, p2: true);
		}
	}

	private void OnRightHeroSelectBtnClick(UIControllerBase p1)
	{
		if (!m_isRightLocked)
		{
			OpenDetailPanel(m_rightChiefId, p2: false);
		}
	}

	private void OnCloseConfirmBtnClick(UIControllerBase p1)
	{
		SceneManager.Instance.PushLayer(m_layerArray[0]);
		PlayUIProcess(m_confirmCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
			(m_currIntent as UIIntentCustom).SetParam("layer", 0);
		});
	}

	private void OpenDetailPanel(int p1, bool p2)
	{
		m_confirmCtrl.UpdatePanel(p1, p2);
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		PlayUIProcess(m_confirmCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				m_confirmCtrl.PlayerActorDialog();
				SceneManager.Instance.PopLayer(m_layerArray[0]);
				(m_currIntent as UIIntentCustom).SetParam("layer", 1);
			}
		});
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
	{
		int characterId = m_confirmCtrl.CharacterId;
		int chiefNextRoundId = FengShenGameUtil.GetChiefNextRoundId(characterId);
		if (GameStaticVar.gamePlayer._0024luD(chiefNextRoundId, characterId, out var p2))
		{
			FengShenSelectInitHeroNetTask fengShenSelectInitHeroNetTask = new FengShenSelectInitHeroNetTask(chiefNextRoundId, characterId);
			fengShenSelectInitHeroNetTask.EventOnStop += (Task task) =>
			{
				FengShenSelectInitHeroNetTask fengShenSelectInitHeroNetTask2 = task as FengShenSelectInitHeroNetTask;
				if (fengShenSelectInitHeroNetTask2.Result != 0)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(fengShenSelectInitHeroNetTask2.Result);
					StartUpdatePipeLine();
				}
				else
				{
					UIIntent prevTaskIntent = (m_currIntent as UIIntentReturnable).PrevTaskIntent;
					FengShenGameTaskSequenceUtil.StopTask("FengShenSelectInitHeroUITask", prevTaskIntent);
				}
			};
			fengShenSelectInitHeroNetTask.Start();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_FengShen");
	}
}
