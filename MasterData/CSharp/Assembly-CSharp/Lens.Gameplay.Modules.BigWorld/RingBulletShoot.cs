using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RingBulletShoot : BulletShoot
{
	private class GridAccelerator : IClass
	{
		private Vector3[,] grid = new Vector3[30, 30];

		private float cellSize;

		private float offset;

		public int size { get; private set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Init(int _size, float cellSize, float outerRadius)
		{
			this.cellSize = cellSize;
			offset = outerRadius;
			size = Mathf.Min(_size, grid.GetLength(0));
		}

		public void AddToGrid(Vector3 point)
		{
			int num = Mathf.FloorToInt((point.x + offset) / cellSize);
			int num2 = Mathf.FloorToInt((point.y + offset) / cellSize);
			if (num >= 0 && num < size && num2 >= 0 && num2 < size)
			{
				grid[num, num2] = point;
			}
		}

		public bool CheckDistance(Vector3 point, float minDistance)
		{
			int num = Mathf.FloorToInt((point.x + offset) / cellSize);
			int num2 = Mathf.FloorToInt((point.y + offset) / cellSize);
			int num3 = Mathf.CeilToInt(minDistance / cellSize);
			for (int i = Mathf.Max(0, num - num3); i <= Mathf.Min(size - 1, num + num3); i++)
			{
				for (int j = Mathf.Max(0, num2 - num3); j <= Mathf.Min(size - 1, num2 + num3); j++)
				{
					Vector3 vector = grid[i, j];
					if (vector != Vector3.zero && Vector3.Distance(point, vector) < minDistance)
					{
						return false;
					}
				}
			}
			return true;
		}

		public void OnReset()
		{
			if (grid == null)
			{
				return;
			}
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					grid[i, j] = Vector3.zero;
				}
			}
		}
	}

	public struct ShotPoint
	{
		public float shotTime;

		public Vector3 shotLocalPoint;
	}

	private int m_shootCount;

	private int m_shootTotalCount;

	private ConfigRingShootDataConfig m_ringShootDataConfig;

	private float m_shotTime;

	private List<ShotPoint> m_shotPoints = new List<ShotPoint>();

	private const int maxAttemptsPerPoint = 30;

	private float cellSize;

	private List<bool> m_angleList = new List<bool>();

	private int m_angleCount;

	public override bool IsEmpty => m_shootCount >= m_shootTotalCount;

	public List<ShotPoint> shotPointList => m_shotPoints;

	public override void OnInit(IShootOwner _owner, ConfigBulletShootDataConfig bulletShootDataConfig, BulletShootCallBack bulletShootCallBack, BulletShootManager.BulletSourceInfo bulletSourceInfo, int shootTargetEntityId = 0, EntityHandle _detectTarget = null)
	{
		base.OnInit(_owner, bulletShootDataConfig, bulletShootCallBack, bulletSourceInfo, shootTargetEntityId, _detectTarget);
		m_ringShootDataConfig = bulletShootDataConfig.ringShootDataConfig;
		switch (m_ringShootDataConfig.shotMode)
		{
		case RingShootDataConfig.ShotMode.ShotByTotalTime:
			m_shootTotalCount = m_ringShootDataConfig.shotTotalTime / m_ringShootDataConfig.shotTimeInterval;
			break;
		case RingShootDataConfig.ShotMode.ShotByRound:
			m_shootTotalCount = m_ringShootDataConfig.shotRoundCount;
			break;
		}
		cellSize = m_ringShootDataConfig.pointMinDistance / Mathf.Sqrt(2f);
		m_angleCount = m_ringShootDataConfig.shotOnceBulletCount;
		OnStartShot();
	}

	private void OnStartShot()
	{
		m_shotTime = 0f;
		OnShot(m_shotTime);
	}

	private void OnShot(float curTime)
	{
		GenerateValidatedPoints(m_ringShootDataConfig.shotOnceBulletCount, curTime, m_shotPoints);
		m_shootCount++;
		OnBatchShot();
	}

	private void ResetAngle()
	{
		m_angleList.Clear();
		for (int i = 0; i < m_angleCount; i++)
		{
			m_angleList.Add(item: false);
		}
	}

	private void GenerateValidatedPoints(int count, float curTime, List<ShotPoint> shotPoints)
	{
		int b = Mathf.CeilToInt(m_ringShootDataConfig.outerRadius * 2f / cellSize);
		b = Mathf.Min(100, b);
		GridAccelerator gridAccelerator = ClassManager.Get<GridAccelerator>();
		gridAccelerator.Init(b, cellSize, m_ringShootDataConfig.outerRadius);
		foreach (ShotPoint shotPoint in m_shotPoints)
		{
			gridAccelerator.AddToGrid(shotPoint.shotLocalPoint);
		}
		ResetAngle();
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = Vector3.zero;
			bool flag = false;
			int angleIndex = 0;
			int num = 0;
			Vector3 localPos = Vector3.zero;
			while (!flag && num < 30)
			{
				vector = GetUniformPointInSector(m_ringShootDataConfig.innerRadius, m_ringShootDataConfig.outerRadius, out angleIndex);
				flag = ValidatePoint(vector, gridAccelerator, out localPos);
				num++;
			}
			if (!flag)
			{
				break;
			}
			shotPoints.Add(new ShotPoint
			{
				shotLocalPoint = localPos,
				shotTime = curTime
			});
			gridAccelerator.AddToGrid(localPos);
			ShotBullet(vector);
			m_angleList.set_Item(angleIndex, true);
		}
		ClassManager.Free(gridAccelerator);
	}

	private void ShotBullet(Vector3 bornPos)
	{
		Matrix4x4 shotPointMatrix4x = owner.GetShotPointMatrix4x4(m_bulletShootDataConfig);
		BulletBornInfo item = new BulletBornInfo
		{
			bulletId = m_ringShootDataConfig.bulletId
		};
		Vector3 lhs = shotPointMatrix4x.rotation * Vector3.forward;
		Vector3 rhs = shotPointMatrix4x.GetPosition() - bornPos;
		Vector3 normalized = Vector3.Cross(lhs, rhs).normalized;
		Quaternion normalized2 = Quaternion.AngleAxis(m_ringShootDataConfig.angleOfCenter, normalized).normalized;
		item.bornDir = (normalized2 * shotPointMatrix4x.rotation * Vector3.forward).normalized;
		item.bornRotation = Quaternion.LookRotation(item.bornDir);
		item.bornPosition = bornPos;
		item.bornShootMatrix = shotPointMatrix4x;
		item.bornShootOwnerMatrix = m_shootOwnerMatrix;
		item.sourceInfo = sourceInfo;
		item.shootTargetEntityId = m_shootTargetEntityID;
		m_bulletBornInfos.Add(item);
	}

	private Vector3 GetUniformPointInSector(float innerRadius, float outerRadius, out int angleIndex)
	{
		angleIndex = 0;
		for (int i = 0; i < m_angleCount; i++)
		{
			if (!m_angleList.get_Item(i))
			{
				angleIndex = i;
			}
		}
		float num = (m_ringShootDataConfig.endAngle - m_ringShootDataConfig.startAngle) / (float)m_angleCount;
		float startAngle = m_ringShootDataConfig.startAngle + num * (float)angleIndex;
		float endAngle = m_ringShootDataConfig.startAngle + num * (float)(angleIndex + 1);
		return GetUniformPointInSector(innerRadius, outerRadius, startAngle, endAngle);
	}

	private Vector3 GetUniformPointInSector(float innerRadius, float outerRadius, float startAngle, float endAngle)
	{
		Matrix4x4 shotPointMatrix4x = owner.GetShotPointMatrix4x4(m_bulletShootDataConfig);
		Vector3 vector = shotPointMatrix4x.MultiplyPoint3x4(Vector3.zero);
		float num = Mathf.Sqrt(UnityEngine.Random.Range(innerRadius * innerRadius, outerRadius * outerRadius));
		float num2 = UnityEngine.Random.Range(startAngle, endAngle);
		Vector3 vector2 = new Vector3(num * Mathf.Cos(num2 * (MathF.PI / 180f)), num * Mathf.Sin(num2 * (MathF.PI / 180f)), 0f);
		return vector + shotPointMatrix4x.rotation * vector2;
	}

	private bool ValidatePoint(Vector3 point, GridAccelerator grid, out Vector3 localPos)
	{
		Matrix4x4 shotPointMatrix4x = owner.GetShotPointMatrix4x4(m_bulletShootDataConfig);
		Vector3 vector = shotPointMatrix4x.MultiplyPoint3x4(Vector3.zero);
		localPos = Quaternion.Inverse(shotPointMatrix4x.rotation) * (point - vector);
		float num = Mathf.Sqrt(localPos.x * localPos.x + localPos.y * localPos.y);
		float num2 = Mathf.Atan2(localPos.y, localPos.x) * 57.29578f;
		if (num < m_ringShootDataConfig.innerRadius || num > m_ringShootDataConfig.outerRadius)
		{
			return false;
		}
		if (num2 < m_ringShootDataConfig.startAngle || num2 > m_ringShootDataConfig.endAngle)
		{
			return false;
		}
		return grid.CheckDistance(localPos, m_ringShootDataConfig.pointMinDistance);
	}

	public override void Shot(float curTime)
	{
		for (int num = m_shotPoints.Count - 1; num >= 0; num--)
		{
			if ((curTime - m_shotPoints.get_Item(num).shotTime) * 1000f > (float)m_ringShootDataConfig.pointLifeTime)
			{
				m_shotPoints.RemoveAt(num);
			}
		}
		if ((curTime - m_shotTime) * 1000f >= (float)m_ringShootDataConfig.shotTimeInterval && m_shootCount < m_shootTotalCount)
		{
			m_shotTime = curTime;
			OnShot(curTime);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_shotPoints.Clear();
		m_angleList.Clear();
		m_shootCount = 0;
		m_angleCount = 0;
	}
}
