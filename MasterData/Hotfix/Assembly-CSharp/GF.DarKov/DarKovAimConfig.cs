using UnityEngine;

namespace GF.DarKov;

[CreateAssetMenu(fileName = "DarKovAimConfig", menuName = "新暗区/生成瞄准配置模板")]
public class DarKovAimConfig : ScriptableObject
{
	private static DarKovAimConfig _runtime;

	[Range(0f, 3600f)]
	public float WasdTurnSmoothAngularSpeedDeg = 720f;

	[Range(0f, 180f)]
	public float WasdTurnSnapAngleDeg = 120f;

	[Range(0.1f, 1f)]
	public float PcCrosshairSensitivity = 1f;

	[Range(0f, 3600f)]
	public float AimLineRecenterAngularSpeedDeg = 180f;

	[Range(0f, 10f)]
	public float AimRecenterMoveHoldSeconds = 2f;

	[Range(0f, 100f)]
	public float AimRecenterCursorDistance = 1f;

	[Range(0.05f, 30f)]
	public float AimBaseSensitivity = 1f;

	[Range(0f, 50f)]
	public float AimAccelSensitivity = 2f;

	[Range(0.05f, 10f)]
	public float AimFlickDistance = 0.5f;

	[Range(0.02f, 2f)]
	public float AimFlickTime = 0.12f;

	[Range(0f, 2f)]
	public float AimBoostReleaseTime = 0.15f;

	[Range(0f, 2f)]
	public float AimSensitivityRampTime;

	[Range(0f, 1f)]
	public float AimDragSpeedSmoothTime = 0.04f;

	[Range(0f, 0.1f)]
	public float AimCursorMoveDeadzone = 0.002f;

	[Range(0f, 100f)]
	public float AimLineSpotWorldDistance = 5f;

	[Range(0f, 50f)]
	public float AimAssistVerticalBand = 3f;

	[Range(0f, 20f)]
	public float CameraFollowDamping = 0.5f;

	public static DarKovAimConfig Runtime
	{
		get
		{
			if (_runtime == null)
			{
				_runtime = PBBDCHLHEGL.EOOJPPCBNLE<DarKovAimConfig>(FFHMEDHDOCG.GEEAPPAJGEB("DarKovAimConfig"));
				if (_runtime == null)
				{
					Debug.LogWarning("[瞄准配置] 未找到 DarKovAimConfig 资产,使用默认值。请经菜单「新暗区/生成瞄准配置模板」创建并放到 HitConfig 目录(与 DarKovKnockBackConfig 同处)。");
					_runtime = ScriptableObject.CreateInstance<DarKovAimConfig>();
				}
				FKBGOKFMLFD.KJJDCAEPAGF(_runtime);
			}
			return _runtime;
		}
	}
}
