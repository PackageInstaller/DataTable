using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CrosswordMapUITask(string p1) : UITask(typeof(CrosswordMapUITask).Name)
{
	public class WordInsInfo
	{
		private int m_index;

		private int m_wordId;

		private bool m_unlock;

		private int m_belongLevelId;

		public int Index => m_index;

		public int WordId => m_wordId;

		public bool Unlock => m_unlock;

		public int BelongLevelId => m_belongLevelId;

		public WordInsInfo(int p1, int p2, bool p3)
		{
			m_index = -1;
			m_wordId = p1;
			m_unlock = p3;
			m_belongLevelId = p2;
		}

		public void SetIndex(int p1)
		{
			m_index = p1;
		}
	}

	protected enum PipeLineStateMaskType
	{
		SaveAnswerInfo
	}

	private static string ParamKey_ActivityId = "ActivityId";

	private static string ParamKey_MapId = "MapId";

	private int m_activityId;

	private int m_mapId;

	private int m_draggingIndex;

	private int m_maxRewardCount;

	private CrosswordMapUIController m_mainCtrl;

	private int m_selectNodeId;

	private List<ConfigDataCrosswordAnswerInfo> m_answerInfoList = new List<ConfigDataCrosswordAnswerInfo>();

	private List<int> m_rightAnswerIdList = new List<int>();

	private List<WordInsInfo> m_allWordIdList = new List<WordInsInfo>();

	private List<CrosswordAnswerInfo> m_answerNodeInfoList = new List<CrosswordAnswerInfo>();

	private List<CrosswordAnswerInfo> m_fixedNodeInfoList = new List<CrosswordAnswerInfo>();

	private List<CrosswordAnswerInfo> m_rightNodeInfoList = new List<CrosswordAnswerInfo>();

	private List<CrosswordAnswerInfo> m_compAnswerNodeInfoList = new List<CrosswordAnswerInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CrosswordMapUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/TianZiBookUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CrosswordMapUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordMapUIController"),
			m_ctrlName = "CrosswordMapUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CrosswordMapUITask StartUITask(UIIntent p1, int p2, int p3, Action<bool> p4)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CrosswordMapUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, p2);
		uIIntentReturnable.SetParam(ParamKey_MapId, p3);
		CrosswordMapUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as CrosswordMapUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordMapUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_wordDicPanelCloseButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardPanelButton", null);
			m_mainCtrl.EventOnItemClick -= OnNodeItemClick;
			m_mainCtrl.EventOnDicItemClick -= OnDicItemClick;
			m_mainCtrl.EventOnItemDragStart -= OnWordDragStart;
			m_mainCtrl.EventOnItemDragging -= OnWordDragging;
			m_mainCtrl.EventOnItemDragEnd -= OnWordDragEnd;
			m_mainCtrl.EventOnWordDicPanelClose -= OnWordDicPanelCloseButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CrosswordMapUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_wordDicPanelCloseButton", OnWordDicPanelCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardPanelButton", OnRewardPanelButtonClick);
			m_mainCtrl.EventOnItemClick += OnNodeItemClick;
			m_mainCtrl.EventOnDicItemClick += OnDicItemClick;
			m_mainCtrl.EventOnItemDragStart += OnWordDragStart;
			m_mainCtrl.EventOnItemDragging += OnWordDragging;
			m_mainCtrl.EventOnItemDragEnd += OnWordDragEnd;
			m_mainCtrl.EventOnWordDicPanelClose += OnWordDicPanelCloseButtonClick;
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
			m_answerInfoList.Clear();
			m_allWordIdList.Clear();
			m_answerNodeInfoList.Clear();
			m_fixedNodeInfoList.Clear();
			foreach (ConfigDataCrosswordAnswerInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordAnswerInfo().Values)
			{
				if (value.MapId == m_mapId)
				{
					m_answerInfoList.Add(value);
				}
			}
			foreach (int defaultUnlockWord in ConfigDataLoader.Instance.GetConfigDataCrosswordMapInfo(m_mapId).DefaultUnlockWordList)
			{
				m_allWordIdList.Add(new WordInsInfo(defaultUnlockWord, 0, p3: true));
			}
			foreach (ConfigDataCrosswordLevelInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataCrosswordLevelInfo().Values)
			{
				if (value2.MapId != m_mapId)
				{
					continue;
				}
				foreach (CrosswordUnlockInfo unlockWord in value2.UnlockWordList)
				{
					bool p = GameStaticVar.gamePlayer._0024yKd(unlockWord.AchieveId);
					m_allWordIdList.Add(new WordInsInfo(unlockWord.Word1, value2.ID, p));
					m_allWordIdList.Add(new WordInsInfo(unlockWord.Word2, value2.ID, p));
				}
			}
			m_allWordIdList.Sort((WordInsInfo wordInsInfo, WordInsInfo wordInsInfo2) =>
			{
				ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(wordInsInfo.WordId);
				ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo2 = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(wordInsInfo2.WordId);
				return (configDataCrosswordDictionaryInfo.Sort != configDataCrosswordDictionaryInfo2.Sort) ? (configDataCrosswordDictionaryInfo.Sort - configDataCrosswordDictionaryInfo2.Sort) : (wordInsInfo.WordId - wordInsInfo2.WordId);
			});
			for (int num = 0; num < m_allWordIdList.Count; num++)
			{
				m_allWordIdList.get_Item(num).SetIndex(num);
			}
			foreach (ConfigDataCrosswordMapNodeInfo value3 in ConfigDataLoader.Instance.GetAllConfigDataCrosswordMapNodeInfo().Values)
			{
				if (value3.MapId == m_mapId)
				{
					if (value3.WordId == 0)
					{
						m_answerNodeInfoList.Add(new CrosswordAnswerInfo
						{
							PosX = value3.PosX,
							PosY = value3.PosY,
							WordId = -1
						});
					}
					else
					{
						m_fixedNodeInfoList.Add(new CrosswordAnswerInfo
						{
							PosX = value3.PosX,
							PosY = value3.PosY,
							WordId = -1
						});
					}
				}
			}
			List<CrosswordAnswerInfo> list = ((LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic != null && LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic.ContainsKey(m_mapId)) ? LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic.get_Item(m_mapId) : null);
			HashSet<int> hashSet = new HashSet<int>();
			if (list == null)
			{
				foreach (ConfigDataCrosswordAnswerInfo answerInfo in m_answerInfoList)
				{
					if (!CrosswordUtil.IsAnswerComp(answerInfo.ID))
					{
						continue;
					}
					foreach (CrosswordAnswerInfo answer in answerInfo.AnswerList)
					{
						CrosswordAnswerInfo answerNodeInfo = GetAnswerNodeInfo(answer.PosX, answer.PosY);
						if (answerNodeInfo == null)
						{
							continue;
						}
						for (int num2 = 0; num2 < m_allWordIdList.Count; num2++)
						{
							if (m_allWordIdList.get_Item(num2).WordId == answer.WordId && !hashSet.Contains(num2))
							{
								hashSet.Add(num2);
								answerNodeInfo.WordId = num2;
								break;
							}
						}
					}
				}
			}
			else
			{
				foreach (CrosswordAnswerInfo item in list)
				{
					CrosswordAnswerInfo answerNodeInfo2 = GetAnswerNodeInfo(item.PosX, item.PosY);
					if (answerNodeInfo2 != null && item.WordId >= 0 && !hashSet.Contains(item.WordId))
					{
						hashSet.Add(item.WordId);
						answerNodeInfo2.WordId = item.WordId;
					}
				}
			}
			m_draggingIndex = -1;
			ConfigDataProgressRewardInfo progressRewardInfo = CrosswordUtil.GetProgressRewardInfo();
			if (progressRewardInfo != null)
			{
				m_maxRewardCount = progressRewardInfo.Progress.Count;
			}
			m_selectNodeId = 0;
		}
		m_rightAnswerIdList.Clear();
		m_rightNodeInfoList.Clear();
		m_compAnswerNodeInfoList.Clear();
		foreach (ConfigDataCrosswordAnswerInfo answerInfo2 in m_answerInfoList)
		{
			bool flag = true;
			bool flag2 = true;
			List<CrosswordAnswerInfo> list2 = new List<CrosswordAnswerInfo>();
			foreach (CrosswordAnswerInfo answer2 in answerInfo2.AnswerList)
			{
				CrosswordAnswerInfo fixNodeInfo = GetFixNodeInfo(answer2.PosX, answer2.PosY);
				if (fixNodeInfo != null)
				{
					list2.Add(fixNodeInfo);
					continue;
				}
				CrosswordAnswerInfo answerNodeInfo3 = GetAnswerNodeInfo(answer2.PosX, answer2.PosY);
				if (answerNodeInfo3 == null || answerNodeInfo3.WordId < 0 || m_allWordIdList.get_Item(answerNodeInfo3.WordId).WordId != answer2.WordId)
				{
					flag = false;
				}
				if (answerNodeInfo3 == null || answerNodeInfo3.WordId < 0)
				{
					flag2 = false;
				}
				list2.Add(answerNodeInfo3);
			}
			if (flag)
			{
				m_rightNodeInfoList.AddRange(list2);
				m_rightAnswerIdList.Add(answerInfo2.ID);
			}
			if (flag2)
			{
				m_compAnswerNodeInfoList.AddRange(list2);
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return m_currPipeLineCtx.m_isInitPipeLine;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Tianzi/UI_Tianzi_hou_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Tianzi/UI_Tianzi_qian_Graphic_Prefab.prefab" };
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			foreach (WordInsInfo allWordId in m_allWordIdList)
			{
				list.Add(allWordId.WordId);
				if (allWordId.Unlock)
				{
					list2.Add(allWordId.Index);
				}
			}
			m_mainCtrl.InitPanel(m_mapId, list, list2, m_answerNodeInfoList);
		}
		m_mainCtrl.UpdateCompCount(m_rightAnswerIdList.Count, m_maxRewardCount);
		m_mainCtrl.UpdateMap(m_answerNodeInfoList, m_rightNodeInfoList, m_compAnswerNodeInfoList, m_draggingIndex, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		m_mainCtrl.UpdateDicPanel(m_answerNodeInfoList, m_rightNodeInfoList, m_compAnswerNodeInfoList, m_draggingIndex);
		if (m_draggingIndex >= 0)
		{
			m_mainCtrl.UpdateDragItem(m_draggingIndex);
		}
		else
		{
			m_mainCtrl.HideDragItem();
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateViewBeforeClearContext()
	{
		base.PostUpdateViewBeforeClearContext();
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SaveAnswerInfo))
		{
			return;
		}
		CrosswordAnswerCompNetTask crosswordAnswerCompNetTask = new CrosswordAnswerCompNetTask(m_mapId, m_rightAnswerIdList);
		crosswordAnswerCompNetTask.EventOnStop += (Task p1) =>
		{
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateCompCount(m_rightAnswerIdList.Count, m_maxRewardCount);
			}
		};
		crosswordAnswerCompNetTask.Start();
		Dictionary<int, List<CrosswordAnswerInfo>> dictionary = LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic;
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, List<CrosswordAnswerInfo>>();
		}
		if (dictionary.ContainsKey(m_mapId))
		{
			dictionary.get_Item(m_mapId).Clear();
		}
		else
		{
			dictionary.set_Item(m_mapId, new List<CrosswordAnswerInfo>());
		}
		foreach (CrosswordAnswerInfo answerNodeInfo in m_answerNodeInfoList)
		{
			dictionary.get_Item(m_mapId).Add(answerNodeInfo);
		}
		LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic = dictionary;
		LocalUserConfig.Instance.Save();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMapUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMapUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Crossword);
	}

	private void OnWordDicPanelCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMapUITask.OnWordDicPanelCloseButtonClick");
		if (m_draggingIndex == -1 && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SaveAnswerInfo))
		{
			m_mainCtrl.ShowOrCloseDicPanel(p1: false, p2: false);
		}
	}

	private void OnRewardPanelButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMapUITask.OnRewardPanelButtonClick");
		if (!CrosswordUtil.IsRewardPanelOpen(p1: true))
		{
			return;
		}
		CrosswordRewardUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnNodeItemClick(int p1)
	{
		Debug.Log("CrosswordMapUITask.OnNodeItemClick");
		m_selectNodeId = p1;
		m_mainCtrl.ShowOrCloseDicPanel(p1: true, p2: false, p1);
	}

	private void OnDicItemClick(int p1)
	{
		Debug.Log("CrosswordMapUITask.OnDicItemClick");
		if (m_selectNodeId == 0 || !CheckWordValid(p1))
		{
			return;
		}
		ConfigDataCrosswordMapNodeInfo nodeConfig = ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(m_selectNodeId);
		CrosswordAnswerInfo crosswordAnswerInfo = null;
		foreach (CrosswordAnswerInfo rightNodeInfo in m_rightNodeInfoList)
		{
			if (rightNodeInfo.WordId == p1 || (rightNodeInfo.PosX == nodeConfig.PosX && rightNodeInfo.PosY == nodeConfig.PosY))
			{
				crosswordAnswerInfo = rightNodeInfo;
				break;
			}
		}
		Action action = () =>
		{
			foreach (CrosswordAnswerInfo answerNodeInfo in m_answerNodeInfoList)
			{
				if (answerNodeInfo.PosX == nodeConfig.PosX && answerNodeInfo.PosY == nodeConfig.PosY)
				{
					if (answerNodeInfo.WordId == p1)
					{
						answerNodeInfo.WordId = -1;
					}
					else
					{
						answerNodeInfo.WordId = p1;
					}
				}
				else if (answerNodeInfo.WordId == p1)
				{
					answerNodeInfo.WordId = -1;
				}
			}
			OnDragEnd();
		};
		if (crosswordAnswerInfo != null)
		{
			MessageBox.Show(StringTableId.StringTableId_CrosswordRemoveWordTip, () =>
			{
				action();
			}, () =>
			{
			});
		}
		else
		{
			action();
		}
	}

	private void OnWordDragStart(int p1)
	{
		Debug.Log("CrosswordMapUITask.OnWordDragStart");
		if (CheckWordValid(p1))
		{
			m_draggingIndex = p1;
			StartUpdateView();
		}
	}

	private void OnWordDragging(Vector2 p1)
	{
		if (m_draggingIndex >= 0)
		{
			m_mainCtrl.UpdateDragItemPos(p1);
		}
	}

	private void OnWordDragEnd(Vector2 p1)
	{
		Debug.Log("CrosswordMapUITask.OnWordDragEnd");
		if (m_draggingIndex < 0)
		{
			return;
		}
		CrosswordMapNodeItemUIController dragCrashItem = m_mainCtrl.GetDragCrashItem(p1);
		ConfigDataCrosswordMapNodeInfo nodeConfig = ((dragCrashItem != null) ? ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(dragCrashItem.NodeId) : null);
		CrosswordAnswerInfo crosswordAnswerInfo = null;
		foreach (CrosswordAnswerInfo rightNodeInfo in m_rightNodeInfoList)
		{
			if (rightNodeInfo.WordId == m_draggingIndex || (nodeConfig != null && rightNodeInfo.PosX == nodeConfig.PosX && rightNodeInfo.PosY == nodeConfig.PosY))
			{
				crosswordAnswerInfo = rightNodeInfo;
				break;
			}
		}
		Action action = () =>
		{
			if (nodeConfig != null)
			{
				foreach (CrosswordAnswerInfo answerNodeInfo in m_answerNodeInfoList)
				{
					if (answerNodeInfo.PosX == nodeConfig.PosX && answerNodeInfo.PosY == nodeConfig.PosY)
					{
						if (answerNodeInfo.WordId == m_draggingIndex)
						{
							answerNodeInfo.WordId = -1;
						}
						else
						{
							answerNodeInfo.WordId = m_draggingIndex;
						}
					}
					else if (answerNodeInfo.WordId == m_draggingIndex)
					{
						answerNodeInfo.WordId = -1;
					}
				}
			}
			else
			{
				foreach (CrosswordAnswerInfo answerNodeInfo2 in m_answerNodeInfoList)
				{
					if (answerNodeInfo2.WordId == m_draggingIndex)
					{
						answerNodeInfo2.WordId = -1;
					}
				}
			}
			OnDragEnd();
		};
		if (crosswordAnswerInfo != null)
		{
			MessageBox.Show(StringTableId.StringTableId_CrosswordRemoveWordTip, () =>
			{
				action();
			}, OnDragEnd);
		}
		else
		{
			action();
		}
	}

	private bool CheckWordValid(int p1)
	{
		if (p1 < 0 || p1 >= m_allWordIdList.Count)
		{
			return false;
		}
		if (!m_allWordIdList.get_Item(p1).Unlock)
		{
			if (CrosswordUtil.IsLevelUnlock(m_allWordIdList.get_Item(p1).BelongLevelId))
			{
				MessageBox.Show(StringTableId.StringTableId_CrosswordGetLockWordTip, () =>
				{
					CrosswordLevelUITask.StartUITask(m_currIntent, m_mapId, m_allWordIdList.get_Item(p1).BelongLevelId);
					Pause();
				}, () =>
				{
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CrosswordWordLockTip);
			}
			return false;
		}
		return true;
	}

	private void OnDragEnd()
	{
		ExecAfterTicks(() =>
		{
			EnablePipelineStateMask(PipeLineStateMaskType.SaveAnswerInfo);
			m_draggingIndex = -1;
			StartUpdatePipeLine();
		}, 1uL);
	}

	private CrosswordAnswerInfo GetAnswerNodeInfo(int p1, int p2)
	{
		foreach (CrosswordAnswerInfo answerNodeInfo in m_answerNodeInfoList)
		{
			if (answerNodeInfo.PosX == p1 && answerNodeInfo.PosY == p2)
			{
				return answerNodeInfo;
			}
		}
		return null;
	}

	private CrosswordAnswerInfo GetFixNodeInfo(int p1, int p2)
	{
		foreach (CrosswordAnswerInfo fixedNodeInfo in m_fixedNodeInfoList)
		{
			if (fixedNodeInfo.PosX == p1 && fixedNodeInfo.PosY == p2)
			{
				return fixedNodeInfo;
			}
		}
		return null;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityId = uIIntentCustom.GetStructParam<int>(ParamKey_ActivityId);
			m_mapId = uIIntentCustom.GetStructParam<int>(ParamKey_MapId);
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
