using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Azur.Gameplay.KiboDuelArena;

public class KiboDuelArenaSummonAreaCtrl : IKiboSummonAreaCtrl
{
	private List<Vector3> m_MiddleLinePosList = new List<Vector3>();

	private Vector3 m_CenterPos;

	private float m_Radius;

	private float m_Radius1;

	private Vector3 m_SelfCampDir;

	private EWorldPosPathType m_PosPathType;

	public void Init(KiboArenaMapMono mono)
	{
		m_MiddleLinePosList.Clear();
		m_MiddleLinePosList.Add(mono.middleLinePos1.position);
		m_MiddleLinePosList.Add(mono.middleLinePos2.position);
		m_CenterPos = mono.transform.position;
		m_Radius = mono.summonArea.localScale.x / 2f;
		m_Radius1 = mono.summonArea.localScale.z / 2f;
		m_PosPathType = mono.summonArea.GetComponent<WorldDataPosPath>().funcType;
		m_SelfCampDir = mono.middleLinePos1.position - mono.middleLinePos2.position;
		m_SelfCampDir.y = 0f;
		m_SelfCampDir.Normalize();
		m_SelfCampDir = Quaternion.Euler(0f, 90f, 0f) * m_SelfCampDir;
	}

	public Vector3 GetCenterPos()
	{
		return m_CenterPos;
	}

	public float GetRadius()
	{
		return m_Radius;
	}

	public void GetSelfForwardLinePosList(List<Vector3> posList)
	{
		if (posList == null)
		{
			return;
		}
		posList.Clear();
		foreach (Vector3 middleLinePos in m_MiddleLinePosList)
		{
			posList.Add(middleLinePos);
		}
	}

	public void GetEnemyForwardLinePosList(List<Vector3> posList)
	{
		if (posList == null)
		{
			return;
		}
		posList.Clear();
		foreach (Vector3 middleLinePos in m_MiddleLinePosList)
		{
			posList.Add(middleLinePos);
		}
	}

	public bool IsInBlockArea(Vector3 pos, float radius = 0f)
	{
		return false;
	}

	public void OnExitKiBoDuel()
	{
	}

	public void ShowSelfArea()
	{
	}

	public bool IsInSelfArea(Vector3 pos, float radius = 0f, bool isGlobalSummon = false)
	{
		if (isGlobalSummon)
		{
			if (!isInSummonArea(isSelf: true, pos, radius))
			{
				return isInSummonArea(isSelf: false, pos, radius);
			}
			return true;
		}
		return isInSummonArea(isSelf: true, pos, radius);
	}

	public bool IsInEnemyArea(Vector3 pos, float radius = 0f)
	{
		return isInSummonArea(isSelf: false, pos, radius);
	}

	private bool isInSummonArea(bool isSelf, Vector3 pos, float radius = 0f)
	{
		if (m_PosPathType == EWorldPosPathType.HalfCircle)
		{
			return IsInCircleArea(isSelf, pos, radius);
		}
		if (m_PosPathType == EWorldPosPathType.Rectangle)
		{
			return IsInRectangleArea(isSelf, pos, radius);
		}
		return false;
	}

	private bool IsInCircleArea(bool isSelf, Vector3 pos, float radius = 0f)
	{
		if (!WorldHelper.IsInRange(m_CenterPos, pos, m_Radius - radius))
		{
			return false;
		}
		Vector3 lhs = pos - m_CenterPos;
		int num = ((!isSelf) ? 1 : (-1));
		if (Vector3.Dot(lhs, m_SelfCampDir) * (float)num > 0f)
		{
			return false;
		}
		return true;
	}

	private bool IsInRectangleArea(bool isSelf, Vector3 pos, float radius = 0f)
	{
		Vector3 lhs = pos - m_CenterPos;
		lhs.y = 0f;
		Vector3 rhs = new Vector3(0f - m_SelfCampDir.z, 0f, m_SelfCampDir.x);
		float num = Vector3.Dot(lhs, m_SelfCampDir);
		float num2 = Vector3.Dot(lhs, rhs);
		float num3 = m_Radius - radius;
		float num4 = (isSelf ? 0f : (0f - num3));
		float num5 = (isSelf ? num3 : 0f);
		float num6 = m_Radius1 - radius;
		if (num >= num4 && num <= num5 && num2 >= 0f - num6)
		{
			return num2 <= num6;
		}
		return false;
	}

	public void SetOccupy(Vector3 occupiedCenter, List<Vector3> vertices, bool isSelfOccupy)
	{
	}

	public bool IsInSummonArea(ECampType campType, Vector3 pos, float radius = 0f, bool isGlobalSummon = false)
	{
		if (campType == ECampType.Blue)
		{
			return IsInSelfArea(pos, radius, isGlobalSummon);
		}
		return IsInEnemyArea(pos, radius);
	}
}
