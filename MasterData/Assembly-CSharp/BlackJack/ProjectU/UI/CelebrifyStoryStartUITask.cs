using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryStartUITask(string _1) : UITask(typeof(CelebrifyStoryStartUITask).Name)
{
	public const string m_gameStageKey = "GameStageKey";

	public const string m_isContinueKey = "IsContinueKey";

	private CelebrifyStoryGameStage m_gameStage;

	private bool m_isContinue;

	private CelebrifyStoryStartUICtrl m_gameStartCtrl;

	private CelebrifyStoryPlayingUICtrl m_gamePlayingCtrl;

	private CelebrifyStoryGameOverUICtrl m_gameOverCtrl;

	private List<CelebrifyStoryOriginItemUICtrl> m_originsCtrlList = new List<CelebrifyStoryOriginItemUICtrl>();

	private List<int> m_originsIdList = new List<int>();

	private HashSet<int> m_unlockOriginIds = new HashSet<int>();

	public int m_maxOriginCount;

	private int m_entryId;

	private int m_sumInitPoints;

	private int m_remainingpoints;

	private Dictionary<int, int> m_props = new Dictionary<int, int>
	{
		{ 1, 0 },
		{ 2, 0 },
		{ 3, 0 },
		{ 4, 0 },
		{ 5, 0 }
	};

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CelebrifyStoryGameUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/LiBai_ABS/LibaiPlayUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CelebrifyStoryGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CelebrifyStoryStartUICtrl"),
			m_ctrlName = "CelebrifyStoryStartUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CelebrifyStoryGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CelebrifyStoryPlayingUICtrl"),
			m_ctrlName = "CelebrifyStoryPlayingUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CelebrifyStoryGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CelebrifyStoryGameOverUICtrl"),
			m_ctrlName = "CelebrifyStoryGameOverUICtrl"
		}
	};

	private CelebrityStoryEntryInfo m_entryinfo => GameStaticVar.gamePlayer._0024lLD();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CelebrifyStoryStartUITask StartUITask(UIIntent _1, CelebrifyStoryGameStage _1 = CelebrifyStoryGameStage.Start)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CelebrifyStoryStartUITask).Name);
		uIIntentReturnable.SetParam("GameStageKey", _1);
		if (_1 == CelebrifyStoryGameStage.Playing)
		{
			uIIntentReturnable.SetParam("IsContinueKey", true);
		}
		else
		{
			uIIntentReturnable.SetParam("IsContinueKey", false);
		}
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CelebrifyStoryStartUITask result))
		{
			Debug.LogError("start CelebrifyStoryStartUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(CelebrifyStoryStartUITask).Name, _1: false) is CelebrifyStoryStartUITask celebrifyStoryStartUITask)
		{
			celebrifyStoryStartUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_gameStage = uIIntentCustom.GetStructParam<CelebrifyStoryGameStage>("GameStageKey");
			m_isContinue = uIIntentCustom.GetStructParam<bool>("IsContinueKey");
		}
		m_entryId = GameStaticVar.gamePlayer._0024KLD();
		List<ConfigDataCelebrifyStoryOriginInfo> list = GameStaticVar.gamePlayer._0024JLD(m_entryId);
		list.Sort((ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2, ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo) =>
		{
			int num = configDataCelebrifyStoryOriginInfo.Rarity.CompareTo(configDataCelebrifyStoryOriginInfo2.Rarity);
			return (num != 0) ? num : configDataCelebrifyStoryOriginInfo2.ID.CompareTo(configDataCelebrifyStoryOriginInfo.ID);
		});
		foreach (ConfigDataCelebrifyStoryOriginInfo item in list)
		{
			m_unlockOriginIds.Add(item.ID);
		}
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(m_entryId);
		m_maxOriginCount = configDataCelebrifyStoryEntryInfo.OriginNumMax;
		m_sumInitPoints = configDataCelebrifyStoryEntryInfo.InitOrginPoints + GameStaticVar.gamePlayer._0024kLD(m_entryId);
		m_remainingpoints = m_sumInitPoints;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_gameStartCtrl != null)
		{
			m_gameStartCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
			m_gameStartCtrl.EventOnGameStartBtnClick -= OnGameStartBtnClick;
			m_gameStartCtrl.EventOnRandomBtnClick -= OnRandomBtnClick;
			m_gameStartCtrl.EventOnOriginSelectBtnClick -= OnOriginBtnClick;
			m_gameStartCtrl.EventOnAddOneBtnClick -= OnAddOnePointBtnClick;
			m_gameStartCtrl.EventOnAddTenBtnClick -= OnAddTenPointBtnClick;
			m_gameStartCtrl.EventOnSubOneBtnClick -= OnSubOnePointBtnClick;
		}
		if (m_gamePlayingCtrl != null)
		{
			m_gamePlayingCtrl.EventOnGameNextYearBtnClick -= OnNextYearBtnClick;
		}
		if (m_gameOverCtrl != null)
		{
			m_gameOverCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
			m_gameOverCtrl.EventOnShareBtnClick -= OnShareBtnClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		base.OnTick();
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

	private void AutomationInitUIControllers()
	{
		m_gameStartCtrl = m_uiCtrlArray[0] as CelebrifyStoryStartUICtrl;
		if (m_gameStartCtrl != null)
		{
			m_gameStartCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_gameStartCtrl.EventOnGameStartBtnClick += OnGameStartBtnClick;
			m_gameStartCtrl.EventOnRandomBtnClick += OnRandomBtnClick;
			m_gameStartCtrl.EventOnOriginSelectBtnClick += OnOriginBtnClick;
			m_gameStartCtrl.EventOnAddOneBtnClick += OnAddOnePointBtnClick;
			m_gameStartCtrl.EventOnAddTenBtnClick += OnAddTenPointBtnClick;
			m_gameStartCtrl.EventOnSubOneBtnClick += OnSubOnePointBtnClick;
			m_gameStartCtrl.m_originsIdList = m_originsIdList;
		}
		m_gamePlayingCtrl = m_uiCtrlArray[1] as CelebrifyStoryPlayingUICtrl;
		if (m_gamePlayingCtrl != null)
		{
			m_gamePlayingCtrl.EventOnGameNextYearBtnClick += OnNextYearBtnClick;
		}
		m_gameOverCtrl = m_uiCtrlArray[2] as CelebrifyStoryGameOverUICtrl;
		if (m_gameOverCtrl != null)
		{
			m_gameOverCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_gameOverCtrl.EventOnShareBtnClick += OnShareBtnClick;
			m_gameOverCtrl.m_unlockOriginIds = new HashSet<int>(m_unlockOriginIds);
		}
	}

	protected override void UpdateView()
	{
		if (m_gameStartCtrl == null)
		{
			Debug.LogError("CelebrifyStoryGame Ctrl Error");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_gameStartCtrl.CreateShowUIProcess(_1: true));
		}
		PlayUIProcess(m_gameStartCtrl.CreateGameStageUIProcess(m_gameStage));
		if (m_gameStage == CelebrifyStoryGameStage.Start)
		{
			m_gameStartCtrl.UpdateView(m_unlockOriginIds, m_props, m_remainingpoints);
		}
		else if (m_gameStage == CelebrifyStoryGameStage.Playing)
		{
			m_gamePlayingCtrl.UpdateView(m_isContinue);
			m_isContinue = false;
		}
		else if (m_gameStage == CelebrifyStoryGameStage.GameOver)
		{
			m_gameOverCtrl.m_eventDescDict = m_gamePlayingCtrl.m_eventDescDict;
			m_gameOverCtrl.UpdateView();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		if (m_gameStage == CelebrifyStoryGameStage.Playing && !m_gamePlayingCtrl.m_isEnd)
		{
			MessageBox.Show(StringTableId.StringTableId_CelebrifyStoryQuitGameTip.GetString(), QuitGame, null);
		}
		else
		{
			QuitGame();
		}
	}

	private void QuitGame()
	{
		if (m_gameStage == CelebrifyStoryGameStage.Playing && !m_gamePlayingCtrl.m_isEnd)
		{
			new CelebrityStoryCancelReqNetTask(m_entryId).Send(delegate
			{
				PlayUIProcess(m_gameStartCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
				{
					Stop();
					ReturnPrevUITask();
				});
			});
		}
		else
		{
			PlayUIProcess(m_gameStartCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
			{
				Stop();
				ReturnPrevUITask();
			});
		}
	}

	private void OnGameStartBtnClick()
	{
		if (m_remainingpoints > 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CelebrifyStoryOriginTip.GetString());
			return;
		}
		GameStaticVar.gamePlayer._0024iLD(m_entryId, m_originsIdList.ToList(), m_props, out var );
		if ( != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo();
		}
		else if (m_remainingpoints > 0 || m_originsIdList.Count < m_maxOriginCount)
		{
			m_gamePlayingCtrl.m_lastEventId = -1;
			MessageBox.Show(StringTableId.StringTableId_CelebrifyStoryRemainingPoint.GetString(), SendCelebrityStoryStartReqNetTask, null);
		}
		else
		{
			SendCelebrityStoryStartReqNetTask();
		}
	}

	private void SendCelebrityStoryStartReqNetTask()
	{
		new CelebrityStoryStartReqNetTask(m_entryId, m_originsIdList, m_props).Send((CelebrityStoryStartReqNetTask celebrityStoryStartReqNetTask) =>
		{
			if (celebrityStoryStartReqNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(celebrityStoryStartReqNetTask.Result);
			}
			else
			{
				m_gamePlayingCtrl.m_oldProps = new Dictionary<int, int>(m_props);
				m_gamePlayingCtrl.CorrectionStartOldPorp(m_originsIdList);
				m_gameStage = CelebrifyStoryGameStage.Playing;
				StartUpdatePipeLine();
			}
		});
	}

	private void OnOriginBtnClick(UIControllerBase _1)
	{
		CelebrifyStoryOriginItemUICtrl celebrifyStoryOriginItemUICtrl = _1 as CelebrifyStoryOriginItemUICtrl;
		if (celebrifyStoryOriginItemUICtrl == null)
		{
			Debug.LogError("OnOriginBtnClick originCtrl Is Null");
			return;
		}
		ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(celebrifyStoryOriginItemUICtrl.m_Id);
		if (!celebrifyStoryOriginItemUICtrl.m_lockState)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<int> list = new List<int>();
			foreach (int conflictId in configDataCelebrifyStoryOriginInfo.ConflictIds)
			{
				foreach (int originsId in m_originsIdList)
				{
					if (!list.Contains(originsId))
					{
						ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(originsId);
						if (configDataCelebrifyStoryOriginInfo2.ConflictIds.Contains(conflictId))
						{
							list.Add(originsId);
							stringBuilder.Append(configDataCelebrifyStoryOriginInfo2.OriginName);
							stringBuilder.Append("、");
						}
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Length--;
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CelebrifyStoryConflictIdTip.GetString(), stringBuilder.ToString()));
			}
			else
			{
				Debug.LogError("No ConflictId For OriginID:" + celebrifyStoryOriginItemUICtrl.m_Id);
			}
			return;
		}
		if (celebrifyStoryOriginItemUICtrl.m_selectState)
		{
			int num = m_originsCtrlList.IndexOf(celebrifyStoryOriginItemUICtrl);
			if (num >= 0)
			{
				m_originsCtrlList.get_Item(num).SetSelectState(_1: false);
				m_originsIdList.Remove(m_originsCtrlList.get_Item(num).m_Id);
				m_originsCtrlList.RemoveAt(num);
			}
		}
		else
		{
			m_originsCtrlList.Add(celebrifyStoryOriginItemUICtrl);
			m_originsIdList.Add(celebrifyStoryOriginItemUICtrl.m_Id);
			celebrifyStoryOriginItemUICtrl.SetSelectState(_1: true);
			if (m_originsCtrlList.Count > m_maxOriginCount)
			{
				CelebrifyStoryOriginItemUICtrl celebrifyStoryOriginItemUICtrl2 = m_originsCtrlList.get_Item(0);
				celebrifyStoryOriginItemUICtrl2.SetSelectState(_1: false);
				m_originsCtrlList.RemoveAt(0);
				m_originsIdList.RemoveAt(0);
				m_gameStartCtrl.SetOriginLockState(celebrifyStoryOriginItemUICtrl2);
				ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo3 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(celebrifyStoryOriginItemUICtrl2.m_Id);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CelebrifyStoryRemoveOriginTip.GetString(), configDataCelebrifyStoryOriginInfo3.OriginName));
			}
		}
		m_gameStartCtrl.SetOriginLockState(celebrifyStoryOriginItemUICtrl);
		m_gameStartCtrl.SetSelectOriginNum(m_originsIdList, m_maxOriginCount);
	}

	private void OnRandomBtnClick()
	{
		m_props = CelebrifyStoryUtility.SplitPoint(m_entryId);
		m_remainingpoints = 0;
		m_gameStartCtrl.UpdatePropsItem(m_props, m_remainingpoints);
		m_originsCtrlList.Clear();
		m_originsIdList.Clear();
		List<int> list = new List<int>(m_unlockOriginIds);
		List<int> list2 = new List<int>();
		Random random = new Random();
		while (list2.Count < m_maxOriginCount)
		{
			int index = random.Next(0, list.Count);
			int num = list.get_Item(index);
			ConfigDataCelebrifyStoryOriginInfo originConf = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(num);
			if (originConf == null)
			{
				Debug.LogError("OnRandomBtnClick Error OriginId" + num);
				return;
			}
			list.Remove(num);
			list2.Add(num);
			if (originConf.ConflictIds.Count == 0)
			{
				continue;
			}
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(list.get_Item(num2)).ConflictIds.Any((int item) => originConf.ConflictIds.Contains(item)))
				{
					list.RemoveAt(num2);
				}
			}
		}
		m_gameStartCtrl.SetOriginCtrlOnClick(list2);
	}

	private void OnAddOnePointBtnClick(CelebrifyStoryOriginPropType _1)
	{
		if (m_props != null && m_props.ContainsKey((int)_1))
		{
			int num = int.MaxValue;
			OriginPropMaxInfo originPropMaxInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(m_entryId).InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo2) => originPropMaxInfo2.Prop == _1);
			if (originPropMaxInfo != null)
			{
				num = originPropMaxInfo.MaxVal;
			}
			int num2 = m_props.get_Item((int)_1) + 1;
			if (m_remainingpoints >= 1 && num2 <= num)
			{
				m_props.get_Item((int)_1)++;
				m_remainingpoints--;
				m_gameStartCtrl.UpdatePropsItem(m_props, m_remainingpoints);
			}
		}
	}

	private void OnAddTenPointBtnClick(CelebrifyStoryOriginPropType _1)
	{
		if (m_props != null && m_props.ContainsKey((int)_1))
		{
			int num = int.MaxValue;
			OriginPropMaxInfo originPropMaxInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(m_entryId).InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo2) => originPropMaxInfo2.Prop == _1);
			if (originPropMaxInfo != null)
			{
				num = originPropMaxInfo.MaxVal;
			}
			int num2 = Math.Min(10, Math.Min(m_remainingpoints, num - m_props.get_Item((int)_1)));
			if (num2 != 0)
			{
				m_props.get_Item((int)_1) += num2;
				m_remainingpoints -= num2;
				m_gameStartCtrl.UpdatePropsItem(m_props, m_remainingpoints);
			}
		}
	}

	private void OnSubOnePointBtnClick(CelebrifyStoryOriginPropType _1)
	{
		if (m_props != null && m_props.ContainsKey((int)_1) && m_props.get_Item((int)_1) > 0)
		{
			m_props.get_Item((int)_1)--;
			m_remainingpoints++;
			m_gameStartCtrl.UpdatePropsItem(m_props, m_remainingpoints);
		}
	}

	private void OnNextYearBtnClick()
	{
		if (m_gamePlayingCtrl.m_isEnd)
		{
			m_gameStage = CelebrifyStoryGameStage.GameOver;
			StartUpdatePipeLine();
			return;
		}
		m_gamePlayingCtrl.m_oldProps = new Dictionary<int, int>(m_entryinfo.CurGameInfo.CelebrityProps);
		new CelebrityStoryNextYearReqNetTask(m_entryId).Send((CelebrityStoryNextYearReqNetTask celebrityStoryNextYearReqNetTask) =>
		{
			if (celebrityStoryNextYearReqNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(celebrityStoryNextYearReqNetTask.Result);
			}
			else
			{
				m_gamePlayingCtrl.UpdateView(m_isContinue);
			}
		});
	}

	private void OnShareBtnClick()
	{
		if (m_gameStage == CelebrifyStoryGameStage.GameOver)
		{
			ShareUITask.StartTask(null, null, ShareStart, null, ShareEnd);
		}
	}

	private void ShareStart()
	{
		m_gameOverCtrl.ShareToShow(_1: false);
	}

	private void ShareEnd(int _1)
	{
		m_gameOverCtrl.ShareToShow(_1: true);
	}
}
