using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PopUpUIModule : Singleton<PopUpUIModule>
{
	internal class PopUpUITask : IReusableClass
	{
		public Type windowType { get; set; }

		public UIBaseData uiData { get; set; }

		public UniTaskCompletionSource completionSource { get; set; }

		public uint MaxStore => 2u;

		public void OnReset()
		{
			windowType = null;
			uiData = null;
			completionSource = null;
		}
	}

	private float _lastUpdateTime;

	private readonly Queue<PopUpUITask> _popUpUIQueue = new Queue<PopUpUITask>();

	private PopUpUITask _popUITask;

	public bool hasPopUpUI => _popUpUIQueue.Count > 0;

	private PopUpUIModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		AddEventListener();
	}

	public void ClearModule()
	{
		RemoveEventListener();
		PopUpUITask popUITask = _popUITask;
		_popUITask = null;
		PopUpUITask popUpUITask = default;
		while (_popUpUIQueue.TryDequeue(ref popUpUITask))
		{
			UIBaseData uiData = popUpUITask.uiData;
			popUpUITask.uiData = null;
			UniTaskCompletionSource completionSource = popUpUITask.completionSource;
			popUpUITask.completionSource = null;
			completionSource?.TrySetCanceled();
			if (popUpUITask != popUITask && uiData != null)
			{
				ClassPool.PutAutoType(uiData);
			}
			ClassPool<PopUpUITask>.Put(popUpUITask);
		}
	}

	private void AddEventListener()
	{
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		MsgDispatcher.AddListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
	}

	private void RemoveEventListener()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		MsgDispatcher.RemoveListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (_popUITask != null && _popUITask.windowType == windowType && !isShow)
		{
			PopUpEnd();
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (!(Time.time - _lastUpdateTime < 0.1f))
		{
			_lastUpdateTime = Time.time;
			if (_popUITask == null && _popUpUIQueue.Count != 0 && !Singleton<StoryManager>.Instance.isPlaying && !Singleton<GuideModule>.Instance.isGuidePanelOpen)
			{
				PopUpUI().Forget();
			}
		}
	}

	private async UniTaskVoid PopUpUI()
	{
		_popUITask = _popUpUIQueue.Peek();
		try
		{
			if (!(await ManagerCenter.UI.ShowWindowAsync(_popUITask.windowType, _popUITask.uiData)))
			{
				PopUpEnd();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			PopUpEnd();
		}
	}

	private void PopUpEnd()
	{
		PopUpUITask popUITask = _popUITask;
		if (popUITask != null)
		{
			_popUITask = null;
			_popUpUIQueue.Dequeue();
			UniTaskCompletionSource completionSource = popUITask.completionSource;
			popUITask.completionSource = null;
			ClassPool<PopUpUITask>.Put(popUITask);
			completionSource?.TrySetResult();
		}
	}

	public void PopUpUILevelUpTips(UD_LevelUpTips uiData)
	{
		EnqueuePopUpUI(typeof(UILevelUpTips), uiData);
	}

	public void PopUpUIItemGet(UD_ItemGet uiData)
	{
		EnqueuePopUpUI(typeof(UIItemGet), uiData);
	}

	public UniTask PopUpUIItemGetAsync(UD_ItemGet uiData)
	{
		if (uiData == null)
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource uniTaskCompletionSource = new UniTaskCompletionSource();
		EnqueuePopUpUI(typeof(UIItemGet), uiData, uniTaskCompletionSource);
		return uniTaskCompletionSource.Task;
	}

	private void EnqueuePopUpUI(Type windowType, UIBaseData uiData, UniTaskCompletionSource completionSource = null)
	{
		PopUpUITask popUpUITask = ClassPool<PopUpUITask>.Get();
		popUpUITask.windowType = windowType;
		popUpUITask.uiData = uiData;
		popUpUITask.completionSource = completionSource;
		_popUpUIQueue.Enqueue(popUpUITask);
	}
}
