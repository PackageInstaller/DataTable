using System.Collections.Generic;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using KittyCafeMainPanel.Component;
using UnityEngine;

public class HCEFOGCKHAN
{
	public static HCEFOGCKHAN IMEHFOJFKKB;

	private Vector3 KIJPPIPHNGN = new Vector3(1000f, 1000f, 1000f);

	private Queue<FlyTextMono> LGBJBDMLAIP;

	private HashSet<FlyTextMono> NMPPFBJBPMP;

	private ScrollListChild BPBNPJJHEKA;

	private Canvas IFIKJPFDAMG;

	public void LPGHBBNLIFA(ScrollListChild FPHDKBLFAPJ)
	{
		BPBNPJJHEKA = FPHDKBLFAPJ;
		IFIKJPFDAMG = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default)?.NJGOAIEBIIC();
		LGBJBDMLAIP = new Queue<FlyTextMono>();
		NMPPFBJBPMP = new HashSet<FlyTextMono>();
		IMEHFOJFKKB = this;
	}

	public void MGBABOEPEIH(FlyTextMono COAFHLEADCK)
	{
		COAFHLEADCK.transform.position = KIJPPIPHNGN;
		LGBJBDMLAIP.Enqueue(COAFHLEADCK);
	}

	private void IIBNFKIAACP(FlyTextMono COAFHLEADCK, string MKFDCACOKJK, ActivityKittyCafeModel FPGEFLMBLHH)
	{
		COAFHLEADCK.MEGBENKDIPG(MKFDCACOKJK);
		COAFHLEADCK.EKPALGJNNIE(FPGEFLMBLHH);
	}

	public void FKBEHNIDJED()
	{
		foreach (FlyTextMono item in NMPPFBJBPMP)
		{
			item.FKBEHNIDJED();
		}
		NMPPFBJBPMP.Clear();
		LGBJBDMLAIP.Clear();
		IMEHFOJFKKB = null;
	}

	public void OKLKJLAPMGP()
	{
		foreach (FlyTextMono item in NMPPFBJBPMP)
		{
			item.OKLKJLAPMGP();
		}
	}

	public void MGKGKLHBNBM(string MKFDCACOKJK, ActivityKittyCafeModel FPGEFLMBLHH)
	{
		FlyTextMono flyTextMono = null;
		if (LGBJBDMLAIP.Count > 0)
		{
			flyTextMono = LGBJBDMLAIP.Dequeue();
		}
		else
		{
			flyTextMono = BPBNPJJHEKA.GHHMGPGKEBD().GGIKAPJFCNL<FlyTextMono>();
			flyTextMono.LPGHBBNLIFA(this, IFIKJPFDAMG.transform as RectTransform);
			NMPPFBJBPMP.Add(flyTextMono);
		}
		IIBNFKIAACP(flyTextMono, MKFDCACOKJK, FPGEFLMBLHH);
	}
}
