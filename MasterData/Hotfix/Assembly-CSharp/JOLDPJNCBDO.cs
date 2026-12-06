using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JOLDPJNCBDO : EJFAGBGLCJM
{
	private HashSet<uint> OOIKCDFMLPB = new HashSet<uint>();

	private List<uint> DDGMBDDADPD = new List<uint>();

	private List<MJHJCPICCOD> LMONCBPPNJA = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild PPOCIDJDMMH;

	private Text ALECGJNLLNK;

	private RectTransform ABDALNLHEPI;

	private Text IMKIHMAHPHJ;

	protected void HDBBNFKFCEL()
	{
		OOIKCDFMLPB.Clear();
		if (HJPAABGGOED == OCIEHHIFJED.FriendReward)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360074);
			{
				foreach (uint key in LKPKEOCIFAI.EKBDJOKEDPG.EIDBJEFCDGJ.Keys)
				{
					RepeatedField<int> repeatedField = HOMJKCMHFCE.OMFPOKKFHHO(key).JJJJFNFNCAI;
					foreach (string item in LKPKEOCIFAI.CBMCJNAHDEL.GetDataById(repeatedField[0]).FJOHFBDLKDH)
					{
						string[] array = item.Split(':');
						if (array.Length != 0)
						{
							uint.TryParse(array[0], out var result);
							OOIKCDFMLPB.Add(result);
						}
					}
				}
				return;
			}
		}
		if (HJPAABGGOED == OCIEHHIFJED.DailyQuest)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360071);
			{
				foreach (CANGFAFCLFG item2 in Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO())
				{
					foreach (uint key2 in item2.EMPMEEGDDMO.Keys)
					{
						OOIKCDFMLPB.Add(key2);
					}
				}
				return;
			}
		}
		if (HJPAABGGOED == OCIEHHIFJED.ControlRoom)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360068);
			{
				foreach (MEGDEMDPCHF item3 in LKPKEOCIFAI.OFJCGHAMNCD.GetList())
				{
					foreach (uint item4 in item3.MDMJNGBLCKM.OMLJOLDNBOE)
					{
						OOIKCDFMLPB.Add(item4);
					}
				}
				return;
			}
		}
		if (HJPAABGGOED == OCIEHHIFJED.GuildReward)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(390137);
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.OLHCEDOOEKK)
			{
				return;
			}
			List<KEKJOAGEEFA> list = LKPKEOCIFAI.HIMDGPCLKID.GetList();
			foreach (BBKEDJFEDDH item5 in LKPKEOCIFAI.DCNJCPPIJHJ.GetList())
			{
				foreach (uint item6 in item5.AGIAEBKPEIM.OMLJOLDNBOE)
				{
					OOIKCDFMLPB.Add(item6);
				}
			}
			{
				foreach (KEKJOAGEEFA item7 in list)
				{
					foreach (uint item8 in item7.AGIAEBKPEIM.OMLJOLDNBOE)
					{
						OOIKCDFMLPB.Add(item8);
					}
				}
				return;
			}
		}
		if (HJPAABGGOED == OCIEHHIFJED.GuildQuest)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(390113);
			DHEFFNPAPKL dataById = LKPKEOCIFAI.HFDKJKIIHHK.GetDataById(Singleton<BGOLELMCJCK>.Instance.BJJDGJBHGNC);
			if (dataById != null)
			{
				JHCFGJPMEPJ jHCFGJPMEPJ = dataById.LDNHJOFIGAJ;
				for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
				{
					OOIKCDFMLPB.Add(jHCFGJPMEPJ.OMLJOLDNBOE[i]);
				}
			}
			{
				foreach (KeyValuePair<uint, uint> item9 in LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.CBLHHMLLKCE).GEHGMPEGIGK)
				{
					OOIKCDFMLPB.Add(item9.Key);
				}
				return;
			}
		}
		if (HJPAABGGOED == OCIEHHIFJED.PVP)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360007);
			for (int j = 0; j < LKPKEOCIFAI.MPNKBMMMJNL.Count; j++)
			{
				JJNELFBHIEG jJNELFBHIEG = LKPKEOCIFAI.MPNKBMMMJNL[j];
				for (int k = 0; k < jJNELFBHIEG.BAAFFGEDLBK.OMLJOLDNBOE.Count; k++)
				{
					OOIKCDFMLPB.Add(jJNELFBHIEG.BAAFFGEDLBK.OMLJOLDNBOE[k]);
				}
			}
			return;
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360007);
		HNOIJIAPLAD hNOIJIAPLAD = null;
		hNOIJIAPLAD = ((HJPAABGGOED != OCIEHHIFJED.SimCombatHard) ? (AIJJBOECABH as LHALAKNOKCJ)?.GNICACKNPHJ() : (AIJJBOECABH as LNDIKLLFKLM).GNICACKNPHJ());
		if (HJPAABGGOED == OCIEHHIFJED.ResourceCash)
		{
			OOIKCDFMLPB.Add(2u);
		}
		if (hNOIJIAPLAD == null)
		{
			return;
		}
		MapField<uint, uint> mapField = hNOIJIAPLAD.POADAGNMMJL;
		if (mapField.Count > 0)
		{
			List<uint> list2 = mapField.Keys.ToList();
			for (int l = 0; l < list2.Count; l++)
			{
				OOIKCDFMLPB.Add(list2.get_Item(l));
			}
		}
		if (hNOIJIAPLAD.GOLBJICPKEE != 0)
		{
			OOIKCDFMLPB.Add(200u);
		}
	}

	public override void DBBPPHOCLEC()
	{
		if (!DNFPOEHOKEL.Contains(HJPAABGGOED))
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		if (HJPAABGGOED == OCIEHHIFJED.ControlRoom)
		{
			long count = LKPKEOCIFAI.OFJCGHAMNCD.Count;
			uint num = LKPKEOCIFAI.OFJCGHAMNCD.GetDataByIndex((int)(count - 1)).KHBEHFPCPBH;
			int num2 = Singleton<MAIACLPCDLN>.Instance.ANAJPKPGNII;
			num2 = (int)Math.Min(num2, num);
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(360082, num2, num);
		}
		else
		{
			ALECGJNLLNK.text = "";
		}
		HDBBNFKFCEL();
		if (HJPAABGGOED == OCIEHHIFJED.GuildReward)
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
			ABDALNLHEPI.KJKHOEOBEPE(OOIKCDFMLPB.Count == 0);
			IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(390264);
		}
		else
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			AGHHMENBCAK(OOIKCDFMLPB.Count > 0);
		}
		BGLOMPPCOBC();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
	}

	public new void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	protected void BGLOMPPCOBC()
	{
		foreach (MJHJCPICCOD item in LMONCBPPNJA)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		DDGMBDDADPD.Clear();
		foreach (uint item2 in OOIKCDFMLPB)
		{
			DDGMBDDADPD.Add(item2);
		}
		DDGMBDDADPD.Sort((uint a, uint b) =>
		{
			_ = 5;
			/*Error near IL_0001: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
		for (int num = 0; num < DDGMBDDADPD.Count; num++)
		{
			if (LMONCBPPNJA.Count <= num)
			{
				LMONCBPPNJA.Add(new MJHJCPICCOD(PPOCIDJDMMH.GHHMGPGKEBD()));
			}
			LMONCBPPNJA.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: true);
			LMONCBPPNJA.get_Item(num).OEFDOBHINHI(DDGMBDDADPD.get_Item(num), 0, 0L);
		}
	}

	public JOLDPJNCBDO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceComp);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceCash);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceRam);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceWeaponExp);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceExp);
		DNFPOEHOKEL.Add(OCIEHHIFJED.PVP);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ControlRoom);
		DNFPOEHOKEL.Add(OCIEHHIFJED.GuildQuest);
		DNFPOEHOKEL.Add(OCIEHHIFJED.SimCombatHard);
		DNFPOEHOKEL.Add(OCIEHHIFJED.DailyQuest);
		DNFPOEHOKEL.Add(OCIEHHIFJED.FriendReward);
		DNFPOEHOKEL.Add(OCIEHHIFJED.GuildReward);
	}
}
