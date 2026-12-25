using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace BlackJack.ProjectU.UI;

public abstract class YunShanMapEventDescBase : MonoBehaviour
{
	public int ConfigId;

	public bool IsAutoTrigger;

	public float AutoTriggerCooldown;

	public Collider AutoTriggerCollider;

	public EventActorType Type;

	public float BubbleShowRange = 5f;

	public float ActorShowRange = 6f;

	public bool IsChaser;

	public float ChaseRange;

	public float LostRange;

	public float Speed = 10f;

	public Transform m_showActorRoot;

	public List<SpriteRenderer> SpriteRendererArray;

	public Transform m_bubbleDummy;

	public NavMeshAgent m_navAgent;

	public List<Transform> WayPointArray;

	public bool HaveSpriteRenderer
	{
		get
		{
			if (SpriteRendererArray != null)
			{
				return SpriteRendererArray.Count > 0;
			}
			return false;
		}
	}

	public bool IsMovable
	{
		get
		{
			if (!IsChaser && Type != EventActorType.Loop)
			{
				return Type == EventActorType.PingPong;
			}
			return true;
		}
	}

	public bool NeedWayPoint
	{
		get
		{
			if (Type != EventActorType.Loop)
			{
				return Type == EventActorType.PingPong;
			}
			return true;
		}
	}
}
