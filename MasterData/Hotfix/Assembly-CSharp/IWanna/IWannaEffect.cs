using UnityEngine;

namespace IWanna;

public class IWannaEffect : MonoBehaviour
{
	public ParticleSystem[] particles;

	public ParticleSystemRenderer[] renderer;

	public void IAGOOHDEMIK(int MOOIAKONNFG)
	{
		if (renderer == null || renderer.Length == 0)
		{
			renderer = GetComponentsInChildren<ParticleSystemRenderer>();
		}
		if (renderer != null)
		{
			ParticleSystemRenderer[] array = renderer;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].sortingOrder = MOOIAKONNFG;
			}
		}
	}

	public void OFCHJEBIIKP()
	{
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void PADJHECFOCO()
	{
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		if (particles == null || particles.Length == 0)
		{
			particles = GetComponentsInChildren<ParticleSystem>();
		}
		if (particles != null)
		{
			ParticleSystem[] array = particles;
			for (int i = 0; i < array.Length; i++)
			{
				ParticleSystem.MainModule main = array[i].main;
				main.simulationSpeed = GMLNMKJCLGK;
			}
		}
	}

	public IWannaEffect()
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
