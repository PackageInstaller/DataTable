using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIQuestTrack : UIEntityWindow
{
	protected class UIB_UIQuestTrack
	{
		public GameObject entityMark { get; protected set; }

		public GameObject questTrackItemPrefab { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("entityMark", out var value);
			entityMark = value;
			__binding.TryGetVariableValue<GameObject>("questTrackItemPrefab", out var value2);
			questTrackItemPrefab = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIQuestTrack",
		layer = EUILayer.Main,
		businessType = 1
	};

	private UIItemPool<UIN_QuestTargetSceneMark> _targetSceneMarkPool;

	private Dictionary<int, UIN_QuestTargetSceneMark> _activeMarks = new Dictionary<int, UIN_QuestTargetSceneMark>();

	private List<int> _expiredMark = new List<int>();

	private ListScrollAdapter<UIN_QuestTrackItem> _questTrackList;

	private List<int> _filteredList = new List<int>();

	private bool _needRefresh;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIQuestTrack ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIQuestTrack();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_questTrackList = InitListScroll<UIN_QuestTrackItem>(ui.questTrackItemPrefab, onRefreshQuestTrackListItem);
		_targetSceneMarkPool = InitPool<UIN_QuestTargetSceneMark>(ui.entityMark);
		isUpdate = true;
	}

	private void onRefreshQuestTrackListItem(UIN_QuestTrackItem item, int index)
	{
		item.Show(_filteredList.get_Item(index));
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshQuestTrackList();
	}

	private void RefreshQuestTrackList()
	{
		_filteredList.Clear();
		int num = 0;
		int num2 = 0;
		foreach (int trackQuestCid in GameDataCenter.PlayerData.quest.trackQuestCids)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(trackQuestCid);
			if (num == 0 && cfgQuest.Type == QuestType.Main)
			{
				num = trackQuestCid;
			}
			else if (num2 == 0 && cfgQuest.Type != QuestType.Main)
			{
				num2 = trackQuestCid;
			}
		}
		if (num > 0)
		{
			_filteredList.Add(num);
		}
		if (num2 > 0)
		{
			_filteredList.Add(num2);
		}
		_questTrackList.RefillCells(_filteredList.Count);
	}

	protected override void OnHide()
	{
		ClearAllMark();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.QuestTrackUpdate, OnTrackUpdate);
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestDataUpdate);
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnQuestAdd);
		uiMsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommit);
		uiMsgDispatcher.AddListener(MsgEventType.QuestGiveUp, OnQuestGiveUp);
		uiMsgDispatcher.AddListener(MsgEventType.Level_OccupationControlDefaultUI, OnOccupationChanged);
	}

	private void OnQuestGiveUp()
	{
		_needRefresh = true;
	}

	private void OnQuestCommit(List<int> cids)
	{
		_needRefresh = true;
	}

	private void OnQuestAdd(List<QuestPOD> arg1)
	{
		_needRefresh = true;
	}

	private void OnQuestDataUpdate(QuestPOD arg1)
	{
		_needRefresh = true;
	}

	private void OnTrackUpdate()
	{
		_needRefresh = true;
	}

	private void OnOccupationChanged()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			HideCanvas(Singleton<LevelPlayModule>.Instance.levelPlay.occupationAffectUI == LevelOccupationAffectUI.ForbiddenInteractAndHide, 1);
		}
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		try
		{
			if (Singleton<LevelPlayModule>.Instance.inLevelPlay && Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.isShowingSceneAndUI)
			{
				return;
			}
			if (_activeMarks.Count > 0)
			{
				_expiredMark.Clear();
				foreach (KeyValuePair<int, UIN_QuestTargetSceneMark> activeMark in _activeMarks)
				{
					int key = activeMark.Key;
					UIN_QuestTargetSceneMark value = activeMark.Value;
					TViewEntity entityById = Singleton<GameplayAreaManager>.Instance.curSceneArea.GetEntityById(key);
					if (entityById != null)
					{
						value.Update(entityById);
					}
					else
					{
						_expiredMark.Add(key);
					}
				}
				foreach (int item in _expiredMark)
				{
					RemoveMark(item);
				}
			}
			if (_needRefresh)
			{
				_needRefresh = false;
				RefreshQuestTrackList();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	public void AddMark(TViewEntity entity, int relativeQuestCid)
	{
		if (!_activeMarks.ContainsKey(entity.id))
		{
			UIN_QuestTargetSceneMark one = _targetSceneMarkPool.GetOne();
			one.SetData(entity, relativeQuestCid);
			one.transform.SetParent(transform, worldPositionStays: false);
			_activeMarks.Add(entity.id, one);
		}
	}

	private void RemoveMark(int entityId)
	{
		if (_activeMarks.Remove(entityId, out var value))
		{
			_targetSceneMarkPool.HideOne(value);
		}
	}

	public void ClearAllMark()
	{
		foreach (KeyValuePair<int, UIN_QuestTargetSceneMark> activeMark in _activeMarks)
		{
			_targetSceneMarkPool.HideOne(activeMark.Value);
		}
		_activeMarks.Clear();
	}

	protected override void OnDispose()
	{
	}
}
