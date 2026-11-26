using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldRangeCheckComp : IWorldRangeCheckComp
{
	private WorldRangeCheckTargetWrapper m_Host;

	private WorldRangeCheckTargetWrapper m_Tar;

	private float m_Range;

	private float m_HostStartAngle;

	private float m_HostAngleRange;

	private float m_TarStartAngle;

	private float m_TarAngleRange;

	private ERangeCheckType m_Type = ERangeCheckType.Circle;

	public const string rectAreaName = "rectArea";

	private Transform m_RectTransform;

	public WorldRangeCheckComp(WorldRangeCheckTargetWrapper host, WorldRangeCheckTargetWrapper tar, float range, TDWorldInteract td)
	{
		m_Host = host;
		m_Tar = tar;
		m_Range = range;
		m_HostStartAngle = 0f;
		m_HostAngleRange = 0f;
		m_TarStartAngle = 0f;
		m_TarAngleRange = 0f;
		if (td.interactAngle.Count > 0)
		{
			List<int> list = td.interactAngle.SafeGetDataSlient(0);
			if (list.Count > 1)
			{
				m_HostStartAngle = list.SafeGetDataSlient(0, 0);
				m_HostAngleRange = list.SafeGetDataSlient(1, 0);
			}
		}
		if (td.interactHeroAngle.Count > 0)
		{
			List<int> list2 = td.interactHeroAngle.SafeGetDataSlient(0);
			if (list2.Count > 1)
			{
				m_TarStartAngle = list2.SafeGetDataSlient(0, 0);
				m_TarAngleRange = list2.SafeGetDataSlient(1, 0);
			}
		}
		m_Type = ERangeCheckType.Circle;
		if (m_Host.GetTarget(out var target, out var _) && !(target == null))
		{
			Transform transform = target.Find("rectArea");
			if (transform != null)
			{
				m_RectTransform = transform;
				m_Type = ERangeCheckType.Rect;
			}
		}
	}

	public void UpdateHostAngle(float hostStartAngle = 0f, float hostAngleRange = 0f)
	{
		m_HostStartAngle = hostStartAngle;
		m_HostAngleRange = hostAngleRange;
	}

	public void UpdateTargetAngle(float tarStartAngle = 0f, float tarAngleRange = 0f)
	{
		m_TarStartAngle = tarStartAngle;
		m_TarAngleRange = tarAngleRange;
	}

	public void InitRange(float range)
	{
		m_Range = range;
	}

	public bool IsInRange(float distance)
	{
		if (m_Host == null || m_Tar == null)
		{
			return false;
		}
		if (!m_Tar.GetTarget(out var target, out var boundsSize))
		{
			return false;
		}
		if (m_Host is WorldRangeCheckTarget_VirtualPoint)
		{
			float num = m_Range + boundsSize;
			return distance < num * num;
		}
		if (!m_Host.GetTarget(out var target2, out var boundsSize2))
		{
			return false;
		}
		switch (m_Type)
		{
		case ERangeCheckType.Circle:
		{
			float num = m_Range + boundsSize2 + boundsSize;
			if (distance < num * num)
			{
				return IsInAngle(target2, target);
			}
			return false;
		}
		case ERangeCheckType.Rect:
			return IsRectInRange(target);
		default:
			return false;
		}
	}

	private bool IsInAngle(Transform hostTrans, Transform tarTrans)
	{
		if (m_HostAngleRange > 0.1f && !WorldHelper.IsInAngle(hostTrans.forward, hostTrans.position, tarTrans.position, m_HostStartAngle, m_HostAngleRange))
		{
			return false;
		}
		if (m_TarAngleRange > 0.1f && !WorldHelper.IsInAngle(tarTrans.forward, tarTrans.position, hostTrans.position, m_TarStartAngle, m_TarAngleRange))
		{
			return false;
		}
		return true;
	}

	private bool IsRectInRange(Transform tarTrans)
	{
		if (m_RectTransform == null)
		{
			return false;
		}
		Vector3 vector = m_RectTransform.InverseTransformPoint(tarTrans.position);
		Vector3 localScale = m_RectTransform.localScale;
		if (Mathf.Abs(vector.x * localScale.x) <= 1f && Mathf.Abs(vector.y * localScale.y) <= 1f)
		{
			return Mathf.Abs(vector.z * localScale.z) <= 1f;
		}
		return false;
	}
}
