using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroCameraController : FreeViewCameraController
{
	private GetFirstHeroController mainController = Singleton<GetFirstHeroModule>.Instance.mainController;

	public override Action<Func<UniTask>> AddPreloadAfterScene => mainController.sceneCtrl.AddPreloadAfterScene;

	protected override bool isPlayerMoving => mainController.gamepadCtrl.isMoving;

	public override PlayerSightFocus.Priority sightPriority => PlayerSightFocus.Priority.MainScene;

	protected override void PreloadCamera(GameObject cameraRoot)
	{
		base.PreloadCamera(cameraRoot);
		vcCharCameraBody.m_CameraDistance = 1f;
		SetPOV(vcCharCameraPov, new Vector2(0f, 0f), new Vector2(180f, 180f));
	}

	protected override IHouseWall CreateHouseWall(GameObject wallGo)
	{
		return null;
	}

	protected override Transform GetPlayerEntityTransform()
	{
		return mainController.playerAvatar.transform;
	}
}
