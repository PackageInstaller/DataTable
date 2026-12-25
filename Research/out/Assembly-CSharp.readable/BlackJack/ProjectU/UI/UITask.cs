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

public class UITask(string p1) : UITaskBase(p1)
{
	protected List<string> m_assets = new List<string>();

	private int m_loadingCustomResCorutineCount;

	protected bool m_isOpeningUI = true;

	protected bool m_isNeedCloseOnPostUpdateViewEnd;

	protected bool m_isNeedRegisterPlayerContextEvents;

	protected bool m_isPlayerContextEventsRegistered;

	protected bool m_isInTaskPool = true;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_isOpeningUI = true;
		m_isNeedRegisterPlayerContextEvents = true;
		Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnPreStart, Name);
		AssetUtility.RegisterDynamicAssetCache(m_dynamicResCacheDict);
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectInitEnd);
		if (m_isInTaskPool)
		{
			MonoSingleton<UITaskPoolManager>.Instance._0024KQb(this);
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_isPlayerContextEventsRegistered)
		{
			m_isPlayerContextEventsRegistered = false;
			UnregisterPlayerContextEvents();
		}
		AssetUtility.UnregisterDynamicAssetCache(m_dynamicResCacheDict);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectInitEnd);
		base.OnStop();
		UIManager.Instance.RemoveIntentFromStack(m_currIntent);
		if (m_isInTaskPool)
		{
			MonoSingleton<UITaskPoolManager>.Instance._0024lQb(this);
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnStop, Name);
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
		Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnPause, Name);
		Debug.Log("UITask.OnPause: " + GetType().Name);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_isOpeningUI = true;
		m_isNeedRegisterPlayerContextEvents = true;
		Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnPreResume, Name);
		InitLayerStateOnLoadAllResCompleted();
		if (m_isInTaskPool)
		{
			MonoSingleton<UITaskPoolManager>.Instance._0024KQb(this);
		}
		bool result = base.OnResume(p1, p2);
		Debug.Log("UITask.OnResume: " + GetType().Name);
		return result;
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		bool result = base.OnNewIntent(p1, p2);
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
			Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnInitOrResumeUpdateView, Name);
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
			Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnStart, Name);
		}
		else if (m_currPipeLineCtx.m_isTaskResume)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.UITask_OnResume, Name);
		}
	}

	protected void DelayPlayProcess(UIProcess p1, ulong p2 = 0uL, Action p3 = null)
	{
		if (p2 == 0)
		{
			PlayUIProcess(p1, p2: true, (UIProcess uIProcess, bool flag) =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
			return;
		}
		PostDelayTicksExecuteAction(() =>
		{
			PlayUIProcess(p1, p2: true, (UIProcess uIProcess, bool flag) =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
		}, p2);
	}

	public IEnumerator PlayUIProcessCoroutine(UIProcess p1)
	{
		bool isEnd = false;
		PlayUIProcess(p1, p2: true, (UIProcess uIProcess, bool flag) =>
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

	public void ShowOrHideLayer(bool p1, SceneLayerBase p2 = null)
	{
		if (State != TaskState.Running)
		{
			return;
		}
		if (p2 == null)
		{
			p2 = MainLayer;
		}
		if (p2 == null)
		{
			return;
		}
		if (p1)
		{
			if (p2.State != SceneLayerBase.LayerState.InStack)
			{
				BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(p2);
			}
		}
		else if (p2.State == SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PopLayer(p2);
		}
	}

	protected UITaskBase ReturnPrevUITask(Action<bool> p1 = null)
	{
		UITaskBase uITaskBase = null;
		UIIntentReturnable intentReturnable = m_currIntent as UIIntentReturnable;
		if (intentReturnable != null && intentReturnable.PrevTaskIntent != null)
		{
			if (!NeedPrepareBeforeStart(intentReturnable.PrevTaskIntent))
			{
				uITaskBase = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent, p1);
				if (uITaskBase == null)
				{
					uITaskBase = UIManager.Instance.StartUITask(intentReturnable.PrevTaskIntent, p2: false, p3: false, null, p1);
				}
			}
			else if (UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName) != null)
			{
				uITaskBase = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent, p1);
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
						if (p1 != null)
						{
							p1(obj: false);
						}
					}
				}, p3: false, p1, () =>
				{
					UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName).ReturnFromRedirectPipLineOnLoadAllResCompleted();
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
			}
		}
		else
		{
			Debug.LogError(string.Format("ReturnPrevUITask fail prev intent is null, " + CurrentIntent.TargetTaskName));
			if (p1 != null)
			{
				p1(obj: true);
			}
		}
		return uITaskBase;
	}

	protected UITaskBase ReturnPrevUITask(Action p1)
	{
		UITaskBase result = null;
		UIIntentReturnable intentReturnable = m_currIntent as UIIntentReturnable;
		if (intentReturnable != null && intentReturnable.PrevTaskIntent != null)
		{
			Action action = () =>
			{
				UIManager.Instance.FindUITaskWithName(intentReturnable.PrevTaskIntent.TargetTaskName).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				if (p1 != null)
				{
					p1();
				}
			};
			if (!NeedPrepareBeforeStart(intentReturnable.PrevTaskIntent))
			{
				result = UIManager.Instance.ReturnUITask(intentReturnable.PrevTaskIntent);
				if (result == null)
				{
					return UIManager.Instance.StartUITask(intentReturnable.PrevTaskIntent, p2: false, p3: false, action);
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
				}, p3: true, null, action);
			}
		}
		if (p1 != null)
		{
			p1();
		}
		return result;
	}

	protected void CollectSprite(List<string> p1, string p2)
	{
		if (p1 != null && !string.IsNullOrEmpty(p2) && !p1.Contains(p2))
		{
			p1.Add(p2);
		}
	}

	public void ShowScene(bool p1, UnitySceneLayer p2)
	{
		if (p2 == null)
		{
			return;
		}
		if (p2 != null)
		{
			foreach (GameObject unitySceneRootObj in p2.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(p1);
			}
		}
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(p2.Scene);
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

	protected void ClearDynamicResourceCache(List<string> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (string item in p1)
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

	protected bool NeedPrepareBeforeStart(UIIntent p1)
	{
		if (!(p1 is UIIntentCustom uIIntentCustom))
		{
			return false;
		}
		return uIIntentCustom.GetStructParam<bool>("NeedPrepareBeforeStart");
	}

	protected static void SetNeedPrepareBeforeStart(UIIntentCustom p1)
	{
		p1.SetParam("NeedPrepareBeforeStart", true);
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

	internal void AppendAllResReadyRedirectCallback(Action p1)
	{
		if (p1 == null)
		{
			return;
		}
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		Action originCallback = pipeLineCtx.m_redirectPipLineOnAllResReady;
		pipeLineCtx.m_redirectPipLineOnAllResReady = () =>
		{
			try
			{
				p1();
			}
			finally
			{
				originCallback?.Invoke();
			}
		};
	}

	internal void AppendPipeLineEndCallback(Action<bool> p1)
	{
		if (p1 == null)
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
				p1(obj);
			}
		};
	}
}
