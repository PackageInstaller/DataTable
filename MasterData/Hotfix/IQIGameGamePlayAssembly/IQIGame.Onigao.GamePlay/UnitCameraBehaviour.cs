using System.Collections.Generic;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Pool;

namespace IQIGame.Onigao.GamePlay;

public class UnitCameraBehaviour : PlayableBehaviour
{
	public string curvePath;

	public bool lookTarget;

	public int effectiveIndex;

	private double startTime = -1.0;

	private const float DefaultFov = 26.2f;

	private CameraCurveConfig cameraCofnig;

	private CinemachineVirtualCamera vc;

	private HashSet<UnitView> moveTargets = new HashSet<UnitView>();

	private bool _startLoading;

	private bool _stoped;

	public static ScriptPlayable<UnitCameraBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<UnitCameraBehaviour>.Null;
		}
		return ScriptPlayable<UnitCameraBehaviour>.Create(graph);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(startTime < 0.0))
		{
			if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
			{
				EndMove();
				return;
			}
			if (cameraCofnig == null)
			{
				StartMove(playerData).Forget();
				return;
			}
			float time = (float)playable.GetTime();
			SetCameraPos(time, playerData);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		startTime = playable.GetTime();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		EndMove();
	}

	private async UniTaskVoid StartMove(object rRole)
	{
		if (_startLoading)
		{
			return;
		}
		_startLoading = true;
		_stoped = false;
		cameraCofnig = await CameraCurveFactory.GetConfig(curvePath);
		if (cameraCofnig == null || _stoped)
		{
			_startLoading = false;
			return;
		}
		vc = Singleton<BattleManager>.Instance.ctrl.sceneCtrl.vc_Character;
		Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetCameraState(EBattleCameraState.Character);
		EntityDriver entityDriver = rRole as EntityDriver;
		if ((bool)entityDriver)
		{
			BattleClientUtil.GetUnitViewByEntityDriver(entityDriver).GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).TempMove();
			Transform roleFollow = Singleton<BattleManager>.Instance.ctrl.sceneCtrl.roleFollow;
			Vector3 position = Vector3.zero;
			_ = Quaternion.identity;
			if (lookTarget)
			{
				UnitView unitViewByEntityDriver = BattleClientUtil.GetUnitViewByEntityDriver(entityDriver);
				if (unitViewByEntityDriver != null)
				{
					position = unitViewByEntityDriver.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).GetCurTargetPos(effectiveIndex);
				}
			}
			else
			{
				position = entityDriver.transform.position;
			}
			Quaternion rotation = entityDriver.transform.rotation;
			if (lookTarget)
			{
				Quaternion quaternion = Quaternion.Euler(0f, 180f, 0f);
				rotation *= quaternion;
			}
			roleFollow.position = position;
			roleFollow.rotation = rotation * cameraCofnig.rootRotation;
		}
		SetCameraPos(0f, rRole);
		_startLoading = false;
	}

	private void EndMove()
	{
		_stoped = true;
		if (Singleton<BattleManager>.Instance.ctrl == null)
		{
			return;
		}
		if (cameraCofnig != null)
		{
			Singleton<BattleManager>.Instance.ctrl.cameraCtrl.ResetCamera();
			vc = null;
		}
		foreach (UnitView moveTarget in moveTargets)
		{
			moveTarget.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).Stop();
		}
		moveTargets.Clear();
		cameraCofnig = null;
	}

	private void SetCameraPos(float time, object role)
	{
		if (cameraCofnig == null)
		{
			return;
		}
		CameraCurveConfig.TryGetVector3(cameraCofnig.pos, time, out var value);
		CameraCurveConfig.TryGetQuaternion(cameraCofnig.rot, time, out var value2);
		if ((bool)vc.Follow)
		{
			vc.Follow.localPosition = value;
			vc.Follow.localRotation = value2;
		}
		float curveValue = CameraCurveConfig.GetCurveValue(cameraCofnig.fov, time);
		vc.m_Lens.FieldOfView = ((curveValue > 0f) ? curveValue : 26.2f);
		EntityDriver entityDriver = role as EntityDriver;
		if (!entityDriver)
		{
			return;
		}
		List<UnitView> list = CollectionPool<List<UnitView>, UnitView>.Get();
		Transform transform = entityDriver.transform;
		GetTargets(entityDriver, list);
		Quaternion rotation = transform.rotation;
		for (int i = 0; i < list.Count; i++)
		{
			UnitView unitView = list.get_Item(i);
			Transform transform2 = unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).transform;
			if (!transform2)
			{
				continue;
			}
			CameraCurveConfig.AnimationCurveArr[] targetPos = cameraCofnig.targetPos;
			if (targetPos != null && targetPos.Length > i && CameraCurveConfig.TryGetVector3(cameraCofnig.targetPos[i], time, out var value3))
			{
				if (moveTargets.Add(unitView))
				{
					unitView.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).TempMove();
				}
				value3 = rotation * value3;
				transform2.localPosition = value3 + transform.position;
			}
			CameraCurveConfig.AnimationCurveArr[] targetRot = cameraCofnig.targetRot;
			if (targetRot != null && targetRot.Length > i && CameraCurveConfig.TryGetQuaternion(cameraCofnig.targetRot[i], time, out var value4))
			{
				if (moveTargets.Add(unitView))
				{
					unitView.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).TempMove();
				}
				transform2.localRotation = rotation * value4;
			}
		}
		CollectionPool<List<UnitView>, UnitView>.Release(list);
	}

	private void GetTargets(EntityDriver selfEntity, List<UnitView> list)
	{
		if (!(selfEntity != null))
		{
			return;
		}
		List<int> curTarget = BattleClientUtil.GetUnitViewByEntityDriver(selfEntity).GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).GetCurTarget(effectiveIndex);
		if (curTarget != null && curTarget.Count > 0)
		{
			for (int i = 0; i < curTarget.Count; i++)
			{
				UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(curTarget.get_Item(i));
				list.Add(unit);
			}
		}
	}
}
