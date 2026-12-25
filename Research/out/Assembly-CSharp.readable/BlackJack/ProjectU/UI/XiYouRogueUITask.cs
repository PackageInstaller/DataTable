using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueUITask(string p1) : UITask(typeof(XiYouRogueUITask).Name)
{
	private static string ParamKey_FirstEnter = "FirstEnter";

	private XiYouRogueUIController m_mainCtrl;

	private XiYouRogueMapManagerUIController m_mapManagerCtrl;

	private XiyouGameInfo m_gameInfo;

	private List<int> m_canReachWayPointIdList = new List<int>();

	private bool m_isFirstEnter;

	private bool m_canTriggerEvent = true;

	private List<int> m_playVoiceLevelList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRoguelikeUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouRogueBGLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/XiYouJiSeries/Maps/XiYouJiSeries_Pata_ABS/XiYouJiSeries_Pata.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueUIController"),
			m_ctrlName = "XiYouRogueUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueMapManagerUIController"),
			m_ctrlName = "XiYouRogueMapManagerUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XiYouRogueUITask StartUITask(UIIntent p1, bool p2 = false, Action p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRogueUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_FirstEnter, p2);
		XiYouRogueUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3, p4) as XiYouRogueUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRogueUITask failed.");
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
		Stop();
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_cardStoreButton", null);
			m_mainCtrl.SetButtonClickListener("m_giveUpButton", null);
			m_mainCtrl.SetButtonClickListener("m_difficultyBtn", null);
		}
		if (m_mapManagerCtrl != null)
		{
			m_mapManagerCtrl.EventOnWayPointClick -= OnWayPointItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouRogueUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cardStoreButton", OnCardStoreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_giveUpButton", OnGiveUpButtonClick);
			m_mainCtrl.SetButtonClickListener("m_difficultyBtn", OnDifficultyButtonClick);
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_mapManagerCtrl = m_uiCtrlArray[1] as XiYouRogueMapManagerUIController;
		}
		if (m_mapManagerCtrl != null)
		{
			m_mapManagerCtrl.EventOnWayPointClick += OnWayPointItemClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			list.Add("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouDownListUIPrefab.prefab");
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_canTriggerEvent = true;
			m_gameInfo = GameStaticVar.gamePlayer._0024nbe();
			m_playVoiceLevelList.Clear();
			System.Random random = new System.Random(m_gameInfo.RandomSeed);
			int num = -1;
			while (num < m_gameInfo.MapInfo.WayPointGroupConfIdList.Count - 3)
			{
				int num2 = random.Next(3, 5);
				num += num2;
				m_playVoiceLevelList.Add(num);
			}
		}
		m_canReachWayPointIdList.Clear();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (m_gameInfo.SelectedWayPointIdxList.Count == 0)
		{
			int num3 = 0;
			foreach (int item3 in m_gameInfo.MapInfo.WayPointGroupConfIdList.get_Item(0))
			{
				_ = item3;
				m_canReachWayPointIdList.Add(num3);
				list.Add(num3);
				num3++;
			}
		}
		else
		{
			m_canReachWayPointIdList.Add((m_gameInfo.SelectedWayPointIdxList.Count - 1) * 100 + m_gameInfo.SelectedWayPointIdxList.Last());
			list.Add(m_gameInfo.SelectedWayPointIdxList.Last());
		}
		for (int i = Mathf.Max(0, m_gameInfo.SelectedWayPointIdxList.Count - 1); i < m_gameInfo.MapInfo.LinkInfoList.Count; i++)
		{
			list2.Clear();
			foreach (int item4 in m_gameInfo.MapInfo.LinkInfoList.get_Item(i))
			{
				int item = item4 >> 16;
				int num4 = item4 & 0xFFFF;
				if (list.Count == 0 || list.Contains(item))
				{
					int item2 = (i + 1) * 100 + num4;
					if (!m_canReachWayPointIdList.Contains(item2))
					{
						m_canReachWayPointIdList.Add(item2);
					}
					if (!list2.Contains(num4))
					{
						list2.Add(num4);
					}
				}
			}
			list.Clear();
			list.AddRange(list2);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mapManagerCtrl.CreateMap(m_gameInfo);
		}
		m_mainCtrl.UpdatePanel(m_gameInfo, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		m_mapManagerCtrl.UpdateMap(m_gameInfo, m_canReachWayPointIdList, m_isFirstEnter);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			WorldMapUtil.HideScene();
			if (!m_isFirstEnter)
			{
				m_mapManagerCtrl.SetMapPos(m_gameInfo.Level);
			}
			m_canTriggerEvent = false;
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_canTriggerEvent = true;
				PlayMapPreviewAni();
			});
		}
	}

	private XiyouMapInfo GetTestMapInfo()
	{
		return new XiyouMapInfo
		{
			WayPointGroupConfIdList = 
			{
				new List<int> { 1, 1 },
				new List<int> { 1, 1, 1, 1 },
				new List<int> { 1, 1, 1 },
				new List<int> { 1, 1, 1, 1, 1, 1 },
				new List<int> { 1, 1 },
				new List<int> { 1 }
			},
			LinkInfoList = 
			{
				new List<int>
				{
					GetLinkInfo(0, 0),
					GetLinkInfo(0, 1),
					GetLinkInfo(0, 2),
					GetLinkInfo(1, 3)
				},
				new List<int>
				{
					GetLinkInfo(0, 0),
					GetLinkInfo(1, 0),
					GetLinkInfo(1, 1),
					GetLinkInfo(2, 1),
					GetLinkInfo(2, 2),
					GetLinkInfo(3, 2)
				},
				new List<int>
				{
					GetLinkInfo(0, 0),
					GetLinkInfo(0, 1),
					GetLinkInfo(1, 2),
					GetLinkInfo(1, 3),
					GetLinkInfo(1, 4),
					GetLinkInfo(2, 5)
				},
				new List<int>
				{
					GetLinkInfo(0, 0),
					GetLinkInfo(1, 0),
					GetLinkInfo(2, 0),
					GetLinkInfo(3, 0),
					GetLinkInfo(4, 1),
					GetLinkInfo(5, 1)
				},
				new List<int>
				{
					GetLinkInfo(0, 0),
					GetLinkInfo(1, 0)
				}
			}
		};
	}

	private int GetLinkInfo(int p1, int p2)
	{
		return (p1 << 16) + p2;
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			WorldMapUtil.ShowScene();
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnGameEnd(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnGameEnd");
		if (GameStaticVar.gamePlayer._0024nbe() != null)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			XiYouRogueEnterUITask.StartUITask((m_currIntent as UIIntentReturnable).PrevTaskIntent, null, () =>
			{
				Stop();
				UIUtility.UITaskLoadAllResCompleted(typeof(XiYouRogueEnterUITask));
			});
		});
	}

	private void OnCardStoreButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnCardStoreButtonClick");
		XiYouCardShopUITask.StartUITask(m_currIntent);
	}

	private void OnCurrencyButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnCurrencyButtonClick");
	}

	private void OnDifficultyButtonClick(UIControllerBase p1)
	{
		XiYouRogueDifficultUITask.StartUITask(m_currIntent);
	}

	private void OnGiveUpButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnGiveUpButtonClick");
		MessageBox.Show(StringTableId.StringTableId_XiYouRogueGiveUpTip, () =>
		{
			XiYouRogueFinishGameNetTask xiYouRogueFinishGameNetTask = new XiYouRogueFinishGameNetTask();
			xiYouRogueFinishGameNetTask.EventOnStop += (Task task) =>
			{
				if (task is XiYouRogueFinishGameNetTask xiYouRogueFinishGameNetTask2)
				{
					if (xiYouRogueFinishGameNetTask2.IsNetworkError)
					{
						Debug.LogError("XiYouRogueFinishGameNetTask.IsNetworkError");
					}
					else if (xiYouRogueFinishGameNetTask2.Result == 0)
					{
						XiYouRoundResultUITask.StartTask(p1: false, () =>
						{
							OnGameEnd(null);
						}, xiYouRogueFinishGameNetTask2.GameInfo);
					}
				}
			};
			xiYouRogueFinishGameNetTask.Start();
		}, null);
	}

	private void OnWayPointItemClick(int p1, int p2, GameObject p3)
	{
		Debug.Log("XiYouRogueUITask.OnWayPointItemClick");
		XiYouRogueWayPointItemUIController component = p3.GetComponent<XiYouRogueWayPointItemUIController>();
		if (component == null)
		{
			return;
		}
		int level = component.Level;
		if (XiYouRogueUIUtil.IsGamePass() && level == m_gameInfo.MapInfo.WayPointGroupConfIdList.Count - 1)
		{
			TryTriggerEvent();
			return;
		}
		if (m_gameInfo.Level < level)
		{
			if (m_gameInfo.CurWayPoint != null && m_gameInfo.CurWayPoint.EventInfo.EventType == XiyouEventType.XiyouEventType_Shop)
			{
				if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.XiYouSkipEvent))
				{
					MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_XiYouRogueSkipEventTip), CompleteCurEvent, null, (bool flag) =>
					{
						MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.XiYouSkipEvent, !flag);
					}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
				}
				else
				{
					CompleteCurEvent();
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiYouRogueCompeleteEventTip);
			}
		}
		if (m_canReachWayPointIdList.Contains(level * 100 + p1) && m_gameInfo.Level == level)
		{
			if (m_gameInfo.CurWayPoint == null)
			{
				XiYouRogueWayPointTipUITask.StartUITask(m_currIntent, p1, p2, p3, OnWayPointGo);
			}
			else
			{
				TryTriggerEvent();
			}
		}
	}

	private void CompleteCurEvent()
	{
		XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask = new XiYouWayPointEventCompleteNetTask();
		xiYouWayPointEventCompleteNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask2)
			{
				if (xiYouWayPointEventCompleteNetTask2.IsNetworkError)
				{
					Debug.LogError("XiYouWayPointEventCompleteNetTask.IsNetworkError");
				}
				else if (xiYouWayPointEventCompleteNetTask2.Result == 0)
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.XiYouWayPointFinish);
				}
			}
		};
		xiYouWayPointEventCompleteNetTask.Start();
	}

	private void OnWayPointEventFinish()
	{
		if (m_playVoiceLevelList.Contains(m_gameInfo.Level))
		{
			XiYouRogueUIUtil.PlayEventVoice(3);
		}
		TryTriggerEvent();
	}

	private void TryTriggerEvent()
	{
		if (m_gameInfo.CurWayPoint != null && m_gameInfo.CurWayPoint.EventInfo != null)
		{
			if (m_gameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo { State: XiyouBattleEventInfo.EventState.BattleFinish })
			{
				CompleteCurEvent();
			}
			else
			{
				XiYouRogueUIUtil.OpenEventTask(m_currIntent, m_gameInfo.CurWayPoint.EventInfo);
			}
		}
		else if (m_gameInfo.Level > m_gameInfo.MapInfo.WayPointGroupConfIdList.Count - 1)
		{
			XiYouRoundResultUITask.StartTask(p1: true, () =>
			{
				OnGameEnd(null);
			}, m_gameInfo);
		}
		else
		{
			StartUpdatePipeLine();
		}
	}

	private void OnWayPointGo(int p1, int p2)
	{
		XiYouRogueSelectWayPointNetTask xiYouRogueSelectWayPointNetTask = new XiYouRogueSelectWayPointNetTask(p1);
		xiYouRogueSelectWayPointNetTask.EventOnStop += (Task task) =>
		{
			if (task is XiYouRogueSelectWayPointNetTask xiYouRogueSelectWayPointNetTask2)
			{
				if (xiYouRogueSelectWayPointNetTask2.IsNetworkError)
				{
					Debug.LogError("XiYouRogueSelectWayPointNetTask.IsNetworkError");
				}
				else if (xiYouRogueSelectWayPointNetTask2.Result == 0)
				{
					m_canTriggerEvent = false;
					EnableUIInput(p1: false, p2: false);
					m_mapManagerCtrl.PlayFirstEnterMapPreviewAni(-1, m_gameInfo.Level, () =>
					{
						EnableUIInput(p1: true, p2: true);
						m_canTriggerEvent = true;
						StartUpdatePipeLine();
						TryTriggerEvent();
					});
				}
			}
		};
		xiYouRogueSelectWayPointNetTask.Start();
	}

	private void OnBagItemChange()
	{
		StartUpdatePipeLine();
	}

	private void OnGetRewardAck(int p1, List<XiyouGetRewardReqParam> p2)
	{
		StartUpdatePipeLine();
	}

	private void PlayMapPreviewAni()
	{
		if (m_isFirstEnter)
		{
			m_canTriggerEvent = false;
			EnableUIInput(p1: false, p2: false);
			XiYouRogueUIUtil.PlayEventVoice(4);
			m_mapManagerCtrl.PlayFirstEnterMapPreviewAni(m_gameInfo.MapInfo.WayPointGroupConfIdList.Count - 1, 0, () =>
			{
				EnableUIInput(p1: true, p2: true);
				m_canTriggerEvent = true;
				m_isFirstEnter = false;
			});
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_isFirstEnter = uIIntentCustom.GetStructParam<bool>(ParamKey_FirstEnter);
		}
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.XiYouWayPointFinish, OnWayPointEventFinish);
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnBagItemChange);
		GameStaticVar.playerContext.EventOnXiyouWayPointGetRewardAck += OnGetRewardAck;
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.XiYouWayPointFinish, OnWayPointEventFinish);
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnBagItemChange);
		GameStaticVar.playerContext.EventOnXiyouWayPointGetRewardAck -= OnGetRewardAck;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LongJuDao");
	}
}
