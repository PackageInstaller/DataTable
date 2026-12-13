using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class UITask(string _1) : UITaskBase(_1)
{
	protected List<string> m_assets = new List<string>();

	private int m_loadingCustomResCorutineCount;

	protected bool m_isOpeningUI = true;

	protected bool m_isNeedCloseOnPostUpdateViewEnd;

	protected bool m_isNeedRegisterPlayerContextEvents;

	protected bool m_isPlayerContextEventsRegistered;

	protected bool m_isInTaskPool = true;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_isOpeningUI = true;
		m_isNeedRegisterPlayerContextEvents = true;
		Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnPreStart, Name);
		AssetUtility.RegisterDynamicAssetCache(m_dynamicResCacheDict);
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectInitEnd);
		if (m_isInTaskPool)
		{
			MonoSingleton<UITaskPoolManager>.Instance._0024dqb(this);
		}
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_isPlayerContextEventsRegistered)
		{
			m_isPlayerContextEventsRegistered = false;
			UnregisterPlayerContextEvents();
		}
		AssetUtility.UnregisterDynamicAssetCache(m_dynamicResCacheDict);
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectInitEnd);
		base.OnStop();
		UIManager.Instance.RemoveIntentFromStack(m_currIntent);
		if (m_isInTaskPool)
		{
			MonoSingleton<UITaskPoolManager>.Instance._0024Dqb(this);
		}
		Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnStop, Name);
		Debug.Log("UITask.OnStop: " + GetType().Name);
	}

	protected override void OnPause()
	{
		if (m_isPlayerContextEventsRegistered)
		{
			m_isPlayerContextEventsRegistered = false;
			UnregisterPlayerContextEvents();
		}
		base.OnPause();
		Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnPause, Name);
		Debug.Log("UITask.OnPause: " + GetType().Name);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		m_isOpeningUI = true;
		m_isNeedRegisterPlayerContextEvents = true;
		Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnPreResume, Name);
		InitLayerStateOnLoadAllResCompleted();
		if (m_isInTaskPool)
		{
			MonoSingleton<UITaskPoolManager>.Instance._0024dqb(this);
		}
		bool result = base.OnResume(_1, _1);
		Debug.Log("UITask.OnResume: " + GetType().Name);
		return result;
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		bool result = base.OnNewIntent(_1, _1);
		Debug.Log("UITask.OnNewIntent: " + GetType().Name);
		return result;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		SceneLayerBase[] layerArray = m_layerArray;
		for (int i = 0; i < layerArray.Length; i++)
		{
			UnitySceneLayer unitySceneLayer = layerArray[i] as UnitySceneLayer;
			if (unitySceneLayer != null && unitySceneLayer.State != SceneLayerBase.LayerState.InStack)
			{
				BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(unitySceneLayer);
				BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.ShowSceneRootObjects(unitySceneLayer);
			}
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	public SceneLayerBase GetMainLayer()
	{
		return MainLayer;
	}

	protected override void StartUpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnInitOrResumeUpdateView, Name);
		}
		base.StartUpdateView();
		if (m_isNeedCloseOnPostUpdateViewEnd)
		{
			m_isNeedCloseOnPostUpdateViewEnd = false;
			Stop();
		}
	}

	protected virtual void RegisterPlayerContextEvents()
	{
	}

	protected virtual void UnregisterPlayerContextEvents()
	{
	}

	protected override void PostUpdateView()
	{
		if (m_isNeedRegisterPlayerContextEvents)
		{
			m_isNeedRegisterPlayerContextEvents = false;
			if (!m_isPlayerContextEventsRegistered)
			{
				m_isPlayerContextEventsRegistered = true;
				RegisterPlayerContextEvents();
			}
		}
		m_isOpeningUI = false;
		base.PostUpdateView();
	}

	protected override void UpdateViewEnd()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnStart, Name);
		}
		else if (m_currPipeLineCtx.m_isTaskResume)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.UITask_OnResume, Name);
		}
	}

	protected void DelayPlayProcess(UIProcess _1, ulong _1 = 0uL, Action _1 = null)
	{
		if (_1 == 0)
		{
			PlayUIProcess(_1, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
			return;
		}
		PostDelayTicksExecuteAction(() =>
		{
			PlayUIProcess(_1, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}, _1);
	}

	public IEnumerator PlayUIProcessCoroutine(UIProcess _1)
	{
		bool isEnd = false;
		PlayUIProcess(_1, _1: true, delegate
		{
			isEnd = true;
		});
		while (!isEnd)
		{
			yield return null;
		}
	}

	protected bool IsLoadingCustomAssets()
	{
		return m_loadingCustomResCorutineCount != 0;
	}

	protected bool IsPipeLineRunning()
	{
		if (m_currPipeLineCtx == null || !m_currPipeLineCtx.m_isRuning)
		{
			return m_piplineQueue.Count != 0;
		}
		return true;
	}

	public void ShowOrHideLayer(bool _1, SceneLayerBase _1 = null)
	{
		if (State != TaskState.Running)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = MainLayer;
		}
		if (_1 == null)
		{
			return;
		}
		if (_1)
		{
			if (_1.State != SceneLayerBase.LayerState.InStack)
			{
				BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(_1);
			}
		}
		else if (_1.State == SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PopLayer(_1);
		}
	}

	protected UITaskBase ReturnPrevUITask(Action<bool> _1 = null)
	{
		UITaskBase uITaskBase = null;
		UIIntentReturnable intentReturnable = m_currIntent as UIIntentReturnable;
		if (intentReturnable != null && intentReturnable.PrevTaskIntent != null)
		{
			if (!NeedPrepareBeforeStart(intentReturnable.PrevTaskIntent))
			{
				uITaskBase = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent, _1);
				if (uITaskBase == null)
				{
					uITaskBase = UIManager.Instance.StartUITask(intentReturnable.PrevTaskIntent, _1: false, _1: false, null, _1);
				}
			}
			else if (UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName) != null)
			{
				uITaskBase = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent, _1);
			}
			else
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
				UIManager.Instance.StartUITaskWithPrepare(intentReturnable.PrevTaskIntent, (bool flag) =>
				{
					if (!flag)
					{
						CommonUITask.Instance.HideFadeOutLoadingFadeIn();
						UIManager.Instance.StartUITask(intentReturnable);
						if (_1 != null)
						{
							_1(obj: false);
						}
					}
				}, _1: false, _1, () =>
				{
					UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName).ReturnFromRedirectPipLineOnLoadAllResCompleted();
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
			}
		}
		else
		{
			Debug.LogError(string.Format("ReturnPrevUITask fail prev intent is null, " + CurrentIntent.TargetTaskName));
			if (_1 != null)
			{
				_1(obj: true);
			}
		}
		return uITaskBase;
	}

	protected UITaskBase ReturnPrevUITask(Action _1)
	{
		UITaskBase result = null;
		UIIntentReturnable intentReturnable = m_currIntent as UIIntentReturnable;
		if (intentReturnable != null && intentReturnable.PrevTaskIntent != null)
		{
			Action action = () =>
			{
				UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				if (_1 != null)
				{
					_1();
				}
			};
			if (!NeedPrepareBeforeStart(intentReturnable.PrevTaskIntent))
			{
				result = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent);
				if (result == null)
				{
					return UIManager.Instance.StartUITask(intentReturnable.PrevTaskIntent, _1: false, _1: false, action);
				}
				action();
				return result;
			}
			if (UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName) != null)
			{
				result = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent);
				action();
			}
			else
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
				UIManager.Instance.StartUITaskWithPrepare(intentReturnable.PrevTaskIntent, (bool flag) =>
				{
					if (!flag)
					{
						UIManager.Instance.StartUITask(intentReturnable);
					}
				}, _1: true, null, action);
			}
		}
		if (_1 != null)
		{
			_1();
		}
		return result;
	}

	protected void CollectSprite(List<string> _1, string _1)
	{
		if (_1 != null && !string.IsNullOrEmpty(_1) && !_1.Contains(_1))
		{
			_1.Add(_1);
		}
	}

	public void ShowScene(bool _1, UnitySceneLayer _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 != null)
		{
			foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(_1);
			}
		}
		if (_1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(_1.Scene);
		}
	}

	protected void ClearUnusedDynamicResourceCache()
	{
		if (m_assets.Count > 0)
		{
			List<string> list = new List<string>();
			foreach (string key in m_dynamicResCacheDict.Keys)
			{
				if (!m_assets.Contains(key))
				{
					list.Add(key);
				}
			}
			{
				foreach (string item in list)
				{
					m_dynamicResCacheDict.Remove(item);
				}
				return;
			}
		}
		m_dynamicResCacheDict.Clear();
	}

	protected virtual void OnReconnectInitEnd()
	{
	}

	protected void ClearDynamicResourceCache(List<string> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (string item in _1)
		{
			m_dynamicResCacheDict.Remove(item);
		}
	}

	protected virtual void OnMemoryWarning()
	{
	}

	protected void PopMainLayer()
	{
		if (MainLayer != null && MainLayer.State == SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PopLayer(MainLayer);
		}
	}

	protected bool NeedPrepareBeforeStart(UIIntent _1)
	{
		if (!(_1 is UIIntentCustom uIIntentCustom))
		{
			return false;
		}
		return uIIntentCustom.GetStructParam<bool>("NeedPrepareBeforeStart");
	}

	protected static void SetNeedPrepareBeforeStart(UIIntentCustom _1)
	{
		_1.SetParam("NeedPrepareBeforeStart", true);
	}

	internal bool IsPipeLineBlockedOnAllResReady()
	{
		if (m_currPipeLineCtx != null && m_blockPipeLine)
		{
			return m_currPipeLineCtx.m_redirectPipLineOnAllResReady != null;
		}
		return false;
	}

	internal bool TryReturnFromAllResReadyRedirect()
	{
		if (!IsPipeLineBlockedOnAllResReady())
		{
			return false;
		}
		ReturnFromRedirectPipLineOnLoadAllResCompleted();
		return true;
	}

	internal bool IsCurrentPipeLineRunning()
	{
		if (m_currPipeLineCtx != null)
		{
			return m_currPipeLineCtx.m_isRuning;
		}
		return false;
	}

	internal void AppendAllResReadyRedirectCallback(Action _1)
	{
		if (_1 == null)
		{
			return;
		}
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		Action originCallback = pipeLineCtx.m_redirectPipLineOnAllResReady;
		pipeLineCtx.m_redirectPipLineOnAllResReady = () =>
		{
			try
			{
				_1();
			}
			finally
			{
				originCallback?.Invoke();
			}
		};
	}

	internal void AppendPipeLineEndCallback(Action<bool> _1)
	{
		if (_1 == null)
		{
			return;
		}
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		Action<bool> originCallback = pipeLineCtx.m_onPipelineEnd;
		pipeLineCtx.m_onPipelineEnd = (bool obj) =>
		{
			try
			{
				originCallback?.Invoke(obj);
			}
			finally
			{
				_1(obj);
			}
		};
	}
}
