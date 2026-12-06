using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

internal sealed class MIFFDNKNBHJ
{
	[CompilerGenerated]
	private sealed class KOBKGCJOCDF
	{
		public MIFFDNKNBHJ _003C_003E4__this;

		public uint id;

		internal void PDLIDPNGPMJ()
		{
			_003C_003E4__this.OLENABLPBED?.Invoke(id);
		}

		public KOBKGCJOCDF()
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
	}

	private const float EFLAGCPACPL = 0.5f;

	private readonly ScrollListChild GCKPICKEBLK;

	private readonly Func<Vector3, Vector2> JKLKFELDALK;

	private readonly Action<uint> OLENABLPBED;

	private readonly Func<string, Sprite> BAHLFNCKHGF;

	private readonly Action<string, Sprite> GHFJELHDKJK;

	private readonly bool MMGANFAAKEF;

	private readonly Dictionary<uint, RectTransform> DGMEEJKEBEH = new Dictionary<uint, RectTransform>();

	private readonly Dictionary<uint, COBJJKBFEEO> PJHJBDMNBGO = new Dictionary<uint, COBJJKBFEEO>();

	private readonly Dictionary<uint, Transform> DPLMDHNJPLL = new Dictionary<uint, Transform>();

	private readonly Dictionary<string, Sprite> MDLALGLKFNG = new Dictionary<string, Sprite>();

	private readonly Dictionary<uint, float> NPGIPLNAKNB = new Dictionary<uint, float>();

	private readonly Dictionary<uint, EKBHOIHCBHH> HNBBMKOIBHJ = new Dictionary<uint, EKBHOIHCBHH>();

	private readonly HashSet<uint> EPJPJPIGMEF = new HashSet<uint>();

	private readonly HashSet<uint> DKCHMBBKIPG = new HashSet<uint>();

	private readonly HashSet<uint> KFMNIGAMOAI = new HashSet<uint>();

	private readonly Vector3[] JBIIFIKLPCL = new Vector3[4];

	private readonly Vector3[] GGGDFLBCJJB = new Vector3[4];

	private readonly List<uint> NLJBCEAMKJE = new List<uint>();

	private readonly List<uint> OJBKPLJCLOF = new List<uint>();

	private float OGFPLCMENDL = 1f;

	private bool BNNMMBDKFHH = true;

	private bool MMHFMNJKHBJ = true;

	private uint AJHOPPHGPGA;

	private static Transform DDAJHENCNKA(Transform IIHMKDNGOAA, string BKMKLPILHGN)
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		if (IIHMKDNGOAA.name == BKMKLPILHGN)
		{
			return IIHMKDNGOAA;
		}
		for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
		{
			Transform transform = DDAJHENCNKA(IIHMKDNGOAA.GetChild(i), BKMKLPILHGN);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void CBLFKNHDDHA(uint IHCHOJFOAAJ, bool NGADOECMJMP)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.CDHIFNGOEIO(NGADOECMJMP);
		}
	}

	private void MDPMMJHLAAJ(uint IHCHOJFOAAJ, string BOKCMAMPIMN)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.OOGHFKDJPJG(BOKCMAMPIMN);
		}
	}

	public bool COKMFALLHIF(uint IHCHOJFOAAJ, Vector3[] OAFJKNEONNM)
	{
		if (OAFJKNEONNM == null || OAFJKNEONNM.Length < 4 || !EPJPJPIGMEF.Contains(IHCHOJFOAAJ) || !PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value) || value?.OOBLACPBMGB == null || !value.OOBLACPBMGB.gameObject.activeInHierarchy)
		{
			return false;
		}
		value.OOBLACPBMGB.GetWorldCorners(OAFJKNEONNM);
		if ((OAFJKNEONNM[1] - OAFJKNEONNM[0]).sqrMagnitude > Mathf.Epsilon)
		{
			return (OAFJKNEONNM[2] - OAFJKNEONNM[1]).sqrMagnitude > Mathf.Epsilon;
		}
		return false;
	}

	private void FALNGBLMCLE(uint IHCHOJFOAAJ, string CDDHFHBBCMD)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.MBBHEJFBFKN(CDDHFHBBCMD);
		}
	}

	public void GPILKJPKOON(uint IHCHOJFOAAJ)
	{
		uint aJHOPPHGPGA = AJHOPPHGPGA;
		AJHOPPHGPGA = (EPJPJPIGMEF.Contains(IHCHOJFOAAJ) ? IHCHOJFOAAJ : 0u);
		JCPNCCAHCPM(aJHOPPHGPGA, HNBBMKOIBHJ.TryGetValue(aJHOPPHGPGA, out var value) && (value.HJBIAIOJGHG || aJHOPPHGPGA == AJHOPPHGPGA));
		if (AJHOPPHGPGA != 0)
		{
			JCPNCCAHCPM(AJHOPPHGPGA, KGLHBNLBMMA: true);
		}
	}

	private bool IIDKAAFJOAA(uint IHCHOJFOAAJ)
	{
		if (NPGIPLNAKNB.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return Time.unscaledTime < value;
		}
		return false;
	}

	public static JNKJFKJGFFF OFGEKJGANKO(string DOILLLAIIOB)
	{
		if (string.IsNullOrEmpty(DOILLLAIIOB))
		{
			return null;
		}
		List<JNKJFKJGFFF> list = LKPKEOCIFAI.MMDBNNJJKHC?.GetList();
		if (list == null)
		{
			return null;
		}
		for (int i = 0; i < list.Count; i++)
		{
			JNKJFKJGFFF jNKJFKJGFFF = list.get_Item(i);
			if (jNKJFKJGFFF != null && MKICDMFHEEM(jNKJFKJGFFF.BKDNOAABAGI, DOILLLAIIOB))
			{
				return jNKJFKJGFFF;
			}
		}
		return null;
	}

	private static bool IDHJKPDBIHC(Vector3[] MEFDGMOEAPC, Vector3[] KEPKACHPHOC)
	{
		for (int i = 0; i < 4; i++)
		{
			Vector3 vector = MEFDGMOEAPC[(i + 1) % 4] - MEFDGMOEAPC[i];
			Vector2 aINAKKLMPEA = new Vector2(0f - vector.y, vector.x);
			if (!(aINAKKLMPEA.sqrMagnitude <= Mathf.Epsilon))
			{
				KMHBPEJKOKA(MEFDGMOEAPC, aINAKKLMPEA, out var AHODKMPDNEP, out var HIDMHKCBMGC);
				KMHBPEJKOKA(KEPKACHPHOC, aINAKKLMPEA, out var AHODKMPDNEP2, out var HIDMHKCBMGC2);
				if (HIDMHKCBMGC < AHODKMPDNEP2 || HIDMHKCBMGC2 < AHODKMPDNEP)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void KMHBPEJKOKA(Vector3[] OAFJKNEONNM, Vector2 AINAKKLMPEA, out float AHODKMPDNEP, out float HIDMHKCBMGC)
	{
		AHODKMPDNEP = (HIDMHKCBMGC = Vector2.Dot(new Vector2(OAFJKNEONNM[0].x, OAFJKNEONNM[0].y), AINAKKLMPEA));
		for (int i = 1; i < 4; i++)
		{
			float b = Vector2.Dot(new Vector2(OAFJKNEONNM[i].x, OAFJKNEONNM[i].y), AINAKKLMPEA);
			AHODKMPDNEP = Mathf.Min(AHODKMPDNEP, b);
			HIDMHKCBMGC = Mathf.Max(HIDMHKCBMGC, b);
		}
	}

	private void MNECHAAHLDI(uint IHCHOJFOAAJ, string PNGCMDKCJHK, string AHKIOBJNOJJ)
	{
		if (!PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value) || value?.GBHFPPDNAOC == null)
		{
			return;
		}
		Image image = value.GBHFPPDNAOC;
		if (string.IsNullOrEmpty(PNGCMDKCJHK) && string.IsNullOrEmpty(AHKIOBJNOJJ))
		{
			image.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		Sprite sprite = HLBHOANMMLK(PNGCMDKCJHK);
		if (sprite == null)
		{
			sprite = HLBHOANMMLK(AHKIOBJNOJJ);
		}
		if (sprite != null)
		{
			if (image.sprite != sprite)
			{
				image.sprite = sprite;
			}
			image.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else
		{
			image.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void DGADEEHHONA(uint IHCHOJFOAAJ)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.GMFAHCGMBKB(BNNMMBDKFHH, MMHFMNJKHBJ);
		}
	}

	public MIFFDNKNBHJ(ScrollListChild OKPCKJFLLPD, Func<Vector3, Vector2> GGJHKFGJJLN, Action<uint> LEPCAIBHCCP = null, Func<string, Sprite> ENDINEHKJJH = null, Action<string, Sprite> HJEIHFDMAPA = null, bool MKOMKNKKNMG = true)
	{
		GCKPICKEBLK = OKPCKJFLLPD;
		MMGANFAAKEF = MKOMKNKKNMG;
		JKLKFELDALK = GGJHKFGJJLN;
		OLENABLPBED = LEPCAIBHCCP;
		BAHLFNCKHGF = ENDINEHKJJH ?? new Func<string, Sprite>(PBBDCHLHEGL.EOOJPPCBNLE<Sprite>);
		GHFJELHDKJK = HJEIHFDMAPA ?? ((Action<string, Sprite>)((string path, Sprite sprite) =>
		{
			PBBDCHLHEGL.DEAGFOOGAHP(path);
		}));
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	private void JCPNCCAHCPM(uint IHCHOJFOAAJ, bool KGLHBNLBMMA)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.DPGGHKEPILI(KGLHBNLBMMA);
		}
	}

	public void FEENCLBGFPF(float GNMBMKEBIKP)
	{
		OGFPLCMENDL = (Mathf.Approximately(GNMBMKEBIKP, 0f) ? 1f : GNMBMKEBIKP);
		foreach (KeyValuePair<uint, RectTransform> item in DGMEEJKEBEH)
		{
			FAFONPFEPKP(item.Value);
			DGADEEHHONA(item.Key);
		}
	}

	private static void JFKGNFNJMAN(RectTransform HJANMMINPGN, string NEBNJKLKFFF)
	{
	}

	private Sprite HLBHOANMMLK(string PNGCMDKCJHK)
	{
		if (string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			return null;
		}
		if (!MDLALGLKFNG.TryGetValue(PNGCMDKCJHK, out var value))
		{
			value = BAHLFNCKHGF(PNGCMDKCJHK);
			MDLALGLKFNG.set_Item(PNGCMDKCJHK, value);
		}
		return value;
	}

	public bool PAFCHAOIFIB(uint NLKJOFLIOOD, List<EKBHOIHCBHH> JNPKKNPHAOK)
	{
		JNPKKNPHAOK?.Clear();
		if (JNPKKNPHAOK == null || !HNBBMKOIBHJ.TryGetValue(NLKJOFLIOOD, out var value) || value.MHDMOKEMAGI)
		{
			return false;
		}
		if (!COKMFALLHIF(NLKJOFLIOOD, JBIIFIKLPCL))
		{
			JNPKKNPHAOK.Add(value);
			return true;
		}
		foreach (KeyValuePair<uint, EKBHOIHCBHH> item in HNBBMKOIBHJ)
		{
			EKBHOIHCBHH value2 = item.Value;
			if (!value2.MHDMOKEMAGI && COKMFALLHIF(item.Key, GGGDFLBCJJB) && ENBPNMIOEOM(JBIIFIKLPCL, GGGDFLBCJJB))
			{
				JNPKKNPHAOK.Add(value2);
			}
		}
		JNPKKNPHAOK.Sort(EPDPOJNNPDF.OOOLHOHCFCH);
		return JNPKKNPHAOK.Count > 0;
	}

	public void COLDJCAAFOG(List<EKBHOIHCBHH> AEHOBKJIEPP, HashSet<uint> GPMDAMNPOOM = null, BJGJCOHLBAE MKMHPMFLKAK = default(BJGJCOHLBAE))
	{
		if (GCKPICKEBLK == null || JKLKFELDALK == null)
		{
			return;
		}
		DKCHMBBKIPG.Clear();
		foreach (KeyValuePair<uint, EKBHOIHCBHH> item in HNBBMKOIBHJ)
		{
			if (item.Value.AFCKCGOPEPP == GMKOGKNBNCK.Event)
			{
				DKCHMBBKIPG.Add(item.Key);
			}
		}
		KFMNIGAMOAI.Clear();
		EPJPJPIGMEF.Clear();
		HNBBMKOIBHJ.Clear();
		OJBKPLJCLOF.Clear();
		AEHOBKJIEPP?.Sort(EPDPOJNNPDF.HMKKOFBJCHJ);
		int num = AEHOBKJIEPP?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			EKBHOIHCBHH value = AEHOBKJIEPP.get_Item(i);
			if (value.BJHIGAPDGBP == 0 || (string.IsNullOrEmpty(value.MHEOFPKFHEI) && string.IsNullOrEmpty(value.JKPIMGKIPGP)))
			{
				continue;
			}
			if (value.AFCKCGOPEPP == GMKOGKNBNCK.Event)
			{
				KFMNIGAMOAI.Add(value.BJHIGAPDGBP);
			}
			if (GPMDAMNPOOM != null && GPMDAMNPOOM.Contains(value.BJHIGAPDGBP))
			{
				continue;
			}
			RectTransform rectTransform = AOMNEPAIDKE(value.BJHIGAPDGBP);
			if (!(rectTransform == null))
			{
				EPJPJPIGMEF.Add(value.BJHIGAPDGBP);
				HNBBMKOIBHJ.set_Item(value.BJHIGAPDGBP, value);
				NPGIPLNAKNB.Remove(value.BJHIGAPDGBP);
				OJBKPLJCLOF.Add(value.BJHIGAPDGBP);
				rectTransform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				JFKGNFNJMAN(rectTransform, value.IKCBLPCLLLK);
				rectTransform.anchoredPosition = JKLKFELDALK(value.PKGABAEELAA);
				FALNGBLMCLE(value.BJHIGAPDGBP, value.HEAKDELLBPK);
				MDPMMJHLAAJ(value.BJHIGAPDGBP, value.OPNILOIAOMD);
				MNECHAAHLDI(value.BJHIGAPDGBP, value.MHEOFPKFHEI, value.JKPIMGKIPGP);
				CBLFKNHDDHA(value.BJHIGAPDGBP, !value.MHDMOKEMAGI);
				JCPNCCAHCPM(value.BJHIGAPDGBP, value.HJBIAIOJGHG || value.BJHIGAPDGBP == AJHOPPHGPGA);
				Color dEMILDDLMBN = ((value.MIAAHFLBBPC.a > 0f) ? value.MIAAHFLBBPC : DAJPEDJKCPJ.IAEMHDLCLEH);
				bool oFHMHGEEFCI = MMGANFAAKEF && value.AFCKCGOPEPP == GMKOGKNBNCK.Quest;
				bool dMGHGEDIMMA = MKMHPMFLKAK.AFFJPPPMDLD && BJGJCOHLBAE.DPCKPIFHMEG(value.ABDKPCKMDAI, MKMHPMFLKAK);
				if (value.AFCKCGOPEPP == GMKOGKNBNCK.Event)
				{
					PEAEALEALNH(value.BJHIGAPDGBP, KGLHBNLBMMA: false, dEMILDDLMBN, Vector2.zero);
				}
				JJMJANDFLDN(value.BJHIGAPDGBP, oFHMHGEEFCI, dMGHGEDIMMA, dEMILDDLMBN);
			}
		}
		LHCAFPPONGB();
		if (AJHOPPHGPGA != 0 && !EPJPJPIGMEF.Contains(AJHOPPHGPGA))
		{
			DMLHJAMGMAB(AJHOPPHGPGA);
		}
		foreach (uint item2 in DKCHMBBKIPG)
		{
			if (!KFMNIGAMOAI.Contains(item2))
			{
				AKPGFBCHOBE(item2);
			}
		}
		foreach (KeyValuePair<uint, RectTransform> item3 in DGMEEJKEBEH)
		{
			if (!EPJPJPIGMEF.Contains(item3.Key) && item3.Value != null)
			{
				JCPNCCAHCPM(item3.Key, KGLHBNLBMMA: false);
				if (IIDKAAFJOAA(item3.Key))
				{
					item3.Value.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
					continue;
				}
				NPGIPLNAKNB.Remove(item3.Key);
				item3.Value.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
	}

	public bool KCMOCFGEDDO(Transform IEELGIJIDAL, out uint IHCHOJFOAAJ)
	{
		IHCHOJFOAAJ = 0u;
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, RectTransform> item in DGMEEJKEBEH)
		{
			if (item.Value != null && IEELGIJIDAL.IsChildOf(item.Value))
			{
				IHCHOJFOAAJ = item.Key;
				return true;
			}
		}
		return false;
	}

	private static bool MKICDMFHEEM(string CPPPAFMFPGJ, string PGFECEDOOPP)
	{
		if (string.Equals(CPPPAFMFPGJ, PGFECEDOOPP, StringComparison.Ordinal))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(CPPPAFMFPGJ) && !string.IsNullOrEmpty(PGFECEDOOPP) && CPPPAFMFPGJ.Length == PGFECEDOOPP.Length + "_Mark".Length && CPPPAFMFPGJ.EndsWith("_Mark", StringComparison.Ordinal))
		{
			return CPPPAFMFPGJ.StartsWith(PGFECEDOOPP, StringComparison.Ordinal);
		}
		return false;
	}

	public void DMLHJAMGMAB(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0 && AJHOPPHGPGA == IHCHOJFOAAJ)
		{
			GPILKJPKOON(0u);
		}
	}

	public void GCOIBHGFMOC()
	{
		AJHOPPHGPGA = 0u;
		foreach (KeyValuePair<uint, COBJJKBFEEO> item in PJHJBDMNBGO)
		{
			item.Value?.DPGGHKEPILI(KGLHBNLBMMA: false);
			item.Value?.MHEEICBDOEE();
		}
		DGMEEJKEBEH.Clear();
		PJHJBDMNBGO.Clear();
		DPLMDHNJPLL.Clear();
		foreach (KeyValuePair<string, Sprite> item2 in MDLALGLKFNG)
		{
			if (item2.Value != null)
			{
				GHFJELHDKJK(item2.Key, item2.Value);
			}
		}
		MDLALGLKFNG.Clear();
		NPGIPLNAKNB.Clear();
		HNBBMKOIBHJ.Clear();
		EPJPJPIGMEF.Clear();
		DKCHMBBKIPG.Clear();
		KFMNIGAMOAI.Clear();
		NLJBCEAMKJE.Clear();
		OJBKPLJCLOF.Clear();
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	private void PEAEALEALNH(uint IHCHOJFOAAJ, bool KGLHBNLBMMA, Color DEMILDDLMBN, Vector2 MICLJJNHJEA)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.HMBPIJFFIHB(KGLHBNLBMMA, DEMILDDLMBN, MICLJJNHJEA / Mathf.Max(OGFPLCMENDL, 0.0001f));
		}
	}

	private void JJMJANDFLDN(uint IHCHOJFOAAJ, bool OFHMHGEEFCI, bool DMGHGEDIMMA, Color DEMILDDLMBN)
	{
		if (!PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return;
		}
		value?.COMHIAMAPDB(DMGHGEDIMMA);
		value?.JBOLBNLPJDK(OFHMHGEEFCI, DEMILDDLMBN);
		if (OFHMHGEEFCI && DPLMDHNJPLL.TryGetValue(IHCHOJFOAAJ, out var value2) && !(value2 == null))
		{
			for (int i = 0; i < value2.childCount; i++)
			{
				value2.GetChild(i).gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
		}
	}

	public void PDMONJJKONK(uint IHCHOJFOAAJ)
	{
		NPGIPLNAKNB.Remove(IHCHOJFOAAJ);
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value?.PDMONJJKONK();
		}
	}

	private void LHCAFPPONGB()
	{
		bool flag = OJBKPLJCLOF.Count != NLJBCEAMKJE.Count;
		if (!flag)
		{
			for (int i = 0; i < OJBKPLJCLOF.Count; i++)
			{
				if (OJBKPLJCLOF.get_Item(i) != NLJBCEAMKJE.get_Item(i))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		NLJBCEAMKJE.Clear();
		for (int j = 0; j < OJBKPLJCLOF.Count; j++)
		{
			uint num = OJBKPLJCLOF.get_Item(j);
			NLJBCEAMKJE.Add(num);
			if (DGMEEJKEBEH.TryGetValue(num, out var value) && value != null)
			{
				value.SetAsLastSibling();
			}
		}
	}

	public void AKPGFBCHOBE(uint IHCHOJFOAAJ)
	{
		if (PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			NPGIPLNAKNB.set_Item(IHCHOJFOAAJ, Time.unscaledTime + 0.5f);
			DMLHJAMGMAB(IHCHOJFOAAJ);
			value?.DPGGHKEPILI(KGLHBNLBMMA: false);
			value?.CDHIFNGOEIO(NGADOECMJMP: false);
			value?.AKPGFBCHOBE();
		}
	}

	public void GMFAHCGMBKB(bool GKLHMFMBJBG, bool NIIFDJDJMNP)
	{
		BNNMMBDKFHH = GKLHMFMBJBG;
		MMHFMNJKHBJ = NIIFDJDJMNP;
		foreach (KeyValuePair<uint, COBJJKBFEEO> item in PJHJBDMNBGO)
		{
			item.Value?.GMFAHCGMBKB(BNNMMBDKFHH, MMHFMNJKHBJ);
		}
	}

	private static bool ENBPNMIOEOM(Vector3[] FEBGKFLDIED, Vector3[] GPCAJLFHHBI)
	{
		if (!IDHJKPDBIHC(FEBGKFLDIED, GPCAJLFHHBI))
		{
			return !IDHJKPDBIHC(GPCAJLFHHBI, FEBGKFLDIED);
		}
		return false;
	}

	private RectTransform AOMNEPAIDKE(uint IHCHOJFOAAJ)
	{
		KOBKGCJOCDF CS_0024_003C_003E8__locals8 = new KOBKGCJOCDF();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.id = IHCHOJFOAAJ;
		if (DGMEEJKEBEH.TryGetValue(CS_0024_003C_003E8__locals8.id, out var value) && value != null)
		{
			return value;
		}
		Transform transform = GCKPICKEBLK.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		value = (transform as RectTransform) ?? transform.GetComponent<RectTransform>();
		value.localEulerAngles = new Vector3(0f, 0f, -45f);
		FAFONPFEPKP(value);
		COBJJKBFEEO cOBJJKBFEEO = new COBJJKBFEEO(transform);
		cOBJJKBFEEO.BIAOPJMJOEO(() =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.OLENABLPBED?.Invoke(CS_0024_003C_003E8__locals8.id);
		});
		cOBJJKBFEEO.GMFAHCGMBKB(BNNMMBDKFHH, MMHFMNJKHBJ);
		DGMEEJKEBEH.set_Item(CS_0024_003C_003E8__locals8.id, value);
		PJHJBDMNBGO.set_Item(CS_0024_003C_003E8__locals8.id, cOBJJKBFEEO);
		Transform transform2 = DDAJHENCNKA(value, "Trans_Light");
		if (transform2 != null)
		{
			DPLMDHNJPLL.set_Item(CS_0024_003C_003E8__locals8.id, transform2);
		}
		return value;
	}

	private void FAFONPFEPKP(RectTransform HJANMMINPGN)
	{
		if (HJANMMINPGN != null)
		{
			HJANMMINPGN.localScale = Vector3.one * OGFPLCMENDL;
		}
	}
}
