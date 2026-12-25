using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public class YunShanBigMapUITask(string p1) : UITask(typeof(YunShanBigMapUITask).Name)
{
	public enum PipeLineStateMaskType
	{
		HasAreaUnlock,
		ShowTitle
	}

	public static string ParamKey_ShowTitle = "ShowTitle";

	private bool m_isAllMainEventClear = true;

	private int m_mapLastShowAreaId;

	private int m_standAreaId;

	private int m_curProcessStoryAreaId;

	private List<int> m_storyAreaList = new List<int>();

	private YunShanBigMapUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YunShanBigMapUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJBGPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanBigMapUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanBigMapUIController"),
			m_ctrlName = "YunShanBigMapUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static YunShanBigMapUITask StartUITask(UIIntent p1, bool p2 = false, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(YunShanBigMapUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ShowTitle, p2);
		YunShanBigMapUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as YunShanBigMapUITask;
		if (obj == null)
		{
			Debug.LogError("start YunShanBigMapUITask failed.");
		}
		return obj;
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
		InitPipeLineCtx(p1);
		HandleUIAudio();
		RegisterNetEvent();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		UnRegisterNetEvent();
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.StandAreaIdRedPointParam);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.StandAreaIdRedPointParam, m_standAreaId);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_goButton", null);
			m_mainCtrl.SetButtonClickListener("m_lianYaoButton", null);
			m_mainCtrl.SetButtonClickListener("m_bossChallengeButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
			m_mainCtrl.SetButtonClickListener("m_reviewButton", null);
			m_mainCtrl.SetButtonClickListener("m_leftButton", null);
			m_mainCtrl.SetButtonClickListener("m_rightButton", null);
			m_mainCtrl.EventOnRewardButtonClick -= OnAreaRewardButtonClick;
			m_mainCtrl.EventOnAreaItemClick -= OnAreaItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as YunShanBigMapUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_goButton", OnGoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_lianYaoButton", OnLianYaoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bossChallengeButton", OnBossChallengeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnStoreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_reviewButton", OnReviewButtonClick);
			m_mainCtrl.SetButtonClickListener("m_leftButton", OnLeftButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rightButton", OnRightButtonClick);
			m_mainCtrl.EventOnRewardButtonClick += OnAreaRewardButtonClick;
			m_mainCtrl.EventOnAreaItemClick += OnAreaItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_isUIInputEnable = true;
		m_storyAreaList = YunShanBigMapUIUtil.GetCurActivityAreaList(p1: true);
		if (m_storyAreaList.Count == 0)
		{
			Debug.LogError("YunShanBigMapUITask.UpdateDataCache No Explore Area");
			return;
		}
		m_storyAreaList.Sort();
		m_curProcessStoryAreaId = m_storyAreaList.get_Item(0);
		m_mapLastShowAreaId = m_storyAreaList.get_Item(0);
		m_isAllMainEventClear = true;
		for (int i = 1; i < m_storyAreaList.Count; i++)
		{
			int num = (m_storyAreaList.IsIndexValid(i - 1) ? m_storyAreaList.get_Item(i - 1) : 0);
			bool flag = YunShanBigMapUIUtil.IsAreaAllMainEventPass(num);
			if ((GameStaticVar.gamePlayer._0024zGe(m_storyAreaList.get_Item(i)) && num != 0) & flag)
			{
				m_curProcessStoryAreaId = m_storyAreaList.get_Item(i);
			}
			if (flag)
			{
				m_mapLastShowAreaId = m_storyAreaList.get_Item(i);
			}
			if (m_isAllMainEventClear && !YunShanBigMapUIUtil.IsAreaAllMainEventPass(m_storyAreaList.get_Item(i)))
			{
				m_isAllMainEventClear = false;
			}
		}
		if (m_storyAreaList.Last() == m_mapLastShowAreaId)
		{
			m_mapLastShowAreaId = 0;
		}
		int p = 0;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.StandAreaIdRedPointParam, out p) && m_storyAreaList.Contains(p) && GameStaticVar.gamePlayer._0024zGe(p))
		{
			m_standAreaId = p;
		}
		else
		{
			m_standAreaId = m_curProcessStoryAreaId;
		}
		if (YunShanBigMapUIUtil.IsAreaNewUnlock(YunShanBigMapUIUtil.GetCurActivityEntryId(), m_curProcessStoryAreaId))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.HasAreaUnlock);
			int num2 = m_storyAreaList.IndexOf(m_curProcessStoryAreaId);
			m_standAreaId = (m_storyAreaList.IsIndexValid(num2 - 1) ? m_storyAreaList.get_Item(num2 - 1) : m_curProcessStoryAreaId);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return m_currPipeLineCtx.m_isInitPipeLine;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideRemindUIPrefab.prefab" };
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_standAreaId, m_mapLastShowAreaId, m_isAllMainEventClear);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowTitle)), p2: true, (UIProcess p1, bool p2) =>
			{
				if (p2)
				{
					OnShowProcessEnd();
				}
				m_mainCtrl.m_titleStateCtrl.SetActiveSafely(p2: false);
			});
		}
		PlayBgMusic();
		m_mainCtrl.SetGuideObj(p1: false);
		m_mainCtrl.UpdatePanel(m_standAreaId, m_mapLastShowAreaId);
		YunShanBigMapUIUtil.RefreshRedPoint();
	}

	protected override void OnTick()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Tick();
		}
		base.OnTick();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnBackButtonClick");
		if (m_isUIInputEnable)
		{
			m_mainCtrl.SetGuideObj(p1: false);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				ReturnPrevUITask();
				Pause();
			});
		}
	}

	private void OnAreaItemClick(YunShanMapItemUIController p1)
	{
		Debug.Log("YunShanBigMapUITask.OnAreaItemClick");
		if (!m_isUIInputEnable)
		{
			return;
		}
		m_mainCtrl.SetGuideObj(p1: false);
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1.AreaId);
		if (configDataYunShanAreaInfo == null)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024zGe(configDataYunShanAreaInfo.ID))
		{
			int num = m_storyAreaList.IndexOf(configDataYunShanAreaInfo.ID) - 1;
			DateTime p2 = YunShanBigMapUIUtil.GetActivityInfo()._0024Gke().AddDays(configDataYunShanAreaInfo.DelayDays);
			p2 = GameStaticVar.gamePlayer._0024FJD(p2);
			if (m_storyAreaList.IsIndexValid(num) && GameStaticVar.gamePlayer._0024zGe(m_storyAreaList.get_Item(num)) && p2 > GameStaticVar.playerContext.GetCurrServerTime())
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmTimeUnlock), UIUtility.TimeSpanToString(p2 - GameStaticVar.playerContext.GetCurrServerTime())));
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_YunShanAreaLockTip);
			}
		}
		else if (configDataYunShanAreaInfo.Type == YunShanAreaType.YunShanAreaType_Repeat)
		{
			if (GameStaticVar.gamePlayer._0024zGe(p1.AreaId))
			{
				YunShanRepeatChallengeUITask.StartUITask(m_currIntent, configDataYunShanAreaInfo.ID);
			}
		}
		else if (m_curProcessStoryAreaId == p1.AreaId && YunShanBigMapUIUtil.IsAreaNewUnlock(YunShanBigMapUIUtil.GetCurActivityEntryId(), m_curProcessStoryAreaId))
		{
			PlayAreaUnlockEffect();
		}
		else
		{
			MoveStandPoint(p1.AreaId, () =>
			{
				EnableUIInput(p1: true, p2: true);
				m_standAreaId = p1.AreaId;
				StartUpdatePipeLine();
			});
		}
	}

	private void OnGoButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnGoButtonClick");
		if (!m_isUIInputEnable)
		{
			return;
		}
		m_mainCtrl.SetGuideObj(p1: false);
		if (!GameStaticVar.gamePlayer._0024zGe(m_standAreaId))
		{
			return;
		}
		ConfigDataYunShanAreaInfo areaConfig = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_standAreaId);
		ConfigDataCutInVideo videoConfig = ConfigDataLoader.Instance.GetConfigDataCutInVideo(areaConfig.CutInVideoID);
		List<int> readPvList = YunShanBigMapUIUtil.GetMapListRedPoint(YunShanBigMapUIUtil.AreaPvRedPointParam);
		Action action = () =>
		{
			YunShanMapUITask.StartUITask(m_currIntent, m_standAreaId, () =>
			{
				readPvList.Add(m_standAreaId);
				YunShanBigMapUIUtil.SetMapListRedPoint(YunShanBigMapUIUtil.AreaPvRedPointParam, readPvList);
				UIUtility.UITaskLoadAllResCompleted(typeof(YunShanMapUITask));
				Pause();
			});
		};
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (videoConfig == null || readPvList.Contains(m_standAreaId) || YunShanBigMapUIUtil.HasAreaAnyEventPass(YunShanBigMapUIUtil.GetCurActivityEntryId(), areaConfig.ID))
			{
				action();
			}
			else
			{
				YunShanBigMapUIUtil.PlayPv(videoConfig.ID, action);
			}
		});
	}

	private void OnBossChallengeButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnBossChallengeButtonClick");
		if (m_isUIInputEnable)
		{
			m_mainCtrl.SetGuideObj(p1: false);
			if (XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
			{
				Pause();
				XianJianChallengeUITask.StartUITask(m_currIntent);
			}
		}
	}

	private void OnStoreButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnStoreButtonClick");
		if (!m_isUIInputEnable)
		{
			return;
		}
		m_mainCtrl.SetGuideObj(p1: false);
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(YunShanBigMapUIUtil.GetActivityInfo()._0024eke());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityCampUICtrl storeId is null !");
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			int? num = recycleStoreInstanceId;
			Debug.LogError("ActivityCampUICtrl storeInfo is null !!!" + num);
		}
		else if (ActivityStoreExchangeUITask.StartTask(exchangeStore, m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnLianYaoButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnLianYaoButtonClick");
		if (!m_isUIInputEnable)
		{
			return;
		}
		m_mainCtrl.SetGuideObj(p1: false);
		if (!LianYaoHelper.IsLianYaoOpen())
		{
			Debug.LogError("炼妖功能未开启 不可进入");
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FuncLocked);
			return;
		}
		LianYaoEntryUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAreaRewardButtonClick(int p1)
	{
		Debug.Log("YunShanBigMapUITask.OnAreaRewardButtonClick");
		if (!m_isUIInputEnable)
		{
			return;
		}
		m_mainCtrl.SetGuideObj(p1: false);
		int p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1).GetEventInProgress().Any() && GameStaticVar.gamePlayer._0024ZGe(p1, out p2))
		{
			YunShanUIUtility.GetAreaReward(p1, (bool flag) =>
			{
				if (flag)
				{
					StartUpdatePipeLine();
				}
			});
		}
		else if (p2 != 12896)
		{
			YunShanRewardPreviewUITask.StartUITask(m_currIntent, p1);
		}
	}

	private void OnReviewButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnReviewButtonClick");
		if (m_isUIInputEnable)
		{
			m_mainCtrl.SetGuideObj(p1: false);
			YunShanReviewUITask.StartUITask(m_currIntent);
		}
	}

	private void OnLeftButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnLeftButtonClick");
		m_mainCtrl.MoveFirstAreaPoint();
	}

	private void OnRightButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanBigMapUITask.OnRightButtonClick");
		m_mainCtrl.MoveLastAreaPoint();
	}

	public void PlayBgMusic()
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(YunShanBigMapUIUtil.GetCurActivityEntryId());
		if (configDataYunShanEntryInfo != null)
		{
			string empty = string.Empty;
			empty = ((!GameStaticVar.gamePlayer._0024FGD(configDataYunShanEntryInfo.ID, configDataYunShanEntryInfo.SpBGUnlockEventId)) ? ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_standAreaId).BackgroundMusic : configDataYunShanEntryInfo.SpBackgroundMusic);
			if (!empty.IsNullOrWhitespace())
			{
				AudioPlayUtility.PlayBackGroundMusic(empty);
			}
		}
	}

	public void PlayBgMusicForTest(int p1)
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(YunShanBigMapUIUtil.GetCurActivityEntryId());
		if (configDataYunShanEntryInfo != null)
		{
			string empty = string.Empty;
			empty = ((p1 < configDataYunShanEntryInfo.SpBGUnlockEventId) ? ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_standAreaId).BackgroundMusic : configDataYunShanEntryInfo.SpBackgroundMusic);
			if (!empty.IsNullOrWhitespace())
			{
				AudioPlayUtility.PlayBackGroundMusic(empty);
			}
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}

	private void OnShowProcessEnd()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.HasAreaUnlock))
		{
			int num = m_storyAreaList.IndexOf(m_curProcessStoryAreaId);
			int p = (m_storyAreaList.IsIndexValid(num - 1) ? m_storyAreaList.get_Item(num - 1) : m_curProcessStoryAreaId);
			m_mainCtrl.MoveScreenToPointsCenter(m_curProcessStoryAreaId, p, null);
		}
	}

	private void PlayAreaUnlockEffect()
	{
		List<int> mapListRedPoint = YunShanBigMapUIUtil.GetMapListRedPoint(YunShanBigMapUIUtil.AreaUnlockRedPointParam);
		mapListRedPoint.Add(m_curProcessStoryAreaId);
		YunShanBigMapUIUtil.SetMapListRedPoint(YunShanBigMapUIUtil.AreaUnlockRedPointParam, mapListRedPoint);
		Action action = () =>
		{
			EnableUIInput(p1: false, p2: true);
			m_mainCtrl.PlayAreaUnlock(m_curProcessStoryAreaId, m_storyAreaList, () =>
			{
				m_standAreaId = m_curProcessStoryAreaId;
				StartUpdatePipeLine();
				EnableUIInput(p1: true, p2: true);
				OnGoButtonClick(null);
			});
		};
		int preAreaIdIndex = m_storyAreaList.IndexOf(m_curProcessStoryAreaId) - 1;
		if (!m_storyAreaList.IsIndexValid(preAreaIdIndex))
		{
			return;
		}
		if (m_storyAreaList.get_Item(preAreaIdIndex) != m_standAreaId)
		{
			MoveStandPoint(m_storyAreaList.get_Item(preAreaIdIndex), () =>
			{
				m_standAreaId = m_storyAreaList.get_Item(preAreaIdIndex);
				m_mainCtrl.UpdatePanel(m_standAreaId, m_mapLastShowAreaId);
			}, action);
		}
		else
		{
			action();
		}
	}

	private void MoveStandPoint(int p1, Action p2, Action p3 = null)
	{
		if (m_standAreaId != p1)
		{
			EnableUIInput(p1: false, p2: true);
			m_mainCtrl.MoveStandPoint(p1, p2, p3);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom && uIIntentCustom.GetStructParam<bool>(ParamKey_ShowTitle))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ShowTitle);
			uIIntentCustom.SetParam(ParamKey_ShowTitle, false);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
