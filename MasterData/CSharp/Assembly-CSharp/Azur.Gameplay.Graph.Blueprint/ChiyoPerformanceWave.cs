using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

public class ChiyoPerformanceWave : IClass
{
	public static readonly Dictionary<EChiyoBaffleType, int> baffleTypeScoreDic = new Dictionary<EChiyoBaffleType, int>
	{
		{
			EChiyoBaffleType.Normal,
			20
		},
		{
			EChiyoBaffleType.Diamond,
			100
		}
	};

	public const float BAFFLE_RADIUS_THICKNESS = 0.1f;

	public const float REBOUND_DEAD_ZONE_DEGREE = 10f;

	private float m_SectorRad;

	internal float m_BaffleRad;

	private float m_CurAngleSpeedRad;

	internal List<float> m_SectorMidRads;

	internal HashSet<int> m_BaffleSectorIndexes;

	private Dictionary<int, EChiyoBaffleType> m_BaffleIndexTypeDic;

	private float m_BaffleArcLength;

	private TDPlayableChiyoWave m_Config;

	private int m_BallOnBaffleIndex;

	private float m_OnBaffleBallRad;

	private float m_OnBaffleBallRadius;

	private float m_OnBaffleBallVelocity;

	private float m_BallOnBaffleDirectionRad;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isValid { get; private set; }

	public int displayWaveIndex => m_WaveIndex + 1;

	internal int m_WaveIndex { get; private set; }

	public float radius { get; private set; }

	public float angleRadian { get; private set; }

	public float angleDegree => angleRadian * 57.29578f;

	public int remainBaffleCount => m_BaffleSectorIndexes.Count;

	public void OnReset()
	{
		isValid = false;
		m_WaveIndex = 0;
		radius = 0f;
		angleRadian = 0f;
		m_SectorRad = 0f;
		m_BaffleRad = 0f;
		m_CurAngleSpeedRad = 0f;
		if (m_SectorMidRads != null)
		{
			m_SectorMidRads.Clear();
			CollectionPool<List<float>, float>.Release(m_SectorMidRads);
			m_SectorMidRads = null;
		}
		if (m_BaffleSectorIndexes != null)
		{
			m_BaffleSectorIndexes.Clear();
			CollectionPool<HashSet<int>, int>.Release(m_BaffleSectorIndexes);
			m_BaffleSectorIndexes = null;
		}
		if (m_BaffleIndexTypeDic != null)
		{
			m_BaffleIndexTypeDic.Clear();
			CollectionPool<Dictionary<int, EChiyoBaffleType>, KeyValuePair<int, EChiyoBaffleType>>.Release(m_BaffleIndexTypeDic);
			m_BaffleIndexTypeDic = null;
		}
		m_BaffleArcLength = 0f;
		m_Config = default;
		m_BallOnBaffleIndex = 0;
		m_OnBaffleBallRad = 0f;
		m_OnBaffleBallRadius = 0f;
		m_OnBaffleBallVelocity = 0f;
		m_BallOnBaffleDirectionRad = 0f;
	}

	public void Init(TDPlayableChiyoWave config, int waveIndex, float radius)
	{
		isValid = false;
		if (waveIndex < 0)
		{
			MJLog.LogError("千代行艺演 波次初始化波次索引{0}不合法,初始化失败", waveIndex, ELogModule.Playable);
			return;
		}
		if (config == null)
		{
			MJLog.LogError("千代行艺演 波次初始化无配表配置,初始化失败", ELogModule.Playable);
			return;
		}
		m_Config = config;
		m_WaveIndex = waveIndex;
		this.radius = radius;
		angleRadian = 0f;
		m_SectorRad = MathF.PI * 2f / (float)m_Config.sectorCount;
		m_BaffleRad = m_SectorRad * m_Config.baffleRatio;
		m_BaffleArcLength = radius * m_BaffleRad;
		if (m_SectorMidRads == null)
		{
			m_SectorMidRads = CollectionPool<List<float>, float>.Get();
		}
		m_SectorMidRads.Clear();
		for (int i = 0; i < m_Config.sectorCount; i++)
		{
			m_SectorMidRads.Add(m_SectorRad * (float)i);
		}
		if (m_BaffleSectorIndexes == null)
		{
			m_BaffleSectorIndexes = CollectionPool<HashSet<int>, int>.Get();
		}
		m_BaffleSectorIndexes.Clear();
		if (m_BaffleIndexTypeDic == null)
		{
			m_BaffleIndexTypeDic = CollectionPool<Dictionary<int, EChiyoBaffleType>, KeyValuePair<int, EChiyoBaffleType>>.Get();
		}
		m_BaffleIndexTypeDic.Clear();
		List<int> noBaffleSectorIndexes = config.noBaffleSectorIndexes;
		List<int> baffleTypes = config.baffleTypes;
		int num = 0;
		for (int j = 0; j < m_SectorMidRads.Count; j++)
		{
			if (!noBaffleSectorIndexes.Contains(j + 1))
			{
				m_BaffleSectorIndexes.Add(j);
				if (num < baffleTypes.Count)
				{
					m_BaffleIndexTypeDic.Add(j, (EChiyoBaffleType)baffleTypes.get_Item(num));
				}
				else
				{
					m_BaffleIndexTypeDic.Add(j, EChiyoBaffleType.Normal);
				}
			}
		}
		isValid = true;
	}

	internal void UpdateAngleRad(float deltaRad, float angleSpeedRad)
	{
		if (!isValid)
		{
			return;
		}
		angleRadian += deltaRad;
		for (int i = 0; i < m_SectorMidRads.Count; i++)
		{
			float num = deltaRad + m_SectorMidRads.get_Item(i);
			num %= MathF.PI * 2f;
			if (num < 0f)
			{
				num += MathF.PI * 2f;
			}
			m_SectorMidRads.set_Item(i, num);
		}
		m_CurAngleSpeedRad = angleSpeedRad;
		if (m_BallOnBaffleIndex >= 0)
		{
			float num2 = deltaRad + m_OnBaffleBallRad;
			num2 %= MathF.PI * 2f;
			if (num2 < 0f)
			{
				num2 += MathF.PI * 2f;
			}
			m_OnBaffleBallRad = num2;
		}
	}

	internal EChiyoBallState CheckAndUpdateBallState(Vector2 lastTickBallPos, Vector2 ballPos, Vector2 ballVelocity, bool setOnBaffle = false)
	{
		if (!isValid)
		{
			return EChiyoBallState.Invalid;
		}
		float magnitude = lastTickBallPos.magnitude;
		float magnitude2 = ballPos.magnitude;
		if (magnitude2 < radius - 0.1f)
		{
			return EChiyoBallState.InRange;
		}
		if (magnitude > radius + 0.1f && magnitude2 > radius + 0.1f)
		{
			return EChiyoBallState.OutOfRange;
		}
		for (int i = 0; i < m_SectorMidRads.Count; i++)
		{
			float num = m_SectorMidRads.get_Item(i);
			float num2 = Mathf.Abs(Vec2ToAngleRad(ballPos) - num);
			num2 *= 2f;
			if (num2 > m_SectorRad)
			{
				continue;
			}
			if (m_BaffleSectorIndexes.Contains(i) && num2 <= m_BaffleRad)
			{
				if (setOnBaffle)
				{
					m_BallOnBaffleIndex = i;
					m_OnBaffleBallRad = Vec2ToAngleRad(ballPos);
					m_OnBaffleBallRadius = radius - 0.1f;
					m_OnBaffleBallVelocity = ballVelocity.magnitude;
					Vector2 normalized = ballPos.normalized;
					m_BallOnBaffleDirectionRad = Vector2.SignedAngle(ballVelocity, normalized) * (MathF.PI / 180f);
				}
				return EChiyoBallState.OnBaffle;
			}
			return EChiyoBallState.BetweenBaffle;
		}
		return EChiyoBallState.BetweenBaffle;
	}

	internal bool TryMarkBallLeaveBaffle(out Vector2 leavePos, out Vector2 leaveVelocity, out int baffleScore)
	{
		baffleScore = 0;
		leaveVelocity = Vector2.zero;
		leavePos = Vector2.zero;
		if (!isValid)
		{
			return false;
		}
		if (m_BallOnBaffleIndex < 0)
		{
			return false;
		}
		EChiyoBaffleType key = m_BaffleIndexTypeDic.get_Item(m_BallOnBaffleIndex);
		baffleScore = baffleTypeScoreDic.get_Item(key);
		m_BaffleSectorIndexes.Remove(m_BallOnBaffleIndex);
		leavePos = AngleRadToVec2(m_OnBaffleBallRad, normalized: false, m_OnBaffleBallRadius);
		float num = Mathf.Abs(m_BallOnBaffleDirectionRad);
		float num2 = MathF.PI / 2f;
		float num3 = Mathf.Abs(num - num2);
		float num4 = Mathf.Abs(m_CurAngleSpeedRad * m_Config.deltaAngleRatio);
		num3 = ((!(m_BallOnBaffleDirectionRad * m_CurAngleSpeedRad > 0f)) ? (num3 + num4) : (num3 - num4));
		num3 = Mathf.Max(num3, 0.17453292f);
		num3 = Mathf.Min(num3, MathF.PI * 17f / 18f);
		float num5;
		if (m_BallOnBaffleDirectionRad > 0f)
		{
			num5 = ((num > num2) ? (num2 - num3) : (num2 + num3));
		}
		else
		{
			num5 = ((num > num2) ? (0f - num2 + num3) : (0f - num2 - num3));
		}
		float num6 = m_OnBaffleBallRad + num5;
		num6 %= MathF.PI * 2f;
		if (num6 < 0f)
		{
			num6 += MathF.PI * 2f;
		}
		leaveVelocity = AngleRadToVec2(num6, normalized: true);
		leaveVelocity *= Mathf.Min(m_OnBaffleBallVelocity + m_Config.reboundDeltaVelocity, m_Config.maxVelocity);
		ResetOnBaffleData();
		return true;
	}

	internal void SetRadius(float newRadius)
	{
		radius = newRadius;
		m_BaffleArcLength = radius * m_BaffleRad;
	}

	private void ResetOnBaffleData()
	{
		m_BallOnBaffleIndex = -1;
		m_OnBaffleBallRad = 0f;
		m_OnBaffleBallRadius = 0f;
		m_OnBaffleBallVelocity = 0f;
		m_BallOnBaffleDirectionRad = 0f;
	}

	private Vector2 AngleRadToVec2(float angleRad, bool normalized, float tarRadius = 1f)
	{
		Vector2 vector = new Vector2(Mathf.Sin(angleRad), Mathf.Cos(angleRad));
		if (!normalized)
		{
			return vector * tarRadius;
		}
		return vector;
	}

	private float Vec2ToAngleRad(Vector2 pos)
	{
		float num = Mathf.Atan2(pos.x, pos.y);
		if (num < 0f)
		{
			num += MathF.PI * 2f;
		}
		return num % (MathF.PI * 2f);
	}
}
