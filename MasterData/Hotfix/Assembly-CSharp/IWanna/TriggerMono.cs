using System;
using UnityEngine;

namespace IWanna;

[DisallowMultipleComponent]
public class TriggerMono : MonoBehaviour
{
	[SerializeReference]
	public IWannaTriggerBase trigger;

	[NonSerialized]
	private bool FBGFAKACGJI;

	public static TriggerMono JCOAMEFCCJG(JOFLICKAFED JEEIEJGFAGF, Transform NMMILDIJDLE, bool KAKPGKPKHFL = false)
	{
		TriggerMono triggerMono = FNOAEGPOJKD.KBHGDMJNMBN(NMMILDIJDLE).gameObject.AddComponent<TriggerMono>();
		triggerMono.name = $"Trigger_{JEEIEJGFAGF.GPNEDNDNELJ}";
		triggerMono.OHKDJFJFJNC(JEEIEJGFAGF);
		if (!KAKPGKPKHFL)
		{
			triggerMono.GMLEELBIDGE();
		}
		return triggerMono;
	}

	public void OHKDJFJFJNC(object CEGOMBCLFEM)
	{
		if (CEGOMBCLFEM is JOFLICKAFED jOFLICKAFED)
		{
			trigger = COJKHMEKJDE.KNBPIGBPJNC(jOFLICKAFED.DGMFPAGGODN);
			trigger.BindMono = this;
			trigger.IDFLDEACODM(jOFLICKAFED);
			if (!MFOJJCADFLK.FNGCCMMKDEK(jOFLICKAFED.MICHINNMLPB()))
			{
				gameObject.name = jOFLICKAFED.MICHINNMLPB();
			}
		}
	}

	public TriggerMono()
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

	private void OnDisable()
	{
		if (trigger != null && CEGJEFDDHMG.IMEHFOJFKKB != null && CEGJEFDDHMG.IMEHFOJFKKB.IHCJCGLANHC(trigger))
		{
			trigger?.FKBEHNIDJED();
			CEGJEFDDHMG.IMEHFOJFKKB.CFBAEDLDFMF(trigger);
		}
	}

	private void OnEnable()
	{
		GMLEELBIDGE();
	}

	private void GMLEELBIDGE()
	{
		if (trigger != null && trigger.Id != 0 && !CEGJEFDDHMG.IMEHFOJFKKB.IHCJCGLANHC(trigger))
		{
			trigger.LPGHBBNLIFA();
			CEGJEFDDHMG.IMEHFOJFKKB.HDJFEEPDHCA(trigger);
		}
	}
}
