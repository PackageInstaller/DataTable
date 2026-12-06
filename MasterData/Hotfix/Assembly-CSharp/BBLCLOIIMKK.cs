using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class BBLCLOIIMKK
{
	private const float EFLAGCPACPL = 0.5f;

	private readonly ScrollListChild GCKPICKEBLK;

	private readonly Func<Vector3, RectTransform, RectTransform, Vector2> BGMLNKEOGDG;

	private readonly Dictionary<uint, RectTransform> DGMEEJKEBEH = new Dictionary<uint, RectTransform>();

	private readonly Dictionary<uint, COBJJKBFEEO> PJHJBDMNBGO = new Dictionary<uint, COBJJKBFEEO>();

	private readonly Dictionary<string, Sprite> MDLALGLKFNG = new Dictionary<string, Sprite>();

	private readonly HashSet<uint> EPJPJPIGMEF = new HashSet<uint>();

	private readonly Dictionary<uint, EKBHOIHCBHH> HKFABEKJFDC = new Dictionary<uint, EKBHOIHCBHH>();

	private readonly HashSet<uint> DKCHMBBKIPG = new HashSet<uint>();

	private readonly HashSet<uint> KFMNIGAMOAI = new HashSet<uint>();

	private readonly Dictionary<uint, float> GANFADLKCBL = new Dictionary<uint, float>();

	private readonly List<uint> NLJBCEAMKJE = new List<uint>();

	private readonly List<uint> OJBKPLJCLOF = new List<uint>();

	private void MNECHAAHLDI(uint IHCHOJFOAAJ, string PNGCMDKCJHK)
	{
		if (!PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value) || value?.GBHFPPDNAOC == null)
		{
			return;
		}
		Image image = value.GBHFPPDNAOC;
		if (!MDLALGLKFNG.TryGetValue(PNGCMDKCJHK, out var value2))
		{
			value2 = PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(PNGCMDKCJHK);
			MDLALGLKFNG.set_Item(PNGCMDKCJHK, value2);
		}
		if (value2 != null)
		{
			if (image.sprite != value2)
			{
				image.sprite = value2;
			}
			image.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else
		{
			image.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private RectTransform LGLIBLFIBIK(uint IHCHOJFOAAJ)
	{
		if (!PJHJBDMNBGO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return null;
		}
		return value?.OFPGFLAPNFH;
	}

	private static void JFKGNFNJMAN(RectTransform HJANMMINPGN, string NEBNJKLKFFF)
	{
	}

	public bool KEMPPDNJKBC(uint IHCHOJFOAAJ, RectTransform LADCOOPKEHD, out Vector2 OEKBDIEELED)
	{
		OEKBDIEELED = Vector2.zero;
		if (LADCOOPKEHD == null || !DGMEEJKEBEH.TryGetValue(IHCHOJFOAAJ, out var value) || value == null || !value.gameObject.activeInHierarchy)
		{
			return false;
		}
		RectTransform rectTransform = LGLIBLFIBIK(IHCHOJFOAAJ) ?? value;
		OEKBDIEELED = LADCOOPKEHD.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.center));
		return true;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<uint, COBJJKBFEEO> item in PJHJBDMNBGO)
		{
			item.Value?.MHEEICBDOEE();
		}
		DGMEEJKEBEH.Clear();
		PJHJBDMNBGO.Clear();
		foreach (KeyValuePair<string, Sprite> item2 in MDLALGLKFNG)
		{
			if (item2.Value != null)
			{
				PBBDCHLHEGL.DEAGFOOGAHP(item2.Key);
			}
		}
		MDLALGLKFNG.Clear();
		EPJPJPIGMEF.Clear();
		HKFABEKJFDC.Clear();
		DKCHMBBKIPG.Clear();
		KFMNIGAMOAI.Clear();
		GANFADLKCBL.Clear();
		NLJBCEAMKJE.Clear();
		OJBKPLJCLOF.Clear();
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	public void COLDJCAAFOG(List<EKBHOIHCBHH> AEHOBKJIEPP)
	{
		if (GCKPICKEBLK == null || BGMLNKEOGDG == null)
		{
			return;
		}
		DKCHMBBKIPG.Clear();
		foreach (KeyValuePair<uint, EKBHOIHCBHH> item in HKFABEKJFDC)
		{
			if (item.Value.AFCKCGOPEPP == GMKOGKNBNCK.Event)
			{
				DKCHMBBKIPG.Add(item.Key);
			}
		}
		KFMNIGAMOAI.Clear();
		HKFABEKJFDC.Clear();
		EPJPJPIGMEF.Clear();
		OJBKPLJCLOF.Clear();
		if (AEHOBKJIEPP != null)
		{
			AEHOBKJIEPP.Sort(EPDPOJNNPDF.HMKKOFBJCHJ);
			for (int i = 0; i < AEHOBKJIEPP.Count; i++)
			{
				EKBHOIHCBHH eKBHOIHCBHH = AEHOBKJIEPP.get_Item(i);
				if (eKBHOIHCBHH.BJHIGAPDGBP == 0 || string.IsNullOrEmpty(eKBHOIHCBHH.MHEOFPKFHEI))
				{
					continue;
				}
				RectTransform rectTransform = AOMNEPAIDKE(eKBHOIHCBHH.BJHIGAPDGBP);
				if (!(rectTransform == null))
				{
					EPJPJPIGMEF.Add(eKBHOIHCBHH.BJHIGAPDGBP);
					HKFABEKJFDC.set_Item(eKBHOIHCBHH.BJHIGAPDGBP, eKBHOIHCBHH);
					if (GANFADLKCBL.Remove(eKBHOIHCBHH.BJHIGAPDGBP))
					{
						PJHJBDMNBGO.get_Item(eKBHOIHCBHH.BJHIGAPDGBP)?.CDHIFNGOEIO(NGADOECMJMP: true);
					}
					OJBKPLJCLOF.Add(eKBHOIHCBHH.BJHIGAPDGBP);
					rectTransform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
					JFKGNFNJMAN(rectTransform, eKBHOIHCBHH.IKCBLPCLLLK);
					MNECHAAHLDI(eKBHOIHCBHH.BJHIGAPDGBP, eKBHOIHCBHH.MHEOFPKFHEI);
					DNNJGHKIPIE(eKBHOIHCBHH);
					rectTransform.anchoredPosition = BGMLNKEOGDG(eKBHOIHCBHH.PKGABAEELAA, rectTransform, LGLIBLFIBIK(eKBHOIHCBHH.BJHIGAPDGBP));
					if (eKBHOIHCBHH.AFCKCGOPEPP == GMKOGKNBNCK.Event)
					{
						KFMNIGAMOAI.Add(eKBHOIHCBHH.BJHIGAPDGBP);
						PJHJBDMNBGO.get_Item(eKBHOIHCBHH.BJHIGAPDGBP)?.HMBPIJFFIHB(KGLHBNLBMMA: false, eKBHOIHCBHH.MIAAHFLBBPC, Vector2.zero);
					}
				}
			}
		}
		LHCAFPPONGB();
		foreach (uint item2 in DKCHMBBKIPG)
		{
			if (!KFMNIGAMOAI.Contains(item2) && PJHJBDMNBGO.TryGetValue(item2, out var value))
			{
				GANFADLKCBL.set_Item(item2, Time.unscaledTime + 0.5f);
				value.CDHIFNGOEIO(NGADOECMJMP: false);
				value.AKPGFBCHOBE();
			}
		}
		foreach (KeyValuePair<uint, RectTransform> item3 in DGMEEJKEBEH)
		{
			if (!EPJPJPIGMEF.Contains(item3.Key) && item3.Value != null)
			{
				bool flag = GANFADLKCBL.TryGetValue(item3.Key, out var value2) && Time.unscaledTime < value2;
				item3.Value.gameObject.JMHGAPHAOEO(flag);
				if (!flag)
				{
					GANFADLKCBL.Remove(item3.Key);
				}
			}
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

	private void DNNJGHKIPIE(EKBHOIHCBHH DMLAAAJAFLL)
	{
		if (PJHJBDMNBGO.TryGetValue(DMLAAAJAFLL.BJHIGAPDGBP, out var value))
		{
			value.DPGGHKEPILI(KGLHBNLBMMA: false);
			Color dEMILDDLMBN = ((DMLAAAJAFLL.MIAAHFLBBPC.a > 0f) ? DMLAAAJAFLL.MIAAHFLBBPC : DAJPEDJKCPJ.IAEMHDLCLEH);
			value.JBOLBNLPJDK(DMLAAAJAFLL.AFCKCGOPEPP == GMKOGKNBNCK.Quest, dEMILDDLMBN);
		}
	}

	public BBLCLOIIMKK(ScrollListChild OKPCKJFLLPD, Func<Vector3, RectTransform, RectTransform, Vector2> IDCKOJJGGDJ)
	{
		GCKPICKEBLK = OKPCKJFLLPD;
		BGMLNKEOGDG = IDCKOJJGGDJ;
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	private RectTransform AOMNEPAIDKE(uint IHCHOJFOAAJ)
	{
		if (DGMEEJKEBEH.TryGetValue(IHCHOJFOAAJ, out var value) && value != null)
		{
			return value;
		}
		Transform transform = GCKPICKEBLK.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		value = (transform as RectTransform) ?? transform.GetComponent<RectTransform>();
		value.localEulerAngles = Vector3.zero;
		value.localScale = Vector3.one;
		COBJJKBFEEO cOBJJKBFEEO = new COBJJKBFEEO(transform);
		cOBJJKBFEEO.BIAOPJMJOEO(null);
		cOBJJKBFEEO.CDHIFNGOEIO(NGADOECMJMP: true);
		cOBJJKBFEEO.JJCJPKAAONE(DOPNDNCHIAB: false);
		cOBJJKBFEEO.GMFAHCGMBKB(GKLHMFMBJBG: false, NIIFDJDJMNP: false);
		DGMEEJKEBEH.set_Item(IHCHOJFOAAJ, value);
		PJHJBDMNBGO.set_Item(IHCHOJFOAAJ, cOBJJKBFEEO);
		return value;
	}
}
