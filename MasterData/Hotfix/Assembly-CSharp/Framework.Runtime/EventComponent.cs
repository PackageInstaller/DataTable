using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Framework.Runtime;

[DisallowMultipleComponent]
public sealed class EventComponent : FrameworkComponent
{
	private HOIMDBFGCBN MHCJOFPEFGF;

	public int JDENEOGNDAK => MHCJOFPEFGF.JDENEOGNDAK;

	public int BCGFPADDGJM => MHCJOFPEFGF.BCGFPADDGJM;

	public void CIEOCHGBBEO(int IHCHOJFOAAJ, EventHandler<FEJCEGEILEB> BKAAJALFCPE)
	{
		MHCJOFPEFGF.CIEOCHGBBEO(IHCHOJFOAAJ, BKAAJALFCPE);
	}

	protected override void Awake()
	{
		base.Awake();
		MHCJOFPEFGF = Singleton<PGDFNLMHIGH>.Instance;
		if (MHCJOFPEFGF == null)
		{
			LoggerHelper.Error("Event manager is invalid.");
		}
	}

	public void CDAEAHCKCOP(EventHandler<FEJCEGEILEB> BKAAJALFCPE)
	{
		MHCJOFPEFGF.CDAEAHCKCOP(BKAAJALFCPE);
	}

	public bool BKOOEELFODE(int IHCHOJFOAAJ, EventHandler<FEJCEGEILEB> BKAAJALFCPE)
	{
		return MHCJOFPEFGF.BKOOEELFODE(IHCHOJFOAAJ, BKAAJALFCPE);
	}

	public void EEIPOPIDPGA(int IHCHOJFOAAJ, EventHandler<FEJCEGEILEB> BKAAJALFCPE)
	{
		MHCJOFPEFGF.EEIPOPIDPGA(IHCHOJFOAAJ, BKAAJALFCPE);
	}

	public unsafe EventComponent()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void MGKGKLHBNBM(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		MHCJOFPEFGF.MGKGKLHBNBM(KLEKEKBHFIK, ILCDDLDDHCM);
	}

	public int PLOJGEPEHHL(int IHCHOJFOAAJ)
	{
		return MHCJOFPEFGF.PLOJGEPEHHL(IHCHOJFOAAJ);
	}

	private void Start()
	{
	}

	public void JFBKJIEIOFE(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		MHCJOFPEFGF.JFBKJIEIOFE(KLEKEKBHFIK, ILCDDLDDHCM);
	}
}
