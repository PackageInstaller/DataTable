using UnityEngine;

public class UIGuildWarParticleControl : MonoBehaviour
{
	private ParticleSystem[] JHCBBHFNIHJ;

	private float PELOCKJACFB;

	private float LMPKNNDBFFF;

	public void DAFFGFLFCLP()
	{
		LMPKNNDBFFF = 0f;
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		else if (JHCBBHFNIHJ != null)
		{
			for (int i = 0; i < JHCBBHFNIHJ.Length; i++)
			{
				JHCBBHFNIHJ[i].Play();
			}
		}
	}

	private void Awake()
	{
		JHCBBHFNIHJ = GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < JHCBBHFNIHJ.Length; i++)
		{
			float duration = JHCBBHFNIHJ[i].main.duration;
			if (duration > PELOCKJACFB)
			{
				PELOCKJACFB = duration;
			}
		}
	}

	private void Update()
	{
		LMPKNNDBFFF += Time.deltaTime;
		if (LMPKNNDBFFF > PELOCKJACFB)
		{
			gameObject.SetActive(value: false);
		}
	}

	public UIGuildWarParticleControl()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
