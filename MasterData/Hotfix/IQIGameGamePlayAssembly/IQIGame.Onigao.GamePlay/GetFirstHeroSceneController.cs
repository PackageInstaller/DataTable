using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroSceneController : TModuleController
{
	public const string SceneName = "Dialog_Lottery";

	public GetFirstHeroSceneLoader _sceneLoader = new GetFirstHeroSceneLoader();

	private bool _startEnter;

	private Camera _previousMainCamera;

	private Camera _sceneCamera;

	private bool _previousCameraHidden;

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public async UniTask EnterScene()
	{
		_previousMainCamera = ManagerCenter.UI.MainCamera;
		_startEnter = true;
		await ManagerCenter.Scene.LoadAbSceneAsync("Dialog_Lottery", LoadSceneMode.Additive, _sceneLoader);
	}

	public async UniTask Unload()
	{
		_startEnter = false;
		RestorePreviousCamera();
		await ManagerCenter.Scene.UnloadSceneAsync("Dialog_Lottery");
	}

	public void AddPreloadAfterScene(Func<UniTask> preloadFunc)
	{
		_sceneLoader.AddAsyncPreload(preloadFunc);
	}

	public void UseSceneCamera(Camera sceneCamera)
	{
		if (_startEnter)
		{
			if (sceneCamera == null || !sceneCamera.isActiveAndEnabled || sceneCamera.gameObject.scene.name != "Dialog_Lottery" || !sceneCamera.CompareTag("MainCamera"))
			{
				throw new InvalidOperationException("首抽场景主相机尚未生效，不能隐藏之前的主相机。");
			}
			_sceneCamera = sceneCamera;
			if (_previousMainCamera != null && _previousMainCamera != sceneCamera && _previousMainCamera.gameObject.activeSelf)
			{
				_previousCameraHidden = true;
				_previousMainCamera.gameObject.SetActive(value: false);
			}
		}
	}

	private void RestorePreviousCamera()
	{
		Camera sceneCamera = _sceneCamera;
		Camera previousMainCamera = _previousMainCamera;
		bool previousCameraHidden = _previousCameraHidden;
		_sceneCamera = null;
		_previousMainCamera = null;
		_previousCameraHidden = false;
		if (sceneCamera != null)
		{
			sceneCamera.gameObject.SetActive(value: false);
		}
		if (previousCameraHidden && previousMainCamera != null)
		{
			previousMainCamera.gameObject.SetActive(value: true);
		}
	}

	protected override void OnDispose()
	{
		if (_startEnter)
		{
			Unload().Forget();
		}
	}
}
