using System;
using System.Collections.Generic;
using Tea.Utils;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI;

public class CreatePlayerHelper : MonoBehaviour
{
	private Dictionary<int, List<Action<PlayableDirector>>> _actionDict = new Dictionary<int, List<Action<PlayableDirector>>>();

	[SerializeField]
	private PlayableDirector mainInterface;

	[SerializeField]
	private PlayableDirector mainInterfaceLoop;

	[SerializeField]
	private PlayableDirector selectMale;

	[SerializeField]
	private PlayableDirector selectMaleLoop;

	[SerializeField]
	private PlayableDirector enterMale;

	[SerializeField]
	private PlayableDirector backMale;

	[SerializeField]
	private PlayableDirector selectFemale;

	[SerializeField]
	private PlayableDirector selectFemaleLoop;

	[SerializeField]
	private PlayableDirector enterFemale;

	[SerializeField]
	private PlayableDirector backFemale;

	[SerializeField]
	private PlayableDirector female2Male;

	[SerializeField]
	private PlayableDirector male2Female;

	private PlayableDirector curTimeline;

	private PlayableDirector loopTimeline;

	private void Awake()
	{
		_actionDict.Clear();
		_actionDict.Add(0, new List<Action<PlayableDirector>>());
		_actionDict.Add(2, new List<Action<PlayableDirector>>());
		_actionDict.Add(6, new List<Action<PlayableDirector>>());
		_actionDict.Add(11, new List<Action<PlayableDirector>>());
		_actionDict.Add(10, new List<Action<PlayableDirector>>());
	}

	private void Start()
	{
		_actionDict.Get(0).Add(_playMainLoop);
		_actionDict.Get(2).Add(_playMaleLoop);
		_actionDict.Get(6).Add(_playFemaleLoop);
		_actionDict.Get(10).Add(_playMaleLoop);
		_actionDict.Get(11).Add(_playFemaleLoop);
		_actionDict.Get(0).Add(onTimelineEnd);
		_actionDict.Get(2).Add(onTimelineEnd);
		_actionDict.Get(6).Add(onTimelineEnd);
		_actionDict.Get(10).Add(onTimelineEnd);
		_actionDict.Get(11).Add(onTimelineEnd);
		enterMale.stopped += onTimelineEnd;
		enterFemale.stopped += onTimelineEnd;
	}

	private void Update()
	{
		if (curTimeline == null || curTimeline.time < curTimeline.duration)
		{
			return;
		}
		PlayableDirector playableDirector = curTimeline;
		string text = curTimeline.name;
		int key = 0;
		if (text == mainInterface.name)
		{
			key = 0;
		}
		else if (text == selectMale.name)
		{
			key = 2;
		}
		else if (text == selectFemale.name)
		{
			key = 6;
		}
		else if (text == female2Male.name)
		{
			key = 10;
		}
		else if (text == male2Female.name)
		{
			key = 11;
		}
		foreach (Action<PlayableDirector> item in _actionDict.get_Item(key))
		{
			item(curTimeline);
		}
		playableDirector.Pause();
	}

	public void PlayTimeline(CreatePlayerState state)
	{
		if (!(curTimeline != null))
		{
			if (loopTimeline != null)
			{
				loopTimeline.Pause();
				loopTimeline.time = 0.0;
				loopTimeline = null;
			}
			switch (state)
			{
			case CreatePlayerState.MainInterface:
				mainInterface.time = 0.0;
				mainInterface.Play();
				curTimeline = mainInterface;
				break;
			case CreatePlayerState.SelectMale:
				selectMale.time = 0.0;
				selectMale.Play();
				curTimeline = selectMale;
				break;
			case CreatePlayerState.EnterMale:
				enterMale.time = 0.0;
				enterMale.Play();
				curTimeline = enterMale;
				break;
			case CreatePlayerState.SelectFemale:
				selectFemale.time = 0.0;
				selectFemale.Play();
				curTimeline = selectFemale;
				break;
			case CreatePlayerState.EnterFemale:
				enterFemale.time = 0.0;
				enterFemale.Play();
				curTimeline = enterFemale;
				break;
			case CreatePlayerState.Female2Male:
				female2Male.time = 0.0;
				female2Male.Play();
				curTimeline = female2Male;
				break;
			case CreatePlayerState.Male2Female:
				male2Female.time = 0.0;
				male2Female.Play();
				curTimeline = male2Female;
				break;
			case CreatePlayerState.MainInterfaceLoop:
			case CreatePlayerState.SelectMaleLoop:
			case CreatePlayerState.BackMale:
			case CreatePlayerState.SelectFemaleLoop:
			case CreatePlayerState.BackFemale:
				break;
			}
		}
	}

	public void AddTimelineCb(CreatePlayerState state, Action<PlayableDirector> cb)
	{
		PlayableDirector playableDirector = mainInterface;
		bool flag = false;
		int key = 0;
		switch (state)
		{
		case CreatePlayerState.MainInterface:
			flag = true;
			key = 0;
			playableDirector = mainInterface;
			break;
		case CreatePlayerState.SelectMale:
			flag = true;
			key = 2;
			playableDirector = selectMale;
			break;
		case CreatePlayerState.EnterMale:
			playableDirector = enterMale;
			break;
		case CreatePlayerState.SelectFemale:
			flag = true;
			key = 6;
			playableDirector = selectFemale;
			break;
		case CreatePlayerState.EnterFemale:
			playableDirector = enterFemale;
			break;
		case CreatePlayerState.Female2Male:
			flag = true;
			key = 10;
			playableDirector = female2Male;
			break;
		case CreatePlayerState.Male2Female:
			flag = true;
			key = 11;
			playableDirector = male2Female;
			break;
		}
		playableDirector.stopped += cb;
		if (flag)
		{
			_actionDict.get_Item(key).Add(cb);
		}
	}

	public void PlayMaleLoop()
	{
		_playMaleLoop(mainInterface);
	}

	public void PlayFemaleLoop()
	{
		_playFemaleLoop(mainInterface);
	}

	private void _playMainLoop(PlayableDirector playableDirector)
	{
		mainInterfaceLoop.Play();
		loopTimeline = mainInterfaceLoop;
	}

	private void _playMaleLoop(PlayableDirector playableDirector)
	{
		selectMaleLoop.Play();
		loopTimeline = selectMaleLoop;
	}

	private void _playFemaleLoop(PlayableDirector playableDirector)
	{
		selectFemaleLoop.Play();
		loopTimeline = selectFemaleLoop;
	}

	private void onTimelineEnd(PlayableDirector playableDirector)
	{
		curTimeline = null;
	}

	public void ClearCache()
	{
		selectMaleLoop.RebuildGraph();
		selectFemaleLoop.RebuildGraph();
	}

	public void OnDestroy()
	{
	}
}
