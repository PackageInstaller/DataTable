using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MenuCameraTacticsManager : NewCameraTacticsBase
{
	public float CameraSearchPos(Transform lookAtPoint, float deltaPosYBetweenEntityAndNode)
	{
		if (cineMachineCamera == null || lookAtPoint == null)
		{
			return deltaPosYBetweenEntityAndNode;
		}
		CinemachineFramingTransposer cinemachineFramingTransposer = cineMachineCamera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineFramingTransposer;
		if (cinemachineFramingTransposer == null)
		{
			return deltaPosYBetweenEntityAndNode;
		}
		HeroEntity heroEntity = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl(isMainHero: true)?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			MJLog.LogError("获取主控失败");
			return deltaPosYBetweenEntityAndNode;
		}
		if (GetIsInWater(heroEntity))
		{
			cinemachineFramingTransposer.m_TrackedObjectOffset = new Vector3(0f, 0.05f, 0f);
		}
		else
		{
			cinemachineFramingTransposer.m_TrackedObjectOffset = new Vector3(0f, 0f, 0f);
		}
		Transform rawTransform = heroEntity.transform.GetRawTransform();
		Vector3 position = rawTransform.position;
		string bloodBarNode = heroEntity.data.unitConfig.bloodBarNode;
		Transform transform = rawTransform.FindInChildren(bloodBarNode, includeHidden: true);
		if (transform != null)
		{
			Vector3 position2 = transform.position;
			deltaPosYBetweenEntityAndNode = ((deltaPosYBetweenEntityAndNode != 0f) ? deltaPosYBetweenEntityAndNode : (position2.y - position.y));
		}
		Vector3 position3 = new Vector3(position.x, position.y + deltaPosYBetweenEntityAndNode, position.z);
		Vector3 eulerAngles = rawTransform.rotation.eulerAngles;
		eulerAngles = new Vector3(eulerAngles.x, eulerAngles.y + 180f, eulerAngles.z);
		if (InKiBoTransformMainControl())
		{
			lookAtPoint.position = new Vector3(position3.x, position3.y + 1f, position3.z);
			lookAtPoint.rotation = Quaternion.Euler(eulerAngles);
		}
		else
		{
			lookAtPoint.position = position3;
			lookAtPoint.rotation = Quaternion.Euler(eulerAngles);
		}
		return deltaPosYBetweenEntityAndNode;
	}

	public void RefreshLookAndFollow(Transform point)
	{
		cineMachineCamera.LookAt = point;
		cineMachineCamera.Follow = point;
	}

	private static bool GetIsInWater(HeroEntity mainHero)
	{
		if (mainHero == null)
		{
			return false;
		}
		if (mainHero.state.GetCurrentStateType() == EFsmStateType.Swim)
		{
			return true;
		}
		return false;
	}

	private static bool InKiBoTransformMainControl()
	{
		return AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform;
	}
}
