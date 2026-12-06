using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class HHEEANJILKM : IFAGNBBCIOJ
{
	private Transform JKGCGJEILDL;

	private static readonly Color AOLLINJJNAM = new Color(1f, 1f, 1f, 1f);

	private static readonly Color ACANODPCODJ = new Color(1f, 0.44f, 0.09f, 1f);

	private static readonly Color MAIJLLPNPHG = new Color(0.94f, 0.69f, 0.08f, 1f);

	private List<HKEHOBDNLCN> GJLLHIMLNNE = new List<HKEHOBDNLCN>();

	private float CMCOIPBLDAA = 0.12f;

	private float NAHFFDHLHIO = 0.12f;

	private float AFDEJEHFANJ = 0.2f;

	private float EKNPPADLKMG = 0.3f;

	private float GBOMJCJLLBA;

	private float KMFNIOKKHED;

	private static Queue<List<int>> NEJGEPAIMAG = new Queue<List<int>>();

	public void AHPPCKAIMPI(Transform PPJGFEAOAKE)
	{
		JKGCGJEILDL = PPJGFEAOAKE;
		GBOMJCJLLBA = CMCOIPBLDAA + NAHFFDHLHIO + AFDEJEHFANJ + EKNPPADLKMG;
		int childCount = JKGCGJEILDL.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GJLLHIMLNNE.Add(new HKEHOBDNLCN(JKGCGJEILDL.GetChild(i), CMCOIPBLDAA, NAHFFDHLHIO, AFDEJEHFANJ, EKNPPADLKMG));
		}
	}

	public void PKBKGFGNFBL(int INBEPFFJIJG, Vector3 HIBJHKBGELE, EIOGOAGEBBN ANHLKODNBDP, bool LOKIKBMJLHO = false)
	{
		KMFNIOKKHED = 0f;
		JKGCGJEILDL.position = HIBJHKBGELE;
		Color dEMILDDLMBN = AOLLINJJNAM;
		switch (ANHLKODNBDP)
		{
		case EIOGOAGEBBN.attackEffct:
			dEMILDDLMBN = ACANODPCODJ;
			break;
		case EIOGOAGEBBN.realHurt:
			dEMILDDLMBN = MAIJLLPNPHG;
			break;
		}
		List<int> list = PABICAHHCNM(INBEPFFJIJG, LOKIKBMJLHO);
		for (int i = 0; i < GJLLHIMLNNE.Count; i++)
		{
			if (list.Count <= i)
			{
				GJLLHIMLNNE.get_Item(i).CBHNBBGNINH(0, dEMILDDLMBN, DFOHHLDOJHC: false, JCKLKPMBLED: true);
			}
			else
			{
				GJLLHIMLNNE.get_Item(i).CBHNBBGNINH(list.get_Item(i), dEMILDDLMBN, list.get_Item(i) < 0);
			}
		}
		GGEMEFGGJPO(list);
	}

	private void GGEMEFGGJPO(List<int> ONJGIIJDPJC)
	{
		ONJGIIJDPJC.Clear();
		NEJGEPAIMAG.Enqueue(ONJGIIJDPJC);
	}

	private List<int> PABICAHHCNM(int INBEPFFJIJG, bool LOKIKBMJLHO)
	{
		List<int> list = ((NEJGEPAIMAG.Count <= 0) ? new List<int>() : NEJGEPAIMAG.Dequeue());
		if (INBEPFFJIJG == 0)
		{
			list.Add(0);
			return list;
		}
		int num = (int)Math.Floor(Math.Log10(Math.Abs(INBEPFFJIJG))) + 1;
		if (LOKIKBMJLHO)
		{
			num++;
		}
		for (int i = 0; i < num; i++)
		{
			list.Add(0);
		}
		int num2 = Math.Abs(INBEPFFJIJG);
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			list.set_Item(num3, num2 % 10);
			num2 /= 10;
		}
		if (LOKIKBMJLHO)
		{
			list.set_Item(0, -1);
		}
		return list;
	}

	public void GGMBBFPLMHH()
	{
		KMFNIOKKHED = 0f;
	}

	public Transform PJAAFIACCHN()
	{
		return JKGCGJEILDL;
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		KMFNIOKKHED += PHLIBECGKMO;
		if (KMFNIOKKHED >= GBOMJCJLLBA)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().BNLOPPKGNEM(this);
			return;
		}
		for (int i = 0; i < GJLLHIMLNNE.Count; i++)
		{
			GJLLHIMLNNE.get_Item(i).OKLKJLAPMGP(PHLIBECGKMO);
		}
	}
}
