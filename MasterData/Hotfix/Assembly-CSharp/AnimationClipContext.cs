using UnityEngine;

public class AnimationClipContext : MotiontContext
{
	public string ActionName;

	private AnimationClip _clip;

	private Transform _cachedTrans;

	private AnimationMotionCurve _motionCurves;

	private bool _loop;

	private float _curTime;

	private float _maxTime;

	private Vector3 _rootPos;

	private Quaternion _rootQua;

	private Matrix4x4 _localToWorldMatrix;

	public AnimationClipContext(AnimationClip clip, AnimationMotionCurve motionCurve, Transform transform, bool loop)
	{
		ActionName = clip.name;
		_clip = clip;
		_loop = loop;
		_maxTime = _clip.length;
		_cachedTrans = transform;
		_motionCurves = motionCurve;
	}

	public override void Start(float startTime, Transform in_rootTrans)
	{
		_curTime = startTime;
		ResetMotionScale();
		Vector3 localPosition = in_rootTrans.localPosition;
		Quaternion localRotation = in_rootTrans.localRotation;
		EvaluateCurves(startTime);
		_rootPos = localPosition;
		_rootQua = localRotation;
		_localToWorldMatrix = _cachedTrans.localToWorldMatrix;
	}

	public override void Tick(float deltaTime)
	{
		_rootMotionPos = Vector3.zero;
		if (_loop && _curTime + deltaTime > _maxTime)
		{
			float num = _maxTime - _curTime;
			float deltaTime2 = deltaTime - num;
			TickRootMotion(num);
			TickRootMotion(deltaTime2);
		}
		else
		{
			TickRootMotion(deltaTime);
		}
	}

	public override void End()
	{
		EvaluateCurves(0f);
		ResetMotionScale();
	}

	public void TickRootMotion(float deltaTime)
	{
		Vector3 rootPos = _rootPos;
		Quaternion rootQua = _rootQua;
		_curTime += deltaTime;
		EvaluateCurves(_curTime);
		CalculateMotion(deltaTime, rootPos, rootQua);
		if (_loop && _curTime >= _maxTime)
		{
			_curTime = 0f;
			EvaluateCurves(0f);
		}
	}

	public void EvaluateCurves(float time)
	{
		MotionCurveEvaluateOut motionCurveEvaluateOut = _motionCurves.EvaluateCurves(time);
		_rootPos = motionCurveEvaluateOut.RootPosition;
		_rootQua = motionCurveEvaluateOut.RootQuaternion;
	}

	public void CalculateMotion(float deltaTime, Vector3 lastRootPos, Quaternion lastRootQua)
	{
		_rootMotionPos = _rootPos - lastRootPos;
		_ = CommonModel.USE_ROOT_MOTION_Y;
		TickMotionScale(deltaTime);
	}
}
