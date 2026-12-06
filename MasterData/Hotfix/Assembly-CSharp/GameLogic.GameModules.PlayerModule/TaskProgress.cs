using System;
using System.Collections.Generic;
using BProto.V.Task;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using Google.Protobuf.Collections;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress : IDisposable
{
	protected class tpInfo
	{
		public int AcquireId;

		public TaskData StepData;

		public int Goal;

		public int Progress;
	}

	protected TaskProgressTrait _trait;

	protected Dictionary<int, tpInfo> _dictInfo = new Dictionary<int, tpInfo>();

	public TaskProgressTrait Trait => _trait;

	public static TaskProgress Create(TaskProgressTrait in_trait, TaskData in_step, int in_goal, int in_progress)
	{
		TaskProgress result = null;
		if (in_step == null)
		{
			return result;
		}
		result = in_trait.x switch
		{
			310 => new TaskProgress_suitGroup(), 
			1065 => new TaskProgress_editShowGirl(), 
			3101 => new TaskProgress_buffDuration(), 
			3102 => new TaskProgress_hitThunderInSec(), 
			3103 => new TaskProgress_reactionInSec(), 
			3104 => new TaskProgress_elementReaction(), 
			3105 => new TaskProgress_reactionSame(), 
			3106 => new TaskProgress_timeStop(), 
			3107 => new TaskProgress_winElementReaction(), 
			3108 => new TaskProgress_winDifferentReaction(), 
			3109 => new TaskProgress_buffCreate(), 
			3110 => new TaskProgress_winLioAndBreakOugi(), 
			3111 => new TaskProgress_winGoldenPrincessAndMissFlower(), 
			3112 => new TaskProgress_winDodgeSecondsSum(), 
			3113 => new TaskProgress_winElementReactionSum(), 
			3114 => new TaskProgress_winXRankSecondsSum(), 
			3115 => new TaskProgress_winKillCountInDodgeSum(), 
			3116 => new TaskProgress_winHealSum(), 
			3117 => new TaskProgress_winSameElementTypeTeamSum(), 
			3118 => new TaskProgress_winNotSameElementTypeTeamSum(), 
			3119 => new TaskProgress_winAllTeamHpLowerThan(), 
			3120 => new TaskProgress_winTeamNoHarm(), 
			3121 => new TaskProgress_winTeamNoAttackType5And6(), 
			_ => new TaskProgress(), 
		};
		result._trait = in_trait;
		return result;
	}

	public virtual void Dispose()
	{
	}

	public int GetGoal(int in_acquireId)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			return _dictInfo.get_Item(in_acquireId).Goal;
		}
		return -1;
	}

	public bool IsComplete(int in_acquireId)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			return getProgress(in_acquireId) >= _dictInfo.get_Item(in_acquireId).Goal;
		}
		return false;
	}

	public float GetProgress(int in_acquireId)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			return Mathf.Clamp01((float)getProgress(in_acquireId) / (float)_dictInfo.get_Item(in_acquireId).Goal);
		}
		return 0f;
	}

	public VecInt2 GetNumberProgress(int in_acquireId)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			return new VecInt2(getProgress(in_acquireId), _dictInfo.get_Item(in_acquireId).Goal);
		}
		return VecInt2.zero;
	}

	protected int getProgress(int in_acquireId)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			return _dictInfo.get_Item(in_acquireId).Progress;
		}
		return 0;
	}

	public void RelativeTask_add(TaskData in_step, int in_goal, int in_progress)
	{
		if (in_step != null)
		{
			int taskId = in_step.TaskId;
			if (_dictInfo.ContainsKey(taskId))
			{
				_dictInfo.get_Item(taskId).Goal = in_goal;
				_dictInfo.get_Item(taskId).Progress = in_progress;
				return;
			}
			tpInfo tpInfo2 = new tpInfo
			{
				AcquireId = taskId,
				Goal = in_goal,
				Progress = in_progress,
				StepData = in_step
			};
			_dictInfo.Add(taskId, tpInfo2);
			tpInfo2.Progress = getProgress(taskId);
		}
	}

	public void RelativeTask_update(int in_acquireId, int in_newProgress)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			_dictInfo.get_Item(in_acquireId).Progress = in_newProgress;
		}
	}

	public void RelativeTask_remove(int in_acquireId)
	{
		if (_dictInfo.ContainsKey(in_acquireId))
		{
			_dictInfo.Remove(in_acquireId);
		}
	}

	public int RelativeTask_count()
	{
		return _dictInfo.Count;
	}

	public void UpdateProgress(int in_acquireId, RepeatedField<TaskCond> in_listCond)
	{
		if (in_listCond == null)
		{
			return;
		}
		bool flag = false;
		tpInfo tpInfo2 = _dictInfo.get_Item(in_acquireId);
		if (tpInfo2 == null)
		{
			return;
		}
		for (int i = 0; i < in_listCond.Count; i++)
		{
			TaskCond taskCond = in_listCond.get_Item(i);
			if (taskCond != null && taskCond.Type == Trait.x && taskCond.Mark == Trait.y.ToInt())
			{
				int num = Mathf.Min((int)taskCond.Value, tpInfo2.Goal);
				addProgressNotify(tpInfo2, tpInfo2.StepData.name, tpInfo2.Progress, num);
				tpInfo2.Progress = num;
				if (tpInfo2.Progress >= tpInfo2.Goal)
				{
					flag = true;
				}
				break;
			}
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_Task__CheckAutoComplete>()?.Invoke();
		}
	}

	protected void proto_Task_updateProgress(int in_acquireId, int in_newProgress)
	{
		string url = Proto_Task_updateProgress.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_updateProgress proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateProgress(in_acquireId, new RepeatedField<TaskCond>
				{
					new TaskCond
					{
						Type = Trait.x,
						Mark = Trait.y.ToInt(),
						Value = in_newProgress
					}
				});
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, new List<VecIntIntStrInt>
		{
			new VecIntIntStrInt(in_acquireId, Trait.x, Trait.y, in_newProgress)
		});
	}

	protected void addProgressNotify(tpInfo in_tpInfo, string in_name, int in_oldProgress, int in_newProgress)
	{
		if (in_tpInfo != null && in_newProgress != 0 && in_tpInfo.Goal != 0)
		{
			setTaskData(in_tpInfo, in_newProgress, in_tpInfo.Goal);
		}
	}

	protected void setTaskData(tpInfo in_tpInfo, float in_progress, float in_goal)
	{
		in_tpInfo.StepData.Prog = in_progress / in_goal;
		in_tpInfo.Progress = (int)in_progress;
		if (Math.Abs(in_tpInfo.StepData.Prog - 1f) < 0.01f)
		{
			Singleton<TaskManager>.Get().AddMidComplete(in_tpInfo.AcquireId);
		}
	}
}
