using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class CoreGameplayDependentMiniGame : BaseMiniGameController
{
	public const float MoveCheckInterval = 0.1f;

	private Transform _originalCameraFollow;

	private Transform _originalCameraLoockAt;

	public MiniGamePadCtrl gamePad { get; protected set; }

	public MiniGamePlayerAvatarEntity playerAvatarEntity { get; protected set; }

	public CoreGameplayDependentMiniGame()
	{
		gamePad = AddSubController<MiniGamePadCtrl>();
	}

	protected abstract UniTask PrepareGameplayScene(int cid);

	protected abstract Transform GetPlayerAvatarHolder();

	protected abstract void OnUpdateCheckMove();

	protected abstract void OnExit();

	protected abstract void OnEnter();

	public override async UniTask Enter(int cid)
	{
		await base.Enter(cid);
		await PrepareGameplayScene(cid);
		playerAvatarEntity = ClassPool<MiniGamePlayerAvatarEntity>.Get();
		playerAvatarEntity.Init(this);
		await LoadPlayerAvatar();
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		curSceneArea.sceneCtrl.SetTemplateCenterPosAvatar(playerAvatarEntity.transform);
		ReplaceCameraTarget();
		await curSceneArea.PrepareMiniGame();
		await gamePad.Active();
		OnEnter();
	}

	protected async UniTask LoadPlayerAvatar()
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		await playerAvatarEntity.CloneOtherEntity(curSceneArea.GetPlayerAvatarEntity(), GetPlayerAvatarHolder());
	}

	public override async UniTask Exit(Vector3 teleportPos = default(Vector3), float playerRotationY = 0f)
	{
		gamePad.Deactive();
		playerAvatarEntity.transform.SetParent(null);
		OnExit();
		await base.Exit(teleportPos, playerRotationY);
		playerAvatarEntity.SetActive(v: false);
		IGameplaySceneArea curArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		await curArea.RecoverSceneAfterMiniGame(teleportPos, playerRotationY);
		RecoverOriginalCameraTarget();
		curArea.sceneCtrl.SetTemplateCenterPosAvatar(null);
		playerAvatarEntity.Free();
		playerAvatarEntity = null;
	}

	private void ReplaceCameraTarget()
	{
		TCameraController cameraCtrl = Singleton<GameplayAreaManager>.Instance.curSceneArea.cameraCtrl;
		_originalCameraFollow = cameraCtrl.characterVirtualCamera.Follow;
		_originalCameraLoockAt = cameraCtrl.characterVirtualCamera.LookAt;
		Transform transform = playerAvatarEntity.transform;
		cameraCtrl.CharacterFllowLook(transform, transform);
	}

	private void RecoverOriginalCameraTarget()
	{
		Singleton<GameplayAreaManager>.Instance.curSceneArea.cameraCtrl.CharacterFllowLook(_originalCameraFollow, _originalCameraLoockAt);
		_originalCameraFollow = null;
		_originalCameraLoockAt = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		playerAvatarEntity?.OnUpdate(deltaTime);
	}

	public void CheckMove()
	{
		OnUpdateCheckMove();
	}
}
