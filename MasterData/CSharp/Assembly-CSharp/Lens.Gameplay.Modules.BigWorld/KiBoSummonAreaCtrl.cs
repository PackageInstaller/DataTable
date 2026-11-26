using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using NativeTrees;
using Pathfinding;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonAreaCtrl : IKiboSummonAreaCtrl
{
	public const string LINE_EFFECT_MEDIA_PACK_NAME = "pre_kibo_advance_line";

	public const float Epsilon = 0.0001f;

	private EffectPool.EffectHandleRef m_lineEffect;

	private Vector3 m_defaultLinePos = Vector3.zero;

	private Vector3 m_frontLinePos = Vector3.zero;

	private Vector3 m_linePos = Vector3.zero;

	private TweenerCore<Vector3, Vector3, VectorOptions> m_lineMoveCore;

	private List<Vector3> m_OriginVecticesList = new List<Vector3>();

	private List<Vector3> m_EnemyVecticesList = new List<Vector3>();

	private List<List<Vector3>> m_BlockList = new List<List<Vector3>>();

	private Vector3 m_dir;

	private Vector3 m_bluePos;

	private Vector3 m_redPos;

	private Vector3 m_Scale;

	private List<CommonPolygon> m_BlockArea = new List<CommonPolygon>();

	private CommonPolygon m_SelfOccupiedArea;

	private CommonPolygon m_SelfOriginArea = new CommonPolygon();

	private List<Vector3> m_SelfForwardLinePointList = new List<Vector3>();

	private Vector3 m_SelfOriginAreaPos;

	private Vector3 m_EnmeyOriginAreaPos;

	private CommonPolygon m_EnemyOccupiedArea;

	private CommonPolygon m_EnemyOriginArea = new CommonPolygon();

	private List<Vector3> m_EnemyForwardLinePointList = new List<Vector3>();

	private CommonPolygon m_NeutralArea = new CommonPolygon();

	private List<Vector3> m_TempPosList = new List<Vector3>();

	private bool m_hasOccupyArea;

	public void OnExitKiBoDuel()
	{
		HideSelfArea();
		SetOccupy(Vector3.zero, null, isSelfOccupy: false);
	}

	public void Init(List<List<Vector3>> blockList, List<Vector3> selfVerticesList, Vector3 selfAreaPos, List<Vector3> enemyVerticesList, Vector3 enemyAreaPos, Vector3 bluePos, Vector3 redPos, float scaleX, Vector3 defaultLinePos, Vector3 frontLinePos)
	{
		m_bluePos = bluePos;
		m_redPos = redPos;
		m_dir = redPos - bluePos;
		m_dir.y = 0f;
		m_dir = m_dir.normalized;
		m_defaultLinePos = defaultLinePos;
		m_frontLinePos = frontLinePos;
		m_SelfOriginAreaPos = selfAreaPos;
		m_OriginVecticesList = selfVerticesList;
		RearrangementVerticesList(m_OriginVecticesList);
		m_SelfOriginArea.Init(selfVerticesList);
		List<Vector3> vertices = new List<Vector3>
		{
			selfVerticesList.get_Item(0),
			selfVerticesList.get_Item(1),
			enemyVerticesList.get_Item(3),
			enemyVerticesList.get_Item(2)
		};
		m_NeutralArea.Init(vertices);
		ResetSelfLinePointList();
		m_BlockArea.Clear();
		m_BlockList = blockList;
		foreach (List<Vector3> block in blockList)
		{
			RearrangementVerticesList(block);
			CommonPolygon commonPolygon = new CommonPolygon();
			commonPolygon.Init(block);
			m_BlockArea.Add(commonPolygon);
		}
		m_EnmeyOriginAreaPos = enemyAreaPos;
		m_EnemyVecticesList = enemyVerticesList;
		RearrangementVerticesList(m_EnemyVecticesList);
		m_EnemyOriginArea.Init(enemyVerticesList);
		ResetEnemyLinePointList();
		m_Scale = new Vector3(scaleX, 1f, 1f);
	}

	private void ResetSelfLinePointList()
	{
		m_TempPosList = m_SelfOriginArea.FindForwardPoints(m_SelfOriginAreaPos, m_dir);
		m_SelfForwardLinePointList.Clear();
		m_SelfForwardLinePointList.Add(m_TempPosList.SafeGetDataSlient(0));
		m_SelfForwardLinePointList.Add(m_TempPosList.SafeGetDataSlient(1));
	}

	private void ResetEnemyLinePointList()
	{
		m_TempPosList = m_EnemyOriginArea.FindForwardPoints(m_EnmeyOriginAreaPos, -m_dir);
		m_EnemyForwardLinePointList.Clear();
		m_EnemyForwardLinePointList.Add(m_TempPosList.SafeGetDataSlient(0));
		m_EnemyForwardLinePointList.Add(m_TempPosList.SafeGetDataSlient(1));
	}

	public void ShowSelfArea()
	{
		m_SelfOriginArea.Init(m_OriginVecticesList);
		if (!m_lineEffect.IsValid() && TDMediaPackTable.TryGetVfxPrefab("pre_kibo_advance_line", out var vfxPrefab))
		{
			m_lineEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				m_lineEffect = effectRef;
				e = effectRef.effect;
				e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				e.transform.localScale = m_Scale;
				e.Play();
				e.gameObject.transform.rotation = Quaternion.LookRotation(m_dir);
				SetLinePos(m_defaultLinePos, immediate: true);
			});
		}
	}

	private void HideSelfArea()
	{
		if (m_lineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_lineEffect);
			m_lineEffect = default;
		}
	}

	public void SetOccupy(Vector3 occupiedCenter, List<Vector3> vertices, bool isSelfOccupy)
	{
		if (vertices != null)
		{
			CommonPolygon commonPolygon = (isSelfOccupy ? m_SelfOriginArea : m_EnemyOriginArea);
			Vector3 center = (isSelfOccupy ? m_SelfOriginAreaPos : m_EnmeyOriginAreaPos);
			Vector3 yAxis = (isSelfOccupy ? m_dir : (-m_dir));
			CommonPolygon commonPolygon2 = new CommonPolygon(vertices);
			List<Vector3> list = commonPolygon.FindBackPoints(center, yAxis);
			List<Vector3> list2 = commonPolygon2.FindForwardPoints(occupiedCenter, yAxis);
			list.AddRange(list2);
			CommonPolygon commonPolygon3 = new CommonPolygon(Polygon.ConvexHullXZ(list.ToArray()).ToList());
			if (isSelfOccupy)
			{
				m_SelfForwardLinePointList.Clear();
				m_SelfForwardLinePointList.Add(list2.get_Item(0));
				m_SelfForwardLinePointList.Add(list2.get_Item(1));
				SetLinePos(m_frontLinePos);
				m_SelfOccupiedArea = commonPolygon3;
				m_EnemyOccupiedArea = null;
				ResetEnemyLinePointList();
			}
			else
			{
				m_EnemyForwardLinePointList.Clear();
				m_EnemyForwardLinePointList.Add(list2.get_Item(0));
				m_EnemyForwardLinePointList.Add(list2.get_Item(1));
				m_EnemyOccupiedArea = commonPolygon3;
				m_SelfOccupiedArea = null;
				SetLinePos(m_defaultLinePos);
				ResetSelfLinePointList();
			}
		}
		else
		{
			m_SelfOccupiedArea = null;
			m_EnemyOccupiedArea = null;
			SetLinePos(m_defaultLinePos);
			ResetEnemyLinePointList();
			ResetSelfLinePointList();
		}
	}

	public bool IsInSummonArea(ECampType campType, Vector3 pos, float radius = 0f, bool isGlobalSummon = false)
	{
		if (campType == ECampType.Blue)
		{
			return IsInSelfArea(pos, radius, isGlobalSummon);
		}
		return IsInEnemyArea(pos, radius);
	}

	public void GetSelfForwardLinePosList(List<Vector3> posList)
	{
		if (posList == null)
		{
			return;
		}
		posList.Clear();
		foreach (Vector3 selfForwardLinePoint in m_SelfForwardLinePointList)
		{
			posList.Add(selfForwardLinePoint);
		}
	}

	public void GetEnemyForwardLinePosList(List<Vector3> posList)
	{
		if (posList == null)
		{
			return;
		}
		posList.Clear();
		foreach (Vector3 enemyForwardLinePoint in m_EnemyForwardLinePointList)
		{
			posList.Add(enemyForwardLinePoint);
		}
	}

	public bool IsInBlockArea(Vector3 pos, float radius = 0f)
	{
		if (m_BlockArea == null || m_BlockArea.Count == 0)
		{
			return false;
		}
		if (radius > 0.0001f)
		{
			foreach (List<Vector3> block in m_BlockList)
			{
				Vector2 vector = (block.get_Item(1) - block.get_Item(0)).ToVector2XZ();
				Vector2 vector2 = (block.get_Item(3) - block.get_Item(0)).ToVector2XZ();
				Vector2 vector3 = block.get_Item(0).ToVector2XZ() - vector.normalized * radius - vector2.normalized * radius;
				AABB2D aABB2D = new AABB2D(float2.zero, new float2(vector.magnitude + 2f * radius, vector2.magnitude + 2f * radius));
				Vector2 lhs = pos.ToVector2XZ() - vector3;
				float2 point = new float2(Vector2.Dot(lhs, vector.normalized), Vector2.Dot(lhs, vector2.normalized));
				if (aABB2D.Contains(point))
				{
					return true;
				}
			}
		}
		else
		{
			foreach (CommonPolygon item in m_BlockArea)
			{
				if (item.IsInPolygon(pos))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInSelfArea(Vector3 pos, float radius = 0f, bool isGlobalSummon = false)
	{
		if (isGlobalSummon)
		{
			return m_NeutralArea.IsCircleInPolygon(pos, radius);
		}
		return m_SelfOccupiedArea?.IsCircleInPolygon(pos, radius) ?? m_SelfOriginArea.IsCircleInPolygon(pos, radius);
	}

	public bool IsInEnemyArea(Vector3 pos, float radius = 0f)
	{
		if (m_EnemyOccupiedArea != null && m_EnemyOccupiedArea.IsInPolygon(pos))
		{
			return true;
		}
		return m_EnemyOriginArea.IsInPolygon(pos);
	}

	private void SetLinePos(Vector3 pos, bool immediate = false)
	{
		m_linePos = pos;
		if (m_lineMoveCore != null)
		{
			m_lineMoveCore.Kill();
		}
		IEffect effect = m_lineEffect.effect;
		if (effect != null)
		{
			if (immediate)
			{
				effect.gameObject.transform.position = m_linePos;
				return;
			}
			float duration = TDGameTable.QueryFloat(ConstType.KIBO_DUEL_LINE_EFFECT_MOVE_TIME, 2f);
			m_lineMoveCore = effect.gameObject.transform.DOMove(m_linePos, duration);
		}
	}

	private float GetDistanceToLine(Vector3 pos, Vector3 linePoint0, Vector3 linePoint1)
	{
		Vector2 vector = linePoint0.ToVector2XZ();
		Vector2 vector2 = linePoint1.ToVector2XZ();
		Vector2 vector3 = pos.ToVector2XZ();
		Vector2 vector4 = vector2 - vector;
		return Mathf.Abs(Vector2.Dot(vector3 - vector, new Vector2(vector4.y, 0f - vector4.x).normalized));
	}

	private void RearrangementVerticesList(List<Vector3> veritcesList)
	{
		if (veritcesList.Count == 4)
		{
			Vector3 vector = veritcesList.get_Item(3);
			Vector3 vector2 = veritcesList.get_Item(2);
			Vector3 vector3;
			veritcesList.set_Item(2, vector3 = vector);
			veritcesList.set_Item(3, vector3 = vector2);
		}
	}
}
