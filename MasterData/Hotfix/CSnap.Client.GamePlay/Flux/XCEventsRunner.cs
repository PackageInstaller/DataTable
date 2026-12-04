using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Flux;

public class XCEventsRunner : MonoBehaviour, ISkillRunner, IAISkillRunner
{
	public XCObjEvent objEvent;

	public List<XCEventsTrack> updateTrack = new List<XCEventsTrack>();

	public List<XCEventsRunner> subRuners = new List<XCEventsRunner>();

	public SkillEventData skillData;

	public UnityEvent onFinishEvent = new UnityEvent();

	public UnityEvent<XCEventsRunner> onDestroyEvent = new UnityEvent<XCEventsRunner>();

	public Vector3 castEuler;

	public Vector3 castPos;

	public XCEventsRunnerContext DataContext;

	public bool isMainSkill;

	public bool isBreak;

	[FormerlySerializedAs("isMainFinish")]
	public bool isFinished;

	public int updateCount;

	public float speed = 1f;

	private RunnerState _state;

	public string BaseSkillId => skillData.skillId;

	public bool IsRuning => !isFinished;

	public RunnerState State
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	public void InitData(SkillEventData skillData, XCEventsRunnerContext inContext, Vector3 castEuler, Vector3 castPos)
	{
		this.skillData = skillData;
		speed = skillData.speed;
		this.castEuler = castEuler;
		this.castPos = castPos;
		DataContext = inContext;
		State = RunnerState.Update;
		subRuners.Clear();
		updateTrack.Clear();
	}

	public void OnUpdateSkill(float deltaTime)
	{
		if (State == RunnerState.StopEnd)
		{
			return;
		}
		if (State == RunnerState.Update)
		{
			updateCount = updateTrack.Count;
			bool flag = updateCount == 0;
			if (!flag)
			{
				OnUpdateImpl(deltaTime);
				foreach (XCEventsRunner subRuner in subRuners)
				{
					subRuner.OnUpdateSkill(deltaTime);
				}
			}
			else
			{
				Finish();
			}
			if (flag && IsSubsEnd())
			{
				State = RunnerState.Stop;
			}
		}
		else if (State == RunnerState.Stop)
		{
			State = RunnerState.StopEnd;
			if (isMainSkill)
			{
				onDestroyEvent?.Invoke(this);
			}
		}
	}

	public string GetSkillIDStr()
	{
		return skillData.skillId;
	}

	public uint GetOwnerId()
	{
		uint result = 0u;
		for (int i = 0; i < updateTrack.Count; i++)
		{
			if (!isBreak && updateTrack.get_Item(i).owner.OwnerEntityId != 0)
			{
				result = updateTrack.get_Item(i).owner.OwnerEntityId;
				break;
			}
		}
		return result;
	}

	private void OnUpdateImpl(float deltaTime)
	{
		for (int num = updateCount - 1; num >= 0; num--)
		{
			if (!isBreak)
			{
				updateTrack.get_Item(num).OnEventUpdate(deltaTime * speed);
			}
			if (isBreak && !updateTrack.get_Item(num).HasTrigger)
			{
				updateTrack.get_Item(num).HasFinished = true;
			}
			if (updateTrack.get_Item(num).HasFinished)
			{
				updateTrack.RemoveAt(num);
			}
		}
	}

	public void AddTrack(XCEventsTrack xCEventTrack)
	{
		if (xCEventTrack != null)
		{
			updateTrack.Add(xCEventTrack);
		}
	}

	public bool IsSubsEnd()
	{
		foreach (XCEventsRunner subRuner in subRuners)
		{
			if (subRuner.State != RunnerState.StopEnd)
			{
				return false;
			}
		}
		return true;
	}

	public void BreakSkill()
	{
		isBreak = true;
		foreach (XCEventsRunner subRuner in subRuners)
		{
			if (subRuner != null)
			{
				subRuner.BreakSkill();
			}
		}
		Finish();
	}

	public void Finish()
	{
		if (isFinished)
		{
			return;
		}
		isFinished = true;
		State = RunnerState.Stop;
		foreach (XCEventsTrack item in updateTrack)
		{
			foreach (XCEvent xcEvent in item.XcEvents)
			{
				if (!xcEvent.HasFinished && xcEvent.HasTriggered)
				{
					xcEvent.OnFinish();
				}
			}
		}
		onFinishEvent?.Invoke();
		CommonObjectPool.Instance().RecycleContainerAllToPool(updateTrack);
		updateTrack.Clear();
	}

	public void CheckRecyle()
	{
		if (objEvent != null)
		{
			objEvent.CheckReCycle();
		}
		DataContext = null;
		isBreak = false;
		isMainSkill = false;
		isFinished = false;
		onDestroyEvent.RemoveAllListeners();
	}
}
