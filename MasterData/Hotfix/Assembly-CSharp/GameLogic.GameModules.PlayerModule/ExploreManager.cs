using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class ExploreManager : IDisposable
{
	public class ExploreMarkInfo
	{
		public int MarkId;

		public ExploreMarkType MarkType;

		public string MarkTitle;

		public int MarkValue;

		public int MarkValueMax;

		public int MarkGroup;

		public bool isHaveReward;
	}

	private int _bindActivityId = -1;

	private Dictionary<int, ExploreMarkInfo> _dictMarkInfo = new Dictionary<int, ExploreMarkInfo>();

	private List<int> _listMarkRewardGot = new List<int>();

	private Dictionary<int, List<int>> _dictMarkGroup = new Dictionary<int, List<int>>();

	private int _sceneExploreId = -1;

	private ExploreManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Explore__exploreButtonClick>(sig_Explore__exploreButtonClick);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Explore__exploreButtonClick>(sig_Explore__exploreButtonClick);
	}

	public void Init()
	{
		_bindActivityId = -1;
		_dictMarkInfo.Clear();
		_listMarkRewardGot.Clear();
		_dictMarkGroup.Clear();
		_sceneExploreId = -1;
		if (!MonoSingleton<UIControllerMgr>.Valid())
		{
			return;
		}
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		if (controller == null)
		{
			return;
		}
		int activityId = controller.GetOpenActivitySubType(EnumActivitySubType.Exploer);
		if (activityId < 0)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ExploreMark> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_ExploreMark gameData_ExploreMark = dataList.get_Item(i);
			if (gameData_ExploreMark == null)
			{
				continue;
			}
			GameData_ExploreMarkEx data = Singleton<DataHub>.Get().GetData<GameData_ExploreMarkEx>(gameData_ExploreMark.ID);
			if (data == null)
			{
				continue;
			}
			if (!_dictMarkInfo.ContainsKey(gameData_ExploreMark.ID))
			{
				_dictMarkInfo.Add(gameData_ExploreMark.ID, new ExploreMarkInfo
				{
					MarkId = gameData_ExploreMark.ID,
					MarkType = (ExploreMarkType)data.type,
					MarkValue = 0,
					MarkValueMax = gameData_ExploreMark.completeValue,
					MarkGroup = gameData_ExploreMark.markGroup,
					MarkTitle = data.title,
					isHaveReward = !gameData_ExploreMark.rewards.IsNullOrEmpty()
				});
			}
			if (!_dictMarkGroup.ContainsKey(gameData_ExploreMark.markGroup))
			{
				_dictMarkGroup.Add(gameData_ExploreMark.markGroup, new List<int> { gameData_ExploreMark.ID });
				continue;
			}
			List<int> list = _dictMarkGroup.get_Item(gameData_ExploreMark.markGroup);
			if (!list.Contains(gameData_ExploreMark.ID))
			{
				list.Add(gameData_ExploreMark.ID);
			}
		}
		string url = Proto_exploreInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_exploreInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				_bindActivityId = activityId;
				if (proto.DATA != null)
				{
					if (proto.DATA.rewards != null)
					{
						for (int j = 0; j < proto.DATA.rewards.Length; j++)
						{
							_listMarkRewardGot.Add(proto.DATA.rewards[j]);
						}
					}
					if (proto.DATA.events != null)
					{
						for (int k = 0; k < proto.DATA.events.Length; k++)
						{
							ProtoData_exploreInfoEvents protoData_exploreInfoEvents = proto.DATA.events[k];
							if (protoData_exploreInfoEvents != null && _dictMarkInfo.ContainsKey(protoData_exploreInfoEvents.id))
							{
								_dictMarkInfo.get_Item(protoData_exploreInfoEvents.id).MarkValue = protoData_exploreInfoEvents.data.ToInt();
							}
						}
					}
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, activityId);
	}

	public bool CheckMarkValue(int in_markId, string in_compareStr, int in_compareNum)
	{
		if (_bindActivityId == -1)
		{
			return false;
		}
		if (!in_compareStr.IsNullOrEmpty() && _dictMarkInfo.ContainsKey(in_markId))
		{
			return Misc.IntCompare(in_compareStr, _dictMarkInfo.get_Item(in_markId).MarkValue, in_compareNum);
		}
		return false;
	}

	public void SetMarkProgress(int in_markId, int in_markProgress)
	{
		if (_bindActivityId == -1 || !_dictMarkInfo.ContainsKey(in_markId) || _dictMarkInfo.get_Item(in_markId).MarkValue == in_markProgress)
		{
			return;
		}
		int newValue = Mathf.Min(in_markProgress, _dictMarkInfo.get_Item(in_markId).MarkValueMax);
		string url = Proto_exploreSet.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_exploreSet proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				_dictMarkInfo.get_Item(in_markId).MarkValue = newValue;
				if (_dictMarkInfo.get_Item(in_markId).MarkValue == _dictMarkInfo.get_Item(in_markId).MarkValueMax)
				{
					getMarkReward(in_markId);
					ExploreMarkInfo exploreMarkInfo = _dictMarkInfo.get_Item(in_markId);
					if (exploreMarkInfo != null && exploreMarkInfo.MarkType != ExploreMarkType.Battle)
					{
						Vector2Int groupProgress = GetGroupProgress(exploreMarkInfo.MarkGroup);
						Singleton<SignalManager>.Get().Find<Signal_DungeonExplore__addCounter>()?.Invoke(exploreMarkInfo.MarkTitle, groupProgress.x, groupProgress.y);
					}
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, _bindActivityId, in_markId, newValue);
	}

	public bool IsMarkComplete(int in_markId)
	{
		if (_bindActivityId == -1)
		{
			return false;
		}
		if (_dictMarkInfo.ContainsKey(in_markId))
		{
			return _dictMarkInfo.get_Item(in_markId).MarkValue == _dictMarkInfo.get_Item(in_markId).MarkValueMax;
		}
		return false;
	}

	public Vector2Int GetGroupProgress(int in_groupId)
	{
		if (_bindActivityId == -1)
		{
			return Vector2Int.zero;
		}
		if (_dictMarkGroup.ContainsKey(in_groupId))
		{
			List<int> list = _dictMarkGroup.get_Item(in_groupId);
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (IsMarkComplete(list.get_Item(i)))
				{
					num++;
				}
			}
			return new Vector2Int(num, list.Count);
		}
		return Vector2Int.zero;
	}

	public (string, ExploreMarkType) GetMarkExtraInfo(int in_groupId)
	{
		ExploreMarkInfo exploreMarkInfo = null;
		if (_dictMarkInfo != null)
		{
			foreach (ExploreMarkInfo value in _dictMarkInfo.Values)
			{
				if (value != null && value.MarkGroup == in_groupId)
				{
					exploreMarkInfo = value;
					break;
				}
			}
		}
		if (exploreMarkInfo != null)
		{
			return (exploreMarkInfo.MarkTitle, exploreMarkInfo.MarkType);
		}
		return (string.Empty, ExploreMarkType.None);
	}

	private void getMarkReward(int in_markId)
	{
		if (_bindActivityId == -1 || _listMarkRewardGot.Contains(in_markId) || !_dictMarkInfo.ContainsKey(in_markId) || !_dictMarkInfo.get_Item(in_markId).isHaveReward)
		{
			return;
		}
		string url = Proto_exploreReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_exploreReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				_listMarkRewardGot.Add(in_markId);
				if (proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					CommonUI.ShowExploreReward(proto.DATA);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, _bindActivityId, in_markId);
	}

	private void sig_Combat__CommonUseMessage(int msgType, int msgId, string msgStr)
	{
		if (msgType == 5)
		{
			if (msgStr.Contains("true"))
			{
				_sceneExploreId = msgId;
			}
			else
			{
				_sceneExploreId = -1;
			}
		}
	}

	private void sig_Explore__exploreButtonClick()
	{
		if (_sceneExploreId >= 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Explore__sendSceneExplore>()?.Invoke(_sceneExploreId);
		}
	}
}
