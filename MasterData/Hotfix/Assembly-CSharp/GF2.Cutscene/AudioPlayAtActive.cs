using GF2.Audio.Component;
using UnityEngine;

namespace GF2.Cutscene;

public class AudioPlayAtActive : MonoBehaviour
{
	private CutsceneInstance OPLEDBENFIK;

	private bool GMAAODLDPNI;

	private void Awake()
	{
		OPLEDBENFIK = GetComponentInParent<CutsceneInstance>();
		GMAAODLDPNI = false;
	}

	private void Update()
	{
		if (OPLEDBENFIK != null && OPLEDBENFIK.gameObject.activeInHierarchy && !GMAAODLDPNI && gameObject.activeInHierarchy)
		{
			EffectAudioComponent component = GetComponent<EffectAudioComponent>();
			if (component != null)
			{
				component.PADJHECFOCO();
			}
			GMAAODLDPNI = true;
		}
		if (!OPLEDBENFIK.gameObject.activeInHierarchy || !gameObject.activeInHierarchy)
		{
			GMAAODLDPNI = false;
		}
	}

	public AudioPlayAtActive()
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
