using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAHFOBEMLCF
{
	private BLNKNFCEFFF EKDNADNKOLI;

	private Action MMGCGLIOBKF;

	private List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GOOPBGDABOI;

	private Text ALECGJNLLNK;

	private ScrollListChild PDBBBKKLNBD;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private GFButton JIPGMNKEEDN;

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void FDJMCGKHNNP(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL.PDGJBGCPCDD())
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, MMGCGLIOBKF);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public void PKBKGFGNFBL(BLNKNFCEFFF EPMDFODHKLI, Action AOOCAPBLDKP)
	{
		EKDNADNKOLI = EPMDFODHKLI;
		MMGCGLIOBKF = AOOCAPBLDKP;
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.FitnessGame, EKDNADNKOLI.BGDKPFLMGCN);
		uint num2 = EKDNADNKOLI.HBKAGACFDJP;
		num = ((num > num2) ? num2 : num);
		string arg = ((num < num2) ? $"<color=#B7E652>{num}</color>" : num.ToString());
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802550), arg, num2);
		ALECGJNLLNK.text = EKDNADNKOLI.HFPGOMDKNJM.EFBNCCHMFCE + text;
		GOOPBGDABOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.FitnessGame, EKDNADNKOLI.BGDKPFLMGCN);
		List<uint> list = EKDNADNKOLI.KONGOGKNNGB.Keys.ToList();
		list.Sort();
		int num3 = 0;
		foreach (uint item in list)
		{
			if (num3 >= CANOAFMBLPC.Count)
			{
				Transform iIHMKDNGOAA = PDBBBKKLNBD.GHHMGPGKEBD();
				CANOAFMBLPC.Add(new MJHJCPICCOD(iIHMKDNGOAA));
			}
			MJHJCPICCOD mJHJCPICCOD = CANOAFMBLPC.get_Item(num3);
			mJHJCPICCOD.OEFDOBHINHI(item, (int)EKDNADNKOLI.KONGOGKNNGB[item], 0L);
			mJHJCPICCOD.FJMNGEOGJKF(pNJFNFMIEAA == PNJFNFMIEAA.Received);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			num3++;
		}
		for (int i = num3; i < CANOAFMBLPC.Count; i++)
		{
			CANOAFMBLPC.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		BPANIINPJPH.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		JIPGMNKEEDN.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		if (!Singleton<ELCLECKEIGP>.Instance.MBHIACBCHMG())
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.FitnessGame, EKDNADNKOLI.BGDKPFLMGCN, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL.PDGJBGCPCDD())
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, MMGCGLIOBKF);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GOOPBGDABOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PDBBBKKLNBD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardItem");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		JIPGMNKEEDN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Get");
	}

	public FAHFOBEMLCF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JIPGMNKEEDN.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			if (Singleton<ELCLECKEIGP>.Instance.MBHIACBCHMG())
			{
				Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.FitnessGame, EKDNADNKOLI.BGDKPFLMGCN, (int JDDALMNFPKL) =>
				{
					if (JDDALMNFPKL.PDGJBGCPCDD())
					{
						PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, MMGCGLIOBKF);
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
					}
				});
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
