using System;
using System.Collections.Generic;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryContext
{
	public int storyCid;

	public string storyName;

	public StoryConfig config;

	public int curIndex;

	public EStoryMode storyMode;

	public TViewEntity conditionEntity;

	public PlayableDirector playable;

	public BehaviorFeatureComp behavior;

	public List<(int, int)> history = new List<(int, int)>();

	public List<int> choose = new List<int>();

	private Func<List<int>, UniTask> _sendServiceFunc;

	public GameObject storyCameraRoot { get; private set; }

	public CinemachineVirtualCamera storyVisualCamera { get; private set; }

	public CinemachineVirtualCamera storyFreeVisualCamera { get; private set; }

	public StoryNodeConfig curNode => config?.nodes.get_Item(curIndex);

	public void InitFunc(Func<List<int>, UniTask> sendServiceFunc)
	{
		_sendServiceFunc = sendServiceFunc;
	}

	public UniTask SendEnd()
	{
		if (_sendServiceFunc == null)
		{
			return default;
		}
		List<int> arg = (config.hasService ? choose : null);
		Func<List<int>, UniTask> sendServiceFunc = _sendServiceFunc;
		_sendServiceFunc = null;
		return sendServiceFunc(arg);
	}

	public bool CheckCondition(int cid)
	{
		return Singleton<GameplayAreaManager>.Instance.curSceneArea.CheckCondition(cid, conditionEntity).Item1;
	}

	public void Stop()
	{
		if ((bool)behavior)
		{
			behavior.StopAndRestore();
		}
		else if ((bool)playable)
		{
			playable.Stop();
		}
		behavior = null;
		playable = null;
	}
}
