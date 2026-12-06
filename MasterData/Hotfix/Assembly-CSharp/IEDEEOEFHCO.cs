using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IEDEEOEFHCO : EJFAGBGLCJM
{
	private HashSet<uint> OOIKCDFMLPB = new HashSet<uint>();

	private List<uint> DDGMBDDADPD = new List<uint>();

	private List<MJHJCPICCOD> LMONCBPPNJA = new List<MJHJCPICCOD>();

	private List<EJLDPBHCAMJ> HMECPPMNFEK = new List<EJLDPBHCAMJ>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild PPOCIDJDMMH;

	private RectTransform DGMGLDAECHE;

	private RectTransform KFPGIIPCLKH;

	private RectTransform ABDALNLHEPI;

	private Text PCGBIFIJDPB;

	public new void MHEEICBDOEE()
	{
	}

	protected void BGLOMPPCOBC()
	{
		DDGMBDDADPD.Clear();
		foreach (uint item in OOIKCDFMLPB)
		{
			DDGMBDDADPD.Add(item);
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

	public IEDEEOEFHCO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KFPGIIPCLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < 5; i++)
		{
			EJLDPBHCAMJ eJLDPBHCAMJ = new EJLDPBHCAMJ(Object.Instantiate(KFPGIIPCLKH, KFPGIIPCLKH.parent));
			eJLDPBHCAMJ.AGHHMENBCAK(IDJOLHPECMD: true);
			HMECPPMNFEK.Add(eJLDPBHCAMJ);
		}
		DNFPOEHOKEL.Add(OCIEHHIFJED.ControlRoom);
		DNFPOEHOKEL.Add(OCIEHHIFJED.GuildReward);
		DNFPOEHOKEL.Add(OCIEHHIFJED.DailyQuest);
		DNFPOEHOKEL.Add(OCIEHHIFJED.FriendReward);
	}

	public override void DBBPPHOCLEC()
	{
		if (!DNFPOEHOKEL.Contains(HJPAABGGOED))
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		DGMGLDAECHE.KJKHOEOBEPE(HJPAABGGOED == OCIEHHIFJED.ControlRoom);
		if (HJPAABGGOED == OCIEHHIFJED.ControlRoom)
		{
			int num = 0;
			foreach (EJLDPBHCAMJ item in HMECPPMNFEK)
			{
				item.PKBKGFGNFBL(null);
			}
			List<GJGNLALBAMG> list = Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA;
			for (int i = 0; i < 10; i++)
			{
				if (list.Count > i && list.get_Item(i).AJIKNEKEDEB != null)
				{
					HMECPPMNFEK.get_Item(num).PKBKGFGNFBL(list.get_Item(i));
					num++;
				}
			}
		}
		HDBBNFKFCEL();
		if (OOIKCDFMLPB.Count <= 0 && HJPAABGGOED == OCIEHHIFJED.ControlRoom)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			AGHHMENBCAK(IDJOLHPECMD: true);
			PCGBIFIJDPB.text = HOMJKCMHFCE.OEFJKLGKDEC(360069);
			PPOCIDJDMMH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			AGHHMENBCAK(OOIKCDFMLPB.Count > 0);
			PPOCIDJDMMH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		BGLOMPPCOBC();
	}

	protected void HDBBNFKFCEL()
	{
		foreach (MJHJCPICCOD item in LMONCBPPNJA)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		OOIKCDFMLPB.Clear();
		if (HJPAABGGOED == OCIEHHIFJED.FriendReward)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360073);
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.ACLCABNIBIL;
			OOIKCDFMLPB.Add(repeatedField[0]);
			return;
		}
		if (HJPAABGGOED == OCIEHHIFJED.DailyQuest)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360070);
			{
				foreach (BADCBGPKNCM item2 in Singleton<MGPGAIFINMN>.Instance.GGNKEKKJFPH())
				{
					foreach (uint key in item2.MKEOLDGOINF.Keys)
					{
						OOIKCDFMLPB.Add(key);
					}
				}
				return;
			}
		}
		if (HJPAABGGOED == OCIEHHIFJED.GuildReward)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(396037);
			{
				foreach (MADPBNNGJHL item3 in LKPKEOCIFAI.CBOFGDAIMPP.GetList())
				{
					foreach (uint item4 in item3.FDOIOMELPJK.OMLJOLDNBOE)
					{
						OOIKCDFMLPB.Add(item4);
					}
					foreach (uint item5 in item3.KNAPPOIOCJC.OMLJOLDNBOE)
					{
						OOIKCDFMLPB.Add(item5);
					}
					foreach (uint item6 in item3.BEHIDLJNABC.OMLJOLDNBOE)
					{
						OOIKCDFMLPB.Add(item6);
					}
				}
				return;
			}
		}
		if (HJPAABGGOED != OCIEHHIFJED.ControlRoom)
		{
			return;
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(360067);
		foreach (GJGNLALBAMG item7 in Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA)
		{
			if (!item7.ANCLLGMIGPE)
			{
				continue;
			}
			JHCFGJPMEPJ jHCFGJPMEPJ = new JHCFGJPMEPJ(item7.CHMEIGMIDOF.INIJCFJPPFG);
			MapField<uint, uint> mapField = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.BPGLKMJMMJL;
			foreach (uint item8 in jHCFGJPMEPJ.OMLJOLDNBOE)
			{
				OOIKCDFMLPB.Add(item8);
			}
			foreach (uint key2 in mapField.Keys)
			{
				OOIKCDFMLPB.Add(key2);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		DGMGLDAECHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrLayout");
		KFPGIIPCLKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DispatchItem");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		PCGBIFIJDPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextEmpty");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
