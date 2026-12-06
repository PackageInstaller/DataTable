using UnityEngine;

namespace MLSpace;

public class BodyColliderScript : ColliderScript
{
	public bool critical;

	public int index = -1;

	[SerializeField]
	[HideInInspector]
	private RagdollManager m_ParentRagdollManager;

	public RagdollManager NABAPMAIKPA
	{
		get
		{
			return m_ParentRagdollManager;
		}
		set
		{
			m_ParentRagdollManager = value;
		}
	}
}
