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

		public void ForceLOD(int _1)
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

	public void SetOrigin(SceneActorBase _1)
	{
		m_originActorInfo = CreateActorInfo(_1, m_origin);
	}

	public void SetTarget(SceneActorBase _1)
	{
		m_targetActorInfo = CreateActorInfo(_1, m_target);
	}

	public void ForceLOD(int _1)
	{
		if (m_originActorInfo.isUsing)
		{
			m_originActorInfo.ForceLOD(_1);
		}
		if (m_targetActorInfo.isUsing)
		{
			m_targetActorInfo.ForceLOD(_1);
		}
	}

	private ActorInfo CreateActorInfo(SceneActorBase _1, GameObject _1)
	{
		ActorInfo result = default;
		if (_1 != null && _1 != null)
		{
			result.isUsing = true;
			result.actor = _1;
			result.pos = _1.transform.position;
			result.eular = _1.transform.eulerAngles;
			result.parent = _1.transform.parent;
			_1.transform.SetParent(_1.transform);
			_1.transform.localPosition = Vector3.zero;
			_1.transform.localEulerAngles = Vector3.zero;
			_1.ShowOrHideActorEffect(_1: false);
		}
		return result;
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
	}

	private void ResetActor(ActorInfo _1)
	{
		if (_1.isUsing)
		{
			_1.actor.transform.position = _1.pos;
			_1.actor.transform.eulerAngles = _1.eular;
			_1.actor.transform.SetParent(_1.parent);
			_1.actor.ShowOrHideActorEffect(_1: true);
			_1.Clear();
		}
	}
}
