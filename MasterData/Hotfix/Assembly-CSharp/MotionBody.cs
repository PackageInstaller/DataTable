using GameLogic.Helper;
using UnityEngine;

public class MotionBody : MonoBehaviour
{
	public enum MoveAction
	{
		None,
		Run,
		Walk
	}

	private class MoveParam
	{
		public Vector3[] corners;

		public float speed;

		public MoveAction moveAction;

		public float rotSpeed;

		public bool keepRot;
	}

	private class SpinParam
	{
		public Quaternion destRot;

		public float rotSpeed;
	}

	public string run;

	public string walk;

	public string stop;

	protected Transform _cachedTrans;

	private MoveParam _moveParam;

	private SpinParam _spinParam;

	private Vector3 rayCheckHigher = new Vector3(0f, 1f, 0f);

	public Transform CachedTrans => _cachedTrans;

	public int CurrentCorner { get; private set; }

	public Vector3 MoveVelocity { get; private set; }

	public CharacterController CC { get; private set; }

	public bool MoveEnabled { get; set; } = true;

	public bool RotateEnabled { get; set; } = true;

	public bool NeedRectifyHeight { get; set; } = true;

	public bool IsStopped()
	{
		return _moveParam == null;
	}

	public void Move(Vector3 dest, float speed, MoveAction withMoveAction, int rotSmooth)
	{
		Move(new Vector3[1] { dest }, speed, withMoveAction, rotSmooth);
	}

	public void Move(Vector3[] dests, float speed, MoveAction withMoveAction, int rotSmooth)
	{
		if (dests.Length != 0)
		{
			switch (withMoveAction)
			{
			case MoveAction.Run:
				PlayRunAction();
				break;
			case MoveAction.Walk:
				PlayWalkAction();
				break;
			}
			bool flag = rotSmooth == 0;
			if (!flag)
			{
				ClearSpin();
			}
			if (_moveParam == null)
			{
				_moveParam = new MoveParam
				{
					corners = dests,
					speed = speed,
					moveAction = withMoveAction,
					rotSpeed = rotSmooth,
					keepRot = flag
				};
			}
			else
			{
				_moveParam.corners = dests;
				_moveParam.speed = speed;
				_moveParam.moveAction = withMoveAction;
				_moveParam.rotSpeed = rotSmooth;
				_moveParam.keepRot = flag;
			}
			CurrentCorner = 0;
		}
	}

	public void StopMove(bool withAction = true)
	{
		CurrentCorner = 0;
		MoveVelocity = Vector3.zero;
		if (_moveParam != null)
		{
			if (withAction && _moveParam.moveAction != MoveAction.None)
			{
				PlayStopAction();
			}
			_moveParam = null;
		}
	}

	public void Spin(Quaternion rot, int smooth)
	{
		StopMove();
		if (smooth != 0)
		{
			_spinParam = new SpinParam
			{
				destRot = rot,
				rotSpeed = smooth
			};
		}
	}

	public void Hop(Vector3 dest, bool keepDir, bool rayCheck, bool useMonsterBarrier, bool enableCC = false)
	{
		bool flag = false;
		if (CC != null)
		{
			flag = CC.enabled;
			CC.enabled = enableCC;
		}
		MoveExec(dest, null, 0u, rayCheck, useMonsterBarrier);
		StopMove(withAction: false);
		if (!keepDir)
		{
			Vector3 forward = dest - _cachedTrans.position;
			forward.y = 0f;
			RotateExec(Quaternion.LookRotation(forward));
		}
		if (CC != null)
		{
			CC.enabled = flag;
		}
	}

	public void ClearSpin()
	{
		_spinParam = null;
	}

	public void KineticUpdate(float deltaTime, ref Vector3 pos, float ratio = 1f)
	{
		if (_moveParam != null)
		{
			float num = _moveParam.speed * ratio;
			Vector3 vector = _moveParam.corners[CurrentCorner];
			if (!_moveParam.keepRot)
			{
				Vector3 destDir = vector - _cachedTrans.position;
				destDir.y = 0f;
				destDir.Normalize();
				UpdateRotation(deltaTime, _moveParam.rotSpeed, destDir);
			}
			if (Vector3.Distance(pos, vector) <= num * deltaTime)
			{
				if (_moveParam.corners.Length > CurrentCorner + 1)
				{
					int currentCorner = CurrentCorner + 1;
					CurrentCorner = currentCorner;
					MoveVelocity = GetDestDir() * num;
					pos += MoveVelocity * deltaTime;
				}
				else
				{
					pos = vector;
					MoveVelocity = Vector3.zero;
				}
			}
			else
			{
				MoveVelocity = GetDestDir() * num;
				pos += MoveVelocity * deltaTime;
			}
			if (MoveVelocity.magnitude == 0f)
			{
				StopMove();
			}
		}
		if (_spinParam != null && UpdateRotation(deltaTime, _spinParam.rotSpeed, _spinParam.destRot * Vector3.forward))
		{
			ClearSpin();
		}
	}

	protected virtual void Awake()
	{
		_cachedTrans = transform;
		CC = GetComponent<CharacterController>();
		if (CC != null)
		{
			CC.stepOffset = 0.2f;
			CC.slopeLimit = 0f;
		}
	}

	protected virtual void Update()
	{
		Vector3 pos = _cachedTrans.position;
		KineticUpdate(Time.deltaTime, ref pos);
		MoveExec(pos);
	}

	protected virtual void PlayRunAction()
	{
	}

	protected virtual void PlayWalkAction()
	{
	}

	protected virtual void PlayStopAction()
	{
	}

	protected bool MoveExec(Vector3 pos, Vector3? in_finalPos = null, uint in_RemoteSerial = 0u, bool in_rayCheck = true, bool in_useMonsterBarrier = false)
	{
		if (_cachedTrans.position == pos)
		{
			return true;
		}
		int num = DCombatBulletSkill.SCENE_BLOCK_MASK_SCENE;
		if (in_useMonsterBarrier)
		{
			num |= 0x8000000;
		}
		if ((CC != null && (in_rayCheck || CC.enabled)) & in_useMonsterBarrier)
		{
			float radius = CC.radius;
			Vector3 point = _cachedTrans.position + new Vector3(0f, radius, 0f);
			Vector3 point2 = _cachedTrans.position + new Vector3(0f, CC.height, 0f);
			Vector3 normalized = (pos - _cachedTrans.position).normalized;
			float maxDistance = Vector3.Distance(_cachedTrans.position, pos);
			if (Physics.CapsuleCast(point, point2, radius, normalized, out var hitInfo, maxDistance, num))
			{
				pos = new Vector3(hitInfo.point.x, _cachedTrans.position.y, hitInfo.point.z) + hitInfo.normal * (radius + 0.01f);
				if (NeedRectifyHeight && GLMisc.GetTerrainHeight(pos, out var height))
				{
					pos.y = height;
				}
			}
		}
		if (MoveEnabled && _cachedTrans.position != pos)
		{
			if (CC != null && CC.enabled)
			{
				Vector3 motion = pos - _cachedTrans.position;
				CC.Move(motion);
				return true;
			}
			_cachedTrans.position = pos;
		}
		return true;
	}

	protected void RotateExec(Quaternion rot)
	{
		if (RotateEnabled)
		{
			_cachedTrans.rotation = rot;
		}
	}

	public void ForceRotateExec(Quaternion rot)
	{
		_cachedTrans.rotation = rot;
	}

	private bool CanMove(Vector3 dest)
	{
		bool flag = Vector3.Distance(_cachedTrans.position, dest) > 1E-05f;
		if (_moveParam != null && _moveParam.corners.Length != 0)
		{
			flag &= Vector3.Distance(_moveParam.corners[_moveParam.corners.Length - 1], dest) > 1E-05f;
		}
		return flag;
	}

	private Vector3 GetDestDir()
	{
		if (_moveParam.keepRot)
		{
			Vector3 result = _moveParam.corners[CurrentCorner] - _cachedTrans.position;
			result.y = 0f;
			result.Normalize();
			return result;
		}
		return _cachedTrans.rotation * Vector3.forward;
	}

	private bool UpdateRotation(float deltaTime, float rotSpeed, Vector3 destDir)
	{
		bool result = false;
		float num = rotSpeed * deltaTime;
		float num2 = Vector3.SignedAngle(_cachedTrans.rotation * Vector3.forward, destDir, Vector3.up);
		if (num >= Mathf.Abs(num2))
		{
			result = true;
			RotateExec(Quaternion.LookRotation(destDir));
		}
		else
		{
			Quaternion quaternion = Quaternion.AngleAxis((num2 > 0f) ? num : (0f - num), Vector3.up);
			RotateExec(quaternion * _cachedTrans.rotation);
		}
		return result;
	}
}
