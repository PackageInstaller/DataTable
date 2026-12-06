using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFKOAFHCDAJ
{
	private uint LKJGADKBJFL;

	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>(3);

	private Action JMEHNNAJGPF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private RectTransform MMCHBCCBLJP;

	private RectTransform GMJGMENDLDL;

	private Animator EOBHELMIIEL;

	private RectTransform HMFCJOEIOIM;

	private GFButton HHLCCPMCHCB;

	private ScrollListChild FFMDIKCNGMG;

	[CompilerGenerated]
	private void ENDGAOHECKF(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			JMEHNNAJGPF?.Invoke();
		}
	}

	private void OJCCDAKGFGH(GameObject BPNAMLNEDMJ)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Iwanna, LKJGADKBJFL, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				JMEHNNAJGPF?.Invoke();
			}
		});
	}

	public CFKOAFHCDAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JPACMFJFKLL();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		FFMDIKCNGMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Content");
	}

	private void AGJCBFONBLP()
	{
		EBOIADEPIHP dataById = LKPKEOCIFAI.LKCIANFOAMF.GetDataById(LKJGADKBJFL);
		List<KeyValuePair<uint, uint>> list = new List<KeyValuePair<uint, uint>>();
		foreach (KeyValuePair<uint, uint> item in dataById.BAAFFGEDLBK)
		{
			list.Add(new KeyValuePair<uint, uint>(item.Key, item.Value));
		}
		int count = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < ILGGFPCLDGM.Count)
			{
				mJHJCPICCOD = ILGGFPCLDGM.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FFMDIKCNGMG.JBJILGPFMHJ());
				ILGGFPCLDGM.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i).Key, (int)list.get_Item(i).Value, 0L);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		for (int j = count; j < ILGGFPCLDGM.Count; j++)
		{
			ILGGFPCLDGM.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public void MNCDGGGKNPH(uint EMOAEIIAJCD, Action JJKNCOLEFOO = null)
	{
		LKJGADKBJFL = EMOAEIIAJCD;
		JMEHNNAJGPF = JJKNCOLEFOO;
		EBOIADEPIHP dataById = LKPKEOCIFAI.LKCIANFOAMF.GetDataById(EMOAEIIAJCD);
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Iwanna, EMOAEIIAJCD);
		num = ((num > dataById.HBKAGACFDJP) ? dataById.HBKAGACFDJP : num);
		string arg = ((num < dataById.HBKAGACFDJP) ? $"<color=#B7E652>{num}</color>" : num.ToString());
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802550), arg, dataById.HBKAGACFDJP);
		ACHMCPDFFNM.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE + " " + text;
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Iwanna, EMOAEIIAJCD);
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		MMCHBCCBLJP.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		HHLCCPMCHCB.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		AGJCBFONBLP();
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = OJCCDAKGFGH;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
