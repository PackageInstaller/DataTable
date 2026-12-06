using UnityEngine;

public abstract class MotiontContext
{
	public Vector3 ReferenceBipPos;

	public Quaternion ReferenceBipRot;

	protected Vector3 _rootMotionPos;

	protected Vector3 _rootMotionRot;

	protected Vector3 _rootMotionRatio;

	protected bool _enableRootMotionRatio;

	protected float _curRootMotionRatioDuration;

	protected float _maxRootMotionRatioDuration;

	public Vector3 RootMotionPos => _rootMotionPos;

	public Vector3 RootMotionRot => _rootMotionRot;

	public abstract void Start(float startTime, Transform in_rootTrans);

	public abstract void Tick(float deltaTime);

	public abstract void End();

	public void SetMotionScale(Vector3 scale, float duration)
	{
		_rootMotionRatio = scale;
		_enableRootMotionRatio = true;
		_curRootMotionRatioDuration = 0f;
		_maxRootMotionRatioDuration = duration;
	}

	public void TickMotionScale(float deltaTime)
	{
		if (_enableRootMotionRatio)
		{
			_rootMotionPos.x *= _rootMotionRatio.x;
			_rootMotionPos.y *= _rootMotionRatio.y;
			_rootMotionPos.z *= _rootMotionRatio.z;
			_curRootMotionRatioDuration += deltaTime;
			if (_maxRootMotionRatioDuration != -1f && _curRootMotionRatioDuration >= _maxRootMotionRatioDuration)
			{
				ResetMotionScale();
			}
		}
	}

	public void ResetMotionScale()
	{
		_rootMotionRatio = Vector3.one;
		_enableRootMotionRatio = false;
		_curRootMotionRatioDuration = 0f;
		_maxRootMotionRatioDuration = 0f;
	}
}
