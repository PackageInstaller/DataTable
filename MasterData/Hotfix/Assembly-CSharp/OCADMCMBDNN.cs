using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class OCADMCMBDNN : MHENBDMLMAE
{
	protected List<GameObject> BGODAKMEGGB = new List<GameObject>(4);

	private HOOKCBGHHLC DDNBHKNHDBN;

	public void PAGFAABHEIO()
	{
		foreach (GameObject item in BGODAKMEGGB)
		{
			Singleton<BACPBJAAMDE>.Instance.HMFDDMOFFOC(item);
		}
	}

	public void Clear()
	{
		PAGFAABHEIO();
		BGODAKMEGGB.Clear();
	}

	private void JDDEKFIFJPD((bool, bool, bool, bool) FKOKILIFDAN, int MCDAKDBJJPP, NCNLJOAEJGK PLBJLNMMDCI)
	{
		if (FKOKILIFDAN.Item1)
		{
			DAJJBNLMHOO(PLBJLNMMDCI, BCMOLLNFFII.Dir_Left, MCDAKDBJJPP);
		}
		if (FKOKILIFDAN.Item2)
		{
			DAJJBNLMHOO(PLBJLNMMDCI, BCMOLLNFFII.Dir_Right, MCDAKDBJJPP);
		}
		if (FKOKILIFDAN.Item3)
		{
			DAJJBNLMHOO(PLBJLNMMDCI, BCMOLLNFFII.Dir_Back, MCDAKDBJJPP);
		}
		if (FKOKILIFDAN.Item4)
		{
			DAJJBNLMHOO(PLBJLNMMDCI, BCMOLLNFFII.Dir_Forward, MCDAKDBJJPP);
		}
	}

	private void DAJJBNLMHOO(NCNLJOAEJGK LFNKFBAPPOE, BCMOLLNFFII MAFGBGEHLBJ, int MCDAKDBJJPP)
	{
		NCNLJOAEJGK nCNLJOAEJGK = null;
		Vector3 eulerAngles = Vector3.zero;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(LFNKFBAPPOE);
		switch (MAFGBGEHLBJ)
		{
		case BCMOLLNFFII.Dir_Forward:
			nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ(LFNKFBAPPOE.HMAFMFPMMAA, (ushort)(LFNKFBAPPOE.PDJKLHDPGMC + MCDAKDBJJPP));
			break;
		case BCMOLLNFFII.Dir_Right:
			nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ((ushort)(LFNKFBAPPOE.HMAFMFPMMAA + MCDAKDBJJPP), LFNKFBAPPOE.PDJKLHDPGMC);
			eulerAngles = new Vector3(0f, 90f, 0f);
			break;
		case BCMOLLNFFII.Dir_Back:
			nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ(LFNKFBAPPOE.HMAFMFPMMAA, (ushort)(LFNKFBAPPOE.PDJKLHDPGMC - MCDAKDBJJPP));
			eulerAngles = new Vector3(0f, 180f, 0f);
			break;
		case BCMOLLNFFII.Dir_Left:
			nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ((ushort)(LFNKFBAPPOE.HMAFMFPMMAA - MCDAKDBJJPP), LFNKFBAPPOE.PDJKLHDPGMC);
			eulerAngles = new Vector3(0f, -90f, 0f);
			break;
		}
		if (nCNLJOAEJGK == null || (DDNBHKNHDBN == null && nCNLJOAEJGK.BEKHOLNEJPB != LFNKFBAPPOE.BEKHOLNEJPB && !LFNKFBAPPOE.BEKHOLNEJPB))
		{
			return;
		}
		if (DDNBHKNHDBN != null)
		{
			PFCALOHBMDJ iMJEPJKHLDA = new PFCALOHBMDJ(LFNKFBAPPOE, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.JJFJOECBHPM);
			HOOKCBGHHLC.MBGFNIEAKDI bIDNAEFCIMO = CNCNIMPHOAM.GBEAMJMIDGG(DDNBHKNHDBN);
			PFCALOHBMDJ iEELGIJIDAL = new PFCALOHBMDJ(nCNLJOAEJGK, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.JJFJOECBHPM);
			if (OEOECJDKKGM.PJLCJGBJIFC(pJMCJFAEDFP, iMJEPJKHLDA, iEELGIJIDAL, bIDNAEFCIMO))
			{
				return;
			}
		}
		GameObject gameObject = Singleton<BACPBJAAMDE>.Instance.LFNEOKLGHKB();
		gameObject.transform.position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, nCNLJOAEJGK.DNDDFBCEICN.y + 0.05f, nCNLJOAEJGK.DNDDFBCEICN.z);
		gameObject.transform.eulerAngles = eulerAngles;
		BGODAKMEGGB.Add(gameObject);
	}

	public (bool, bool, bool, bool) FJCKNDEFDKB(int ELMIMECHFIN, int DAEOFHFNLCE, NCNLJOAEJGK PLBJLNMMDCI = null, HOOKCBGHHLC LKALAAJENMF = null)
	{
		NCNLJOAEJGK nCNLJOAEJGK = ((PLBJLNMMDCI != null) ? PLBJLNMMDCI : Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.BHHDFGNPJGE);
		int mCDAKDBJJPP = OEOECJDKKGM.ADKLOMPNHEF(DAEOFHFNLCE);
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		BGODAKMEGGB.Clear();
		(KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA) tuple = bACPBJAAMDE.ELIADDONFFO(nCNLJOAEJGK, ELMIMECHFIN, DAEOFHFNLCE);
		DDNBHKNHDBN = LKALAAJENMF;
		(bool, bool, bool, bool) tuple2 = ValueTuple.Create(tuple.Item1.KMJFHKHIHJC, tuple.Item2.KMJFHKHIHJC, tuple.Item3.KMJFHKHIHJC, tuple.Item4.KMJFHKHIHJC);
		JDDEKFIFJPD(tuple2, mCDAKDBJJPP, nCNLJOAEJGK);
		return tuple2;
	}

	public static BCMOLLNFFII HBEBFLKGIMI((bool, bool, bool, bool) GFCBKCFCJPC)
	{
		bool flag = false;
		BCMOLLNFFII result = BCMOLLNFFII.Dir_Invalid;
		int num = 0;
		while (!flag && num < 4)
		{
			switch (num)
			{
			case 0:
				(flag, _, _, _) = GFCBKCFCJPC;
				if (flag)
				{
					result = BCMOLLNFFII.Dir_Left;
				}
				break;
			case 1:
				flag = GFCBKCFCJPC.Item2;
				if (flag)
				{
					result = BCMOLLNFFII.Dir_Right;
				}
				break;
			case 2:
				flag = GFCBKCFCJPC.Item3;
				if (flag)
				{
					result = BCMOLLNFFII.Dir_Back;
				}
				break;
			case 3:
				flag = GFCBKCFCJPC.Item4;
				if (flag)
				{
					result = BCMOLLNFFII.Dir_Forward;
				}
				break;
			}
			num++;
		}
		return result;
	}
}
