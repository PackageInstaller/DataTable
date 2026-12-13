using UnityEngine;

public class catmullDemo : MonoBehaviour
{
	public Transform m_startPos;

	public Vector3 m_startSpeed;

	public float m_timeCoefficient;

	public float m_gravityCoefficient;

	private void Start()
	{
		gameObject.transform.localPosition = m_startPos.localPosition + new Vector3(Random.Range(-50, 50), Random.Range(-50, 50), 0f);
		m_startSpeed += new Vector3(0f, Random.Range(-25, 15), 0f);
	}

	private void Update()
	{
		if (CheckIfGoOutOfCanvas())
		{
			Debug.LogErrorFormat("gameObject {0} is out of the border of canvas", gameObject.name);
		}
		float num = Time.deltaTime * m_timeCoefficient;
		m_startSpeed.y += Physics.gravity.y * num * m_gravityCoefficient;
		float x = m_startSpeed.x * num;
		float y = m_startSpeed.y * num + 0.5f * Physics.gravity.y * Mathf.Pow(num, 2f);
		gameObject.transform.localPosition += new Vector3(x, y, 0f);
	}

	private bool CheckIfGoOutOfCanvas()
	{
		Vector3 vector = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0f, 0f - Camera.main.transform.position.z));
		Vector3 vector2 = vector;
		Debug.Log("boundary ::" + vector2.ToString());
		Debug.Log("gameObject local ::" + gameObject.transform.position.ToString());
		if (vector.y - gameObject.transform.position.y >= 0f)
		{
			return m_startSpeed.y < 0f;
		}
		return false;
	}
}
