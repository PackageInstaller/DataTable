using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GreenSnakeEntryUITask(string p1) : UITask(typeof(GreenSnakeEntryUITask).Name)
{
	private GreenSnakeEntryUIController m_mainCtrl;

	private bool m_needShowBg;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GreenSnakeEntryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/QingShe_ABS/QingSheMainPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GreenSnakeEntryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GreenSnakeEntryUIController"),
			m_ctrlName = "GreenSnakeEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GreenSnakeEntryUITask StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(GreenSnakeEntryUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is GreenSnakeEntryUITask result))
		{
			Debug.LogError("start GreenSnakeEntryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		GreenSnakeUITask.m_staticNodeId = 0;
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GreenSnakeEntryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_summonButton", OnSelectCard);
			m_mainCtrl.SetButtonClickListener("m_bossButton", OnBossChallengeCb);
			m_mainCtrl.SetButtonClickListener("m_storeButton", (UIControllerBase p1) =>
			{
				OnEventEnterFunType(GameFunctionType.GameFunctionType_ExchangeStore);
			});
			m_mainCtrl.SetButtonClickListener("m_transmigrationButton", OnGotoSnake);
		}
	}

	protected override void PostOnLoadAllResCompleted()
	{
		base.PostOnLoadAllResCompleted();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		string entryBgStr = GreenSnakeUtils.GetEntryBgStr();
		m_assets.Add(entryBgStr);
		return m_assets;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_needShowBg)
			{
				m_mainCtrl.CreateSpineBg();
			}
			m_needShowBg = false;
			if (IsFirstEnter())
			{
				ConfigDataUnrealSeaSetting p = null;
				List<ConfigDataUnrealSeaInfo> p2 = new List<ConfigDataUnrealSeaInfo>();
				GreenSnakeUtils.GetConfList(ref p, p2);
				if (p != null)
				{
					ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(p.Video);
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
						{
							AudioPlayUtility.PlaySoundIndependently("UnmuteUI_ENV");
							ShowProcess();
						});
					}
					else
					{
						ShowProcess();
					}
				}
			}
			else
			{
				ShowProcess();
			}
		}
		m_mainCtrl.UpdateView();
	}

	private void ShowProcess()
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		m_mainCtrl.PlaySpineBgAni();
	}

	public bool IsFirstEnter()
	{
		ILBOperationalActivityBase snakeActivityInfo = GreenSnakeUtils.GetSnakeActivityInfo();
		if (snakeActivityInfo != null && !m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_GreenSnake, snakeActivityInfo._0024eke()))
		{
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_GreenSnake, snakeActivityInfo._0024eke());
			return true;
		}
		return false;
	}

	private void OnSelectCard(UIControllerBase p1)
	{
		OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_GreenSnake, m_currIntent, Pause);
	}

	private void OnGotoSnake(UIControllerBase p1)
	{
		if (GreenSnakeUtils.IsActivityOpen(p1: true))
		{
			m_needShowBg = true;
			GreenSnakeUITask.StartTask(m_currIntent, GreenSnakeUITask.m_staticNodeId);
			Pause();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnEventEnterFunType(GameFunctionType p1)
	{
		if (!MidAutumnActivityUtils.CanActivityGameFunOpen(p1, p2: true))
		{
			return;
		}
		if (p1 == GameFunctionType.GameFunctionType_ExchangeStore)
		{
			StartStore();
			return;
		}
		WindowJumpIntent p2 = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		if (WindowJump.JumpTo(p1, p2, p3: true))
		{
			Pause();
		}
	}

	private void StartStore()
	{
		int p = GreenSnakeUtils.GetSnakeActivityInfo()?._0024eke() ?? 0;
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p);
		if (!storeId.HasValue)
		{
			Debug.LogError("MidAutumnActivityEntryUITask storeId is null ! ActivityId=" + p);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
			Pause();
		});
	}

	private void OnBossChallengeCb(UIControllerBase p1)
	{
		Debug.Log("BaoQTBookUITask.OnBossChallengeCb");
		if (!XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			XianJianChallengeUITask.StartUITask(m_currIntent);
			Pause();
			UIUtility.UITaskLoadAllResCompleted(typeof(XianJianChallengeUITask));
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianYingMiaoHui");
	}
}
