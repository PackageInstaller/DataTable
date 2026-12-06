using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class EHAPLDGKHJE : EJFAGBGLCJM
{
	private List<KFHBBABMAGP> LMONCBPPNJA = new List<KFHBBABMAGP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild COJOFOCAAJL;

	public EHAPLDGKHJE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		for (int i = 0; i < 3; i++)
		{
			LMONCBPPNJA.Add(new KFHBBABMAGP(COJOFOCAAJL.GHHMGPGKEBD()));
			LMONCBPPNJA.get_Item(i).PFCMEJCNCJO(this, i);
		}
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceComp);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceCash);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceRam);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceWeaponExp);
		DNFPOEHOKEL.Add(OCIEHHIFJED.ResourceExp);
		DNFPOEHOKEL.Add(OCIEHHIFJED.GuildBattle);
		DNFPOEHOKEL.Add(OCIEHHIFJED.PVP);
		DNFPOEHOKEL.Add(OCIEHHIFJED.SimCombatHard);
	}

	public new void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JNBLPODKANF(int HOEJHMHCHHJ, int IHCHOJFOAAJ)
	{
		if (HJPAABGGOED == OCIEHHIFJED.PVP)
		{
			if (HOEJHMHCHHJ == 0)
			{
				if (AMNLAPCHKLM.CHKKFHNDLNA == null)
				{
					AMNLAPCHKLM.CHKKFHNDLNA = new OFAAPLHFEKM();
				}
				AMNLAPCHKLM.CHKKFHNDLNA.OFOMKEHBOKB = (uint)IHCHOJFOAAJ;
			}
			if (HOEJHMHCHHJ == 1)
			{
				AMNLAPCHKLM.DLNMMODBIIJ = (uint)IHCHOJFOAAJ;
			}
			Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
		}
		else if (HJPAABGGOED == OCIEHHIFJED.GuildBattle)
		{
			if (AMNLAPCHKLM.BKENNDJMADP == null)
			{
				AMNLAPCHKLM.BKENNDJMADP = new IMJKHGDIEMO();
				AMNLAPCHKLM.BKENNDJMADP.LLEGOJJGBKK = true;
				AMNLAPCHKLM.BKENNDJMADP.JOFKANPGNHN = 43u;
			}
			if (HOEJHMHCHHJ == 0)
			{
				AMNLAPCHKLM.BKENNDJMADP.JOFKANPGNHN = (uint)IHCHOJFOAAJ;
			}
			if (HOEJHMHCHHJ == 1)
			{
				AMNLAPCHKLM.DLNMMODBIIJ = (uint)IHCHOJFOAAJ;
			}
			if (HOEJHMHCHHJ == 2)
			{
				AMNLAPCHKLM.BKENNDJMADP.LLEGOJJGBKK = IHCHOJFOAAJ == 1;
			}
			Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
		}
		else if (HJPAABGGOED == OCIEHHIFJED.ResourceComp)
		{
			if (HOEJHMHCHHJ == 0)
			{
				AMNLAPCHKLM.JEACPPPFBFN.LGMKIGJKIKE = (uint)IHCHOJFOAAJ;
			}
			if (HOEJHMHCHHJ == 2)
			{
				AMNLAPCHKLM.NLCEOGLCJCH = (uint)IHCHOJFOAAJ;
			}
			Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
			if (HOEJHMHCHHJ == 2 && IHCHOJFOAAJ == 0)
			{
				FOLKDAPDNON(2);
			}
		}
		else
		{
			if (HOEJHMHCHHJ == 0)
			{
				AMNLAPCHKLM.NLCEOGLCJCH = (uint)IHCHOJFOAAJ;
			}
			Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
			if (HOEJHMHCHHJ == 0 && IHCHOJFOAAJ == 0)
			{
				FOLKDAPDNON(0);
			}
		}
		NENGOOHEDMN.CPJBEGADIPP();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		COJOFOCAAJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC");
	}

	[CompilerGenerated]
	private void FJGHPPPAGJN(int LMOJOLOLOCJ)
	{
		AMNLAPCHKLM.JEACPPPFBFN.DOHLBIOGOFE = (uint)LMOJOLOLOCJ;
		Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
		NENGOOHEDMN.CPJBEGADIPP();
	}

	public void FOLKDAPDNON(int HOEJHMHCHHJ)
	{
		if (HJPAABGGOED == OCIEHHIFJED.ResourceComp)
		{
			if (HOEJHMHCHHJ == 1)
			{
				List<OBNDPEFMLBD> list = Singleton<KILGDGPEMBF>.Instance.PDDFAEPPAPA(AMNLAPCHKLM.JEACPPPFBFN.LGMKIGJKIKE);
				ANCMFFHOLOH lCHDHKPOFMB = new ANCMFFHOLOH
				{
					BJHIGAPDGBP = list.get_Item(0).IHCHOJFOAAJ,
					AOFAFPJLPLK = (int LMOJOLOLOCJ) =>
					{
						AMNLAPCHKLM.JEACPPPFBFN.DOHLBIOGOFE = (uint)LMOJOLOLOCJ;
						Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(HJPAABGGOED);
						NENGOOHEDMN.CPJBEGADIPP();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatWeaponModWishDialog, lCHDHKPOFMB);
			}
			if (HOEJHMHCHHJ == 2)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAFKAssistantConsumptionDialog, HJPAABGGOED);
			}
		}
		else if (HOEJHMHCHHJ == 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAFKAssistantConsumptionDialog, HJPAABGGOED);
		}
	}

	public override void DBBPPHOCLEC()
	{
		AGHHMENBCAK(DNFPOEHOKEL.Contains(HJPAABGGOED));
		int num = (int)Mathf.Max(1f, AMNLAPCHKLM.DLNMMODBIIJ);
		if (HJPAABGGOED == OCIEHHIFJED.PVP)
		{
			AGHFFAOLCJC(2);
			Dictionary<int, string> oODNDJLEFAD = new Dictionary<int, string>
			{
				{
					0,
					HOMJKCMHFCE.OEFJKLGKDEC(360006)
				},
				{
					1,
					HOMJKCMHFCE.OEFJKLGKDEC(360005)
				},
				{
					2,
					HOMJKCMHFCE.OEFJKLGKDEC(360059)
				}
			};
			LMONCBPPNJA.get_Item(0).ANFGKPAMOPH(HOMJKCMHFCE.OEFJKLGKDEC(360003), oODNDJLEFAD, (int)((AMNLAPCHKLM.CHKKFHNDLNA != null) ? AMNLAPCHKLM.CHKKFHNDLNA.OFOMKEHBOKB : 0));
			int num2 = BNGMAKOMKFF.NJCMLCPDGMK(102u);
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			for (int i = 1; i <= num2; i++)
			{
				dictionary.Add(i, i.ToString());
			}
			LMONCBPPNJA.get_Item(1).ANFGKPAMOPH(HOMJKCMHFCE.OEFJKLGKDEC(360004), dictionary, num);
		}
		else if (HJPAABGGOED == OCIEHHIFJED.GuildBattle)
		{
			AGHFFAOLCJC(3);
			bool flag = AMNLAPCHKLM.BKENNDJMADP != null && AMNLAPCHKLM.BKENNDJMADP.JOFKANPGNHN == 44;
			Dictionary<int, string> dictionary2 = new Dictionary<int, string> { 
			{
				43,
				HOMJKCMHFCE.OEFJKLGKDEC(360043)
			} };
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(19001u))
			{
				dictionary2.Add(44, HOMJKCMHFCE.OEFJKLGKDEC(360044));
			}
			LMONCBPPNJA.get_Item(0).ANFGKPAMOPH(HOMJKCMHFCE.OEFJKLGKDEC(360042), dictionary2, flag ? 44 : 43);
			Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
			for (int j = 1; j <= 2; j++)
			{
				dictionary3.Add(j, j.ToString());
			}
			LMONCBPPNJA.get_Item(1).ANFGKPAMOPH(HOMJKCMHFCE.OEFJKLGKDEC(360029), dictionary3, num);
			bool flag2 = AMNLAPCHKLM.BKENNDJMADP == null || AMNLAPCHKLM.BKENNDJMADP.LLEGOJJGBKK;
			Dictionary<int, string> dictionary4 = new Dictionary<int, string>();
			dictionary4.Add(1, HOMJKCMHFCE.OEFJKLGKDEC(360084));
			dictionary4.Add(0, HOMJKCMHFCE.OEFJKLGKDEC(360085));
			LMONCBPPNJA.get_Item(2).ANFGKPAMOPH(HOMJKCMHFCE.OEFJKLGKDEC(360083), dictionary4, flag2 ? 1 : 0);
		}
		else if (HJPAABGGOED == OCIEHHIFJED.ResourceComp)
		{
			AGHFFAOLCJC(3);
			Dictionary<int, string> dictionary5 = new Dictionary<int, string>();
			List<int> list = new List<int>();
			foreach (uint item2 in LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(41L).LGMKIGJKIKE)
			{
				CPCBPKGPFOG dataById = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(item2);
				dictionary5.Add((int)dataById.BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(dataById.CBLNILEIJLA));
			}
			if (Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL() != 0)
			{
				uint item = Singleton<CPODIFCBKBB>.Instance.LKHAOEKNNFK(out var _);
				list.Add((int)item);
			}
			LMONCBPPNJA.get_Item(0).ANFGKPAMOPH(HOMJKCMHFCE.OEFJKLGKDEC(360079), dictionary5, (int)AMNLAPCHKLM.JEACPPPFBFN.LGMKIGJKIKE, list);
			LKPKEOCIFAI.BHEBNFEPJCF.ForcePreLoadAll();
			foreach (CENFLCBEMEH item3 in LKPKEOCIFAI.BHEBNFEPJCF.GetList())
			{
				if (item3.HFOPLGPBFOI == AMNLAPCHKLM.JEACPPPFBFN.DOHLBIOGOFE)
				{
					MNBCNOONEKO dataById2 = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(item3.DGOKKNPPEGN);
					LMONCBPPNJA.get_Item(1).DDEMMBLFBPB(HOMJKCMHFCE.OEFJKLGKDEC(360080), JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM));
					break;
				}
			}
			string lKMNBCLNBCF = ((AMNLAPCHKLM.NLCEOGLCJCH != 0) ? HOMJKCMHFCE.OEFJKLGKDEC(360051) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(360052), num));
			LMONCBPPNJA.get_Item(2).DDEMMBLFBPB(HOMJKCMHFCE.OEFJKLGKDEC(360027), lKMNBCLNBCF);
		}
		else
		{
			AGHFFAOLCJC(1);
			string lKMNBCLNBCF2 = ((AMNLAPCHKLM.NLCEOGLCJCH != 0) ? HOMJKCMHFCE.OEFJKLGKDEC(360051) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(360052), num));
			LMONCBPPNJA.get_Item(0).DDEMMBLFBPB(HOMJKCMHFCE.OEFJKLGKDEC(360027), lKMNBCLNBCF2);
		}
	}

	private void AGHFFAOLCJC(int INBEPFFJIJG)
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).AGHHMENBCAK(i < INBEPFFJIJG);
		}
	}
}
