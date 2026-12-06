using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class MGALAFOMOOP
{
	private const int HIDJCPGDMOD = 1;

	private readonly ScrollRect AMDGDGHALIG;

	private readonly RectTransform FCMKJABEDAA;

	private readonly GameObject CHBEHMCJIID;

	private readonly Vector2 BIOCKGJNEOP;

	private readonly Vector4 LIAJHOKAFPH;

	private readonly Func<DCELPPJBMDK, string> GOJAGHAFMOL;

	private readonly Action<NDMPBNOAJED> EOJDKAKHHMD;

	private readonly Func<DCELPPJBMDK, bool> JGOFOKFGDKI;

	private readonly Action<NDMPBNOAJED, bool> GHDKMAAOJFG;

	private readonly Dictionary<int, NDMPBNOAJED> ECACABAAFDJ = new Dictionary<int, NDMPBNOAJED>();

	private readonly Stack<NDMPBNOAJED> JEKBCECGHJP = new Stack<NDMPBNOAJED>();

	private readonly List<int> GAOOHHAIFLI = new List<int>();

	private readonly List<DCELPPJBMDK> DMLAAAJAFLL = new List<DCELPPJBMDK>();

	private Vector2 HPFIIAAENEO;

	private int BAEFHEELICO = 1;

	public int PLOJGEPEHHL => DMLAAAJAFLL.Count;

	private NDMPBNOAJED COAJIAIFHLN(int JFDBEBMJNEE)
	{
		NDMPBNOAJED nDMPBNOAJED = ((JEKBCECGHJP.Count > 0) ? JEKBCECGHJP.Pop() : NDMPBNOAJED.CPHAJOBJLKL(CHBEHMCJIID, FCMKJABEDAA));
		DCELPPJBMDK dCELPPJBMDK = DMLAAAJAFLL.get_Item(JFDBEBMJNEE);
		nDMPBNOAJED.DNGOOEBKGBL(dCELPPJBMDK, GOJAGHAFMOL(dCELPPJBMDK), EOJDKAKHHMD);
		GHDKMAAOJFG(nDMPBNOAJED, JGOFOKFGDKI(dCELPPJBMDK));
		int num = JFDBEBMJNEE / BAEFHEELICO;
		int num2 = JFDBEBMJNEE % BAEFHEELICO;
		RectTransform rectTransform = nDMPBNOAJED.KLHFEKGGHDN;
		Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0f, 1f));
		rectTransform.anchorMin = anchorMin;
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.sizeDelta = HPFIIAAENEO;
		rectTransform.anchoredPosition = new Vector2(LIAJHOKAFPH.x + (float)num2 * (HPFIIAAENEO.x + BIOCKGJNEOP.x) + HPFIIAAENEO.x * 0.5f, 0f - (LIAJHOKAFPH.z + (float)num * (HPFIIAAENEO.y + BIOCKGJNEOP.y) + HPFIIAAENEO.y * 0.5f));
		return nDMPBNOAJED;
	}

	private void FDCHEKJPFDJ()
	{
		float num = HPFIIAAENEO.y + BIOCKGJNEOP.y;
		float num2 = Mathf.Max(0f, FCMKJABEDAA.anchoredPosition.y - LIAJHOKAFPH.z);
		int num3 = Mathf.Max(0, Mathf.FloorToInt(num2 / num) - 1);
		int num4 = Mathf.CeilToInt(AMDGDGHALIG.viewport.rect.height / num) + 1 + 2;
		int num5 = num3 * BAEFHEELICO;
		int num6 = Mathf.Min(DMLAAAJAFLL.Count, (num3 + num4) * BAEFHEELICO);
		GAOOHHAIFLI.Clear();
		foreach (KeyValuePair<int, NDMPBNOAJED> item in ECACABAAFDJ)
		{
			if (item.Key < num5 || item.Key >= num6)
			{
				GAOOHHAIFLI.Add(item.Key);
			}
		}
		foreach (int item2 in GAOOHHAIFLI)
		{
			NDMPBNOAJED nDMPBNOAJED = ECACABAAFDJ.get_Item(item2);
			ECACABAAFDJ.Remove(item2);
			nDMPBNOAJED.FPNPPHIPMGF(ECACABAAFDJ: false);
			JEKBCECGHJP.Push(nDMPBNOAJED);
		}
		for (int i = num5; i < num6; i++)
		{
			if (!ECACABAAFDJ.ContainsKey(i))
			{
				ECACABAAFDJ.set_Item(i, COAJIAIFHLN(i));
			}
		}
	}

	public void FKBEHNIDJED()
	{
		AMDGDGHALIG.onValueChanged.RemoveListener(LDMJJFMKJIE);
		foreach (KeyValuePair<int, NDMPBNOAJED> item in ECACABAAFDJ)
		{
			item.Value.BGEOHDGJPOC();
		}
		ECACABAAFDJ.Clear();
		while (JEKBCECGHJP.Count > 0)
		{
			JEKBCECGHJP.Pop().BGEOHDGJPOC();
		}
	}

	private void LDMJJFMKJIE(Vector2 AGGJPFNCODF)
	{
		FDCHEKJPFDJ();
	}

	private void DFDGLBKDCCA()
	{
		foreach (KeyValuePair<int, NDMPBNOAJED> item in ECACABAAFDJ)
		{
			item.Value.FPNPPHIPMGF(ECACABAAFDJ: false);
			JEKBCECGHJP.Push(item.Value);
		}
		ECACABAAFDJ.Clear();
	}

	public void KOHGEMFMMAA()
	{
		float num = ((FCMKJABEDAA.rect.width > 0f) ? FCMKJABEDAA.rect.width : AMDGDGHALIG.viewport.rect.width) - LIAJHOKAFPH.x - LIAJHOKAFPH.y + BIOCKGJNEOP.x;
		BAEFHEELICO = Mathf.Max(1, Mathf.FloorToInt(num / (HPFIIAAENEO.x + BIOCKGJNEOP.x)));
		int num2 = (DMLAAAJAFLL.Count + BAEFHEELICO - 1) / BAEFHEELICO;
		float y = LIAJHOKAFPH.z + LIAJHOKAFPH.w + Mathf.Max(0f, (float)num2 * (HPFIIAAENEO.y + BIOCKGJNEOP.y) - BIOCKGJNEOP.y);
		FCMKJABEDAA.sizeDelta = new Vector2(FCMKJABEDAA.sizeDelta.x, y);
		DFDGLBKDCCA();
		FDCHEKJPFDJ();
	}

	public void PKBKGFGNFBL(IReadOnlyList<DCELPPJBMDK> JPFCMHEDDEJ)
	{
		FGOODIIEENL(JPFCMHEDDEJ);
		FCMKJABEDAA.anchoredPosition = Vector2.zero;
		KOHGEMFMMAA();
	}

	public void PIBBHIBHOGI(IReadOnlyList<DCELPPJBMDK> JPFCMHEDDEJ)
	{
		int count = DMLAAAJAFLL.Count;
		FGOODIIEENL(JPFCMHEDDEJ);
		if (DMLAAAJAFLL.Count != count)
		{
			KOHGEMFMMAA();
			return;
		}
		foreach (KeyValuePair<int, NDMPBNOAJED> item in ECACABAAFDJ)
		{
			DCELPPJBMDK dCELPPJBMDK = DMLAAAJAFLL.get_Item(item.Key);
			item.Value.DNGOOEBKGBL(dCELPPJBMDK, GOJAGHAFMOL(dCELPPJBMDK), EOJDKAKHHMD);
			GHDKMAAOJFG(item.Value, JGOFOKFGDKI(dCELPPJBMDK));
		}
	}

	private void FGOODIIEENL(IReadOnlyList<DCELPPJBMDK> JPFCMHEDDEJ)
	{
		DMLAAAJAFLL.Clear();
		if (JPFCMHEDDEJ != null)
		{
			for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
			{
				DMLAAAJAFLL.Add(JPFCMHEDDEJ.get_Item(i));
			}
		}
	}

	public MGALAFOMOOP(ScrollRect AMDGDGHALIG, RectTransform FCMKJABEDAA, GameObject CHBEHMCJIID, Vector2 HPFIIAAENEO, Vector2 BIOCKGJNEOP, Vector4 LIAJHOKAFPH, Func<DCELPPJBMDK, string> GOJAGHAFMOL, Action<NDMPBNOAJED> EOJDKAKHHMD, Func<DCELPPJBMDK, bool> JGOFOKFGDKI, Action<NDMPBNOAJED, bool> GHDKMAAOJFG)
	{
		this.AMDGDGHALIG = AMDGDGHALIG;
		this.FCMKJABEDAA = FCMKJABEDAA;
		this.CHBEHMCJIID = CHBEHMCJIID;
		this.HPFIIAAENEO = HPFIIAAENEO;
		this.BIOCKGJNEOP = BIOCKGJNEOP;
		this.LIAJHOKAFPH = LIAJHOKAFPH;
		this.GOJAGHAFMOL = GOJAGHAFMOL;
		this.EOJDKAKHHMD = EOJDKAKHHMD;
		this.JGOFOKFGDKI = JGOFOKFGDKI;
		this.GHDKMAAOJFG = GHDKMAAOJFG;
		AMDGDGHALIG.onValueChanged.AddListener(LDMJJFMKJIE);
	}

	public void PMEKPMGNLED()
	{
		foreach (KeyValuePair<int, NDMPBNOAJED> item in ECACABAAFDJ)
		{
			GHDKMAAOJFG(item.Value, JGOFOKFGDKI(item.Value.MDOEPDEILIN));
		}
	}

	public void ECJOFOGEHEK(Vector2 MICLJJNHJEA)
	{
		HPFIIAAENEO = MICLJJNHJEA;
		KOHGEMFMMAA();
	}
}
