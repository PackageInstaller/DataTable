using CommonFrameWork;
using UnityEngine;

public class AutoDestroyParticle : MonoBehaviour
{
	public float Duration;

	private AJKNCHEJGEA OMJBLEHGMPE;

	public void GCOIBHGFMOC(object BPHHALPPCME)
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static float DGKIFGKGODF(GameObject LLJMDMEOLKJ)
	{
		ParticleSystem[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<ParticleSystem>();
		float num = 0f;
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			if (particleSystem.emission.enabled)
			{
				ParticleSystem.MainModule main = particleSystem.main;
				if (particleSystem.main.loop)
				{
					return -1f;
				}
				float num2 = 0f;
				num2 = ((!(particleSystem.emission.rateOverTimeMultiplier <= 0f)) ? (main.startDelayMultiplier + Mathf.Max(main.duration, main.startLifetimeMultiplier)) : (main.startDelayMultiplier + main.startLifetimeMultiplier));
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public void GHPGGFNJCKD()
	{
		Duration = DGKIFGKGODF(gameObject);
	}

	private void OnDestroy()
	{
		if (OMJBLEHGMPE != null)
		{
			OMJBLEHGMPE.OFCHJEBIIKP();
		}
	}

	private void Start()
	{
		if (!(Duration <= 0f))
		{
			OMJBLEHGMPE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(Duration, GCOIBHGFMOC);
		}
	}

	private void Awake()
	{
		GHPGGFNJCKD();
	}

	public AutoDestroyParticle()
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
