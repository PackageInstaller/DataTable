using UnityEngine;

namespace CAT;

[AddComponentMenu("引擎工具/魁墨御卷飞行")]
public class KuimoFlyUtillity : MonoBehaviour
{
	public float speed;

	private Transform m_weapon;

	private Transform m_weapon1;

	private Transform m_weapon2;

	private Transform m_weapon3;

	private Transform m_weapon4;

	private Transform m_body;

	private Vector3 m_lastPos;

	private float m_flow;

	public float min = 0.1f;

	public float max = 4f;

	private void Start()
	{
		GetComponent<Animator>().Play("Idle");
		m_flow = Random.Range(0f, 3.14f);
		m_lastPos = base.transform.position;
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == "root")
			{
				m_body = transform;
			}
			else if (transform.name == "weapon_01_skinJnt")
			{
				m_weapon = transform;
			}
			else if (transform.name == "weapon_02_skinJnt")
			{
				m_weapon1 = transform;
			}
			else if (transform.name == "weapon_03_skinJnt")
			{
				m_weapon2 = transform;
			}
			else if (transform.name == "weapon_04_skinJnt")
			{
				m_weapon3 = transform;
			}
			else if (transform.name == "weapon_05_skinJnt")
			{
				m_weapon4 = transform;
			}
		}
	}

	private void LateUpdate()
	{
		speed = Mathf.Max(min, Mathf.Min(max, (m_lastPos - transform.position).magnitude / Time.deltaTime));
		if (speed * Time.deltaTime != float.NaN)
		{
			m_flow += speed * Time.deltaTime;
		}
		m_lastPos = transform.position;
		if (m_weapon != null)
		{
			float flow = m_flow;
			float num = 0.1f;
			m_weapon.localScale = new Vector3(1f, 1f, 1f);
			Vector3 localPosition = m_weapon.localPosition;
			localPosition.x = num * Mathf.Sin((flow + 3.4f) * 1.2f);
			localPosition.y = num * Mathf.Sin((flow + 8.7f) * 1.8f);
			localPosition.z = 0.8f;
			m_weapon.localPosition = localPosition;
			Vector3 localPosition2 = m_weapon1.localPosition;
			localPosition2.x = -0.4f;
			flow += 5343.345f;
			localPosition2.y = num * Mathf.Sin((flow + 3.4f) * 1.8f) - localPosition.x;
			localPosition2.z = num * Mathf.Sin((flow + 8.7f) * 1.5f) - localPosition.y;
			m_weapon1.localPosition = localPosition2;
			localPosition2 = m_weapon2.localPosition;
			localPosition2.x = -0.8f;
			localPosition2.y = 0f - localPosition.x;
			localPosition2.z = 0f - localPosition.y;
			m_weapon2.localPosition = localPosition2;
			localPosition2 = m_weapon3.localPosition;
			localPosition2.x = -1.2f;
			flow += 5542.345f;
			localPosition2.y = num * Mathf.Sin((flow + 3.4f) * 1.1f) - localPosition.x;
			localPosition2.z = num * Mathf.Sin((flow + 8.7f) * 1.3f) - localPosition.y;
			m_weapon3.localPosition = localPosition2;
			localPosition2 = m_weapon4.localPosition;
			localPosition2.x = -1.6f;
			flow += 2312.345f;
			localPosition2.y = num * Mathf.Sin((flow + 3.4f) * 1.7f) - localPosition.x;
			localPosition2.z = num * Mathf.Sin((flow + 8.7f) * 1.4f) - localPosition.y;
			m_weapon4.localPosition = localPosition2;
			localPosition2 = m_body.localPosition;
			flow += 4353.345f;
			localPosition2.y = num * 0.5f * Mathf.Sin((flow + 3.4f) * 1.2f);
			localPosition2.z = num * 0.5f * Mathf.Sin((flow + 8.7f) * 1.5f);
			m_body.localPosition = localPosition2;
		}
	}
}
