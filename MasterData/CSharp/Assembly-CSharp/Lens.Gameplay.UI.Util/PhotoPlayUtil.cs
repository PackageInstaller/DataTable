using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.Util;

public static class PhotoPlayUtil
{
	public static bool CanPlayerSkillInputPhoto()
	{
		PlayerData playerData = EntityManager.MainPlayer?.GetData<PlayerData>();
		if (playerData != null)
		{
			if (playerData.CanPlayerSkillInput(EPlayerInputType.ignoreMove))
			{
				return playerData.CanPlayerSkillInput(EPlayerInputType.ignoreJump);
			}
			return false;
		}
		return true;
	}

	public static bool CanPlayerSkillCameraPhoto()
	{
		ECameraType tacticsType = CameraManager.GetTacticsType();
		if (tacticsType == ECameraType.UltimateSkill || tacticsType == ECameraType.SkillTimeline)
		{
			return false;
		}
		return true;
	}

	public static bool IsMainControlInPLatform()
	{
		Vector3 relativePos;
		Quaternion relativeRot;
		Transform platformTransform;
		return AzurWorld.WorldUnitGroupManager.TryGetControllingEntityRelativeTR2Platform(out relativePos, out relativeRot, out platformTransform);
	}
}
