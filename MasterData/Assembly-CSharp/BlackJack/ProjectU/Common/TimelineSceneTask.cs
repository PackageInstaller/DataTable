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

public class TimelineSceneTask(string p1) : MapSceneTaskBase(p1)
{
	private LayerDesc[] _0024WYA = new LayerDesc[0];

	[CompilerGenerated]
	private Action _0024xYA;

	public Action actionOnEnd;

	public Action<int> mActionOnTimelineStart;

	private List<string> _0024XYA = new List<string>();

	private Camera[] _0024yYA;

	private PlayableDirector[] _0024YYA;

	private int _0024zYA;

	private int _0024ZYA = -1;

	[CompilerGenerated]
	private int _0024azA;

	protected override LayerDesc[] LayerDescArray => _0024WYA;

	public int NextSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024azA;
		}
		[CompilerGenerated]
		set
		{
			_0024azA = value;
		}
	}

	public event Action EventOnResLoaded
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024xYA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024xYA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024xYA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024xYA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		_0024WYA = new LayerDesc[_0024XYA.Count];
		for (int i = 0; i < _0024XYA.Count; i++)
		{
			_0024WYA[i].m_isUILayer = false;
			_0024WYA[i].m_layerName = Path.GetFileName(_0024XYA.get_Item(i));
			_0024WYA[i].m_layerResPath = _0024XYA.get_Item(i);
		}
		if (_0024XYA.Count > 1)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.IsSkipSceneLayerAutoManage = true;
		}
		base.StartLoadStaticRes(p1);
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		_0024AQb();
		_0024yYA = new Camera[_0024XYA.Count];
		_0024YYA = new PlayableDirector[_0024XYA.Count];
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (_0024XYA.Count > 1)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.IsSkipSceneLayerAutoManage = false;
		}
		_0024bQb();
		base.OnStop();
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (p1.m_loadingStaticResCorutineCount > 0)
		{
			return;
		}
		int num = m_layerArray.Length;
		while (_0024zYA < num)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[_0024zYA] as UnitySceneLayer;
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
							_0024yYA[_0024zYA] = component;
						}
					}
					else if (unitySceneRootObj.name.ToLower().Contains("timeline"))
					{
						PlayableDirector component2 = unitySceneRootObj.GetComponent<PlayableDirector>();
						if (component2 != null)
						{
							_0024YYA[_0024zYA] = component2;
						}
					}
					else
					{
						PlayableDirector component3 = unitySceneRootObj.GetComponent<PlayableDirector>();
						if (component3 != null)
						{
							_0024YYA[_0024zYA] = component3;
						}
					}
					unitySceneRootObj.SetActiveSafely(p2: false);
				}
			}
			_0024zYA++;
		}
		base.OnLoadStaticResCompleted(p1);
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (_0024xYA != null)
		{
			Action action = _0024xYA;
			_0024xYA = null;
			action();
		}
		base.OnLoadAllResCompleted(p1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		LoadingUITask.StopLoadingUITask();
		_0024zqb(0);
		base.UpdateView(p1);
	}

	public void _0024yqb(string p1)
	{
		if (!_0024XYA.Contains(p1))
		{
			_0024XYA.Add(p1);
		}
	}

	public IEnumerator _0024Yqb(int p1)
	{
		int num = p1 - 1;
		if (num >= 0)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[num] as UnitySceneLayer;
			if (unitySceneLayer != null)
			{
				foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
				{
					if (unitySceneRootObj != _0024yYA[num].gameObject)
					{
						unitySceneRootObj.SetActiveSafely(p2: false);
					}
				}
			}
		}
		UnitySceneLayer unitySceneLayer2 = m_layerArray[p1] as UnitySceneLayer;
		if (unitySceneLayer2 != null)
		{
			foreach (GameObject unitySceneRootObj2 in unitySceneLayer2.UnitySceneRootObjs)
			{
				unitySceneRootObj2.SetActiveSafely(p2: true);
			}
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer2.Scene);
		}
		if (_0024YYA[p1] != null)
		{
			_0024YYA[p1].Play();
		}
		_0024ZYA = p1;
		yield return null;
		if (num >= 0)
		{
			if (_0024YYA[num] != null)
			{
				_0024YYA[num].Pause();
			}
			_0024yYA[num].gameObject.SetActiveSafely(p2: false);
		}
		_0024yYA[p1].enabled = true;
	}

	public void _0024zqb(int p1)
	{
		if (mActionOnTimelineStart != null)
		{
			mActionOnTimelineStart(p1);
		}
		m_corutineHelper.StartCorutine(_0024Yqb(p1));
	}

	public void _0024Zqb()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
		_0024aQb(NextSceneId);
		_0024ZYA = -1;
	}

	protected override void OnUpdate()
	{
		if (_0024ZYA == -1)
		{
			return;
		}
		if (_0024ZYA == _0024XYA.Count - 1)
		{
			if (_0024YYA[_0024ZYA] == null || _0024YYA[_0024ZYA].state != PlayState.Playing)
			{
				if (actionOnEnd != null)
				{
					actionOnEnd();
				}
				_0024aQb(NextSceneId);
				_0024ZYA = -1;
			}
		}
		else if (_0024YYA[_0024ZYA] == null || (_0024YYA[_0024ZYA] != null && _0024YYA[_0024ZYA].state != PlayState.Playing))
		{
			_0024zqb(_0024ZYA + 1);
		}
		base.OnUpdate();
	}

	private void _0024aQb(int p1)
	{
		if (p1 == 0)
		{
			WorldMapTask.StartTask();
		}
		else if (p1 > 0)
		{
			CommonUITask.Instance.StartWayPointScenario(WorldMapUtil.GetFirstWayPointEventId(), p1, WorldMapUtil.GetFirstWayPointId());
		}
		Stop();
	}

	private void _0024AQb()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.CommonSkipButtonClick, () =>
		{
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
			_0024aQb(NextSceneId);
			_0024ZYA = -1;
		});
	}

	private void _0024bQb()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.CommonSkipButtonClick, () =>
		{
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
			_0024aQb(NextSceneId);
			_0024ZYA = -1;
		});
		_0024xYA = null;
	}
}
