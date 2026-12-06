using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONFFEJMOIKD
{
	private uint LNELHJPOFHG;

	private KLIKAKFHHHP MOJLCOFCJMD;

	private List<MJHJCPICCOD> FEGDPOPOCHA = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild FAHNHJHIINI;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform ICGEFHIAJDD;

	private Text MIFDJNKHAEC;

	private UIReplaceSkin KGDMEIBPBOG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FAHNHJHIINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReward");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ICGEFHIAJDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RankNow");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		KGDMEIBPBOG = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossRankRewardItem");
	}

	public ONFFEJMOIKD(Transform NMMILDIJDLE, ScrollListChild BKBECJGLENL, uint BBADBPKMNDA)
	{
		Transform iIHMKDNGOAA = Object.Instantiate(BKBECJGLENL.childItem, NMMILDIJDLE);
		CABFAEFNFJI(iIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		MOJLCOFCJMD = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(LNELHJPOFHG);
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, KGDMEIBPBOG);
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in FEGDPOPOCHA)
		{
			item.MHEEICBDOEE();
		}
		FEGDPOPOCHA.Clear();
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK);
		}
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		ECDKGCALJHN dataById = LKPKEOCIFAI.CKKLEAFHALF.GetDataById(JJDBINEHHEK);
		if (dataById == null)
		{
			return;
		}
		MIFDJNKHAEC.text = dataById.HPHDIBDIACK.EFBNCCHMFCE;
		uint pHFMKPIMANB = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		List<KeyValuePair<uint, uint>> list = BNDNAEHHCIL.JMCPBFLOLHH(JJDBINEHHEK, pHFMKPIMANB);
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in list)
		{
			uint key = item.Key;
			uint value = item.Value;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(key);
			if (oIJFLKHENML != null)
			{
				MJHJCPICCOD mJHJCPICCOD;
				if (num >= FEGDPOPOCHA.Count)
				{
					mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
					FEGDPOPOCHA.Add(mJHJCPICCOD);
				}
				else
				{
					mJHJCPICCOD = FEGDPOPOCHA.get_Item(num);
				}
				mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML, (int)value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
		}
		for (int i = num; i < FEGDPOPOCHA.Count; i++)
		{
			FEGDPOPOCHA.get_Item(i).HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM.FKJBGJONBJD != null)
		{
			uint lLHOLOLDGHL = Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM.FKJBGJONBJD.IILPPJKCLIO;
			uint aGMECIEFKJB = Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM.AGMECIEFKJB;
			uint num2 = BNDNAEHHCIL.GKHLFIOMBDL(LNELHJPOFHG, lLHOLOLDGHL, aGMECIEFKJB);
			ICGEFHIAJDD.KJKHOEOBEPE(num2 == JJDBINEHHEK);
		}
		else
		{
			ICGEFHIAJDD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
