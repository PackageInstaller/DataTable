using UnityEngine;

public class FollowSceneActor : MonoBehaviour
{
	private Transform m_followActor;

	private Vector3 m_offset;

	private void LateUpdate()
	{
		transform.position = m_followActor.transform.position;
	}

	public void SetFollowActor(Transform p1)
	{
		m_followActor = p1;
	}
}
