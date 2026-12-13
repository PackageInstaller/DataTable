using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.Utils;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

public class UITaskBase(string _1) : Task(_1)
{
	public class PlayingUpdateViewEffectItem
	{
		public string m_name;

		public DateTime? m_timeOutTime;

		public Action<string> m_onTimeOut;
	}

	public class LayerDesc
	{
		public string m_layerName;

		public string m_layerResPath;

		public bool m_isUILayer;

		public bool m_isLazyLoad;

		public int m_index;

		public bool m_isReserve;
	}

	public class UIControllerDesc
	{
		public string m_ctrlName;

		public string m_luaModuleName;

		public TypeDNName m_ctrlTypeDNName;

		public string m_attachLayerName;

		public string m_attachPath;
	}

	public class DelayTimeExecItem
	{
		public DateTime m_execTargetTime;

		public Action m_action;
	}

	public class PiplineQueueItem
	{
		public UIIntent m_intent;

		public bool m_onlyUpdateView;

		public bool m_canBeSkip;

		public Action<bool> m_onPipelineEnd;
	}

	protected List<string> m_modeDefine;

	protected UIIntent m_currIntent;

	protected string m_currMode;

	protected bool m_isUIInputEnable = true;

	protected bool m_enableUIInputLog = true;

	protected int m_loadingStaticResCorutineCount;

	protected int m_loadingDynamicResCorutineCount;

	protected List<PlayingUpdateViewEffectItem> m_playingUpdateViewEffectList = new List<PlayingUpdateViewEffectItem>();

	protected SceneLayerBase[] m_layerArray;

	protected UIControllerBase[] m_uiCtrlArray;

	protected UITaskPipeLineCtx m_currPipeLineCtx;

	protected Dictionary<string, UnityEngine.Object> m_dynamicResCacheDict = new Dictionary<string, UnityEngine.Object>();

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	protected bool m_blockPipeLine;

	protected bool m_enableUpdateViewAsync;

	private ulong m_lastStartUpdatePipeLineTime;

	private readonly LinkedList<DelayTimeExecItem> m_delayTimeExecList = new LinkedList<DelayTimeExecItem>();

	protected List<PiplineQueueItem> m_piplineQueue = new List<PiplineQueueItem>();

	protected List<string> m_tagList;

	public UIIntent CurrentIntent => m_currIntent;

	protected bool IsUIInputEnable
	{
		get
		{
			if (m_isUIInputEnable)
			{
				return IsGlobalUIInputEnable;
			}
			return false;
		}
	}

	protected static bool IsGlobalUIInputEnable => UIManager.Instance.IsGlobalUIInputEnable();

	protected virtual SceneLayerBase MainLayer
	{
		get
		{
			if (m_layerArray != null && m_layerArray.Length != 0)
			{
				return m_layerArray[0];
			}
			return null;
		}
	}

	protected virtual LayerDesc[] LayerDescArray
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected virtual UIControllerDesc[] UICtrlDescArray
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsNeedPauseTimeOut { get; private set; }

	public virtual void InitlizeBeforeManagerStartIt()
	{
		if (LayerDescArray != null)
		{
			for (int i = 0; i < LayerDescArray.Length; i++)
			{
				LayerDescArray[i].m_index = i;
			}
			m_layerArray = new SceneLayerBase[LayerDescArray.Length];
		}
	}

	public virtual void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
	}

	public bool IsAnyPipeLineRuning()
	{
		if (m_currPipeLineCtx == null || !m_currPipeLineCtx.m_isRuning)
		{
			return m_piplineQueue.Count != 0;
		}
		return true;
	}

	protected sealed override bool OnStart(object _1, Action<bool> _1)
	{
		return OnStart(_1 as UIIntent, _1);
	}

	protected virtual bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		return StartUpdatePipeLine(_1, _1: false, _1: false, _1: true, _1);
	}

	protected UITaskPipeLineCtx GetPipeLineCtx()
	{
		if (m_currPipeLineCtx == null)
		{
			m_currPipeLineCtx = CreatePipeLineCtx();
		}
		return m_currPipeLineCtx;
	}

	protected virtual UITaskPipeLineCtx CreatePipeLineCtx()
	{
		return new UITaskPipeLineCtx();
	}

	protected override void OnStop()
	{
		EnableUIInput(true, true);
		UIManager.Instance.GlobalUIInputBlockClear(Name);
		ClearAllContextAndRes();
		if (m_uiCtrlArray == null)
		{
			return;
		}
		UIControllerBase[] uiCtrlArray = m_uiCtrlArray;
		foreach (UIControllerBase uIControllerBase in uiCtrlArray)
		{
			if (uIControllerBase != null)
			{
				uIControllerBase.Clear();
			}
		}
		m_uiCtrlArray = null;
	}

	protected override void OnPause()
	{
		Debug.Log($"UITask OnPause {Name}");
		EnableUIInput(true, true);
		UIManager.Instance.GlobalUIInputBlockClear(Name);
		SaveContextInIntentOnPause();
		HideAllView();
		ClearContextOnPause();
	}

	protected sealed override bool OnResume(object _1 = null, Action<bool> _1 = null)
	{
		Debug.Log($"UITask OnResume {Name}    param{_1}");
		return OnResume(_1 as UIIntent, _1);
	}

	protected virtual bool OnResume(UIIntent _1, Action<bool> _1 = null)
	{
		m_currPipeLineCtx.m_isTaskResume = true;
		return StartUpdatePipeLine(_1, _1: false, _1: false, _1: true, _1);
	}

	public virtual bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return StartUpdatePipeLine(_1, _1: false, _1: false, _1: true, _1);
	}

	protected bool StartUpdatePipeLine(UIIntent _1 = null, bool _1 = false, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		if (State != TaskState.Running)
		{
			Debug.LogError($"UITaskBase.StartUpdatePipeLine Error: State {State} != TaskState.Running");
			return false;
		}
		if (m_blockPipeLine)
		{
			return false;
		}
		if (m_currPipeLineCtx.m_isRuning)
		{
			if (_1)
			{
				m_piplineQueue.Add(new PiplineQueueItem
				{
					m_canBeSkip = _1,
					m_intent = _1,
					m_onlyUpdateView = _1,
					m_onPipelineEnd = _1
				});
			}
			return false;
		}
		if (_1 && NeedSkipUpdatePipeLine(_1, _1))
		{
			Debug.Log("UITaskBase.StartUpdatePipeLine Skiped");
			return true;
		}
		if (_1 != null && (m_currIntent != _1 || m_currMode != _1.TargetMode))
		{
			if (!SetCurrentMode(_1.TargetMode))
			{
				Debug.LogError($"UITaskBase.StartUpdatePipeLine fail error mode {_1.TargetMode}");
				return false;
			}
			ClearContextOnIntentChange(_1);
			m_currIntent = _1;
		}
		m_currPipeLineCtx.m_isRuning = true;
		m_currPipeLineCtx.m_onPipelineEnd = _1;
		m_lastStartUpdatePipeLineTime = Timer.m_currTick;
		if (m_currPipeLineCtx.m_blockGlobalUIInput)
		{
			EnableUIInput(false, false);
		}
		if (_1)
		{
			StartUpdateView();
			return true;
		}
		if (IsNeedUpdateDataCache())
		{
			UpdateDataCache();
		}
		bool flag = IsNeedLoadStaticRes();
		bool flag2 = IsNeedLoadDynamicRes();
		if (flag | flag2)
		{
			if (flag)
			{
				StartLoadStaticRes();
			}
			if (flag2)
			{
				StartLoadDynamicRes();
			}
			return true;
		}
		if (m_currPipeLineCtx.m_redirectPipLineOnAllResReady != null)
		{
			m_blockPipeLine = true;
			m_currPipeLineCtx.m_redirectPipLineOnAllResReady();
			return true;
		}
		StartUpdateView();
		return true;
	}

	protected virtual bool NeedSkipUpdatePipeLine(UIIntent _1, bool _1)
	{
		if (Timer.m_currTick <= m_lastStartUpdatePipeLineTime)
		{
			return true;
		}
		return false;
	}

	protected virtual bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected virtual void UpdateDataCache()
	{
	}

	protected virtual bool IsNeedLoadStaticRes()
	{
		return MainLayer == null;
	}

	protected virtual void StartLoadStaticRes()
	{
		List<LayerDesc> list = CollectAllStaticResDescForLoad();
		CheckLayerDescArray(list);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (m_layerArray[list.get_Item(num).m_index] != null)
			{
				list.RemoveAt(num);
			}
			else
			{
				m_loadingStaticResCorutineCount++;
			}
		}
		if (list.Count == 0)
		{
			OnLoadStaticResCompleted();
			return;
		}
		foreach (LayerDesc item in list)
		{
			string layerName = item.m_layerName;
			string layerResPath = item.m_layerResPath;
			bool isUILayer = item.m_isUILayer;
			int index = item.m_index;
			if (isUILayer)
			{
				m_currPipeLineCtx.m_layerLoadedInPipe = true;
				SceneManager.Instance.CreateLayer(typeof(UISceneLayer), layerName, layerResPath, (SceneLayerBase sceneLayerBase) =>
				{
					if (sceneLayerBase == null)
					{
						Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
					}
					else
					{
						m_layerArray[index] = sceneLayerBase;
						m_loadingStaticResCorutineCount--;
						OnLoadStaticResCompleted();
					}
				});
				continue;
			}
			if (layerResPath.EndsWith(".unity"))
			{
				SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), layerName, layerResPath, (SceneLayerBase sceneLayerBase) =>
				{
					if (sceneLayerBase == null)
					{
						Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
					}
					else
					{
						m_layerArray[index] = sceneLayerBase;
						m_loadingStaticResCorutineCount--;
						OnLoadStaticResCompleted();
					}
				});
				continue;
			}
			m_currPipeLineCtx.m_layerLoadedInPipe = true;
			SceneManager.Instance.CreateLayer(typeof(ThreeDSceneLayer), layerName, layerResPath, (SceneLayerBase sceneLayerBase) =>
			{
				if (sceneLayerBase == null)
				{
					Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
				}
				else
				{
					m_layerArray[index] = sceneLayerBase;
					m_loadingStaticResCorutineCount--;
					OnLoadStaticResCompleted();
				}
			});
		}
	}

	protected virtual void CheckLayerDescArray(List<LayerDesc> _1)
	{
		if (_1 == null || _1.Count <= 0)
		{
			Debug.LogError("StartLoadStaticRes fail LayerDescArray size error");
			throw new Exception("StartLoadStaticRes fail LayerDescArray size error");
		}
	}

	protected virtual void OnLoadStaticResCompleted()
	{
		if (!IsLoadAllResCompleted())
		{
			return;
		}
		if (State == TaskState.Paused)
		{
			Debug.Log("UITaskBase::StartUpdatePipeLine::OnLoadStaticResCompleted TaskState == Paused, Name: " + Name);
			ClearContextOnUpdateViewEnd();
			EnableUIInput(true, true);
			if (m_currPipeLineCtx.m_onPipelineEnd != null)
			{
				m_currPipeLineCtx.m_onPipelineEnd(obj: false);
			}
		}
		else if (State == TaskState.Stopped)
		{
			Debug.Log("UITaskBase::StartUpdatePipeLine::OnLoadStaticResCompleted TaskState == Stopped, Name: " + Name);
			ClearContextOnUpdateViewEnd();
			EnableUIInput(true, true);
			Action<bool> onPipelineEnd = m_currPipeLineCtx.m_onPipelineEnd;
			ClearAllContextAndRes();
			onPipelineEnd?.Invoke(obj: false);
		}
		else
		{
			OnLoadAllResCompleted();
		}
	}

	protected virtual bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected virtual void StartLoadDynamicRes()
	{
		List<string> list = CollectAllDynamicResForLoad();
		if (list == null || list.Count == 0)
		{
			OnLoadDynamicResCompleted();
			return;
		}
		HashSet<string> hashSet = CalculateDynamicResReallyNeedLoad(list);
		if (hashSet == null || hashSet.Count == 0)
		{
			OnLoadDynamicResCompleted();
			return;
		}
		m_loadingDynamicResCorutineCount++;
		ResourceManager.Instance.StartLoadAssetsCorutine(hashSet, m_dynamicResCacheDict, () =>
		{
			m_loadingDynamicResCorutineCount--;
			OnLoadDynamicResCompleted();
		});
	}

	protected virtual List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected virtual List<LayerDesc> CollectAllStaticResDescForLoad()
	{
		if (MainLayer == null)
		{
			List<LayerDesc> list = new List<LayerDesc>();
			LayerDesc[] layerDescArray = LayerDescArray;
			foreach (LayerDesc layerDesc in layerDescArray)
			{
				if (!layerDesc.m_isLazyLoad)
				{
					list.Add(layerDesc);
				}
			}
			return list;
		}
		return null;
	}

	protected HashSet<string> CalculateDynamicResReallyNeedLoad(List<string> _1)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string item in _1)
		{
			if (!string.IsNullOrEmpty(item) && !m_dynamicResCacheDict.ContainsKey(item))
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	protected virtual void OnLoadDynamicResCompleted()
	{
		if (!IsLoadAllResCompleted())
		{
			return;
		}
		if (State == TaskState.Paused)
		{
			ClearContextOnUpdateViewEnd();
			EnableUIInput(true, true);
			if (m_currPipeLineCtx.m_onPipelineEnd != null)
			{
				m_currPipeLineCtx.m_onPipelineEnd(obj: false);
			}
		}
		else if (State == TaskState.Stopped)
		{
			ClearContextOnUpdateViewEnd();
			EnableUIInput(true, true);
			Action<bool> onPipelineEnd = m_currPipeLineCtx.m_onPipelineEnd;
			ClearAllContextAndRes();
			onPipelineEnd?.Invoke(obj: false);
		}
		else
		{
			OnLoadAllResCompleted();
		}
	}

	public void RedirectPipLineOnAllResReady(Action _1)
	{
		if (m_currPipeLineCtx == null)
		{
			m_currPipeLineCtx = CreatePipeLineCtx();
		}
		m_currPipeLineCtx.m_redirectPipLineOnAllResReady = _1;
	}

	protected virtual void OnLoadAllResCompleted()
	{
		Debug.Log($"OnLoadAllResCompleted task={ToString()}");
		if (m_currPipeLineCtx.m_redirectPipLineOnAllResReady != null)
		{
			m_blockPipeLine = true;
			m_currPipeLineCtx.m_redirectPipLineOnAllResReady();
			return;
		}
		if (m_currPipeLineCtx.m_layerLoadedInPipe)
		{
			InitLayerStateOnLoadAllResCompleted();
			InitAllUIControllers();
		}
		PostOnLoadAllResCompleted();
	}

	public void ReturnFromRedirectPipLineOnLoadAllResCompleted()
	{
		if (m_currPipeLineCtx.m_redirectPipLineOnAllResReady == null)
		{
			Debug.LogError("ReturnFromRedirectPipLineOnLoadAllResCompleted error: m_currPipeLineCtx.m_redirectPipLineOnAllResReady == null, can't ReturnFromRedirectPipLine");
			return;
		}
		m_currPipeLineCtx.m_redirectPipLineOnAllResReady = null;
		m_blockPipeLine = false;
		if (m_currPipeLineCtx.m_layerLoadedInPipe)
		{
			InitLayerStateOnLoadAllResCompleted();
			InitAllUIControllers();
		}
		PostOnLoadAllResCompleted();
	}

	protected virtual void InitLayerStateOnLoadAllResCompleted()
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
	}

	protected virtual void InitAllUIControllers()
	{
		if (UICtrlDescArray == null || UICtrlDescArray.Length == 0)
		{
			return;
		}
		if (m_uiCtrlArray == null)
		{
			m_uiCtrlArray = new UIControllerBase[UICtrlDescArray.Length];
		}
		List<UIControllerBase> list = new List<UIControllerBase>();
		for (int i = 0; i < UICtrlDescArray.Length; i++)
		{
			if (m_uiCtrlArray[i] != null)
			{
				continue;
			}
			UIControllerDesc uIControllerDesc = UICtrlDescArray[i];
			LayerDesc layerDescByName = GetLayerDescByName(uIControllerDesc.m_attachLayerName);
			SceneLayerBase layerByName = GetLayerByName(uIControllerDesc.m_attachLayerName);
			if (layerByName == null)
			{
				if (layerDescByName != null && layerDescByName.m_isLazyLoad)
				{
					continue;
				}
				Debug.LogError($"InitAllUIControllers fail for ctrl={uIControllerDesc.m_ctrlName} can not find layer={uIControllerDesc.m_attachLayerName} in task={ToString()}");
			}
			if (layerByName != null)
			{
				PrefabControllerBase prefabControllerBase = PrefabControllerBase.AddControllerToGameObject(layerByName.LayerPrefabRoot, uIControllerDesc.m_attachPath, uIControllerDesc.m_ctrlTypeDNName, uIControllerDesc.m_ctrlName, uIControllerDesc.m_luaModuleName);
				if (prefabControllerBase == null)
				{
					Debug.LogError($"InitAllUIControllers AddControllerToGameObject fail for ctrl={uIControllerDesc.m_ctrlName} layer={uIControllerDesc.m_attachLayerName} in task={ToString()}");
				}
				m_uiCtrlArray[i] = prefabControllerBase as UIControllerBase;
				list.Add(prefabControllerBase as UIControllerBase);
			}
		}
		foreach (UIControllerBase item in list)
		{
			if (item != null)
			{
				item.BindFields();
			}
		}
	}

	protected virtual void PostOnLoadAllResCompleted()
	{
		StartUpdateView();
	}

	protected virtual bool IsLoadAllResCompleted()
	{
		if (m_loadingStaticResCorutineCount == 0)
		{
			return m_loadingDynamicResCorutineCount == 0;
		}
		return false;
	}

	protected virtual void StartUpdateView()
	{
		if (m_enableUpdateViewAsync)
		{
			m_playingUpdateViewEffectList.Add(null);
			m_corutineHelper.StartCorutine(UpdateViewAsync(() =>
			{
				UnregUpdateViewPlayingEffect();
			}));
		}
		else
		{
			m_playingUpdateViewEffectList.Add(null);
			UpdateView();
			UpdateViewEnd();
			m_playingUpdateViewEffectList.Remove(null);
		}
		if (m_playingUpdateViewEffectList.Count == 0)
		{
			PostUpdateViewBeforeClearContext();
			RaiseNotify(UIManager.UITaskNotifyType.UpdateViewComplete, m_currPipeLineCtx.m_taskNotifyDesc);
			Action<bool> onPipelineEnd = m_currPipeLineCtx.m_onPipelineEnd;
			ClearContextOnUpdateViewEnd();
			EnableUIInput(true, true);
			onPipelineEnd?.Invoke(obj: true);
			PostUpdateView();
		}
	}

	protected virtual void UpdateView()
	{
		throw new NotImplementedException();
	}

	protected virtual void UpdateViewEnd()
	{
	}

	protected virtual IEnumerator UpdateViewAsync(Action _1)
	{
		throw new NotImplementedException();
	}

	protected void EnableUpdateViewAsync()
	{
		m_enableUpdateViewAsync = true;
	}

	protected void RegUpdateViewPlayingEffect(string _1 = null, int _1 = 0, Action<string> _1 = null)
	{
		if (_1 == null)
		{
			m_playingUpdateViewEffectList.Add(null);
			return;
		}
		PlayingUpdateViewEffectItem playingUpdateViewEffectItem = new PlayingUpdateViewEffectItem
		{
			m_name = _1
		};
		if (_1 != 0)
		{
			playingUpdateViewEffectItem.m_timeOutTime = Timer.m_currTime.AddMilliseconds(_1);
			playingUpdateViewEffectItem.m_onTimeOut = _1;
		}
		m_playingUpdateViewEffectList.Add(playingUpdateViewEffectItem);
	}

	protected void UnregUpdateViewPlayingEffect(string _1 = null, bool _1 = false)
	{
		Action<string> action = null;
		if (_1 == null)
		{
			m_playingUpdateViewEffectList.Remove(null);
		}
		else
		{
			PlayingUpdateViewEffectItem playingUpdateViewEffectItem = m_playingUpdateViewEffectList.Find((PlayingUpdateViewEffectItem playingUpdateViewEffectItem2) => playingUpdateViewEffectItem2 != null && playingUpdateViewEffectItem2.m_name == _1);
			if (playingUpdateViewEffectItem != null)
			{
				action = playingUpdateViewEffectItem.m_onTimeOut;
				m_playingUpdateViewEffectList.Remove(playingUpdateViewEffectItem);
			}
		}
		if (_1)
		{
			action?.Invoke(_1);
		}
		if (m_playingUpdateViewEffectList.Count == 0)
		{
			PostUpdateViewBeforeClearContext();
			RaiseNotify(UIManager.UITaskNotifyType.UpdateViewComplete, m_currPipeLineCtx.m_taskNotifyDesc);
			Action<bool> onPipelineEnd = m_currPipeLineCtx.m_onPipelineEnd;
			ClearContextOnUpdateViewEnd();
			EnableUIInput(true, true);
			onPipelineEnd?.Invoke(obj: true);
			PostUpdateView();
		}
	}

	public void PlayUIProcess(UIProcess _1, bool _1 = true, Action<UIProcess, bool> _1 = null)
	{
		if (_1 == null || State == TaskState.Paused || State == TaskState.Stopped)
		{
			if (_1 != null)
			{
				_1(_1, arg2: false);
			}
			return;
		}
		if (m_currPipeLineCtx.m_isRuning)
		{
			RegUpdateViewPlayingEffect(_1.ToString());
			_1.Start((UIProcess arg, bool arg2) =>
			{
				if (_1 != null)
				{
					_1(arg, arg2);
				}
				UnregUpdateViewPlayingEffect(_1.ToString());
			});
			return;
		}
		if (_1)
		{
			EnableUIInput(false, false);
		}
		_1.Start((UIProcess arg, bool arg2) =>
		{
			if (_1)
			{
				EnableUIInput(true, true);
			}
			if (_1 != null)
			{
				_1(arg, arg2);
			}
		});
	}

	protected virtual void PostUpdateView()
	{
		if (State == TaskState.Running && m_piplineQueue.Count != 0)
		{
			PiplineQueueItem piplineQueueItem = m_piplineQueue.get_Item(0);
			m_piplineQueue.RemoveAt(0);
			StartUpdatePipeLine(piplineQueueItem.m_intent, piplineQueueItem.m_onlyUpdateView, piplineQueueItem.m_canBeSkip);
		}
	}

	protected virtual void PostUpdateViewBeforeClearContext()
	{
	}

	protected virtual void HideAllView()
	{
		if (m_layerArray == null || m_layerArray.Length == 0)
		{
			return;
		}
		SceneLayerBase[] layerArray = m_layerArray;
		foreach (SceneLayerBase sceneLayerBase in layerArray)
		{
			if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(sceneLayerBase);
			}
		}
	}

	protected virtual void ClearAllContextAndRes()
	{
		if (m_layerArray != null)
		{
			SceneLayerBase[] layerArray = m_layerArray;
			foreach (SceneLayerBase sceneLayerBase in layerArray)
			{
				if (sceneLayerBase != null)
				{
					SceneManager.Instance.FreeLayer(sceneLayerBase);
				}
			}
		}
		m_dynamicResCacheDict.Clear();
	}

	protected virtual void SaveContextInIntentOnPause()
	{
	}

	protected virtual void ClearContextOnPause()
	{
	}

	protected virtual void ClearContextOnIntentChange(UIIntent _1)
	{
	}

	protected virtual void ClearContextOnUpdateViewEnd()
	{
		m_currPipeLineCtx.Clear();
	}

	public virtual void EnableUIInput(bool _1)
	{
		m_isUIInputEnable = _1;
	}

	public virtual void EnableUIInput(bool _1, bool _1)
	{
		m_isUIInputEnable = _1;
		UIManager.Instance.GlobalUIInputEnable(Name, _1);
	}

	protected LayerDesc GetLayerDescByName(string _1)
	{
		LayerDesc[] layerDescArray = LayerDescArray;
		foreach (LayerDesc layerDesc in layerDescArray)
		{
			if (layerDesc.m_layerName == _1)
			{
				return layerDesc;
			}
		}
		return null;
	}

	protected SceneLayerBase GetLayerByName(string _1)
	{
		SceneLayerBase[] layerArray = m_layerArray;
		foreach (SceneLayerBase sceneLayerBase in layerArray)
		{
			if (sceneLayerBase != null && sceneLayerBase.LayerName == _1)
			{
				return sceneLayerBase;
			}
		}
		return null;
	}

	protected void RegisterModesDefine(string _1, params string[] _1)
	{
		if (m_modeDefine != null)
		{
			throw new Exception("RegisterModesDefine already called");
		}
		m_modeDefine = new List<string> { _1 };
		m_modeDefine.AddRange(_1);
	}

	protected virtual bool SetCurrentMode(string _1)
	{
		if (m_currMode == _1)
		{
			return true;
		}
		if (m_modeDefine != null)
		{
			if (string.IsNullOrEmpty(_1))
			{
				m_currMode = m_modeDefine.get_Item(0);
			}
			else
			{
				if (!m_modeDefine.Contains(_1))
				{
					Debug.LogError($"UITaskBase.SetCurrentMode fail error mode {_1}");
					return false;
				}
				m_currMode = _1;
			}
		}
		return true;
	}

	protected void SetIsNeedPauseTimeOut(bool _1)
	{
		IsNeedPauseTimeOut = _1;
	}

	protected override void OnTick()
	{
		TickForDelayTimeExecuteActionList();
		if (m_corutineHelper != null)
		{
			m_corutineHelper.Tick();
		}
		if (m_playingUpdateViewEffectList.Count == 0)
		{
			return;
		}
		foreach (PlayingUpdateViewEffectItem playingUpdateViewEffect in m_playingUpdateViewEffectList)
		{
			if (playingUpdateViewEffect != null && playingUpdateViewEffect.m_timeOutTime.HasValue && playingUpdateViewEffect.m_timeOutTime <= Timer.m_currTime)
			{
				UnregUpdateViewPlayingEffect(playingUpdateViewEffect.m_name);
				break;
			}
		}
	}

	private void TickForDelayTimeExecuteActionList()
	{
		if (m_delayTimeExecList == null || m_delayTimeExecList.Count == 0)
		{
			return;
		}
		while (m_delayTimeExecList.First != null)
		{
			DelayTimeExecItem value = m_delayTimeExecList.First.Value;
			if (value.m_execTargetTime <= Timer.m_currTime)
			{
				value.m_action();
				m_delayTimeExecList.RemoveFirst();
				continue;
			}
			break;
		}
	}

	public void PostDelayTimeExecuteAction(Action _1, float _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 < 0f)
		{
			_1 = 0f;
		}
		DelayTimeExecItem delayTimeExecItem = new DelayTimeExecItem
		{
			m_execTargetTime = Timer.m_currTime.AddSeconds(_1),
			m_action = _1
		};
		if (m_delayTimeExecList.Count == 0 || m_delayTimeExecList.Last.Value.m_execTargetTime <= delayTimeExecItem.m_execTargetTime)
		{
			m_delayTimeExecList.AddLast(delayTimeExecItem);
			return;
		}
		LinkedListNode<DelayTimeExecItem> linkedListNode = m_delayTimeExecList.First;
		while (linkedListNode.Value.m_execTargetTime <= delayTimeExecItem.m_execTargetTime)
		{
			linkedListNode = linkedListNode.Next;
		}
		m_delayTimeExecList.AddBefore(linkedListNode, delayTimeExecItem);
	}

	public void PostDelayTicksExecuteAction(Action _1, ulong _1)
	{
		ExecAfterTicks(_1, _1);
	}

	public void SetTag(string _1)
	{
		if (m_tagList == null)
		{
			m_tagList = new List<string>();
		}
		if (!m_tagList.Contains(_1))
		{
			m_tagList.Add(_1);
		}
	}

	public bool HasTag(string _1)
	{
		if (m_tagList == null)
		{
			return false;
		}
		return m_tagList.Contains(_1);
	}

	public bool IsLayerInStack()
	{
		if (m_layerArray == null)
		{
			return false;
		}
		SceneLayerBase[] layerArray = m_layerArray;
		foreach (SceneLayerBase sceneLayerBase in layerArray)
		{
			if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
			{
				return true;
			}
		}
		return false;
	}

	protected void RaiseNotify(UIManager.UITaskNotifyType _1, string _1)
	{
		UIManager.Instance.OnUITaskNotify(this, _1, _1);
	}
}
