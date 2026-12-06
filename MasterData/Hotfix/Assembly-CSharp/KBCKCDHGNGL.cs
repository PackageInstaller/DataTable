using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class KBCKCDHGNGL
{
	private readonly Dictionary<int, bool> HCNHONKGALG = new Dictionary<int, bool>();

	private readonly List<RectTransform> EBPDNCIKDAL = new List<RectTransform>(3);

	private readonly List<BOIMMELAFPE> AMPHPGAIPGG = new List<BOIMMELAFPE>(3);

	private readonly Dictionary<int, RectTransform> DJFECECIFFB = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, RectTransform> IICGMLIFDPH = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, RectTransform> OKEHLLABFGL = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, BOIMMELAFPE> LALCDKDONDD = new Dictionary<int, BOIMMELAFPE>();

	private readonly Dictionary<int, BOIMMELAFPE> LJPECOLCPPG = new Dictionary<int, BOIMMELAFPE>();

	private readonly Dictionary<int, BOIMMELAFPE> DAMIOGKAMOD = new Dictionary<int, BOIMMELAFPE>();

	private readonly Dictionary<int, CALLGFMODLG> BBKPGMPKBHC = new Dictionary<int, CALLGFMODLG>();

	private readonly Dictionary<int, long> DIFNNOAHOJH = new Dictionary<int, long>();

	private readonly Dictionary<int, long> EJKPEEMMLJP = new Dictionary<int, long>();

	private readonly Dictionary<int, long> FOKJPOECFMF = new Dictionary<int, long>();

	private readonly Dictionary<int, long> EFHHOIJMCLN = new Dictionary<int, long>();

	public bool AJGPEFMLAIP(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		return IBHKPNPBBGN(DJFECECIFFB, HOCCILHDMBC, PKONBMECNDM) >= 0;
	}

	public bool JCKCCAPBFHE(IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, out long JNKBNOEMECF)
	{
		JNKBNOEMECF = 0L;
		Dictionary<int, long> dictionary = MMGAFKOBCGH(CHKEMPKIOCP);
		if (MFKPKHGPOCK < 0 || dictionary == null || !dictionary.TryGetValue(MFKPKHGPOCK, out JNKBNOEMECF))
		{
			return false;
		}
		dictionary.Remove(MFKPKHGPOCK);
		return true;
	}

	[CompilerGenerated]
	private bool NOHMDGEFKGF(int JFDBEBMJNEE)
	{
		if (HCNHONKGALG.TryGetValue(JFDBEBMJNEE, out var value))
		{
			return !value;
		}
		return false;
	}

	public void BGNONMLCNDK(Action<int, BOIMMELAFPE> EKKHGACDHMG)
	{
		foreach (KeyValuePair<int, BOIMMELAFPE> item in LALCDKDONDD)
		{
			EKKHGACDHMG?.Invoke(item.Key, item.Value);
		}
	}

	private static bool IGINMIAALNL(RectTransform PELLKEJMBKO, Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (PELLKEJMBKO != null && PELLKEJMBKO.gameObject.activeInHierarchy)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(PELLKEJMBKO, HOCCILHDMBC, PKONBMECNDM);
		}
		return false;
	}

	private bool EDHNDKKDMFN(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, bool ODDFNPNOMHE, out int MFKPKHGPOCK)
	{
		Func<int, bool> lDGMPMNJILM = null;
		if (ODDFNPNOMHE)
		{
			lDGMPMNJILM = (int JFDBEBMJNEE) => HCNHONKGALG.TryGetValue(JFDBEBMJNEE, out var value) && !value;
		}
		MFKPKHGPOCK = IBHKPNPBBGN(DJFECECIFFB, HOCCILHDMBC, PKONBMECNDM, lDGMPMNJILM, !ODDFNPNOMHE);
		return MFKPKHGPOCK >= 0;
	}

	public bool LINHKDCPMAD(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		int num = FIFDOJOFIAH(HOCCILHDMBC, PKONBMECNDM);
		IEELGIJIDAL = ((num >= 0) ? KOAIJEPFEDG(num, MEIPFEEBMBE.GunWeapon) : EKOFJMJNECE.GBAGCEGMLIF);
		return num >= 0;
	}

	[CompilerGenerated]
	private bool MJJJBNEHFPL(int JFDBEBMJNEE)
	{
		bool value;
		return HCNHONKGALG.TryGetValue(JFDBEBMJNEE, out value) & value;
	}

	public bool PPEJKHKCMMF(int MFKPKHGPOCK, out CALLGFMODLG IIAFALNHEHI)
	{
		return BBKPGMPKBHC.TryGetValue(MFKPKHGPOCK, out IIAFALNHEHI);
	}

	public bool HCLPKMFNBHH(int EPLDLKBAFJE, int JBHGNDPNHFP, int NPPFAHLPKNB, int LFBAJHBPKCG)
	{
		if (BBKPGMPKBHC.Count == EPLDLKBAFJE && OKEHLLABFGL.Count == JBHGNDPNHFP && IICGMLIFDPH.Count == NPPFAHLPKNB)
		{
			return DJFECECIFFB.Count == LFBAJHBPKCG;
		}
		return false;
	}

	public void DJPBAINEFPH()
	{
		HCNHONKGALG.Clear();
		DJFECECIFFB.Clear();
		LALCDKDONDD.Clear();
		DIFNNOAHOJH.Clear();
	}

	public bool MOIGNEOHJBE(int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		return DAMIOGKAMOD.TryGetValue(MFKPKHGPOCK, out IIAFALNHEHI);
	}

	public bool ECLPPOHDPEJ(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out MEIPFEEBMBE ABPIIJDOEPO, out HIHIFAFGBPG OEDJAIAEONJ)
	{
		foreach (KeyValuePair<int, CALLGFMODLG> item in BBKPGMPKBHC)
		{
			if (item.Value.FGHMBEHDNNC(HOCCILHDMBC, PKONBMECNDM, out ABPIIJDOEPO, out OEDJAIAEONJ))
			{
				MFKPKHGPOCK = item.Key;
				return true;
			}
		}
		MFKPKHGPOCK = -1;
		ABPIIJDOEPO = MEIPFEEBMBE.None;
		OEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
		return false;
	}

	private static void EIKOJHGMIAC(Dictionary<int, RectTransform> MABDGFOJIOP, int MFKPKHGPOCK, RectTransform LDOGLMFLAAN)
	{
		if (LDOGLMFLAAN != null && !MABDGFOJIOP.ContainsKey(MFKPKHGPOCK))
		{
			MABDGFOJIOP.set_Item(MFKPKHGPOCK, LDOGLMFLAAN);
		}
	}

	public bool MGHPKFMKKHJ(int MFKPKHGPOCK, out RectTransform LDOGLMFLAAN)
	{
		LDOGLMFLAAN = (BBKPGMPKBHC.TryGetValue(MFKPKHGPOCK, out var value) ? value.EDICDGJFIHB() : null);
		return LDOGLMFLAAN != null;
	}

	public bool JBKKLNNALGK(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		int num = -1;
		float num2 = float.MaxValue;
		foreach (KeyValuePair<int, CALLGFMODLG> item in BBKPGMPKBHC)
		{
			if (AMGBDNIIJMM(item.Value.PPHCOLJPIJP(), HOCCILHDMBC, PKONBMECNDM, out var MJNJJOGNIBF) && !(MJNJJOGNIBF >= num2))
			{
				num = item.Key;
				num2 = MJNJJOGNIBF;
			}
		}
		MFKPKHGPOCK = num;
		return MFKPKHGPOCK >= 0;
	}

	public bool CFCMJPCPBHB(int MFKPKHGPOCK, out RectTransform LDOGLMFLAAN)
	{
		LDOGLMFLAAN = ((MFKPKHGPOCK >= 0 && MFKPKHGPOCK < EBPDNCIKDAL.Count) ? EBPDNCIKDAL.get_Item(MFKPKHGPOCK) : null);
		return LDOGLMFLAAN != null;
	}

	public bool BMKBHDANLFI(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int BGDOLMNJGOA, out LCBANOFJPJE KMGKMBGJOCK)
	{
		foreach (KeyValuePair<int, CALLGFMODLG> item in BBKPGMPKBHC)
		{
			if (item.Value != null && item.Value.BMKBHDANLFI(HOCCILHDMBC, PKONBMECNDM, out KMGKMBGJOCK))
			{
				BGDOLMNJGOA = item.Key;
				return true;
			}
		}
		BGDOLMNJGOA = -1;
		KMGKMBGJOCK = LCBANOFJPJE.None;
		return false;
	}

	[CompilerGenerated]
	private bool HNHEBGLMODO(int JFDBEBMJNEE)
	{
		return LJPECOLCPPG.ContainsKey(JFDBEBMJNEE);
	}

	public void IJMJEPBFBKE(int MFKPKHGPOCK, CALLGFMODLG CHGGFNEIDLG)
	{
		if (MFKPKHGPOCK >= 0 && CHGGFNEIDLG != null)
		{
			BBKPGMPKBHC.set_Item(MFKPKHGPOCK, CHGGFNEIDLG);
		}
	}

	public bool NFBKFMBCIDK(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		int num = IBHKPNPBBGN(DJFECECIFFB, HOCCILHDMBC, PKONBMECNDM, (int JFDBEBMJNEE) => HCNHONKGALG.TryGetValue(JFDBEBMJNEE, out var value) & value);
		if (num >= 0 && LALCDKDONDD.TryGetValue(num, out IIAFALNHEHI))
		{
			MFKPKHGPOCK = num;
			return true;
		}
		MFKPKHGPOCK = -1;
		IIAFALNHEHI = null;
		return false;
	}

	public RectTransform HKOLEDHACAG(int MFKPKHGPOCK)
	{
		if (!BBKPGMPKBHC.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return null;
		}
		Transform transform = value.EDICDGJFIHB().Find("Trans_SelTip");
		if (!(transform != null))
		{
			return null;
		}
		return transform as RectTransform;
	}

	private bool PKMLPFGEDLC(Dictionary<int, long> CBNNMEFCNLN, long JNKBNOEMECF, out int MFKPKHGPOCK)
	{
		foreach (KeyValuePair<int, long> item in CBNNMEFCNLN)
		{
			if (item.Value == JNKBNOEMECF)
			{
				MFKPKHGPOCK = item.Key;
				return true;
			}
		}
		MFKPKHGPOCK = -1;
		return false;
	}

	public int BKNHLMNJNBH()
	{
		return EBPDNCIKDAL.Count;
	}

	public RectTransform HKOLEDHACAG(EKOFJMJNECE IEELGIJIDAL)
	{
		return HKOLEDHACAG(IEELGIJIDAL.DMPHBCMIKDG);
	}

	internal bool FDOOFANPGCM(int EPLDLKBAFJE, int JBHGNDPNHFP, int NPPFAHLPKNB, int LFBAJHBPKCG, bool IJMCCPMKCCP = false)
	{
		if (!HCLPKMFNBHH(EPLDLKBAFJE, JBHGNDPNHFP, NPPFAHLPKNB, IJMCCPMKCCP ? DJFECECIFFB.Count : LFBAJHBPKCG))
		{
			return false;
		}
		for (int i = 0; i < EPLDLKBAFJE; i++)
		{
			if (!BBKPGMPKBHC.TryGetValue(i, out var value) || value == null || value.EDICDGJFIHB() == null)
			{
				return false;
			}
		}
		if (HPAEDALDEOE(OKEHLLABFGL, DAMIOGKAMOD, JBHGNDPNHFP) && HPAEDALDEOE(IICGMLIFDPH, LJPECOLCPPG, NPPFAHLPKNB))
		{
			if (!IJMCCPMKCCP)
			{
				return HPAEDALDEOE(DJFECECIFFB, LALCDKDONDD, LFBAJHBPKCG);
			}
			return true;
		}
		return false;
	}

	public void KAKCDKFGJHE(int MFKPKHGPOCK, RectTransform LDOGLMFLAAN, bool NPECBLOCCCB, BOIMMELAFPE IIAFALNHEHI)
	{
		if (MFKPKHGPOCK >= 0)
		{
			HCNHONKGALG.set_Item(MFKPKHGPOCK, NPECBLOCCCB);
			EIKOJHGMIAC(DJFECECIFFB, MFKPKHGPOCK, LDOGLMFLAAN);
			if (IIAFALNHEHI != null)
			{
				LALCDKDONDD.set_Item(MFKPKHGPOCK, IIAFALNHEHI);
			}
		}
	}

	private static bool HPAEDALDEOE(Dictionary<int, RectTransform> GLGDOOACBEK, Dictionary<int, BOIMMELAFPE> LLMGPFJMIIA, int CCFNJIAIHMB)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (!GLGDOOACBEK.TryGetValue(i, out var value) || value == null || !LLMGPFJMIIA.TryGetValue(i, out var value2) || value2 == null || value2.IIOABMACGMK != value)
			{
				return false;
			}
		}
		return true;
	}

	public bool LPOPAKNDFOI(int MFKPKHGPOCK, out RectTransform LDOGLMFLAAN)
	{
		if (IICGMLIFDPH.TryGetValue(MFKPKHGPOCK, out LDOGLMFLAAN))
		{
			return LDOGLMFLAAN != null;
		}
		return false;
	}

	public bool DBKMJNDHONM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		return EDHNDKKDMFN(HOCCILHDMBC, PKONBMECNDM, ODDFNPNOMHE: true, out MFKPKHGPOCK);
	}

	public bool IIDCPPPKBMP(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		int num = IBHKPNPBBGN(OKEHLLABFGL, HOCCILHDMBC, PKONBMECNDM, null, IDJHKPIKAEJ: true);
		IEELGIJIDAL = ((num >= 0) ? new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.Equipment,
			DMPHBCMIKDG = num
		} : EKOFJMJNECE.GBAGCEGMLIF);
		return num >= 0;
	}

	private EKOFJMJNECE KOAIJEPFEDG(int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO)
	{
		return new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.Weapon,
			DMPHBCMIKDG = MFKPKHGPOCK,
			BCMMAKBMAKL = ABPIIJDOEPO
		};
	}

	public void NNDCPLAINIF(int JFDBEBMJNEE)
	{
		HCNHONKGALG.Remove(JFDBEBMJNEE);
		DJFECECIFFB.Remove(JFDBEBMJNEE);
		LALCDKDONDD.Remove(JFDBEBMJNEE);
		DIFNNOAHOJH.Remove(JFDBEBMJNEE);
	}

	public void MFIJKPABAKO(int MFKPKHGPOCK, RectTransform LDOGLMFLAAN, BOIMMELAFPE IIAFALNHEHI = null)
	{
		if (MFKPKHGPOCK >= 0)
		{
			EIKOJHGMIAC(IICGMLIFDPH, MFKPKHGPOCK, LDOGLMFLAAN);
			if (IIAFALNHEHI != null)
			{
				LJPECOLCPPG.set_Item(MFKPKHGPOCK, IIAFALNHEHI);
			}
		}
	}

	public bool MFCFFKDFFIG(int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		return LALCDKDONDD.TryGetValue(MFKPKHGPOCK, out IIAFALNHEHI);
	}

	private void OKBOOHDCMCF(long JNKBNOEMECF)
	{
		if (JNKBNOEMECF > 0)
		{
			CIIMONJGLPF(EFHHOIJMCLN, JNKBNOEMECF);
			CIIMONJGLPF(FOKJPOECFMF, JNKBNOEMECF);
			CIIMONJGLPF(EJKPEEMMLJP, JNKBNOEMECF);
			CIIMONJGLPF(DIFNNOAHOJH, JNKBNOEMECF);
		}
	}

	public bool ANGFKLMLJFN(int MFKPKHGPOCK, out RectTransform LDOGLMFLAAN)
	{
		if (OKEHLLABFGL.TryGetValue(MFKPKHGPOCK, out LDOGLMFLAAN))
		{
			return LDOGLMFLAAN != null;
		}
		return false;
	}

	public BOIMMELAFPE DALEJJJNPMG(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK < 0 || !DAMIOGKAMOD.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return null;
		}
		return value;
	}

	public bool MDPFJFKBLFM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		int num = IBHKPNPBBGN(OKEHLLABFGL, HOCCILHDMBC, PKONBMECNDM, (int JFDBEBMJNEE) => DAMIOGKAMOD.ContainsKey(JFDBEBMJNEE));
		if (num >= 0 && DAMIOGKAMOD.TryGetValue(num, out IIAFALNHEHI))
		{
			MFKPKHGPOCK = num;
			return true;
		}
		MFKPKHGPOCK = -1;
		IIAFALNHEHI = null;
		return false;
	}

	public void JGBOKIKKINM(Action<int, CALLGFMODLG> EKKHGACDHMG)
	{
		foreach (KeyValuePair<int, CALLGFMODLG> item in BBKPGMPKBHC)
		{
			EKKHGACDHMG?.Invoke(item.Key, item.Value);
		}
	}

	public void ICMCBIFLDLA(int MFKPKHGPOCK, RectTransform LDOGLMFLAAN, BOIMMELAFPE IIAFALNHEHI = null)
	{
		if (MFKPKHGPOCK >= 0)
		{
			EIKOJHGMIAC(OKEHLLABFGL, MFKPKHGPOCK, LDOGLMFLAAN);
			if (IIAFALNHEHI != null)
			{
				DAMIOGKAMOD.set_Item(MFKPKHGPOCK, IIAFALNHEHI);
			}
		}
	}

	public bool OLJGMMKAAOM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		int num = IBHKPNPBBGN(IICGMLIFDPH, HOCCILHDMBC, PKONBMECNDM, null, IDJHKPIKAEJ: true);
		IEELGIJIDAL = ((num >= 0) ? new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.SafeBox,
			DMPHBCMIKDG = num
		} : EKOFJMJNECE.GBAGCEGMLIF);
		return num >= 0;
	}

	public bool DDODOEDNJNH(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int JHEDMNCMIJJ)
	{
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < EBPDNCIKDAL.Count; i++)
		{
			if (AMGBDNIIJMM(EBPDNCIKDAL.get_Item(i), HOCCILHDMBC, PKONBMECNDM, out var MJNJJOGNIBF) && !(MJNJJOGNIBF >= num2))
			{
				num = i;
				num2 = MJNJJOGNIBF;
			}
		}
		JHEDMNCMIJJ = num;
		return JHEDMNCMIJJ >= 0;
	}

	public BOIMMELAFPE OJGHCLAHIFE(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK < 0 || !LALCDKDONDD.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return null;
		}
		return value;
	}

	private int FIFDOJOFIAH(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		int result = -1;
		float num = float.MaxValue;
		foreach (KeyValuePair<int, CALLGFMODLG> item in BBKPGMPKBHC)
		{
			if (AMGBDNIIJMM(item.Value.EDICDGJFIHB(), HOCCILHDMBC, PKONBMECNDM, out var MJNJJOGNIBF) && !(MJNJJOGNIBF >= num))
			{
				result = item.Key;
				num = MJNJJOGNIBF;
			}
		}
		return result;
	}

	public void FIOBNLFBPJE(Action<int, BOIMMELAFPE> EKKHGACDHMG)
	{
		foreach (KeyValuePair<int, BOIMMELAFPE> item in DAMIOGKAMOD)
		{
			EKKHGACDHMG?.Invoke(item.Key, item.Value);
		}
	}

	public bool LNJNDMDFPCM(int MFKPKHGPOCK, out RectTransform LDOGLMFLAAN)
	{
		if (DJFECECIFFB.TryGetValue(MFKPKHGPOCK, out LDOGLMFLAAN))
		{
			return LDOGLMFLAAN != null;
		}
		return false;
	}

	public bool EDHNDKKDMFN(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		return EDHNDKKDMFN(HOCCILHDMBC, PKONBMECNDM, ODDFNPNOMHE: false, out MFKPKHGPOCK);
	}

	public void MIEPLLCLKCL(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (MFKPKHGPOCK < 0)
		{
			return;
		}
		switch (NAALIKDNMLM)
		{
		case AEMMAGNNCEO.MainBag:
		{
			if (LALCDKDONDD.TryGetValue(MFKPKHGPOCK, out var value2))
			{
				value2?.MFCJPDELFJN();
			}
			break;
		}
		case AEMMAGNNCEO.SafeBox:
		{
			if (LJPECOLCPPG.TryGetValue(MFKPKHGPOCK, out var value4))
			{
				value4?.MFCJPDELFJN();
			}
			break;
		}
		case AEMMAGNNCEO.Equipment:
		{
			if (DAMIOGKAMOD.TryGetValue(MFKPKHGPOCK, out var value3))
			{
				value3?.MFCJPDELFJN();
			}
			break;
		}
		case AEMMAGNNCEO.QuickBar:
			if (MFKPKHGPOCK < AMPHPGAIPGG.Count)
			{
				AMPHPGAIPGG.get_Item(MFKPKHGPOCK)?.MFCJPDELFJN();
			}
			break;
		case AEMMAGNNCEO.Weapon:
		{
			if (BBKPGMPKBHC.TryGetValue(MFKPKHGPOCK, out var value))
			{
				value?.MIEPLLCLKCL(ABPIIJDOEPO);
			}
			break;
		}
		}
	}

	public void LHKBJEFNPKG(IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, long JNKBNOEMECF)
	{
		Dictionary<int, long> dictionary = MMGAFKOBCGH(CHKEMPKIOCP);
		if (MFKPKHGPOCK >= 0 && dictionary != null)
		{
			if (JNKBNOEMECF > 0)
			{
				OKBOOHDCMCF(JNKBNOEMECF);
				dictionary.set_Item(MFKPKHGPOCK, JNKBNOEMECF);
			}
			else
			{
				dictionary.Remove(MFKPKHGPOCK);
			}
		}
	}

	private static int IBHKPNPBBGN(Dictionary<int, RectTransform> MABDGFOJIOP, Vector2 HOCCILHDMBC, Camera PKONBMECNDM, Func<int, bool> LDGMPMNJILM = null, bool IDJHKPIKAEJ = false)
	{
		int num = -1;
		float num2 = float.MaxValue;
		foreach (KeyValuePair<int, RectTransform> item in MABDGFOJIOP)
		{
			if ((LDGMPMNJILM == null || LDGMPMNJILM(item.Key)) && AMGBDNIIJMM(item.Value, HOCCILHDMBC, PKONBMECNDM, out var MJNJJOGNIBF, IDJHKPIKAEJ) && !(MJNJJOGNIBF > num2) && (MJNJJOGNIBF != num2 || item.Key < num))
			{
				num = item.Key;
				num2 = MJNJJOGNIBF;
			}
		}
		return num;
	}

	public void PBONPOFBGNA(RectTransform LDOGLMFLAAN, BOIMMELAFPE IIAFALNHEHI = null)
	{
		EBPDNCIKDAL.Add(LDOGLMFLAAN);
		AMPHPGAIPGG.Add(IIAFALNHEHI);
	}

	public void GDHEMANNCMC()
	{
		EBPDNCIKDAL.Clear();
		AMPHPGAIPGG.Clear();
	}

	public bool HDEENPNIAEN(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		int num = IBHKPNPBBGN(IICGMLIFDPH, HOCCILHDMBC, PKONBMECNDM, (int JFDBEBMJNEE) => LJPECOLCPPG.ContainsKey(JFDBEBMJNEE));
		if (num >= 0 && LJPECOLCPPG.TryGetValue(num, out IIAFALNHEHI))
		{
			MFKPKHGPOCK = num;
			return true;
		}
		MFKPKHGPOCK = -1;
		IIAFALNHEHI = null;
		return false;
	}

	public void HLOOGFCAHPA(Action<int, BOIMMELAFPE> EKKHGACDHMG)
	{
		foreach (KeyValuePair<int, BOIMMELAFPE> item in LJPECOLCPPG)
		{
			EKKHGACDHMG?.Invoke(item.Key, item.Value);
		}
	}

	private static void CIIMONJGLPF(Dictionary<int, long> CBNNMEFCNLN, long JNKBNOEMECF)
	{
		if (CBNNMEFCNLN == null || CBNNMEFCNLN.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, long> item in CBNNMEFCNLN)
		{
			if (item.Value == JNKBNOEMECF)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			CBNNMEFCNLN.Remove(list.get_Item(i));
		}
	}

	public void NIJCKENBIHJ()
	{
		HCNHONKGALG.Clear();
		EBPDNCIKDAL.Clear();
		AMPHPGAIPGG.Clear();
		DJFECECIFFB.Clear();
		IICGMLIFDPH.Clear();
		OKEHLLABFGL.Clear();
		LALCDKDONDD.Clear();
		LJPECOLCPPG.Clear();
		DAMIOGKAMOD.Clear();
		BBKPGMPKBHC.Clear();
		DIFNNOAHOJH.Clear();
		EJKPEEMMLJP.Clear();
		FOKJPOECFMF.Clear();
		EFHHOIJMCLN.Clear();
	}

	public bool LGLOCKPAFKL(int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		return LJPECOLCPPG.TryGetValue(MFKPKHGPOCK, out IIAFALNHEHI);
	}

	[CompilerGenerated]
	private bool JPOPNMJJHND(int JFDBEBMJNEE)
	{
		return DAMIOGKAMOD.ContainsKey(JFDBEBMJNEE);
	}

	private static bool AMGBDNIIJMM(RectTransform PELLKEJMBKO, Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out float MJNJJOGNIBF, bool IDJHKPIKAEJ = false)
	{
		MJNJJOGNIBF = float.MaxValue;
		if (!(IDJHKPIKAEJ ? KFEJPIEIAED.IGINMIAALNL(PELLKEJMBKO, HOCCILHDMBC, PKONBMECNDM) : IGINMIAALNL(PELLKEJMBKO, HOCCILHDMBC, PKONBMECNDM)))
		{
			return false;
		}
		Vector3 lossyScale = PELLKEJMBKO.lossyScale;
		MJNJJOGNIBF = Mathf.Abs(PELLKEJMBKO.rect.width * lossyScale.x * PELLKEJMBKO.rect.height * lossyScale.y);
		return true;
	}

	public BOIMMELAFPE NJEFPJIDCBJ(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK < 0 || !LJPECOLCPPG.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return null;
		}
		return value;
	}

	public RectTransform BEKIMFBOCOE(long JNKBNOEMECF)
	{
		if (PKMLPFGEDLC(EFHHOIJMCLN, JNKBNOEMECF, out var MFKPKHGPOCK) && BBKPGMPKBHC.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return value.MLEPMENBPLP() ?? value.EDICDGJFIHB();
		}
		if (PKMLPFGEDLC(FOKJPOECFMF, JNKBNOEMECF, out var MFKPKHGPOCK2) && DAMIOGKAMOD.TryGetValue(MFKPKHGPOCK2, out var value2))
		{
			return value2.BEKIMFBOCOE();
		}
		if (PKMLPFGEDLC(EJKPEEMMLJP, JNKBNOEMECF, out var MFKPKHGPOCK3) && LJPECOLCPPG.TryGetValue(MFKPKHGPOCK3, out var value3))
		{
			return value3.BEKIMFBOCOE();
		}
		if (PKMLPFGEDLC(DIFNNOAHOJH, JNKBNOEMECF, out var MFKPKHGPOCK4) && LALCDKDONDD.TryGetValue(MFKPKHGPOCK4, out var value4))
		{
			return value4.BEKIMFBOCOE();
		}
		return null;
	}

	private Dictionary<int, long> MMGAFKOBCGH(IFMPPNOEGIK CHKEMPKIOCP)
	{
		return CHKEMPKIOCP switch
		{
			IFMPPNOEGIK.Weapon => EFHHOIJMCLN, 
			IFMPPNOEGIK.Equipment => FOKJPOECFMF, 
			IFMPPNOEGIK.SafeBox => EJKPEEMMLJP, 
			IFMPPNOEGIK.Backpack => DIFNNOAHOJH, 
			_ => null, 
		};
	}

	public BOIMMELAFPE NFMAEKGOEBD(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= AMPHPGAIPGG.Count)
		{
			return null;
		}
		return AMPHPGAIPGG.get_Item(MFKPKHGPOCK);
	}
}
