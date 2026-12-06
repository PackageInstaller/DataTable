using System.Collections.Generic;
using UGUIBezierLine;
using UnityEngine;
using XLua.LuaUiBind;

public class IBONADCAOMN
{
	private Transform BDPENFDOCPE;

	private LuaBindingNew NMADGKHJGEI;

	private RectTransform MOPJHCHPKPL;

	private RectTransform CLMICDPIALD;

	private BezierLineMesh BCHGOHFGMLM;

	private BezierLineMesh GGOELHGDBFP;

	private bool FKLHLBJCFDH;

	private bool PLLGFHPPJJI;

	public int LCDBLGOFEEB => (PLLGFHPPJJI ? 1000 : 0) + (FKLHLBJCFDH ? 9999 : 0);

	public void GDCNKCFENBG(bool ECACABAAFDJ)
	{
		PLLGFHPPJJI = ECACABAAFDJ;
		MOPJHCHPKPL.KJKHOEOBEPE(PLLGFHPPJJI);
		CLMICDPIALD.KJKHOEOBEPE(!PLLGFHPPJJI);
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		BDPENFDOCPE.name = LOFOELMBDBM;
	}

	public void FBDPGDOINDK(List<Vector2> MGGAMAAKFEI, float KKLLNAOJDIL)
	{
		BCHGOHFGMLM.AKAECJEPGHL(MGGAMAAKFEI, KKLLNAOJDIL);
		GGOELHGDBFP.AKAECJEPGHL(MGGAMAAKFEI, KKLLNAOJDIL);
	}

	public IBONADCAOMN(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		NMADGKHJGEI = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MOPJHCHPKPL = NMADGKHJGEI.GMBACJEEACH<RectTransform>("mTrans_LineActive");
		CLMICDPIALD = NMADGKHJGEI.GMBACJEEACH<RectTransform>("mTrans_LineInactive");
		BCHGOHFGMLM = NMADGKHJGEI.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_LineActive");
		GGOELHGDBFP = NMADGKHJGEI.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_LineInactive");
		GDCNKCFENBG(ECACABAAFDJ: true);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)BDPENFDOCPE)
		{
			Object.Destroy(BDPENFDOCPE.gameObject);
		}
	}

	public void FLBMFGBFIIA(Vector2 IELCECJECBE, Vector2 LLMIPOFIFOC, float ELBNJGIBEDB)
	{
		Vector2 item = new Vector2(ELBNJGIBEDB, IELCECJECBE.y);
		Vector2 item2 = new Vector2(ELBNJGIBEDB, LLMIPOFIFOC.y);
		FBDPGDOINDK(new List<Vector2> { IELCECJECBE, item, item2, LLMIPOFIFOC }, 0f);
	}

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		FKLHLBJCFDH = IDJOLHPECMD;
		BDPENFDOCPE.KJKHOEOBEPE(FKLHLBJCFDH);
	}

	public void NHEEOCIMLBN(int JFDBEBMJNEE)
	{
		BDPENFDOCPE.SetSiblingIndex(JFDBEBMJNEE);
	}

	public void FLBMFGBFIIA(Vector2 IELCECJECBE, Vector2 LLMIPOFIFOC)
	{
		float x = (IELCECJECBE.x + LLMIPOFIFOC.x) / 2f;
		Vector2 item = new Vector2(x, IELCECJECBE.y);
		Vector2 item2 = new Vector2(x, LLMIPOFIFOC.y);
		FBDPGDOINDK(new List<Vector2> { IELCECJECBE, item, item2, LLMIPOFIFOC }, 0f);
	}
}
