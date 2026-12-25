using UnityEngine;

public class InputManagerDemo : MonoBehaviour
{
	private GameObject m_projectileLayer;

	private void Start()
	{
		m_projectileLayer = gameObject.FindChild("EnemyLayer");
	}

	private void Update()
	{
		bool flag = Input.touchCount > 0;
		bool mouseButtonDown = Input.GetMouseButtonDown(0);
		if (flag)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Began)
			{
				return;
			}
			_ = touch.position;
		}
		else
		{
			if (!mouseButtonDown)
			{
				return;
			}
			_ = (Vector2)Input.mousePosition;
		}
		_ = Camera.main;
	}
}
