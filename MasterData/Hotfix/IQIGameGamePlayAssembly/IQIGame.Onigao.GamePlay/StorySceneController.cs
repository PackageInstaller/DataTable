using CfgTable;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.GamePlay;

public class StorySceneController : TSceneController<StorySceneLoader>
{
	private int _scenenID;

	private CfgScene _sceneConfig;

	private Vector3 _centerPos;

	public int sceneID => _scenenID;

	public Vector3 centerPos => _centerPos;

	protected override int blockSize => 20;

	protected override void OnDispose()
	{
		RemoveScene();
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	protected override void AfterLoadScene()
	{
	}

	public override Vector3 GetCenterPosition()
	{
		return _centerPos;
	}

	protected override CfgScene GetSceneCfg()
	{
		return _sceneConfig;
	}

	protected override void SetCameraFollowPlayer()
	{
	}

	protected override void OnBlockChanged(bool isToRemoved, GameObject blockGameObject)
	{
	}

	public override GameObject GetFadeOutEfxPrefab()
	{
		return null;
	}

	public async UniTask EnterScene(int sceneID, Vector3 centerPos)
	{
		_centerPos = centerPos;
		_scenenID = sceneID;
		_sceneConfig = TableCenter.scene.Get(sceneID);
		await EnterScene(LoadSceneMode.Additive);
		MsgDispatcher.Broadcast(MsgEventType.Story_EnterScene);
	}

	public override async UniTask EnterScene(LoadSceneMode loadMode = LoadSceneMode.Single)
	{
		AddAsyncPreloadFinal(UpdateBlockOnEnterScene);
		await LoadScene(GetSceneCfg().SceneName, loadMode);
	}

	public void RemoveScene()
	{
		_scenenID = 0;
		string text = _sceneConfig?.SceneName;
		_sceneConfig = null;
		SceneBlockController sceneBlockController = blockController;
		blockController = null;
		sceneBlockController?.Dispose();
		if (!string.IsNullOrEmpty(text))
		{
			MsgDispatcher.Broadcast(MsgEventType.Story_ExitScene);
			UnLoadScene(text);
		}
	}

	public void RefreshCenterPos(Vector3 centerPos)
	{
		_centerPos = centerPos;
	}
}
