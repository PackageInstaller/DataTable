using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKLJNOIDNMF
{
	public GACIPJJMPHF DKDKJPCNGFB;

	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>();

	private Action JMEHNNAJGPF;

	private uint FPFOLIDNJCA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GOOPBGDABOI;

	private Text ALECGJNLLNK;

	private ScrollListChild PDBBBKKLNBD;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private GFButton JIPGMNKEEDN;

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<ELCLECKEIGP>.Instance.EBLCDFNCHOG())
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, DKDKJPCNGFB.BGDKPFLMGCN, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				JMEHNNAJGPF?.Invoke();
			}
		});
	}

	[CompilerGenerated]
	private void OLCMCEFKCLL(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			JMEHNNAJGPF?.Invoke();
		}
	}

	public DKLJNOIDNMF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JIPGMNKEEDN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (Singleton<ELCLECKEIGP>.Instance.EBLCDFNCHOG())
			{
				Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, DKDKJPCNGFB.BGDKPFLMGCN, (int JDDALMNFPKL) =>
				{
					if (JDDALMNFPKL == -1000001)
					{
						JMEHNNAJGPF?.Invoke();
					}
				});
			}
		});
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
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

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(GACIPJJMPHF OMHKNCEOJCI, Action JJKNCOLEFOO = null)
	{
		DKDKJPCNGFB = OMHKNCEOJCI;
		JMEHNNAJGPF = JJKNCOLEFOO;
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, OMHKNCEOJCI.BGDKPFLMGCN);
		num = ((num > OMHKNCEOJCI.HBKAGACFDJP) ? OMHKNCEOJCI.HBKAGACFDJP : num);
		string arg = ((num < OMHKNCEOJCI.HBKAGACFDJP) ? $"<color=#B7E652>{num}</color>" : num.ToString());
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802550), arg, OMHKNCEOJCI.HBKAGACFDJP);
		ALECGJNLLNK.text = OMHKNCEOJCI.HFPGOMDKNJM.EFBNCCHMFCE + text;
		FPFOLIDNJCA = 0u;
		foreach (DLCKIJMFIAL item in Singleton<ELCLECKEIGP>.Instance.NFBEEBMJGGG)
		{
			if (item.OFKAECKPDPN.OLJNLKIMMFB == OMHKNCEOJCI.OLJNLKIMMFB)
			{
				FPFOLIDNJCA = item.OFKAECKPDPN.KOPEKKOAHAD;
				break;
			}
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(FPFOLIDNJCA, ignoreEmpty: true);
		if (dataById != null)
		{
			CLHFHGJABNF dataById2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN);
			if (dataById2 != null)
			{
				GOOPBGDABOI.sprite = APCFNMEIDEM.LJLKKMFHMAO("Img_LobbyButtGame_Name_" + dataById2.KDOFGHLOOCC);
			}
		}
		GOOPBGDABOI.KJKHOEOBEPE(FPFOLIDNJCA != 0);
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, OMHKNCEOJCI.BGDKPFLMGCN);
		List<uint> list = OMHKNCEOJCI.KONGOGKNNGB.Keys.ToList();
		list.Sort();
		foreach (MJHJCPICCOD item2 in ILGGFPCLDGM)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < ILGGFPCLDGM.Count)
			{
				mJHJCPICCOD = ILGGFPCLDGM.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(PDBBBKKLNBD.GHHMGPGKEBD());
				ILGGFPCLDGM.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), (int)OMHKNCEOJCI.KONGOGKNNGB[list.get_Item(i)], 0L);
			mJHJCPICCOD.FJMNGEOGJKF(pNJFNFMIEAA == PNJFNFMIEAA.Received);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		BPANIINPJPH.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		JIPGMNKEEDN.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
	}
}
