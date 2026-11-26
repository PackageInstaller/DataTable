using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public class WorldManagerManualUpdateGlobalCheckHost : IManualUpdateGlobalCheckHost
{
	private const float EffectLodGlobalDirtyPosEpsilonSqr = 0.0009f;

	private const float EffectLodGlobalDirtyRotEpsilonDeg = 0.2f;

	private static int _effectLODToolGlobalDirtyFrame = -1;

	private Vector3 _lastCameraPos;

	private Quaternion _lastCameraRot = Quaternion.identity;

	private bool _lastOnlyLowLod;

	private bool _lastSceneEffectLodShowOnlyLow;

	private bool _lastShowAllSkillEffectLod;

	private bool _lastEffectQualityMid;

	private bool _lastEffectQualityHigh;

	public static bool EffectLODToolGlobalDirtyThisFrame => _effectLODToolGlobalDirtyFrame == Time.frameCount;

	public void OnReset()
	{
		_effectLODToolGlobalDirtyFrame = -1;
		_lastCameraPos = Vector3.zero;
		_lastCameraRot = Quaternion.identity;
		_lastOnlyLowLod = false;
		_lastSceneEffectLodShowOnlyLow = false;
		_lastShowAllSkillEffectLod = false;
		_lastEffectQualityMid = false;
		_lastEffectQualityHigh = false;
	}

	public bool CheckDirty()
	{
		Camera main = Camera.main;
		Vector3 vector = ((main != null) ? main.transform.position : Vector3.zero);
		Quaternion quaternion = ((main != null) ? main.transform.rotation : Quaternion.identity);
		bool onlyLowLod = EffectGMTools.onlyLowLod;
		bool sceneEffectLodShowOnlyLow = EffectGMTools.SceneEffectLodShowOnlyLow;
		bool showAllSkillEffectLod = EffectGMTools.ShowAllSkillEffectLod;
		bool effectQualitySettings_Mid = EffectGMTools.EffectQualitySettings_Mid;
		bool effectQualitySettings_High = EffectGMTools.EffectQualitySettings_High;
		bool flag = (vector - _lastCameraPos).sqrMagnitude > 0.0009f;
		bool flag2 = main != null && Quaternion.Angle(quaternion, _lastCameraRot) > 0.2f;
		int num;
		if (!(flag | flag2) && onlyLowLod == _lastOnlyLowLod && sceneEffectLodShowOnlyLow == _lastSceneEffectLodShowOnlyLow && showAllSkillEffectLod == _lastShowAllSkillEffectLod && effectQualitySettings_Mid == _lastEffectQualityMid)
		{
			num = ((effectQualitySettings_High != _lastEffectQualityHigh) ? 1 : 0);
			if (num == 0)
			{
				goto IL_011b;
			}
		}
		else
		{
			num = 1;
		}
		_effectLODToolGlobalDirtyFrame = Time.frameCount;
		_lastCameraPos = vector;
		_lastCameraRot = quaternion;
		_lastOnlyLowLod = onlyLowLod;
		_lastSceneEffectLodShowOnlyLow = sceneEffectLodShowOnlyLow;
		_lastShowAllSkillEffectLod = showAllSkillEffectLod;
		_lastEffectQualityMid = effectQualitySettings_Mid;
		_lastEffectQualityHigh = effectQualitySettings_High;
		goto IL_011b;
		IL_011b:
		return (byte)num != 0;
	}
}
