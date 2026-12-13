using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GreenSnakeEntryUITask(string _1) : UITask(typeof(GreenSnakeEntryUITask).Name)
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

	public static GreenSnakeEntryUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GreenSnakeEntryUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is GreenSnakeEntryUITask result))
		{
			Debug.LogError("start GreenSnakeEntryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		GreenSnakeUITask.m_staticNodeId = 0;
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
			m_mainCtrl.SetButtonClickListener("m_storeButton", delegate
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
				ConfigDataUnrealSeaSetting  = null;
				List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
				GreenSnakeUtils.GetConfList(ref , list);
				if ( != null)
				{
					ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(.Video);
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
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		m_mainCtrl.PlaySpineBgAni();
	}

	public bool IsFirstEnter()
	{
		ILBOperationalActivityBase snakeActivityInfo = GreenSnakeUtils.GetSnakeActivityInfo();
		if (snakeActivityInfo != null && !m_playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_GreenSnake, snakeActivityInfo._0024dCe()))
		{
			m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_GreenSnake, snakeActivityInfo._0024dCe());
			return true;
		}
		return false;
	}

	private void OnSelectCard(UIControllerBase _1)
	{
		OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_GreenSnake, m_currIntent, Pause);
	}

	private void OnGotoSnake(UIControllerBase _1)
	{
		if (GreenSnakeUtils.IsActivityOpen(_1: true))
		{
			m_needShowBg = true;
			GreenSnakeUITask.StartTask(m_currIntent, GreenSnakeUITask.m_staticNodeId);
			Pause();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnEventEnterFunType(GameFunctionType _1)
	{
		if (!MidAutumnActivityUtils.CanActivityGameFunOpen(_1, _1: true))
		{
			return;
		}
		if (_1 == GameFunctionType.GameFunctionType_ExchangeStore)
		{
			StartStore();
			return;
		}
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		if (WindowJump.JumpTo(_1, windowJumpIntent, true))
		{
			Pause();
		}
	}

	private void StartStore()
	{
		int num = GreenSnakeUtils.GetSnakeActivityInfo()?._0024dCe() ?? 0;
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(num);
		if (!storeId.HasValue)
		{
			Debug.LogError("MidAutumnActivityEntryUITask storeId is null ! ActivityId=" + num);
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

	private void OnBossChallengeCb(UIControllerBase _1)
	{
		Debug.Log("BaoQTBookUITask.OnBossChallengeCb");
		if (!XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianYingMiaoHui");
	}
}
