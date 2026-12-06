using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class ActionCameraPathMgr : MonoBehaviour
{
	public static readonly string PATH_RESOURCE_FOLDER = "ActionCameraPath/";

	public static readonly string DungeonStartPath = "DungeonStartPath";

	public static float TIME_SMOOTH_IN = 0.3f;

	public static float TIME_SMOOTH_OUT = 0.3f;

	private ActionCameraPathData _acpd;

	private float _simulateBegin = -1f;

	private bool _mirrorPath;

	private Action _completedAction;

	public void PlayActionCameraPath(string in_assetName)
	{
		PlayActionCameraPath(in_assetName, null);
	}

	public void PlayActionCameraPath(string in_assetName, Action completedAction)
	{
		_acpd = null;
		_simulateBegin = -1f;
		_mirrorPath = false;
		DCombater playerDcombater = getPlayerDcombater();
		if (playerDcombater == null || playerDcombater.BindChar == null || playerDcombater.BindChar.ActiveModel == null)
		{
			return;
		}
		Camera camera = getCamera();
		if (camera == null)
		{
			return;
		}
		string path = PATH_RESOURCE_FOLDER + in_assetName;
		_acpd = Singleton<AssetsManager>.Get().Load<ActionCameraPathData>(path);
		if (_acpd == null)
		{
			return;
		}
		if (_acpd.TimeLength <= 0f || _acpd.PathLength <= 0f || _acpd.DictPathTimePercent == null || _acpd.CurveLag == null || _acpd.CurveLag.length == 0 || _acpd.CurveSpeed == null || _acpd.CurveSpeed.length == 0)
		{
			_acpd = null;
			return;
		}
		_completedAction = completedAction;
		Vector3 normalized = (playerDcombater.BindChar.Rotation * Vector3.forward).normalized;
		Vector3 normalized2 = (camera.transform.position - playerDcombater.BindChar.Position).normalized;
		float num = Vector3.SignedAngle(normalized, normalized2, Vector3.up);
		Vector3 forward = Vector3.forward;
		Vector3 normalized3 = _acpd.PathStartPosition.normalized;
		float num2 = Vector3.SignedAngle(forward, normalized3, Vector3.up);
		if (num * num2 < 0f)
		{
			_mirrorPath = true;
		}
		transform.rotation = playerDcombater.BindChar.Rotation;
		transform.position = playerDcombater.BindChar.ActiveModel.transform.position;
		camera.transform.parent = transform;
		_simulateBegin = GLMisc.GetFrameTime();
		Update();
	}

	private void Update()
	{
		if (_acpd == null)
		{
			return;
		}
		DCombater playerDcombater = getPlayerDcombater();
		if (playerDcombater == null || playerDcombater.BindChar == null || playerDcombater.BindChar.ActiveModel == null)
		{
			return;
		}
		Transform cameraCradleTrans = getCameraCradleTrans();
		if (cameraCradleTrans == null)
		{
			return;
		}
		Camera camera = getCamera();
		if (camera == null || _simulateBegin < 0f)
		{
			return;
		}
		float num = GLMisc.GetFrameTime() - _simulateBegin;
		if (TIME_SMOOTH_IN < 0f)
		{
			TIME_SMOOTH_IN = 0f;
			camera.transform.localPosition = new Vector3((_mirrorPath ? (-1f) : 1f) * _acpd.PathStartPosition.x, _acpd.PathStartPosition.y, _acpd.PathStartPosition.z);
			Quaternion rotation = Quaternion.LookRotation((playerDcombater.BindChar.Position + Vector3.up - camera.transform.position).normalized);
			camera.transform.rotation = rotation;
		}
		else if (num <= TIME_SMOOTH_IN)
		{
			Vector3 vector = _acpd.GetPathPosition(0f, transform.position);
			if (_mirrorPath)
			{
				vector = getMirrorPosition(vector);
			}
			Vector3 vector2 = transform.TransformPoint(vector);
			Quaternion quaternion = Quaternion.LookRotation((playerDcombater.BindChar.Position + Vector3.up - vector2).normalized);
			float num2 = _acpd.CurveLag.Evaluate(Mathf.Min(num, _acpd.CurveLag.keys[0].time));
			Vector3 position = vector2 - quaternion * Vector3.forward * num2;
			float smoothTime = TIME_SMOOTH_IN - num;
			SmoothTransform.Translate(camera.transform, position, smoothTime);
			SmoothTransform.Rotate(camera.transform, quaternion, smoothTime);
		}
		else if (num <= TIME_SMOOTH_IN + _acpd.TimeLength)
		{
			num -= TIME_SMOOTH_IN;
			SetTransformBasedOnTime(num, playerDcombater.BindChar.Position + Vector3.up, transform, camera.transform, _acpd.DictPathTimePercent, _acpd, _acpd.PosSmooth, _acpd.RotSmooth, _mirrorPath);
		}
		else if (num <= TIME_SMOOTH_IN + _acpd.TimeLength + TIME_SMOOTH_OUT)
		{
			camera.transform.parent = cameraCradleTrans;
			Vector3 position2 = cameraCradleTrans.position;
			Quaternion rotation2 = cameraCradleTrans.rotation;
			float smoothTime2 = TIME_SMOOTH_IN + _acpd.TimeLength + TIME_SMOOTH_OUT - num;
			SmoothTransform.Translate(camera.transform, position2, smoothTime2);
			SmoothTransform.Rotate(camera.transform, rotation2, smoothTime2);
		}
		else
		{
			_acpd = null;
			_simulateBegin = -1f;
			_mirrorPath = false;
			UnityEngine.Object.DestroyImmediate(camera.GetComponent<SmoothTransform>());
			camera.transform.localPosition = Vector3.zero;
			camera.transform.localEulerAngles = Vector3.zero;
			_completedAction?.Invoke();
		}
	}

	public static void SetTransformBasedOnTime(float in_timePass, Vector3 in_playerPos, Transform in_rootBase, Transform mo_transCam, Dictionary<float, float> in_dictTimeLength, ActionCameraPathData in_acpd, float in_posSmooth, float in_rotSmooth, bool in_mirror)
	{
		if (mo_transCam == null || in_dictTimeLength == null || in_acpd == null || in_rootBase == null)
		{
			return;
		}
		float key = (float)Mathf.RoundToInt(in_timePass / ActionCameraPathData.SIMULATE_SAMPLE_INTERVAL) * ActionCameraPathData.SIMULATE_SAMPLE_INTERVAL;
		if (in_dictTimeLength.ContainsKey(key))
		{
			float percentage = in_dictTimeLength.get_Item(key);
			Vector3 vector = in_acpd.GetPathPosition(percentage, in_rootBase.position);
			if (in_mirror)
			{
				vector = getMirrorPosition(vector);
			}
			setTransform(in_playerPos, mo_transCam, in_timePass, in_rootBase.TransformPoint(vector), in_acpd.CurveLag, in_posSmooth, in_rotSmooth);
		}
	}

	private static void setTransform(Vector3 in_playerPos, Transform mo_transCam, float in_timePass, Vector3 in_worldPos, AnimationCurve in_lagCurve, float in_posSmooth, float in_rotSmooth)
	{
		if (!(mo_transCam == null) && in_lagCurve != null && in_lagCurve.length != 0)
		{
			Quaternion quaternion = Quaternion.LookRotation((in_playerPos - in_worldPos).normalized);
			float num = in_lagCurve.Evaluate(Mathf.Min(in_timePass, in_lagCurve.keys[in_lagCurve.length - 1].time));
			Vector3 position = in_worldPos - quaternion * Vector3.forward * num;
			SmoothTransform.Translate(mo_transCam, position, in_posSmooth);
			SmoothTransform.Rotate(mo_transCam, quaternion, in_rotSmooth);
		}
	}

	private static Vector3 getMirrorPosition(Vector3 in_oriPos)
	{
		return new Vector3(-1f * in_oriPos.x, in_oriPos.y, in_oriPos.z);
	}

	private Camera getCamera()
	{
		if (MonoSingleton<GameMain>.Valid())
		{
			return MonoSingleton<GameMain>.Get().MainCamera;
		}
		return null;
	}

	private DCombater getPlayerDcombater()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null)
		{
			return validCombater;
		}
		return null;
	}

	private Transform getCameraCradleTrans()
	{
		if (MonoSingleton<WorldCameraCradle>.Valid())
		{
			return MonoSingleton<WorldCameraCradle>.Get().CameraCradle;
		}
		return null;
	}
}
