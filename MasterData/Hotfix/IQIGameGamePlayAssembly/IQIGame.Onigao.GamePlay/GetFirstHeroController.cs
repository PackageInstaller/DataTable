using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroController : TController
{
	private bool _isInited;

	private GameObject _heroGoBefore;

	private GameObject _heroGoAfter;

	private GameObject _showEffect;

	private uint _uniqueDelayTimer;

	private bool _isLoadingStart;

	public GetFirstHeroSceneController sceneCtrl { get; private set; }

	public GetFirstHeroSceneGamePad gamepadCtrl { get; private set; }

	public GetFirstHeroCameraController cameraCtrl { get; private set; }

	public GetFirstHeroScenePlayerAvatar playerAvatar { get; private set; }

	public AutoResetUniTaskCompletionSource mainTask { get; private set; }

	public GameObject backWall { get; private set; }

	public void Init()
	{
		_isInited = true;
		ManagerCenter.Audio.AddBgm(103);
		sceneCtrl = AddSubController<GetFirstHeroSceneController>();
		gamepadCtrl = AddSubController<GetFirstHeroSceneGamePad>();
		cameraCtrl = AddSubController<GetFirstHeroCameraController>();
		gamepadCtrl.onClickInteract += OnClickInteractBtn;
	}

	public async UniTask Enter()
	{
		Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Story, null);
		_isLoadingStart = true;
		DispatchInnerEvent(TControllerEvent.OnModuleGameplayInit);
		sceneCtrl.AddPreloadAfterScene(Preload);
		await sceneCtrl.EnterScene();
		if (_isInited)
		{
			DispatchInnerEvent(TControllerEvent.OnSceneLoaded);
			Transform bindPoint = playerAvatar.bindPointComponent.GetBindPoint(EntityBindPointCommonType.Bottom);
			cameraCtrl.CharacterFllowLook(bindPoint, bindPoint, isInstantly: true);
			sceneCtrl.UseSceneCamera(cameraCtrl.mainCamera);
			await gamepadCtrl.Active();
			if (_isInited)
			{
				Singleton<LoadingModule>.Instance.EndLoading();
				_isLoadingStart = false;
			}
		}
	}

	private async UniTask Preload()
	{
		playerAvatar = new GetFirstHeroScenePlayerAvatar();
		await playerAvatar.Load(GameObject.Find("EntityRoot").transform);
		if (!_isInited)
		{
			return;
		}
		playerAvatar.transform.position = new Vector3(0f, 0f, 10f);
		backWall = GameObject.Find("Wall/BackWall");
		_heroGoBefore = GameObject.Find("KeyRoot/MasterSoul");
		_heroGoAfter = GameObject.Find("KeyRoot/FinalSoul")?.transform.GetChild(0)?.gameObject;
		if (_heroGoAfter == null)
		{
			LogGame.LogError("场景上找不到KeyRoot/FinalSoul节点，请确认其存在且默认显示，隐藏时请隐藏内部的Root节点");
			return;
		}
		_showEffect = GameObject.Find("KeyRoot/ShowEffect")?.transform.GetChild(0)?.gameObject;
		if (_showEffect == null)
		{
			LogGame.LogError("场景上找不到KeyRoot/ShowEffect节点，请确认其存在且默认显示，隐藏时请隐藏内部的Root节点");
			return;
		}
		_heroGoBefore.SetActive(value: true);
		_heroGoAfter.SetActive(value: false);
		_showEffect.SetActive(value: false);
		gamepadCtrl.BackWallFollow();
	}

	public async UniTask WaitLeave()
	{
		_ = 1;
		try
		{
			mainTask = AutoResetUniTaskCompletionSource.Create();
			await mainTask.Task;
			playerAvatar.Dispose();
			playerAvatar = null;
			await sceneCtrl.Unload();
		}
		catch (OperationCanceledException)
		{
		}
	}

	public void CallMainTaskComplete()
	{
		if (mainTask != null)
		{
			mainTask.TrySetResult();
			mainTask = null;
		}
	}

	public void CallMainTaskCancel()
	{
		if (mainTask != null)
		{
			mainTask.TrySetCanceled();
			mainTask = null;
		}
	}

	private void OnClickInteractBtn()
	{
		gamepadCtrl.Disable();
		PlayFinalAnimation().Forget();
	}

	private async UniTaskVoid PlayFinalAnimation()
	{
		_ = 1;
		try
		{
			_showEffect.SetActive(value: true);
			_uniqueDelayTimer = ManagerCenter.Timer.StartOneTimer(0.3f);
			await _uniqueDelayTimer.AwaitTimer();
			_uniqueDelayTimer = 0u;
			_heroGoBefore.SetActive(value: false);
			_heroGoAfter.SetActive(value: true);
			_uniqueDelayTimer = ManagerCenter.Timer.StartOneTimer(2f);
			await _uniqueDelayTimer.AwaitTimer();
			_uniqueDelayTimer = 0u;
			CallMainTaskComplete();
		}
		catch (OperationCanceledException)
		{
		}
		_uniqueDelayTimer = 0u;
	}

	private void ClearUniqueDelayTimer()
	{
		if (_uniqueDelayTimer != 0)
		{
			_uniqueDelayTimer.StopTimer();
			_uniqueDelayTimer = 0u;
		}
	}

	protected override void OnDispose()
	{
		if (_isInited)
		{
			_isInited = false;
			ManagerCenter.Audio.RemoveBgm(103);
			CallMainTaskCancel();
			ClearUniqueDelayTimer();
			if (_isLoadingStart)
			{
				Singleton<LoadingModule>.Instance.EndLoading();
				_isLoadingStart = false;
			}
			playerAvatar?.Dispose();
			backWall = null;
			_showEffect = null;
			_heroGoBefore = null;
			_heroGoAfter = null;
		}
	}
}
