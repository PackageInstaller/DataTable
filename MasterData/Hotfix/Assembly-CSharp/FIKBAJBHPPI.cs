using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class FIKBAJBHPPI : IPIFBFAEOOO
{
	private int EENHPCJNHOP;

	private int POIDCJBHBAO;

	private string FDBEMKLIGII;

	private string GDAHGGCMHMO;

	private int NDEBAGOPPLE;

	private List<uint> CCMAPMDAHKD;

	public override void DBLNKDNPLBF(NIGLDFLIHPB JOFKDJEAKKC)
	{
		base.DBLNKDNPLBF(JOFKDJEAKKC);
		EENHPCJNHOP = JOFKDJEAKKC.CGILCPPPKBF.BGEHJPHGIKO();
		POIDCJBHBAO = JOFKDJEAKKC.BNMBCPNJIIP.BGEHJPHGIKO();
		FDBEMKLIGII = JOFKDJEAKKC.IFCHCHCEKFN;
		GDAHGGCMHMO = JOFKDJEAKKC.PAGELEIIEHP;
		NDEBAGOPPLE = JOFKDJEAKKC.AMEPEEJCFNH.BGEHJPHGIKO();
		string[] array = JOFKDJEAKKC.ELJEIBMALDN.Split('#');
		CCMAPMDAHKD = new List<uint>();
		for (int i = 0; i < array.Length; i++)
		{
			CCMAPMDAHKD.Add(array[i].KBPCOLMMOPB());
		}
	}

	[CompilerGenerated]
	private bool JJGKDCFKKJM(LJPIDECHBCG GIANBBJADPH)
	{
		return GIANBBJADPH.MCECGOJNAPA == POIDCJBHBAO;
	}

	public override void PEGOFJHGEBN(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN GEEIOAEFEIG)
	{
		base.PEGOFJHGEBN(EBMBKEMFICN, GEEIOAEFEIG);
		bool flag = false;
		List<LJPIDECHBCG> list = EBMBKEMFICN.NONJLMHBFPP();
		if (EENHPCJNHOP == 0)
		{
			flag = true;
		}
		else if (EENHPCJNHOP == 1)
		{
			flag = list.Exists((LJPIDECHBCG GIANBBJADPH) => GIANBBJADPH.MCECGOJNAPA == POIDCJBHBAO);
		}
		else if (EENHPCJNHOP == 2)
		{
			flag = list.Exists((LJPIDECHBCG GIANBBJADPH) => GIANBBJADPH.DIODKDCNOPM == POIDCJBHBAO);
		}
		else if (EENHPCJNHOP == 3 && EBMBKEMFICN is GBKHJPLILON)
		{
			flag = (EBMBKEMFICN as GBKHJPLILON).DHBLNIGEOCI.EOOIAAJDIFK == POIDCJBHBAO;
		}
		if (!flag)
		{
			return;
		}
		float num = HLOFELBABKB.LFJCBBNFKIB(FDBEMKLIGII, BFGKEMILACB, GEEIOAEFEIG);
		float num2 = HLOFELBABKB.LFJCBBNFKIB(GDAHGGCMHMO, BFGKEMILACB, GEEIOAEFEIG);
		float num3 = Random.Range(0, 100);
		MapField<uint, int> mapField = new MapField<uint, int>();
		if (num >= num3)
		{
			if (NDEBAGOPPLE == 0)
			{
				for (int num4 = 0; (float)num4 < num2; num4++)
				{
					int index = num4 % CCMAPMDAHKD.Count;
					uint key = CCMAPMDAHKD.get_Item(index);
					int value = 0;
					mapField.TryGetValue(key, out value);
					mapField[key] = value + 1;
				}
			}
			else if (NDEBAGOPPLE == 1)
			{
				for (int num5 = 0; (float)num5 < num2; num5++)
				{
					int index2 = Mathf.FloorToInt(Random.Range(0, CCMAPMDAHKD.Count));
					uint key2 = CCMAPMDAHKD.get_Item(index2);
					int value2 = 0;
					mapField.TryGetValue(key2, out value2);
					mapField[key2] = value2 + 1;
				}
			}
		}
		Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().NLBFEEAMELI(EBMBKEMFICN.NPOBPNMFFBB.position, mapField);
	}

	[CompilerGenerated]
	private bool MJNJAJLODGK(LJPIDECHBCG GIANBBJADPH)
	{
		return GIANBBJADPH.DIODKDCNOPM == POIDCJBHBAO;
	}
}
