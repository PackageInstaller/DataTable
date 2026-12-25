using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class TimelineCollection : MonoBehaviour
{
	private struct ActorInfo
	{
		public SceneActorBase actor;

		public Transform parent;

		public Vector3 pos;

		public Vector3 eular;

		public bool isUsing;

		public void Clear()
		{
			isUsing = false;
			actor = null;
			parent = null;
		}

		public void ForceLOD(int p1)
		{
		}
	}

	[SerializeField]
	private GameObject m_origin;

	[SerializeField]
	private GameObject m_target;

	[SerializeField]
	private bool m_useOutDistance = true;

	[SerializeField]
	private float m_outDistance = 3f;

	private ActorInfo m_originActorInfo;

	private ActorInfo m_targetActorInfo;

	public void SetOrigin(SceneActorBase p1)
	{
		m_originActorInfo = CreateActorInfo(p1, m_origin);
	}

	public void SetTarget(SceneActorBase p1)
	{
		m_targetActorInfo = CreateActorInfo(p1, m_target);
	}

	public void ForceLOD(int p1)
	{
		if (m_originActorInfo.isUsing)
		{
			m_originActorInfo.ForceLOD(p1);
		}
		if (m_targetActorInfo.isUsing)
		{
			m_targetActorInfo.ForceLOD(p1);
		}
	}

	private ActorInfo CreateActorInfo(SceneActorBase p1, GameObject p2)
	{
		ActorInfo result = default;
		if (p1 != null && p2 != null)
		{
			result.isUsing = true;
			result.actor = p1;
			result.pos = p1.transform.position;
			result.eular = p1.transform.eulerAngles;
			result.parent = p1.transform.parent;
			p1.transform.SetParent(p2.transform);
			p1.transform.localPosition = Vector3.zero;
			p1.transform.localEulerAngles = Vector3.zero;
			p1.ShowOrHideActorEffect(p1: false);
		}
		return result;
	}

	internal bool ContainsActor(int p1)
	{
		if (p1 != 0)
		{
			if (!(m_originActorInfo.actor != null) || m_originActorInfo.actor.ActorId != p1)
			{
				if (m_targetActorInfo.actor != null)
				{
					return m_targetActorInfo.actor.ActorId == p1;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public void ResetAllActor()
	{
		if (m_originActorInfo.isUsing && m_targetActorInfo.isUsing)
		{
			ResetActor(m_originActorInfo);
			ResetActor(m_targetActorInfo);
			if (m_useOutDistance)
			{
				m_targetActorInfo.actor.transform.position = m_originActorInfo.pos + m_originActorInfo.actor.transform.forward * m_outDistance;
			}
		}
		else
		{
			ResetActor(m_originActorInfo);
			ResetActor(m_targetActorInfo);
		}
		m_originActorInfo.Clear();
		m_targetActorInfo.Clear();
	}

	private void ResetActor(ActorInfo p1)
	{
		if (p1.isUsing)
		{
			p1.actor.transform.position = p1.pos;
			p1.actor.transform.eulerAngles = p1.eular;
			p1.actor.transform.SetParent(p1.parent);
			p1.actor.ShowOrHideActorEffect(p1: true);
		}
	}
}
