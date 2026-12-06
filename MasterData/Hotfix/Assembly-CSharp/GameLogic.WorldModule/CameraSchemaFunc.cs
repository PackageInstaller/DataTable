using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc : IDisposable
{
	protected class State
	{
		public CameraPath Path { get; set; }

		public float DistanceToTarget { get; set; }

		public float ImpactFactor { get; set; }

		public float ImpactRatio { get; set; }

		public float NearestPercent { get; set; }

		public Vector3 NearestPoint { get; set; }

		public Vector3 NearestPointDir { get; set; }
	}

	protected const int accuracy = 3;

	protected WorldCameraRouter _router;

	protected int _activePathIndex;

	protected int _cameraBarrierMask;

	protected List<DCombater> _combaterPool = new List<DCombater>();

	protected readonly List<State> _states = new List<State>();

	private Vector3[] cameraClipPoints = new Vector3[4];

	public float DeltaTime { protected get; set; }

	public Vector2 ManualRotation { protected get; set; }

	public virtual void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		_router = router;
		for (int i = 0; i < paths.Length; i++)
		{
			_states.Add(new State
			{
				Path = paths[i]
			});
		}
		_cameraBarrierMask = LayerMask.GetMask("Scene1", "BarrierScene1");
	}

	public virtual void Dispose()
	{
	}

	public virtual void SetActive(bool active)
	{
	}

	public virtual void ParseParam(string extraParam)
	{
	}

	public virtual void SetActivePath(int index)
	{
		if (index < _states.Count)
		{
			_activePathIndex = index;
		}
	}

	public virtual void CalcPhase1(Transform target, ref Vector3 pos, ref Vector3 dir)
	{
		if (_states.Count != 0)
		{
			State state = _states.get_Item(_activePathIndex);
			state.NearestPercent = state.Path.GetNearestPoint(target.position, ignoreNormalisation: false, 3);
			state.NearestPoint = state.Path.GetPathPosition(state.NearestPercent, ignoreNormalisation: false);
			state.NearestPointDir = state.Path.GetPathDirection(state.NearestPercent).normalized;
			pos = state.NearestPoint;
			dir = state.NearestPointDir;
		}
	}

	public virtual void CalcPhase2(Transform target, float lag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		Quaternion quaternion = Quaternion.Euler(rotation);
		rot = Quaternion.LookRotation(dir) * quaternion;
		dest = pos + offset - rot * Vector3.forward * lag;
	}

	public virtual void CalcPhase3(Transform target, ref Vector3 dest, ref Quaternion rot)
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (!(mainCamera != null))
		{
			return;
		}
		float nearClipPlane = mainCamera.nearClipPlane;
		float num = Mathf.Tan(mainCamera.fieldOfView / MathF.PI) * nearClipPlane;
		float num2 = num / mainCamera.aspect;
		float num3 = float.PositiveInfinity;
		int num4 = 0;
		Vector3 vector = Vector3.Project(target.position - dest, rot * Vector3.forward);
		Vector3 vector2 = dest + vector;
		Quaternion quaternion = rot;
		cameraClipPoints[0] = quaternion * new Vector3(0f - num, num2, nearClipPlane) + dest;
		cameraClipPoints[1] = quaternion * new Vector3(num, num2, nearClipPlane) + dest;
		cameraClipPoints[2] = quaternion * new Vector3(0f - num, 0f - num2, nearClipPlane) + dest;
		cameraClipPoints[3] = quaternion * new Vector3(num, 0f - num2, nearClipPlane) + dest;
		for (int i = 0; i < cameraClipPoints.Length; i++)
		{
			Ray ray = new Ray(vector2, cameraClipPoints[i] - vector2);
			float maxDistance = Vector3.Distance(cameraClipPoints[i], vector2);
			if (Physics.Raycast(ray, out var hitInfo, maxDistance, _cameraBarrierMask))
			{
				if (hitInfo.distance < num3)
				{
					num3 = hitInfo.distance;
				}
				num4++;
			}
		}
		if (num4 > 0)
		{
			Vector3 vector3 = vector2 - quaternion * Vector3.forward * num3;
			float y = dest.y;
			vector3.y = y;
			dest = vector3;
			rot = Quaternion.LookRotation(vector2 - dest);
		}
	}

	protected void CheckAndAimTargets(Character[] targets, float fov, ref Vector3 pos, ref Vector3 dir)
	{
		Vector3 to = targets[1].Position - targets[0].Position;
		to.y = 0f;
		dir.y = 0f;
		float num = Vector3.SignedAngle(dir, to, Vector3.up);
		if (Mathf.Abs(num) > fov)
		{
			num -= ((num > 0f) ? fov : (0f - fov));
			num = Mathf.Clamp(num, -5f, 5f);
			dir = Quaternion.AngleAxis(num, Vector3.up) * dir;
		}
		pos = targets[0].Position;
	}

	protected Character FindTarget(DCombater self, string targetAlias)
	{
		Character result = null;
		if (!string.IsNullOrEmpty(targetAlias))
		{
			_combaterPool.Clear();
			Singleton<DCombatManager>.Get().GetValidCombatersByCharacterAlias(targetAlias, ref _combaterPool);
			float num = float.MaxValue;
			for (int i = 0; i < _combaterPool.Count; i++)
			{
				if (_combaterPool.get_Item(i).Valid && _combaterPool.get_Item(i).Alive && !_combaterPool.get_Item(i).Cloaking && !_combaterPool.get_Item(i).BindChar.Trait.Check(TagEnum.Object) && _combaterPool.get_Item(i).Camp != self.Camp)
				{
					float distanceToCharacter = self.BindChar.GetDistanceToCharacter(_combaterPool.get_Item(i).BindChar, out var _);
					if (distanceToCharacter < num)
					{
						num = distanceToCharacter;
						result = _combaterPool.get_Item(i).BindChar;
					}
				}
			}
		}
		return result;
	}

	protected static float CalcSideLengthWithCosineLaw(float c, float a, float theta)
	{
		float num = Mathf.Cos(theta * (MathF.PI / 180f));
		return Mathf.Sqrt(c * c - a * a + a * a * num * num) + a * num;
	}
}
