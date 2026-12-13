using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CameraUnitTest : MonoBehaviour
{
	public GameObject m_cinemachinePrefab;

	public Transform m_actor1;

	public Transform m_actor2;

	public void Start()
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.Initialize(m_cinemachinePrefab);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.M))
		{
			Vector3 vector = new Vector3(Random.Range(0, 10), 0f, Random.Range(0, 10));
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(vector);
		}
		ActorMoveControl();
	}

	private void ActorMoveControl()
	{
		if (Input.GetKey(KeyCode.W))
		{
			m_actor1.position += m_actor1.forward * 0.05f;
		}
		if (Input.GetKey(KeyCode.S))
		{
			m_actor1.position -= m_actor1.forward * 0.05f;
		}
		if (Input.GetKey(KeyCode.A))
		{
			m_actor1.position -= m_actor1.right * 0.05f;
		}
		if (Input.GetKey(KeyCode.D))
		{
			m_actor1.position += m_actor1.right * 0.05f;
		}
	}
}
