using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class HDCFIFFIELP : LNMLCPEBJMB
{
	private string BIGJELNCIFP;

	private Vector3 DGKCAKKGODE;

	public HDCFIFFIELP(FEAOJHGABFL OLIOHPIGCIM, int KHHMKPDJKPG, GameObject AKHPHGMEGDL, string CKIIBCCAMGC, Vector3 MKEMAJFGGCH)
		: base(OLIOHPIGCIM, KHHMKPDJKPG)
	{
		AKEBICOHFDP = new List<GameObject> { AKHPHGMEGDL };
		BIGJELNCIFP = CKIIBCCAMGC;
		DGKCAKKGODE = MKEMAJFGGCH;
		MDHIPPIJHOI = AKHPHGMEGDL.GetComponent<LMDJLIKFEAJ>();
		AKHPHGMEGDL.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO);
		AKHPHGMEGDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (MDHIPPIJHOI != null)
		{
			MDHIPPIJHOI.AJDJGIBPJBJ(DGKCAKKGODE, OLIOHPIGCIM.AEMIODFJKKJ.JLJJLHALGAD as GameObject);
		}
		MBGAGEAOCBB = MHLDCAEMOMJ.Common;
	}

	public override void GCOIBHGFMOC(bool HBBIHLOGEDB = false)
	{
		foreach (GameObject item in AKEBICOHFDP)
		{
			if (item != null)
			{
				if (HBBIHLOGEDB)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
				}
				else
				{
					Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.MMJCKFPDIDC(BIGJELNCIFP, item);
				}
			}
		}
		AKEBICOHFDP.Clear();
		AKEBICOHFDP = null;
	}
}
