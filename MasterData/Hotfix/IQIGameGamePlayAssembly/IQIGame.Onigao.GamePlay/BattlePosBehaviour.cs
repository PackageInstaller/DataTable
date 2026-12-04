using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class BattlePosBehaviour : PlayableBehaviour
{
	public string curves;

	public float distance;

	public int effectiveIndex;

	public bool toTargetNow;

	public bool careRadius;

	private float _targetDistance = -1f;

	private Transform _modelTransform;

	private Animator _animator;

	private double _startTime = -1.0;

	private BattleAnimationMoveConfig _animationMoveConfig;

	private bool _isStartLoading;

	public static ScriptPlayable<BattlePosBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<BattlePosBehaviour>.Null;
		}
		return ScriptPlayable<BattlePosBehaviour>.Create(graph);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (_startTime <= -0.5)
		{
			return;
		}
		EntityDriver entityDriver = playerData as EntityDriver;
		if (entityDriver == null)
		{
			return;
		}
		if (_targetDistance < 0f || _modelTransform == null)
		{
			Start(entityDriver);
		}
		if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
		{
			End();
		}
		else if (!toTargetNow)
		{
			if (_animationMoveConfig == null)
			{
				LoadMoveConfig().Forget();
				return;
			}
			float time = (float)playable.GetTime();
			CameraCurveConfig.AnimationCurveArr animationCurveArr = _animationMoveConfig.curves;
			Vector3 localPosition = new Vector3(animationCurveArr.value[0].GetValue(time), animationCurveArr.value[1].GetValue(time), animationCurveArr.value[2].GetValue(time) * _targetDistance / _animationMoveConfig.maxMove);
			_modelTransform.localPosition = localPosition;
		}
	}

	private async UniTaskVoid LoadMoveConfig()
	{
		if (!_isStartLoading)
		{
			_animationMoveConfig = await BattleScriptableLoader.GetConfig(curves);
			_isStartLoading = false;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		_startTime = playable.GetTime();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		End();
	}

	private void Start(EntityDriver driver)
	{
		UnitView unitViewByEntityDriver = BattleClientUtil.GetUnitViewByEntityDriver(driver);
		BattleTimelineComponent component = unitViewByEntityDriver.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		UnitViewComponent component2 = unitViewByEntityDriver.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		List<int> curTarget = component.GetCurTarget(effectiveIndex);
		if (curTarget.Count > 0)
		{
			UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(curTarget.get_Item(0));
			Vector3 curTargetPos = component.GetCurTargetPos(effectiveIndex);
			float radius = unit.radius;
			float num = 0f;
			if (careRadius)
			{
				num += radius + unitViewByEntityDriver.radius + distance;
			}
			Vector3 position = component2.position;
			Vector3 vector = curTargetPos - position;
			Vector3 normalized = vector.normalized;
			_targetDistance = (vector - normalized * num).magnitude;
		}
		_modelTransform = component2.model.transform;
		_animator = component2.animator;
		_animator.applyRootMotion = true;
		if (toTargetNow)
		{
			_modelTransform.localPosition = new Vector3(0f, 0f, _targetDistance);
		}
	}

	private void End()
	{
		if (_startTime > -0.5)
		{
			_modelTransform.localPosition = Vector3.zero;
			_startTime = -1.0;
			_animator.applyRootMotion = false;
			_animator = null;
			_modelTransform = null;
			_targetDistance = -1f;
		}
	}
}
