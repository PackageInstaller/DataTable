using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using GF.DarKov.ECS;
using UnityEngine;

public abstract class GKAIIDMNPMN : PJCFHPHBECI
{
	private const float EKLJMGOCANP = 0.0001f;

	public uint FMAEDOJIBLA;

	private float FMBFBFIKOAP;

	private float IFLHEMEKOOC;

	private bool HODDDJBAJNA;

	private bool MPKBDMAKDDD;

	private bool LIEGJPALKLF;

	private HFNJHOFFADK CILJIDNNAII;

	[CompilerGenerated]
	private KIBJEACOMBK NHJLCGABJNM__BackingField;

	[CompilerGenerated]
	private EOOBCALLNAF AFMCONFJKGD__BackingField;

	[CompilerGenerated]
	private float GBGAIEFIMLL__BackingField;

	[CompilerGenerated]
	private float GNPKOMDAJIH__BackingField;

	[CompilerGenerated]
	private float NNKPKJAOLIJ__BackingField;

	protected KIBJEACOMBK HPEIKBOCHAI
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

	public EOOBCALLNAF ILHJJCKDBCP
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
			if (ILHJJCKDBCP != EOOBCALLNAF.Clip)
			{
				return ILHJJCKDBCP == EOOBCALLNAF.Keep;
			}
			return true;
		}
	}

	public bool OKKMDFJDHMB => ILHJJCKDBCP == EOOBCALLNAF.Keep;

	public bool GCKEKIHDCJN => LIEGJPALKLF;

	public bool FGODCDDKECC => MPKBDMAKDDD;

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
			if (num <= 0f)
			{
				if (!MPKBDMAKDDD)
				{
					return 0f;
				}
				return 1f;
			}
			return Mathf.Clamp01(Mathf.Max(0f, NBIFPAEECFE - JNFCCBKEFEE) / num);
		}
	}

	public event Action<GKAIIDMNPMN> HGOLLIJAOMA;

	protected float IFHAFOLNKCH(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		if (!float.TryParse(ABHEPMHILML(PEAPNNGJCBM, JFDBEBMJNEE), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0f;
		}
		return result;
	}

	protected virtual void JNGEEGEOFCI()
	{
	}

	protected virtual void ONBGLMOHIKF(float BKAHDCCPEHL, float MKLGCENPBKL, float EGLHMKOGCCI, EOOBCALLNAF ADBCFPCOCBP)
	{
		JNFCCBKEFEE = BKAHDCCPEHL;
		NBIFPAEECFE = JNFCCBKEFEE;
		if (ADBCFPCOCBP == EOOBCALLNAF.Moment)
		{
			BNLGLMGGLOG = JNFCCBKEFEE;
		}
		else
		{
			BNLGLMGGLOG = JNFCCBKEFEE + MKLGCENPBKL;
		}
		ILHJJCKDBCP = ADBCFPCOCBP;
		FMBFBFIKOAP = ((EGLHMKOGCCI == 0f) ? ((float)ACICDLHOIDK.IAHMBKEDGPN / 1000f) : EGLHMKOGCCI);
	}

	public static GKAIIDMNPMN HKLHANAMGJN(DarKovPlayableAssetExportData MOGDKBJDGPO)
	{
		return DarKovPlayableAssetBase.GGFDHAODLFJ(MOGDKBJDGPO);
	}

	protected virtual void HEDCNIKFCDC()
	{
	}

	protected uint[] BLKCHIEEOMD(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		string text = ABHEPMHILML(PEAPNNGJCBM, JFDBEBMJNEE);
		if (string.IsNullOrEmpty(text))
		{
			return Array.Empty<uint>();
		}
		string[] array = text.Split('|');
		uint[] array2 = new uint[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = (uint.TryParse(array[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0u);
		}
		return array2;
	}

	public void DEOLKPJOOIJ()
	{
		NLIKHIAFNBP(GHNPBJBDBLI);
	}

	protected string ABHEPMHILML(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		if (PEAPNNGJCBM == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PEAPNNGJCBM.Length)
		{
			return string.Empty;
		}
		return PEAPNNGJCBM[JFDBEBMJNEE] ?? string.Empty;
	}

	protected virtual void LCJPHCHEHGO()
	{
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	protected uint FFLEAKKDJEJ(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		if (!uint.TryParse(ABHEPMHILML(PEAPNNGJCBM, JFDBEBMJNEE), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0u;
		}
		return result;
	}

	[CompilerGenerated]
	private void LCFPOJAFAPL()
	{
		HGOLLIJAOMA?.Invoke(this);
	}

	public void Update(float PHLIBECGKMO)
	{
		if (LIEGJPALKLF && !HODDDJBAJNA)
		{
			IFLHEMEKOOC += PHLIBECGKMO;
			NBIFPAEECFE += PHLIBECGKMO;
			LKOLLIOIEBI(PHLIBECGKMO);
			OGMIKFFHJLI();
		}
	}

	public void FANBMNGPLKC()
	{
		if (!HODDDJBAJNA && LIEGJPALKLF)
		{
			LIEGJPALKLF = false;
			HEAHGBMBIPL();
		}
	}

	protected List<uint> DINPECFECIP(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		string text = ABHEPMHILML(PEAPNNGJCBM, JFDBEBMJNEE);
		List<uint> list = new List<uint>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	internal void ONBGLMOHIKF(DarKovPlayableAssetExportData MOGDKBJDGPO)
	{
		if (MOGDKBJDGPO != null)
		{
			ONBGLMOHIKF(MOGDKBJDGPO.StartTime, MOGDKBJDGPO.Duration, MOGDKBJDGPO.UpdateInterval, MOGDKBJDGPO.UpdateType);
		}
	}

	protected virtual void GHNPBJBDBLI()
	{
	}

	protected virtual void FAGHHFMMNLH()
	{
	}

	protected void PLPLMEKEFPB(IBALDOEDCEJ GEGHENLENEF)
	{
		CILJIDNNAII?.ICIJJDOCOKE(GEGHENLENEF);
	}

	protected virtual void HEAHGBMBIPL()
	{
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	protected bool NLFNBOJHDLP(out KKNLEHECDDI EEPGILDJNCD)
	{
		EEPGILDJNCD = HPEIKBOCHAI?.CAPOIBMIJAF;
		if (EEPGILDJNCD != null && !EEPGILDJNCD.CCLNFHBHAFC)
		{
			return true;
		}
		ICGIBJMKKJL.HCACLDKOOCC($"[DarKovSkill] Timeline runtime unavailable, skillId={LEGAOBBEPEI}");
		return false;
	}

	protected abstract void MGLMFCAKBCJ(string[] DMLAAAJAFLL);

	private void PAIOADAMAJE(Action EKKHGACDHMG, string KCKCKDDOPNG)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG();
		}
		catch (Exception kBPOAHCNKOE)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarKovSkill]{HPEIKBOCHAI.BOEJKPDMCBH}Task finish step exception, TaskType={0}, Step={1}, Error={2}", GetType().Name, KCKCKDDOPNG, kBPOAHCNKOE);
		}
	}

	protected GKAIIDMNPMN()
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

	private void OGMIKFFHJLI()
	{
		if (ILHJJCKDBCP == EOOBCALLNAF.Clip && !HODDDJBAJNA && NBIFPAEECFE >= BNLGLMGGLOG)
		{
			IBNGOMEDHEE();
		}
	}

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
	}

	protected int CGJDGLGCHDO(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		if (!int.TryParse(ABHEPMHILML(PEAPNNGJCBM, JFDBEBMJNEE), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	protected virtual void FBIDEAALDLK()
	{
	}

	public void Start()
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Skill);
		if (!HODDDJBAJNA && !MPKBDMAKDDD)
		{
			HODDDJBAJNA = false;
			MPKBDMAKDDD = true;
			LIEGJPALKLF = true;
			IFLHEMEKOOC = 0f;
			NBIFPAEECFE = JNFCCBKEFEE;
			HEDCNIKFCDC();
		}
	}

	private void NLIKHIAFNBP(Action GNGLHKOHFFM)
	{
		if (!HODDDJBAJNA)
		{
			HODDDJBAJNA = true;
			LIEGJPALKLF = false;
			PAIOADAMAJE(GNGLHKOHFFM, "FinishAction");
			PAIOADAMAJE(FBIDEAALDLK, "OnAfterFinish");
			PAIOADAMAJE(() =>
			{
				HGOLLIJAOMA?.Invoke(this);
			}, "Finished");
		}
	}

	protected Vector3 ODOJILNEDEL(string[] PEAPNNGJCBM, int INLLLLLKLDA)
	{
		return new Vector3((float)CGJDGLGCHDO(PEAPNNGJCBM, INLLLLLKLDA) / 100f, (float)CGJDGLGCHDO(PEAPNNGJCBM, INLLLLLKLDA + 1) / 100f, (float)CGJDGLGCHDO(PEAPNNGJCBM, INLLLLLKLDA + 2) / 100f);
	}

	public void KAHDGHAEOPC(string DMLAAAJAFLL)
	{
		if (!string.IsNullOrEmpty(DMLAAAJAFLL))
		{
			string[] dMLAAAJAFLL = DMLAAAJAFLL.Split(',');
			MGLMFCAKBCJ(dMLAAAJAFLL);
		}
	}

	public void LPGHBBNLIFA(HFNJHOFFADK HKPFCJPBJHF, KIBJEACOMBK DMLAAAJAFLL)
	{
		CILJIDNNAII = HKPFCJPBJHF;
		HPEIKBOCHAI = DMLAAAJAFLL;
		FAGHHFMMNLH();
	}

	public void EKELMLFAEFL()
	{
		if (!HODDDJBAJNA && !LIEGJPALKLF)
		{
			LIEGJPALKLF = true;
			JNGEEGEOFCI();
		}
	}

	public void IBNGOMEDHEE()
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Skill);
		NLIKHIAFNBP(LCJPHCHEHGO);
	}

	protected bool LOPEPAPAFGM(string[] PEAPNNGJCBM, int JFDBEBMJNEE)
	{
		return CGJDGLGCHDO(PEAPNNGJCBM, JFDBEBMJNEE) != 0;
	}
}
