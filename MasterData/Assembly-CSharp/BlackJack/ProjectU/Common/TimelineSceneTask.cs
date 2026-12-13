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
	private LayerDesc[] _0024iWA = new LayerDesc[0];

	[CompilerGenerated]
	private Action _0024IWA;

	public Action actionOnEnd;

	public Action<int> mActionOnTimelineStart;

	private List<string> _0024jWA = new List<string>();

	private Camera[] _0024JWA;

	private PlayableDirector[] _0024kWA;

	private int _0024KWA;

	private int _0024lWA = -1;

	[CompilerGenerated]
	private int _0024LWA;

	protected override LayerDesc[] LayerDescArray => _0024iWA;

	public int NextSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024LWA;
		}
		[CompilerGenerated]
		set
		{
			_0024LWA = value;
		}
	}

	public event Action EventOnResLoaded
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024IWA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024IWA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024IWA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024IWA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		_0024iWA = new LayerDesc[_0024jWA.Count];
		for (int i = 0; i < _0024jWA.Count; i++)
		{
			_0024iWA[i].m_isUILayer = false;
			_0024iWA[i].m_layerName = Path.GetFileName(_0024jWA.get_Item(i));
			_0024iWA[i].m_layerResPath = _0024jWA.get_Item(i);
		}
		if (_0024jWA.Count > 1)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.IsSkipSceneLayerAutoManage = true;
		}
		base.StartLoadStaticRes(_1);
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		_0024PPb();
		_0024JWA = new Camera[_0024jWA.Count];
		_0024kWA = new PlayableDirector[_0024jWA.Count];
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (_0024jWA.Count > 1)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.IsSkipSceneLayerAutoManage = false;
		}
		_0024qPb();
		base.OnStop();
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		if (_1.m_loadingStaticResCorutineCount > 0)
		{
			return;
		}
		int num = m_layerArray.Length;
		while (_0024KWA < num)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[_0024KWA] as UnitySceneLayer;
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
							_0024JWA[_0024KWA] = component;
						}
					}
					else if (unitySceneRootObj.name.ToLower().Contains("timeline"))
					{
						PlayableDirector component2 = unitySceneRootObj.GetComponent<PlayableDirector>();
						if (component2 != null)
						{
							_0024kWA[_0024KWA] = component2;
						}
					}
					else
					{
						PlayableDirector component3 = unitySceneRootObj.GetComponent<PlayableDirector>();
						if (component3 != null)
						{
							_0024kWA[_0024KWA] = component3;
						}
					}
					unitySceneRootObj.SetActiveSafely(_1: false);
				}
			}
			_0024KWA++;
		}
		base.OnLoadStaticResCompleted(_1);
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		if (_0024IWA != null)
		{
			Action action = _0024IWA;
			_0024IWA = null;
			action();
		}
		base.OnLoadAllResCompleted(_1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		LoadingUITask.StopLoadingUITask();
		_0024oPb(0);
		base.UpdateView(_1);
	}

	public void _0024nPb(string _1)
	{
		if (!_0024jWA.Contains(_1))
		{
			_0024jWA.Add(_1);
		}
	}

	public IEnumerator _0024NPb(int _1)
	{
		int num = _1 - 1;
		if (num >= 0)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[num] as UnitySceneLayer;
			if (unitySceneLayer != null)
			{
				foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
				{
					if (unitySceneRootObj != _0024JWA[num].gameObject)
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
		if (_0024kWA[_1] != null)
		{
			_0024kWA[_1].Play();
		}
		_0024lWA = _1;
		yield return null;
		if (num >= 0)
		{
			if (_0024kWA[num] != null)
			{
				_0024kWA[num].Pause();
			}
			_0024JWA[num].gameObject.SetActiveSafely(_1: false);
		}
		_0024JWA[_1].enabled = true;
	}

	public void _0024oPb(int _1)
	{
		if (mActionOnTimelineStart != null)
		{
			mActionOnTimelineStart(_1);
		}
		m_corutineHelper.StartCorutine(_0024NPb(_1));
	}

	public void _0024OPb()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
		_0024pPb(NextSceneId);
		_0024lWA = -1;
	}

	protected override void OnUpdate()
	{
		if (_0024lWA == -1)
		{
			return;
		}
		if (_0024lWA == _0024jWA.Count - 1)
		{
			if (_0024kWA[_0024lWA] == null || _0024kWA[_0024lWA].state != PlayState.Playing)
			{
				if (actionOnEnd != null)
				{
					actionOnEnd();
				}
				_0024pPb(NextSceneId);
				_0024lWA = -1;
			}
		}
		else if (_0024kWA[_0024lWA] == null || (_0024kWA[_0024lWA] != null && _0024kWA[_0024lWA].state != PlayState.Playing))
		{
			_0024oPb(_0024lWA + 1);
		}
		base.OnUpdate();
	}

	private void _0024pPb(int _1)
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

	private void _0024PPb()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.CommonSkipButtonClick, () =>
		{
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
			_0024pPb(NextSceneId);
			_0024lWA = -1;
		});
	}

	private void _0024qPb()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.CommonSkipButtonClick, () =>
		{
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
			_0024pPb(NextSceneId);
			_0024lWA = -1;
		});
		_0024IWA = null;
	}
}
