using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class TRegionController : TModuleController
{
	private int _sceneLocks;

	private int _uiLocks;

	private bool _sceneVisible = true;

	private bool _uiVisible;

	public bool isShowingSceneAndUI
	{
		get
		{
			if (!isShowingScene)
			{
				return isShowingUI;
			}
			return true;
		}
	}

	public bool isShowingScene { get; private set; }

	public bool isShowingUI { get; private set; }

	protected override void OnSceneLoaded()
	{
		OnRegionSceneLoaded();
		Singleton<PlayerSightFocus>.Instance.BackToMainScene();
	}

	protected abstract void OnRegionSceneLoaded();

	protected async UniTask ShowDefautUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		RemoveLock(ref _uiLocks, owner);
		if (_uiLocks == 0 && !_uiVisible)
		{
			_uiVisible = true;
			isShowingUI = true;
			await OnShowDefautUI();
			isShowingUI = false;
		}
	}

	protected void HideDefautUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		AddLock(ref _uiLocks, owner);
		if (_uiVisible)
		{
			_uiVisible = false;
			OnHideDefautUI();
		}
	}

	protected async UniTask ShowScene(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		RemoveLock(ref _sceneLocks, owner);
		if (_sceneLocks == 0 && !_sceneVisible)
		{
			_sceneVisible = true;
			isShowingScene = true;
			await OnShowScene();
			Singleton<PlayerSightFocus>.Instance.BackToMainScene();
			isShowingScene = false;
		}
	}

	protected void HideScene(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		AddLock(ref _sceneLocks, owner);
		if (_sceneVisible)
		{
			_sceneVisible = false;
			OnHideScene();
		}
	}

	private static void AddLock(ref int locks, GameplayVisibilityOwner owner)
	{
		locks |= (int)owner;
	}

	private static void RemoveLock(ref int locks, GameplayVisibilityOwner owner)
	{
		locks &= (int)(~owner);
	}

	protected virtual async UniTask ShowSceneAndUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		await ShowScene(owner);
		await ShowDefautUI(owner);
	}

	protected virtual void HideSceneAndUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		HideDefautUI(owner);
		HideScene(owner);
	}

	protected abstract UniTask OnShowDefautUI();

	protected abstract void OnHideDefautUI();

	protected abstract UniTask OnShowScene();

	protected abstract void OnHideScene();
}
