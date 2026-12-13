using System;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

internal class CampMovePathSetting : MonoBehaviour
{
	[Tooltip("触发权重")]
	public int Weight;

	[Tooltip("冷却时间")]
	public float CDTime;

	[Tooltip("冷却时间")]
	public float MoveSpeed;

	[Tooltip("当前节点序号")]
	public int CurNodeIdx = -1;

	[Tooltip("是否回程")]
	public bool Return;

	[Tooltip("单向")]
	public bool OneWay;

	[Tooltip("指定ID")]
	public int IdentityID;

	[HideInInspector]
	public float mCurStayTime;

	[HideInInspector]
	public bool mStaying;

	[HideInInspector]
	public CampMovePathNode[] Nodes;

	private Action<CampMovePathNode> onStayBegin;

	private Action<CampMovePathNode> onMoveBegin;

	private void Start()
	{
		Nodes = GetComponentsInChildren<CampMovePathNode>();
	}

	public void Begin(Transform _1, Action<CampMovePathNode> _1, Action<CampMovePathNode> _1)
	{
		CurNodeIdx = 0;
		mCurStayTime = 0f;
		mStaying = true;
		Return = false;
		onStayBegin = _1;
		onMoveBegin = _1;
		if (CurNodeIdx >= 0 && CurNodeIdx < Nodes.Length)
		{
			CampMovePathNode campMovePathNode = Nodes[CurNodeIdx];
			_1.position = campMovePathNode.transform.position;
		}
	}

	public void End()
	{
		CurNodeIdx = -1;
	}

	public void UpdateMove(Transform _1, float _1, float _1)
	{
		if (CurNodeIdx < 0 || CurNodeIdx >= Nodes.Length)
		{
			return;
		}
		CampMovePathNode campMovePathNode = Nodes[CurNodeIdx];
		float num = _1;
		CampMovePathNode campMovePathNode2 = null;
		if (Return)
		{
			num = ((campMovePathNode.MoveSpeedPrev > 0f) ? campMovePathNode.MoveSpeedPrev : num);
			if (CurNodeIdx > 0)
			{
				campMovePathNode2 = Nodes[CurNodeIdx - 1];
			}
			else
			{
				End();
			}
		}
		else
		{
			num = ((campMovePathNode.MoveSpeedNext > 0f) ? campMovePathNode.MoveSpeedNext : num);
			if (CurNodeIdx == Nodes.Length - 1)
			{
				if (!OneWay)
				{
					Return = true;
				}
				else
				{
					End();
				}
				return;
			}
			campMovePathNode2 = Nodes[CurNodeIdx + 1];
		}
		if (campMovePathNode2 == null)
		{
			return;
		}
		if (mStaying)
		{
			mCurStayTime += _1;
			if (mCurStayTime > campMovePathNode.StayTime)
			{
				BeginMoveToNextNode();
				Vector3 vector = campMovePathNode2.transform.position - _1.position;
				vector.y = 0f;
				if (vector.sqrMagnitude > 0f)
				{
					_1.forward = vector.normalized;
				}
			}
		}
		else
		{
			Vector3 vector2 = campMovePathNode2.transform.position - _1.position;
			float num2 = _1 * num;
			if (vector2.sqrMagnitude < num2 * num2)
			{
				OnReachNextNode();
			}
			else
			{
				_1.position = Vector3.MoveTowards(_1.position, campMovePathNode2.transform.position, num2);
			}
		}
	}

	private void BeginMoveToNextNode()
	{
		mStaying = false;
		if (onMoveBegin != null)
		{
			onMoveBegin(Nodes[CurNodeIdx]);
		}
	}

	private void OnReachNextNode()
	{
		if (Return)
		{
			CurNodeIdx--;
		}
		else
		{
			CurNodeIdx++;
		}
		mCurStayTime = 0f;
		mStaying = true;
		if (onStayBegin != null)
		{
			onStayBegin(Nodes[CurNodeIdx]);
		}
	}

	public bool IsFinish()
	{
		if (CurNodeIdx < 0 || CurNodeIdx >= Nodes.Length)
		{
			return true;
		}
		if (Return)
		{
			return CurNodeIdx == 0;
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		if (Nodes != null)
		{
			Gizmos.color = Color.yellow;
			for (int i = 0; i < Nodes.Length - 1; i++)
			{
				Gizmos.DrawLine(Nodes[i].transform.position, Nodes[i + 1].transform.position);
			}
		}
	}
}
