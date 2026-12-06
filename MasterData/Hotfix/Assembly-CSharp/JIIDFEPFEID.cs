using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

public class JIIDFEPFEID
{
	private float FMBFBFIKOAP;

	private float IFLHEMEKOOC;

	private GPIKGFFKJMB CILJIDNNAII;

	private bool HODDDJBAJNA;

	private bool MPKBDMAKDDD;

	private bool LIEGJPALKLF;

	[CompilerGenerated]
	private NIBLELJNBMD NHJLCGABJNM__BackingField;

	[CompilerGenerated]
	private BFBFFFEOIMP AFMCONFJKGD__BackingField;

	[CompilerGenerated]
	private float GBGAIEFIMLL__BackingField;

	[CompilerGenerated]
	private float GNPKOMDAJIH__BackingField;

	[CompilerGenerated]
	private float NNKPKJAOLIJ__BackingField;

	private Queue<OKFDNLAHEJO> CMEEEFJJAJE;

	protected NIBLELJNBMD HPEIKBOCHAI
	{
		[CompilerGenerated]
		get
		{
			return NHJLCGABJNM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHJLCGABJNM__BackingField = value;
		}
	}

	public BFBFFFEOIMP ILHJJCKDBCP
	{
		[CompilerGenerated]
		get
		{
			return AFMCONFJKGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFMCONFJKGD__BackingField = value;
		}
	}

	public uint LEGAOBBEPEI => CILJIDNNAII.BOEJKPDMCBH;

	public bool IOGKIIDMBLJ
	{
		get
		{
			if (ILHJJCKDBCP != BFBFFFEOIMP.Clip)
			{
				return ILHJJCKDBCP == BFBFFFEOIMP.Keep;
			}
			return true;
		}
	}

	public bool OKKMDFJDHMB => ILHJJCKDBCP == BFBFFFEOIMP.Keep;

	public bool GCKEKIHDCJN => LIEGJPALKLF;

	public float BNLGLMGGLOG
	{
		[CompilerGenerated]
		get
		{
			return GBGAIEFIMLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GBGAIEFIMLL__BackingField = value;
		}
	}

	public float NBIFPAEECFE
	{
		[CompilerGenerated]
		get
		{
			return GNPKOMDAJIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNPKOMDAJIH__BackingField = value;
		}
	}

	public float JNFCCBKEFEE
	{
		[CompilerGenerated]
		get
		{
			return NNKPKJAOLIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNKPKJAOLIJ__BackingField = value;
		}
	}

	public float BEECOFBHHJL
	{
		get
		{
			float num = BNLGLMGGLOG - JNFCCBKEFEE;
			return Mathf.Clamp(Mathf.Max(0f, NBIFPAEECFE) / num, 0f, 1f);
		}
	}

	protected virtual void LCJPHCHEHGO()
	{
	}

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
	}

	public void DEOLKPJOOIJ()
	{
		if (!HODDDJBAJNA)
		{
			HODDDJBAJNA = true;
			GHNPBJBDBLI();
			FBIDEAALDLK();
		}
	}

	protected virtual void HEDCNIKFCDC()
	{
	}

	public JIIDFEPFEID()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EKELMLFAEFL()
	{
		if (!HODDDJBAJNA && !LIEGJPALKLF)
		{
			JNGEEGEOFCI();
		}
	}

	protected virtual void GHNPBJBDBLI()
	{
	}

	protected virtual void BAGIIONBDNB(Queue<OKFDNLAHEJO> FIDGEPOLCAH)
	{
	}

	protected virtual void FAGHHFMMNLH()
	{
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	private void ONBGLMOHIKF(DzPlayableAssetBase NEDCMFNGHFC)
	{
		NBIFPAEECFE = JNFCCBKEFEE;
		JNFCCBKEFEE = NEDCMFNGHFC.StartTime;
		if (NEDCMFNGHFC.UpdateType == BFBFFFEOIMP.Moment)
		{
			BNLGLMGGLOG = JNFCCBKEFEE;
		}
		else
		{
			BNLGLMGGLOG = JNFCCBKEFEE + NEDCMFNGHFC.Duration;
		}
		ILHJJCKDBCP = NEDCMFNGHFC.UpdateType;
		FMBFBFIKOAP = NEDCMFNGHFC.UpdateInterval;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (LIEGJPALKLF && !HODDDJBAJNA)
		{
			IFLHEMEKOOC += PHLIBECGKMO;
			NBIFPAEECFE += PHLIBECGKMO;
			if (IFLHEMEKOOC > FMBFBFIKOAP)
			{
				LKOLLIOIEBI(PHLIBECGKMO);
				IFLHEMEKOOC -= FMBFBFIKOAP;
			}
		}
	}

	public void FANBMNGPLKC()
	{
		if (!HODDDJBAJNA && LIEGJPALKLF)
		{
			HEAHGBMBIPL();
		}
	}

	protected virtual void HEAHGBMBIPL()
	{
	}

	protected virtual void FBIDEAALDLK()
	{
	}

	public void IBNGOMEDHEE()
	{
		if (!HODDDJBAJNA)
		{
			HODDDJBAJNA = true;
			LCJPHCHEHGO();
			FBIDEAALDLK();
		}
	}

	public void Start()
	{
		if (!HODDDJBAJNA && !MPKBDMAKDDD)
		{
			HODDDJBAJNA = false;
			MPKBDMAKDDD = true;
			LIEGJPALKLF = true;
			NBIFPAEECFE = JNFCCBKEFEE;
			HEDCNIKFCDC();
			BAGIIONBDNB(CMEEEFJJAJE);
		}
	}

	public void LPGHBBNLIFA(GPIKGFFKJMB HKPFCJPBJHF, NIBLELJNBMD DMLAAAJAFLL, Queue<OKFDNLAHEJO> EEGBBPIAHFE)
	{
		CILJIDNNAII = HKPFCJPBJHF;
		HPEIKBOCHAI = DMLAAAJAFLL;
		CMEEEFJJAJE = EEGBBPIAHFE;
		FAGHHFMMNLH();
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	public static T HKMIGCJLPHO<T>(DzPlayableAssetBase NEDCMFNGHFC) where T : JIIDFEPFEID, new()
	{
		T val = new T();
		val.ONBGLMOHIKF(NEDCMFNGHFC);
		return val;
	}

	protected virtual void JNGEEGEOFCI()
	{
	}
}
