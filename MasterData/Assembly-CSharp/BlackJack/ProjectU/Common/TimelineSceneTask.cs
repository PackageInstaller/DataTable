using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.Common;

public class TimelineSceneTask(string _1) : MapSceneTaskBase(_1)
{
	private LayerDesc[] _0024zyA = new LayerDesc[0];

	[CompilerGenerated]
	private Action _0024ZyA;

	public Action actionOnEnd;

	public Action<int> mActionOnTimelineStart;

	private List<string> _0024aYA = new List<string>();

	private Camera[] _0024AYA;

	private PlayableDirector[] _0024bYA;

	private int _0024BYA;

	private int _0024cYA = -1;

	[CompilerGenerated]
	private int _0024CYA;

	protected override LayerDesc[] LayerDescArray => _0024zyA;

	public int NextSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024CYA;
		}
		[CompilerGenerated]
		set
		{
			_0024CYA = value;
		}
	}

	public event Action EventOnResLoaded
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024ZyA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZyA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024ZyA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZyA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		_0024zyA = new LayerDesc[_0024aYA.Count];
		for (int i = 0; i < _0024aYA.Count; i++)
		{
			_0024zyA[i].m_isUILayer = false;
			_0024zyA[i].m_layerName = Path.GetFileName(_0024aYA.get_Item(i));
			_0024zyA[i].m_layerResPath = _0024aYA.get_Item(i);
		}
		if (_0024aYA.Count > 1)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.IsSkipSceneLayerAutoManage = true;
		}
		base.StartLoadStaticRes(_1);
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		_0024tPb();
		_0024AYA = new Camera[_0024aYA.Count];
		_0024bYA = new PlayableDirector[_0024aYA.Count];
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (_0024aYA.Count > 1)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.IsSkipSceneLayerAutoManage = false;
		}
		_0024TPb();
		base.OnStop();
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		if (_1.m_loadingStaticResCorutineCount > 0)
		{
			return;
		}
		int num = m_layerArray.Length;
		while (_0024BYA < num)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[_0024BYA] as UnitySceneLayer;
			if (unitySceneLayer != null)
			{
				foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
				{
					CommonUtility.ConfigureVideoPlaybackInChildren(unitySceneRootObj);
					if (unitySceneRootObj.name.Equals("Main Camera"))
					{
						Camera component = unitySceneRootObj.GetComponent<Camera>();
						if (component != null)
						{
							component.enabled = false;
							_0024AYA[_0024BYA] = component;
						}
					}
					else if (unitySceneRootObj.name.ToLower().Contains("timeline"))
					{
						PlayableDirector component2 = unitySceneRootObj.GetComponent<PlayableDirector>();
						if (component2 != null)
						{
							_0024bYA[_0024BYA] = component2;
						}
					}
					else
					{
						PlayableDirector component3 = unitySceneRootObj.GetComponent<PlayableDirector>();
						if (component3 != null)
						{
							_0024bYA[_0024BYA] = component3;
						}
					}
					unitySceneRootObj.SetActiveSafely(_1: false);
				}
			}
			_0024BYA++;
		}
		base.OnLoadStaticResCompleted(_1);
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		if (_0024ZyA != null)
		{
			Action action = _0024ZyA;
			_0024ZyA = null;
			action();
		}
		base.OnLoadAllResCompleted(_1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		LoadingUITask.StopLoadingUITask();
		_0024RPb(0);
		base.UpdateView(_1);
	}

	public void _0024QPb(string _1)
	{
		if (!_0024aYA.Contains(_1))
		{
			_0024aYA.Add(_1);
		}
	}

	public IEnumerator _0024rPb(int _1)
	{
		int num = _1 - 1;
		if (num >= 0)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[num] as UnitySceneLayer;
			if (unitySceneLayer != null)
			{
				foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
				{
					if (unitySceneRootObj != _0024AYA[num].gameObject)
					{
						unitySceneRootObj.SetActiveSafely(_1: false);
					}
				}
			}
		}
		UnitySceneLayer unitySceneLayer2 = m_layerArray[_1] as UnitySceneLayer;
		if (unitySceneLayer2 != null)
		{
			foreach (GameObject unitySceneRootObj2 in unitySceneLayer2.UnitySceneRootObjs)
			{
				unitySceneRootObj2.SetActiveSafely(_1: true);
			}
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer2.Scene);
		}
		if (_0024bYA[_1] != null)
		{
			_0024bYA[_1].Play();
		}
		_0024cYA = _1;
		yield return null;
		if (num >= 0)
		{
			if (_0024bYA[num] != null)
			{
				_0024bYA[num].Pause();
			}
			_0024AYA[num].gameObject.SetActiveSafely(_1: false);
		}
		_0024AYA[_1].enabled = true;
	}

	public void _0024RPb(int _1)
	{
		if (mActionOnTimelineStart != null)
		{
			mActionOnTimelineStart(_1);
		}
		m_corutineHelper.StartCorutine(_0024rPb(_1));
	}

	public void _0024sPb()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
		_0024SPb(NextSceneId);
		_0024cYA = -1;
	}

	protected override void OnUpdate()
	{
		if (_0024cYA == -1)
		{
			return;
		}
		if (_0024cYA == _0024aYA.Count - 1)
		{
			if (_0024bYA[_0024cYA] == null || _0024bYA[_0024cYA].state != PlayState.Playing)
			{
				if (actionOnEnd != null)
				{
					actionOnEnd();
				}
				_0024SPb(NextSceneId);
				_0024cYA = -1;
			}
		}
		else if (_0024bYA[_0024cYA] == null || (_0024bYA[_0024cYA] != null && _0024bYA[_0024cYA].state != PlayState.Playing))
		{
			_0024RPb(_0024cYA + 1);
		}
		base.OnUpdate();
	}

	private void _0024SPb(int _1)
	{
		if (_1 == 0)
		{
			WorldMapTask.StartTask();
		}
		else if (_1 > 0)
		{
			CommonUITask.Instance.StartWayPointScenario(WorldMapUtil.GetFirstWayPointEventId(), _1, WorldMapUtil.GetFirstWayPointId());
		}
		Stop();
	}

	private void _0024tPb()
	{
		Singleton<EventManager>.Instance._0024qNb(EventID.CommonSkipButtonClick, () =>
		{
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
			_0024SPb(NextSceneId);
			_0024cYA = -1;
		});
	}

	private void _0024TPb()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.CommonSkipButtonClick, () =>
		{
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
			_0024SPb(NextSceneId);
			_0024cYA = -1;
		});
		_0024ZyA = null;
	}
}
