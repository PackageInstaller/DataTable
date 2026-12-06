using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHKNHFGEPPC
{
	private DHOPFLNKHNK MIOAPELLMAI;

	private global::MBKFJEICOHH<EOICOPLMKAL> COLFGPBDCED;

	private Action FOIDDNIMHLK;

	private List<RectTransform> DENGNLJLGIA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IEMMJHKCIBL;

	private RectTransform OGLKMKCNMNM;

	private GFButton CCGGPLLJEDA;

	private RectTransform ILJJCDPNFBL;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JBKALFFIBLB()
	{
		List<global::PBICOGFMMKG<EOICOPLMKAL>> list = COLFGPBDCED.OANJOCKGOHH();
		for (int i = 0; i < list.Count; i++)
		{
			global::PBICOGFMMKG<EOICOPLMKAL> pBICOGFMMKG = list.get_Item(i);
			List<DMCIOPEEOME> list2 = new List<DMCIOPEEOME>();
			string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
			list2.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
			for (int j = 0; j < pBICOGFMMKG.KDNAHLLNEFB.Count; j++)
			{
				global::ACIGHLFFJGI<EOICOPLMKAL> aCIGHLFFJGI = pBICOGFMMKG.KDNAHLLNEFB.get_Item(j);
				list2.Add(new DMCIOPEEOME(j + 1, aCIGHLFFJGI.MOLMKCBPIAH, j + 1));
			}
			MIOAPELLMAI.KJMNDLGGJFB(i, list2, pBICOGFMMKG.MHCLLDKNEPE);
			MIOAPELLMAI.AFEFMOJEIME(i, COLFGPBDCED.BKMNPBABOOM(i) << 1);
		}
	}

	private void FCMJAOAKENO(GameObject ILBHDFODPJI)
	{
		COLFGPBDCED.KEBILAJFAKG();
		GFCCAJMPICO();
		FOIDDNIMHLK?.Invoke();
	}

	public void JGAOCGHHBIF(List<EOICOPLMKAL> BHBKBMJLPOC, List<EOICOPLMKAL> EMJNHPCAPOK)
	{
		if (COLFGPBDCED == null)
		{
			EMJNHPCAPOK.Clear();
			EMJNHPCAPOK.AddRange(BHBKBMJLPOC);
		}
		else
		{
			COLFGPBDCED.GMFJBJADNIP(BHBKBMJLPOC, EMJNHPCAPOK);
		}
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(IEMMJHKCIBL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(CCGGPLLJEDA).onClick = null;
		MIOAPELLMAI?.MHEEICBDOEE();
		MIOAPELLMAI = null;
		for (int i = 0; i < DENGNLJLGIA.Count; i++)
		{
			UnityEngine.Object.Destroy(DENGNLJLGIA.get_Item(i).gameObject);
		}
		DENGNLJLGIA.Clear();
		OGLKMKCNMNM.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void HADPDPFEABJ()
	{
		bool flag = false;
		for (int i = 0; i < COLFGPBDCED.PLOJGEPEHHL; i++)
		{
			int num = COLFGPBDCED.BKMNPBABOOM(i);
			int num2 = MIOAPELLMAI.NEIGHNDNDKE(i) >> 1;
			if (num != num2)
			{
				COLFGPBDCED.PACHJMGDFBE(i, num2);
				flag = true;
			}
		}
		if (flag)
		{
			GFCCAJMPICO();
			FOIDDNIMHLK?.Invoke();
		}
	}

	private void GFCCAJMPICO()
	{
		List<global::PBICOGFMMKG<EOICOPLMKAL>> list = COLFGPBDCED.OANJOCKGOHH();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			global::PBICOGFMMKG<EOICOPLMKAL> pBICOGFMMKG = list.get_Item(i);
			int num2 = COLFGPBDCED.BKMNPBABOOM(i);
			if (num2 <= 0)
			{
				continue;
			}
			for (int j = 0; j < pBICOGFMMKG.KDNAHLLNEFB.Count; j++)
			{
				int num3 = 1 << j;
				if ((pBICOGFMMKG.EOGDJKJPEKN & (1 << j)) == 0L && (num2 & num3) > 0)
				{
					RectTransform rectTransform;
					if (num < DENGNLJLGIA.Count)
					{
						rectTransform = DENGNLJLGIA.get_Item(num);
					}
					else
					{
						rectTransform = UnityEngine.Object.Instantiate(ILJJCDPNFBL, ILJJCDPNFBL.parent);
						DENGNLJLGIA.Add(rectTransform);
					}
					rectTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
					rectTransform.Find("Text_Name").GetComponent<Text>().text = pBICOGFMMKG.KDNAHLLNEFB.get_Item(j).MOLMKCBPIAH;
					num++;
				}
			}
		}
		for (int k = num; k < DENGNLJLGIA.Count; k++)
		{
			DENGNLJLGIA.get_Item(k).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		OGLKMKCNMNM.KJKHOEOBEPE(num > 0);
	}

	public void LDKMNPLBGIF(global::MBKFJEICOHH<EOICOPLMKAL> COLFGPBDCED)
	{
		this.COLFGPBDCED = COLFGPBDCED;
	}

	public void DFIHCAPCMBD(Action JJKNCOLEFOO)
	{
		FOIDDNIMHLK = JJKNCOLEFOO;
	}

	public LHKNHFGEPPC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IEMMJHKCIBL).onClick = IONLLJCPKGK;
		MHCKECCEIAH.DCCGIKDBLPO(CCGGPLLJEDA).onClick = FCMJAOAKENO;
		ILJJCDPNFBL.KJKHOEOBEPE(JLDANEKNAAH: false);
		DENGNLJLGIA = new List<RectTransform>();
	}

	private void IONLLJCPKGK(GameObject ILBHDFODPJI)
	{
		if (MIOAPELLMAI == null)
		{
			MIOAPELLMAI = new DHOPFLNKHNK();
			MIOAPELLMAI.FAGHHFMMNLH();
			MIOAPELLMAI.JAGEDHNFONG(HADPDPFEABJ);
			JBKALFFIBLB();
		}
		for (int i = 0; i < COLFGPBDCED.PLOJGEPEHHL; i++)
		{
			MIOAPELLMAI.AFEFMOJEIME(i, COLFGPBDCED.BKMNPBABOOM(i) << 1);
		}
		MIOAPELLMAI.PGGIPMNNIKI();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IEMMJHKCIBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Filter");
		OGLKMKCNMNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FilterContent");
		CCGGPLLJEDA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClearFilter");
		ILJJCDPNFBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text1");
	}
}
