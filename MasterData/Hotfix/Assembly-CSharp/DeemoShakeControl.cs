using UnityEngine;

public class DeemoShakeControl : MonoBehaviour
{
	private float LMPKNNDBFFF;

	private float GPODLGPMLAP;

	private bool JCECOLIPJCB;

	public float StartTime = 1f;

	public float shakeTime = 1f;

	public Camera cam;

	public float shakeRange = 5f;

	private void Update()
	{
		if (!(cam != null) || JCECOLIPJCB)
		{
			return;
		}
		LMPKNNDBFFF += Time.deltaTime;
		if (LMPKNNDBFFF >= StartTime)
		{
			GPODLGPMLAP += Time.deltaTime;
			OEFLJDMPKJL(shakeRange);
			if (GPODLGPMLAP >= shakeTime)
			{
				JCECOLIPJCB = true;
				cam.rect = new Rect(0f, 0f, 1f, 1f);
			}
		}
	}

	private void OEFLJDMPKJL(float IDNIHEBJCOL)
	{
		float num = IDNIHEBJCOL / 1000f;
		cam.rect = new Rect(num * (-1f + 2f * Random.value), num * (-1f + 2f * Random.value), 1f, 1f);
	}

	private void OnEnable()
	{
		LMPKNNDBFFF = 0f;
		GPODLGPMLAP = 0f;
		JCECOLIPJCB = false;
		if (cam == null)
		{
			cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
		}
	}
}
