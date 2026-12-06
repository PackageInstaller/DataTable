using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class ICMFEEIOOAI : global::GHFAAMMIEKH<DHGKIMDFMLJ>
{
	private List<List<Vector2Int>> EJIDJMDIPOL;

	private Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF;

	private List<NCNLJOAEJGK> CPKAEMIMMKK;

	private NCNLJOAEJGK FOGGPDJOKBP;

	private uint ACCPPFCJFKG;

	protected override void HPEMFOAJBLD()
	{
		EJIDJMDIPOL = new List<List<Vector2Int>>();
		DJOCOKMPBAF = new Dictionary<uint, List<KeyValuePair<uint, uint>>>();
		CPKAEMIMMKK = new List<NCNLJOAEJGK>();
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int i = 0; i < dataById.KIDPEPNHMLJ.JGOKOMHHCMK.Count; i++)
		{
			bool flag = dataById.KIDPEPNHMLJ.AMNMCAFEIHN.get_Item(i);
			EJIDJMDIPOL.Add(new List<Vector2Int>());
			if (i == 0)
			{
				uint num = dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.get_Item(0);
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(num);
				}
				FOGGPDJOKBP = pJMCJFAEDFP.EFNOKNLJFLE(num);
				if (flag)
				{
					DJOCOKMPBAF.Add(FOGGPDJOKBP.GPNEDNDNELJ, new List<KeyValuePair<uint, uint>>());
				}
			}
			List<Vector2Int> list = new List<Vector2Int>();
			for (int j = 0; j < dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.Count; j++)
			{
				Vector2Int zero = Vector2Int.zero;
				Vector2Int zero2 = Vector2Int.zero;
				uint num2 = dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.get_Item(j);
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(num2);
				}
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(num2);
				zero = new Vector2Int(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC);
				if (j >= dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.Count - 1)
				{
					continue;
				}
				NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE(dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.get_Item(j + 1));
				zero2 = new Vector2Int(nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC);
				if (zero.x == zero2.x)
				{
					if (zero.y > zero2.y)
					{
						for (int num3 = zero.y; num3 >= zero2.y; num3--)
						{
							list.Add(new Vector2Int(zero.x, num3));
						}
						ACCPPFCJFKG = 3u;
					}
					else
					{
						for (int k = zero.y; k <= zero2.y; k++)
						{
							list.Add(new Vector2Int(zero.x, k));
						}
						ACCPPFCJFKG = 4u;
					}
					continue;
				}
				if (zero.y == zero2.y)
				{
					if (zero.x > zero2.x)
					{
						for (int num4 = zero.x; num4 >= zero2.x; num4--)
						{
							list.Add(new Vector2Int(num4, zero.y));
						}
						ACCPPFCJFKG = 2u;
					}
					else
					{
						for (int l = zero.x; l <= zero2.x; l++)
						{
							list.Add(new Vector2Int(l, zero.y));
						}
						ACCPPFCJFKG = 1u;
					}
					continue;
				}
				KIKIGOOBEJP();
				return;
			}
			uint num5 = dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.get_Item(dataById.KIDPEPNHMLJ.JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.Count - 1);
			pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(num5);
			CPKAEMIMMKK.Add(pJMCJFAEDFP.EFNOKNLJFLE(num5));
			if (flag)
			{
				DJOCOKMPBAF.get_Item(FOGGPDJOKBP.GPNEDNDNELJ).Add(new KeyValuePair<uint, uint>(num5, ACCPPFCJFKG));
			}
			EJIDJMDIPOL.get_Item(i).AddRange(list);
		}
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(101194u, EJIDJMDIPOL, DJOCOKMPBAF);
		dNJBEJGCEKM.HPBNKJPDKIC("Targets", (object)CPKAEMIMMKK);
		dNJBEJGCEKM.HPBNKJPDKIC("Source", (object)FOGGPDJOKBP);
		dNJBEJGCEKM.HPBNKJPDKIC("EventId", (object)FDGBMNHFJAL);
		dNJBEJGCEKM.HPBNKJPDKIC("LineType", (object)dataById.KIDPEPNHMLJ.JEDDAKJPADI);
		dNJBEJGCEKM.HPBNKJPDKIC("Color", (object)dataById.KIDPEPNHMLJ.LFPLAOOIIHC);
		Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		KIKIGOOBEJP();
	}

	public ICMFEEIOOAI(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}
}
