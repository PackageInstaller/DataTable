using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityCameraCtrl : FreeViewCameraController
{
	private static readonly Quaternion opposite = Quaternion.Euler(0f, 180f, 0f);

	private uint _loockAtCameraBlendTimer;

	protected MainCityRegionCtrl regionCtrl => parent as MainCityRegionCtrl;

	public override Action<Func<UniTask>> AddPreloadAfterScene => regionCtrl.sceneCtrl.AddPreloadAfterScene;

	protected override bool isPlayerMoving => regionCtrl.gamepadCtrl.isMoving;

	public override PlayerSightFocus.Priority sightPriority => PlayerSightFocus.Priority.MainScene;

	protected override void OnSceneLoaded()
	{
		base.OnSceneLoaded();
		regionCtrl.gamepadCtrl.onTouchGesture += CameraGesture;
		regionCtrl.gamepadCtrl.onTouchUp += CameraTouchUp;
		regionCtrl.gamepadCtrl.onTouchTap += CameraTouchTap;
	}

	protected override Transform GetPlayerEntityTransform()
	{
		return regionCtrl.entityCtrl.playerAvatarEntity.transform;
	}

	protected override IHouseWall CreateHouseWall(GameObject wallGo)
	{
		return null;
	}

	public async UniTask LookAtGameObject(Transform targetTrans, Vector3 offset = default(Vector3), float offsetRotY = 0f)
	{
		float num = 0.6f;
		float oldTime = cinemachineBrain.m_DefaultBlend.m_Time;
		cinemachineBrain.m_DefaultBlend.m_Time = num;
		targetMain.position = targetTrans.position + offset;
		Quaternion quaternion = targetTrans.rotation * opposite;
		if (offsetRotY != 0f)
		{
			targetMain.rotation = quaternion * Quaternion.Euler(0f, offsetRotY, 0f);
		}
		else
		{
			targetMain.rotation = quaternion;
		}
		vc_LookTarget.gameObject.SetActive(value: true);
		_loockAtCameraBlendTimer = ManagerCenter.Timer.StartOneTimer(num);
		try
		{
			await _loockAtCameraBlendTimer.AwaitTimer();
			_loockAtCameraBlendTimer = 0u;
		}
		finally
		{
			cinemachineBrain.m_DefaultBlend.m_Time = oldTime;
		}
	}

	public void StopLookAtGameObject()
	{
		if (_loockAtCameraBlendTimer != 0)
		{
			_loockAtCameraBlendTimer.StopTimer();
			_loockAtCameraBlendTimer = 0u;
		}
		vc_LookTarget.gameObject.SetActive(value: false);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}
}
