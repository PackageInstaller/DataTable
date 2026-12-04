using CfgTable;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandSceneController : TSceneController<HomeLandSceneLoader>
{
	private int _scenenID;

	private CfgScene _sceneConfig;

	private Vector3 _centerPos;

	public SceneBlockController _blockController { get; private set; }

	public int sceneID => _scenenID;

	public Vector3 centerPos => _centerPos;

	protected override int blockSize => 20;

	private HomeLandMainCtrl MainCtrl => parent as HomeLandMainCtrl;

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	protected override CfgScene GetSceneCfg()
	{
		return _sceneConfig;
	}

	protected override void SetCameraFollowPlayer()
	{
		FakerPlayerEntity fakerPlayer = MainCtrl.FakerPlayer;
		MainCtrl.cameraCtrl.CharacterFllowLook(fakerPlayer.transform, fakerPlayer.transform, isInstantly: true);
	}

	public override Vector3 GetCenterPosition()
	{
		return Vector3.zero;
	}

	public override GameObject GetFadeOutEfxPrefab()
	{
		return null;
	}

	protected override void OnBlockChanged(bool isToRemoved, GameObject blockGameObject)
	{
	}

	public async UniTask EnterScene(int sceneID, Vector3 centerPos)
	{
		_centerPos = centerPos;
		_scenenID = sceneID;
		await EnterScene();
	}

	public override async UniTask EnterScene(LoadSceneMode loadMode = LoadSceneMode.Single)
	{
		AddAsyncPreloadFinal(SetCamera);
		string sceneName = "HomeLand";
		await LoadScene(sceneName, loadMode);
	}

	private async UniTask SetCamera()
	{
		SetCameraFollowPlayer();
	}

	public void RemoveScene()
	{
		_scenenID = 0;
		string text = "HomeLand";
		_sceneConfig = null;
		if (_blockController != null)
		{
			_blockController.Dispose();
			_blockController = null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			UnLoadScene(text);
		}
	}
}
