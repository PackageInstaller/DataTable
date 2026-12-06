using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NHKLCALAEGH
{
	public AGCFEGAAFHJ DKDKJPCNGFB;

	private List<MJHJCPICCOD> DIDPAHPCLOO = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DLOHGCHCJOH;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform INFGCFAKHBM;

	private Button NMLEDDFACCG;

	private RectTransform GKDDENBLEGI;

	private RectTransform LCJBOPKNICI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		INFGCFAKHBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnComplete");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
	}

	private void GKHIABNLNHG()
	{
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, DKDKJPCNGFB.IHCHOJFOAAJ);
		List<uint> list = DKDKJPCNGFB.EMPMEEGDDMO.Keys.ToList();
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < DIDPAHPCLOO.Count)
			{
				mJHJCPICCOD = DIDPAHPCLOO.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				DIDPAHPCLOO.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), (int)DKDKJPCNGFB.EMPMEEGDDMO[list.get_Item(i)], 0L);
			mJHJCPICCOD.FJMNGEOGJKF(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		}
		GKDDENBLEGI.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		INFGCFAKHBM.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
	}

	public void PKBKGFGNFBL(AGCFEGAAFHJ DMLAAAJAFLL)
	{
		DKDKJPCNGFB = DMLAAAJAFLL;
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, DMLAAAJAFLL.IHCHOJFOAAJ);
		DLOHGCHCJOH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803166), num, DMLAAAJAFLL.HBKAGACFDJP);
		LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
		GKHIABNLNHG();
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, DKDKJPCNGFB.IHCHOJFOAAJ, (int errCode) =>
		{
			if (errCode == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnPlantRewardRefresh, null, null);
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NHKLCALAEGH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NMLEDDFACCG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, DKDKJPCNGFB.IHCHOJFOAAJ, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnPlantRewardRefresh, null, null);
				}
			});
		});
	}

	public void MHEEICBDOEE()
	{
	}
}
