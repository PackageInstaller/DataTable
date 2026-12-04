using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCitySceneCtrl : TSceneController<MainCitySceneLoader>
{
	public MainCityRegionCtrl regionCtrl => parent as MainCityRegionCtrl;

	protected override int blockSize => 40;

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
		Singleton<EntityDriverEnvironment>.Instance.defaultGroundId = regionCtrl.cfgScene.DefaultGround;
	}

	public void ClearEntityDriverEnvironment()
	{
		Singleton<EntityDriverEnvironment>.Instance.Clear();
	}

	protected override CfgScene GetSceneCfg()
	{
		return regionCtrl.cfgScene;
	}

	protected override int GetCurTimeHour()
	{
		return Singleton<MainCityModule>.Instance.curDisplayTimeHour;
	}

	public override GameObject GetFadeOutEfxPrefab()
	{
		if (Singleton<MainCityModule>.Instance?.mainController?.permanentResource?.GeneralFullScreenFadeOut == null)
		{
			return null;
		}
		return Singleton<MainCityModule>.Instance.mainController.permanentResource.GeneralFullScreenFadeOut;
	}

	protected override void OnGroundColliderActiveChanged(bool isActive)
	{
		if (isActive)
		{
			regionCtrl?.entityCtrl?.AdjustAllExistedEntityPos();
		}
	}

	protected override void SetCameraFollowPlayer()
	{
		MainCityPlayerAvatarEntity playerAvatarEntity = regionCtrl.entityCtrl.playerAvatarEntity;
		regionCtrl.cameraCtrl.SetCameraRotationY(playerAvatarEntity.dynPlayerAvatarEntity.dirEuler.y);
		regionCtrl.cameraCtrl.CharacterFllowLook(playerAvatarEntity.transform, playerAvatarEntity.transform, isInstantly: true);
	}

	public override Vector3 GetCenterPosition()
	{
		if (_avatarTrans != null)
		{
			return _avatarTrans.position;
		}
		return regionCtrl.entityCtrl.playerAvatarEntity?.transform.position ?? Vector3.zero;
	}

	protected override void OnBlockChanged(bool isToRemoved, GameObject blockGameObject)
	{
		if (regionCtrl != null && regionCtrl.isValid)
		{
			regionCtrl.displayObjCtrl.OnSceneBlockChanged(isToRemoved, blockGameObject);
			regionCtrl.mapRoomCtrl.OnSceneBlockChanged(isToRemoved, blockGameObject);
		}
	}

	protected override void OnDispose()
	{
		ClearEntityDriverEnvironment();
		base.OnDispose();
	}

	public async UniTask ChangeSceneRenderTime(int hourBefore, int hour24)
	{
		bool flag = CheckIsNight(hourBefore);
		bool flag2 = CheckIsNight(hour24);
		if (flag != flag2)
		{
			await RefreshSceneOnChangeTime();
			regionCtrl.mediaCtrl.RefreshLevelBGMPlay();
		}
	}

	private async UniTask RefreshSceneOnChangeTime()
	{
		ChangeDayNightBaseRender(isInit: false);
		CfgScene cfgScene = GetSceneCfg();
		if (!cfgScene.BlockLoad)
		{
			LogGame.LogWarning("时间变化刷新场景失败：非分块地图无法在地图内刷新场景（因为需要重新切换整个场景）");
			return;
		}
		await blockController.LoadSceneBlockOnceAsync(GameGlobalConst.FarEnoughPosition);
		blockController.ChangeSceneName(cfgScene.SceneName, GetSceneName(cfgScene));
		await AwaitBlockLoad();
	}
}
