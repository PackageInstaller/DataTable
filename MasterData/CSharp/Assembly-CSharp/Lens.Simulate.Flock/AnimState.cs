using System;
using UnityEngine;

namespace Lens.Simulate.Flock;

[Serializable]
public struct AnimState
{
	public Quaternion curRot;

	public Vector3 curPos;

	public Vector3 curScale;

	public bool avoid;

	public bool idle;

	public bool landing;

	public bool moving;

	public bool dived;

	public bool soar;

	[Header("Params")]
	public float stuckCount;

	public float curDamping;

	public float curSpeed;

	public Vector3 tarPos;

	public float tarSpeed;

	public float curSoarTime;

	public bool resetArea;

	public AnimType curAnimState;

	public AnimType idleAnimState;

	public float curAnimSpeed;

	public float curLandTime;

	public bool landRotate;

	public bool landReach;

	public int landingLerpCounter;

	public bool releaseSpot;

	private Vector3 spotPos;

	private Quaternion spotRot;

	private int seed;

	public int Seed
	{
		get
		{
			seed = (seed + 321) % int.MaxValue;
			return seed;
		}
		set
		{
			seed = value;
		}
	}

	public void Init(SteerSetting setting)
	{
		moving = true;
		tarPos = FindWaypoint(setting);
		Wander(setting);
		curSpeed = tarSpeed;
	}

	public void UpdateMove(SteerSetting setting)
	{
		SoarTimeLimit(setting);
		CheckForDistanceToWaypoint(setting);
		RotationBasedOnWaypointOrAvoidance(setting);
		LimitRotationOfModel(setting);
	}

	public void UpdateLand(SteerSetting steerSetting, LandSetting landSetting)
	{
		UpdateLanding(steerSetting, landSetting, spotPos, spotRot);
		if (landReach && curLandTime <= 0f)
		{
			ScareAtPoint(steerSetting);
		}
	}

	public void UpdateLanding(SteerSetting steerSetting, LandSetting landSetting, Vector3 spotPos, Quaternion spotRot)
	{
		float timeScale = landSetting.timeScale;
		float deltaTime = steerSetting.DeltaTime;
		bool soarLand = steerSetting.soarLand;
		Vector2 speedRange = steerSetting.speedRange;
		Vector3 a = curPos;
		if (landReach)
		{
			curPos = spotPos + landSetting.posOffset;
			LandingRotate(deltaTime, landSetting.rotateSpeed, spotRot);
			curLandTime -= deltaTime * timeScale;
			if (curLandTime <= 0f)
			{
				ScareAtPoint(steerSetting);
			}
			return;
		}
		if (landing)
		{
			float num = Vector3.Distance(a, spotPos + landSetting.posOffset);
			if (num < 5f && num > landSetting.landRotDis)
			{
				if (soarLand)
				{
					if (num < 2f)
					{
						OnAnimFlap(steerSetting);
					}
					else
					{
						OnAnimSoar(steerSetting);
					}
				}
				tarSpeed = speedRange.y * landSetting.moveSpeedMul;
				tarPos = spotPos + landSetting.posOffset;
				curDamping = landSetting.turnSpeedMul;
				avoid = false;
			}
			else if (num <= landSetting.landRotDis)
			{
				tarPos = spotPos + landSetting.posOffset;
				if (num < landSetting.snapDis && !idle)
				{
					idle = true;
					OnAnimIdle();
				}
				if (num > landSetting.snapDis)
				{
					tarSpeed = speedRange.x * landSetting.moveSpeedMul;
					float num2 = deltaTime * curSpeed * landSetting.moveSpeedMul * 2f;
					if (num < 1f)
					{
						num2 = Mathf.Min(num2, num);
					}
					curPos += (spotPos + landSetting.posOffset - curPos) * num2;
				}
				else
				{
					landReach = true;
				}
				moving = false;
				LandingRotate(deltaTime, landSetting.rotateSpeed, spotRot);
			}
			else
			{
				tarPos = spotPos + landSetting.posOffset;
			}
			curDamping += 0.01f;
		}
		LandingStraighten();
	}

	public void LandingStraighten()
	{
		Vector3 eulerAngles = curRot.eulerAngles;
		if (eulerAngles.x != 0f)
		{
			eulerAngles.z = 0f;
			curRot.eulerAngles = eulerAngles;
		}
	}

	private void LandingRotate(float deltaTime, float landRotSpeed, Quaternion spotRot)
	{
		if (!idle && landRotate)
		{
			landingLerpCounter++;
			Quaternion quaternion = curRot;
			Vector3 eulerAngles = quaternion.eulerAngles;
			eulerAngles.y = Mathf.LerpAngle(quaternion.eulerAngles.y, spotRot.eulerAngles.y, (float)landingLerpCounter * deltaTime * landRotSpeed);
			quaternion.eulerAngles = eulerAngles;
			curRot = quaternion;
		}
	}

	public void LandAtPoint(LandSetting setting, Vector3 spotPos, Quaternion spotRot)
	{
		landing = true;
		landRotate = setting.landRotate;
		curLandTime = UnityEngine.Random.Range(setting.timeRange.x, setting.timeRange.y);
		tarPos = spotPos + setting.posOffset;
		this.spotPos = spotPos;
		this.spotRot = spotRot;
	}

	public void ScareAtPoint(SteerSetting setting)
	{
		avoid = true;
		landing = false;
		idle = false;
		landReach = false;
		dived = true;
		moving = true;
		releaseSpot = true;
		curSpeed = 0f;
		curDamping = setting.dampRange.y;
		landingLerpCounter = 0;
		OnAnimFlap(setting);
		tarPos += Vector3.up * 10f;
	}

	private void SoarTimeLimit(SteerSetting setting)
	{
		if (!landing && setting.soarMaxTime > 0f)
		{
			if (curSoarTime > setting.soarMaxTime)
			{
				OnAnimFlap(setting);
				curSoarTime = 0f;
			}
			else
			{
				curSoarTime += setting.DeltaTime;
			}
		}
	}

	private void CheckForDistanceToWaypoint(SteerSetting setting)
	{
		if (!landing && (curPos - tarPos).magnitude < setting.wayPointDis + stuckCount)
		{
			Wander(setting);
			stuckCount = 0f;
		}
		else if (!landing)
		{
			stuckCount += setting.DeltaTime;
		}
		else
		{
			stuckCount = 0f;
		}
	}

	private void RotationBasedOnWaypointOrAvoidance(SteerSetting setting)
	{
		float deltaTime = setting.DeltaTime;
		bool randomAfterReach = setting.randomAfterReach;
		Vector3 vector = setting.areaPos - setting.originPos;
		bool birdAvoid = setting.birdAvoid;
		Vector3 vector2 = curPos;
		Vector3 vector3 = tarPos - vector2;
		if (tarSpeed > -1f && vector3 != Vector3.zero)
		{
			curRot = Quaternion.Slerp(b: Quaternion.LookRotation(vector3), a: curRot, t: deltaTime * curDamping);
		}
		if (randomAfterReach && (vector2 - vector).magnitude < 1f)
		{
			resetArea = true;
		}
		curSpeed = Mathf.Lerp(curSpeed, tarSpeed, deltaTime * 2.5f);
		if (moving)
		{
			curPos += curRot * Vector3.forward * curSpeed * deltaTime;
		}
	}

	private void LimitRotationOfModel(SteerSetting setting)
	{
		float deltaTime = setting.DeltaTime;
		bool flatSoar = setting.flatSoar;
		bool flatFly = setting.flatFly;
		Quaternion quaternion = curRot;
		Vector3 eulerAngles = quaternion.eulerAngles;
		Vector3 eulerAngles2 = curRot.eulerAngles;
		if ((((soar & flatSoar) || (flatFly && !soar)) && tarPos.y > curPos.y) || landing)
		{
			eulerAngles.x = Mathf.LerpAngle(eulerAngles2.x, 0f - eulerAngles2.x, deltaTime * 1.75f);
			quaternion.eulerAngles = eulerAngles;
			curRot = quaternion;
		}
		else
		{
			eulerAngles.x = Mathf.LerpAngle(eulerAngles2.x, 0f, deltaTime * 1.75f);
			quaternion.eulerAngles = eulerAngles;
			curRot = quaternion;
		}
	}

	public void SetRandomMode(SteerSetting setting)
	{
		if (!dived && setting.RandomValue(Seed) < setting.soarFreq)
		{
			OnAnimSoar(setting);
		}
		else if (!dived && setting.RandomValue(Seed) < setting.diveFreq)
		{
			OnAnimDive(setting);
		}
		else
		{
			OnAnimFlap(setting);
		}
	}

	private void OnAnimFlap(SteerSetting setting)
	{
		if (moving)
		{
			soar = false;
			dived = false;
			tarPos = FindWaypoint(setting);
			ChangeAnimationSpeed(setting);
			curAnimState = AnimType.Flap;
		}
	}

	private void OnAnimDive(SteerSetting setting)
	{
		dived = true;
		tarPos = FindWaypoint(setting);
		tarPos.y -= setting.diveDepth;
		curAnimState = AnimType.Soar;
	}

	private void OnAnimSoar(SteerSetting setting)
	{
		if (moving)
		{
			soar = true;
			tarPos = FindWaypoint(setting);
			curAnimState = AnimType.Soar;
		}
	}

	private void OnAnimIdle()
	{
		curAnimState = idleAnimState;
	}

	private void ChangeAnimationSpeed(SteerSetting setting)
	{
		if (!dived && !landing)
		{
			float num = setting.RandomRange(setting.animSpeedRange.x, setting.animSpeedRange.y, Seed);
			curAnimSpeed = num;
		}
		else
		{
			curAnimSpeed = setting.animSpeedRange.y;
		}
	}

	public void Wander(SteerSetting setting)
	{
		Vector2 dampRange = setting.dampRange;
		Vector2 speedRange = setting.speedRange;
		if (!landing)
		{
			curDamping = setting.RandomRange(dampRange.x, dampRange.y, Seed);
			tarSpeed = setting.RandomRange(speedRange.x, speedRange.y, Seed);
			SetRandomMode(setting);
		}
	}

	private Vector3 FindWaypoint(SteerSetting setting)
	{
		Vector3 vector = setting.areaPos - setting.originPos;
		Vector3 areaSize = setting.areaSize;
		Vector3 zero = Vector3.zero;
		zero.x = setting.RandomRange(0f - areaSize.x, areaSize.x, Seed) + vector.x;
		zero.y = setting.RandomRange(0f - areaSize.y, areaSize.y, Seed) + vector.y;
		zero.z = setting.RandomRange(0f - areaSize.z, areaSize.z, Seed) + vector.z;
		return zero;
	}
}
