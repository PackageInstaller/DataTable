using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class AEHKKEFNDLB : global::LJMJMLDBAMD<JFIAGDEEAHJ.BCFDFDAPEEL, JMOFDEMNNGB>
{
	private class JDLCGLOMIJG
	{
		private Transform NIMMFOPDCAG;

		public void LPPAJJGAGKC(bool KNEJDHGPNOO)
		{
			NIMMFOPDCAG.gameObject.SetActive(KNEJDHGPNOO);
		}

		public JDLCGLOMIJG(Transform IIHMKDNGOAA)
		{
			NIMMFOPDCAG = IIHMKDNGOAA.GetChild(1);
		}
	}

	[CompilerGenerated]
	private sealed class LKICIMJMCLF
	{
		public string str;

		internal void FCGLEKBHLPH(object o)
		{
			PDOCNHDPILG.LMKOMGKCLJH(str);
		}

		public LKICIMJMCLF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class KDIDNIPOLNG
	{
		public NKLLDOHAHLD fleetPanelData;

		public KDIDNIPOLNG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void AINABHHMNBN(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamPanel, fleetPanelData);
		}
	}

	private static readonly int HBPBJFCBMGG = Animator.StringToHash("Bool");

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private const string PIGPCANKEJF = "{0}InfoComplete";

	private EJJKNHGDALD AOHPEPFBHNM;

	private JFIAGDEEAHJ LCHJEOPGGJH;

	private List<JDLCGLOMIJG> CBAFNLDEDFI = new List<JDLCGLOMIJG>(3);

	private void LPIEOEAHMAG()
	{
		if (EJJKNHGDALD.JDEFNCDHDNM)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTalentPanel);
			PlayerPrefs.SetInt(EJJKNHGDALD.EGPFCOIDCGO, 1);
			return;
		}
		IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(EJJKNHGDALD.DPDDFKOJNKM);
		if (dataById != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0} 没有找到配置", EJJKNHGDALD.DPDDFKOJNKM);
		}
	}

	private void LCBPOKGAAGB()
	{
		if (NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC != KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			AJEIKDPGGEK.KECKIJHFKCI.text = IALIFPILDMA();
			switch (NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC)
			{
			case KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Easy:
			{
				Sprite iFECOKPIPNB3 = APCFNMEIDEM.CHNJLLGEHFO("Img_DarkzoneExploreMainPanel_Difficulty_1");
				AGAKLCLLJEN.JCDBOJLIDBB(AJEIKDPGGEK.NOKBBHCOGNM, iFECOKPIPNB3);
				break;
			}
			case KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Normal:
			{
				Sprite iFECOKPIPNB2 = APCFNMEIDEM.CHNJLLGEHFO("Img_DarkzoneExploreMainPanel_Difficulty_2");
				AGAKLCLLJEN.JCDBOJLIDBB(AJEIKDPGGEK.NOKBBHCOGNM, iFECOKPIPNB2);
				break;
			}
			case KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Hard:
			{
				Sprite iFECOKPIPNB = APCFNMEIDEM.CHNJLLGEHFO("Img_DarkzoneExploreMainPanel_Difficulty_3");
				AGAKLCLLJEN.JCDBOJLIDBB(AJEIKDPGGEK.NOKBBHCOGNM, iFECOKPIPNB);
				break;
			}
			}
		}
	}

	public override void KHKKOIACPJF(JFIAGDEEAHJ.BCFDFDAPEEL DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		AJEIKDPGGEK.DBGJIKMPGNC.GMBABDPHHIL(PLFFLBMABNE.IIJCIMDACOC());
		AJEIKDPGGEK.BLOOEGLPLMI.KJKHOEOBEPE(KDOPFCJLLKE.BFMHOFDBAFJ(AIDCPJEOOBB.AutoDismantleModDarkzone));
		AOHPEPFBHNM = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		BKLNOBHICGJ();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CPMCPDJBPBJ>(AFKDMDMGOAJ.MsgScDarkZoneSetWeeklyDifficulty, OLCGJLHOKKK);
		if (Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.Count == 0)
		{
			Singleton<GKIBAODEDHB>.Instance.LICBGBJFOBC();
		}
		if (PNOCAGFGFKB.BHJMNHPMLHE())
		{
			AJEIKDPGGEK.GNKMDMIOKIA.gameObject.SetActive(value: true);
			for (int i = 0; i < EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD; i++)
			{
				JDLCGLOMIJG item = new JDLCGLOMIJG(AJEIKDPGGEK.KEEDGEOLHLF.JBJILGPFMHJ());
				CBAFNLDEDFI.Add(item);
			}
		}
		BLNADMDHGNK();
	}

	public AEHKKEFNDLB(JFIAGDEEAHJ DOOKDDOEPED)
	{
		LCHJEOPGGJH = DOOKDDOEPED;
	}

	private void FALKPCDIJID()
	{
		BJEBBGNLDJK.EDIEBBCPGDG lCHDHKPOFMB = new BJEBBGNLDJK.EDIEBBCPGDG(NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreSelDifficultyDialog, lCHDHKPOFMB);
	}

	private void ANAGCLGKIFA()
	{
		if (NEEBPPIPBBP.FHONBALIKOL.OJNLBIBFPPD >= 100f)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(240313));
		}
		else
		{
			Singleton<GKIBAODEDHB>.Instance.LICBGBJFOBC(MOPJMBJOKAI);
		}
	}

	public override void HNPFKHLMMMD(JFIAGDEEAHJ.BCFDFDAPEEL DMLAAAJAFLL)
	{
		base.HNPFKHLMMMD(DMLAAAJAFLL);
		BLNADMDHGNK();
	}

	private string IALIFPILDMA()
	{
		return LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC).MOLMKCBPIAH.EFBNCCHMFCE;
	}

	private void MOPJMBJOKAI(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExplorePutPanel, NEEBPPIPBBP.FHONBALIKOL.KHDOMIMNGLK);
		}
	}

	private void MODICEEOPPK()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.LGOEHNGANKB, LDNHJOFIGAJ);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.CMILKNCHINC, FALKPCDIJID);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.CLBNEAHKKOF, CEMMAJJGOAA);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.HOIHEDLCLBL, LPIEOEAHMAG);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.EIKAJBFHOLJ, ODECMFPJLIJ);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.KJDJOLEKNMP, ANAGCLGKIFA);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.CMCOFKBEPBN, EIHHNOEONBK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HHHELBLCCEO>(AFKDMDMGOAJ.MsgScDarkZoneGetContract, DHCPIDFPLLO);
	}

	private void DHCPIDFPLLO(HHHELBLCCEO BPNAMLNEDMJ)
	{
		AJEIKDPGGEK.KILPOOAHJOH.gameObject.SetActive(EJJKNHGDALD.IFDONNGMDAB);
	}

	private void OLCGJLHOKKK(CPMCPDJBPBJ CBJNHMPKKCN)
	{
		DMAIBPDOCDD.IDLJLMKJJJA.DGNOIAMIIEE<EJJKNHGDALD>().OOPNGJGFFJC(CBJNHMPKKCN.MMDABBJGEAC);
		if (!CBJNHMPKKCN.MMDABBJGEAC.Equals(NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC))
		{
			NEEBPPIPBBP.FHONBALIKOL.HJJBHOFFPPM(CBJNHMPKKCN.MMDABBJGEAC);
			LCHJEOPGGJH.CPDJGDLPEBI.SetBool(GGKJCGLJEKO, value: true);
		}
		BLNADMDHGNK();
	}

	private void EIHHNOEONBK()
	{
		KDOPFCJLLKE.AFALAMAANEE(AIDCPJEOOBB.AutoDismantleModDarkzone);
		AJEIKDPGGEK.BLOOEGLPLMI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MEPFOFNKFPN.NHMMDPMDIAK lCHDHKPOFMB = new MEPFOFNKFPN.NHMMDPMDIAK
		{
			OBOGOAAHKME = AIDCPJEOOBB.AutoDismantleModDarkzone
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatComPartDialog, lCHDHKPOFMB);
	}

	public void CFHCDPHLFGL()
	{
		if (AOHPEPFBHNM != null && AOHPEPFBHNM.JFAKNMMMKPG)
		{
			LKICIMJMCLF CS_0024_003C_003E8__locals2 = new LKICIMJMCLF();
			int iPHIGCPAMGO = 240811;
			AOHPEPFBHNM.JFAKNMMMKPG = false;
			CS_0024_003C_003E8__locals2.str = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
			{
				PDOCNHDPILG.LMKOMGKCLJH(CS_0024_003C_003E8__locals2.str);
			});
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		base.FALCDMCOLAO(KOIOGLNOFPH);
		MODICEEOPPK();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CPMCPDJBPBJ>(AFKDMDMGOAJ.MsgScDarkZoneSetWeeklyDifficulty, OLCGJLHOKKK);
		AJEIKDPGGEK.KEEDGEOLHLF.PNIJEOPHBEE();
	}

	private void GJMKAIIMBJG()
	{
		NEEBPPIPBBP.FHONBALIKOL.IMEPAHJKDBN.TryGetValue(1u, out var value);
		NEEBPPIPBBP.FHONBALIKOL.JPLCCEAMKEF.TryGetValue(1u, out var value2);
		AJEIKDPGGEK.JJCJCCHOBHL.text = $"<color=#2C7C93>{value}</color>/{value2}";
		NEEBPPIPBBP.FHONBALIKOL.IMEPAHJKDBN.TryGetValue(2u, out var value3);
		NEEBPPIPBBP.FHONBALIKOL.JPLCCEAMKEF.TryGetValue(2u, out var value4);
		AJEIKDPGGEK.PKCPIBKLOBC.text = $"<color=#68599F>{value3}</color>/{value4}";
		NEEBPPIPBBP.FHONBALIKOL.IMEPAHJKDBN.TryGetValue(3u, out var value5);
		NEEBPPIPBBP.FHONBALIKOL.JPLCCEAMKEF.TryGetValue(3u, out var value6);
		AJEIKDPGGEK.LJJADJFKFKM.text = $"<color=#BF8710>{value5}</color>/{value6}";
	}

	private void BLNADMDHGNK()
	{
		LCBPOKGAAGB();
		AJEIKDPGGEK.KHDOMIMNGLK.text = $"Lv.{NEEBPPIPBBP.FHONBALIKOL.KHDOMIMNGLK}";
		AJEIKDPGGEK.EFIOENINICL.text = $"/{NEEBPPIPBBP.FHONBALIKOL.EFIOENINICL}";
		AJEIKDPGGEK.ILHKIKJJNFD.fillAmount = NEEBPPIPBBP.FHONBALIKOL.HGOAKGNCBKP;
		AJEIKDPGGEK.KAKOIKJEPLK.gameObject.SetActive(EJJKNHGDALD.PCDIPCMPDIF());
		GJMKAIIMBJG();
		if (PNOCAGFGFKB.BHJMNHPMLHE())
		{
			uint num = EDHAMJHELMD.IMEHFOJFKKB.KHFHFEAMABC();
			if (CBAFNLDEDFI.Count != EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD)
			{
				for (int i = CBAFNLDEDFI.Count; i < EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD; i++)
				{
					JDLCGLOMIJG item = new JDLCGLOMIJG(AJEIKDPGGEK.KEEDGEOLHLF.JBJILGPFMHJ());
					CBAFNLDEDFI.Add(item);
				}
			}
			for (int j = 0; j < EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD; j++)
			{
				CBAFNLDEDFI.get_Item(j)?.LPPAJJGAGKC(j < num);
			}
			if (num == EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD)
			{
				KLGADKHPDLJ();
			}
		}
		bool flag = NEEBPPIPBBP.FHONBALIKOL.OJNLBIBFPPD >= 100f;
		AJEIKDPGGEK.OPDLKGPNMEL.gameObject.SetActive(flag);
		AJEIKDPGGEK.FBGAJDMFIEB.gameObject.SetActive(!flag && NEEBPPIPBBP.FHONBALIKOL.KIBCPEMIPII > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		AJEIKDPGGEK.APKMODOBDAM.GMBABDPHHIL(NEEBPPIPBBP.FHONBALIKOL.KIBCPEMIPII);
		AJEIKDPGGEK.KILPOOAHJOH.gameObject.SetActive(EJJKNHGDALD.IFDONNGMDAB);
		AJEIKDPGGEK.PKFNGNINLIH.gameObject.SetActive(AOHPEPFBHNM.OGDJIMCAEFE());
		AJEIKDPGGEK.CHAFLJFKPPA.gameObject.SetActive(EJJKNHGDALD.AHHMOAKBLJP());
		AJEIKDPGGEK.HOIHEDLCLBL.GetComponent<Animator>().SetBool(HBPBJFCBMGG, EJJKNHGDALD.JDEFNCDHDNM);
		AJEIKDPGGEK.EIKAJBFHOLJ.KJKHOEOBEPE(EJJKNHGDALD.HONJFAEFAGK);
		IMFIFMDLEGP();
	}

	private void IMFIFMDLEGP()
	{
		int count = NEEBPPIPBBP.FHONBALIKOL.BKBOJJGDJMC.Count;
		int num = Enumerable.Count(NEEBPPIPBBP.FHONBALIKOL.BKBOJJGDJMC, (GFIFOILKABH questInfo) => questInfo.CHBHOPHEGHL);
		AJEIKDPGGEK.ILMBLEKAPLD.text = $"/{count}";
		AJEIKDPGGEK.OFJLKNFGIMH.text = num.ToString();
		AJEIKDPGGEK.EIKAJBFHOLJ.GetComponent<Animator>().SetBool("Bool", count == num);
	}

	private void CEMMAJJGOAA()
	{
		KDIDNIPOLNG CS_0024_003C_003E8__locals3 = new KDIDNIPOLNG();
		CS_0024_003C_003E8__locals3.fleetPanelData = NKLLDOHAHLD.OBLJKMINBBA(NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC);
		JFIAGDEEAHJ.CKKLHAOPHDE = 0;
		if (NEEBPPIPBBP.FHONBALIKOL.OJNLBIBFPPD >= 100f)
		{
			string arg = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC).MOLMKCBPIAH.EFBNCCHMFCE;
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240312), arg);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamPanel, CS_0024_003C_003E8__locals3.fleetPanelData);
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamPanel, CS_0024_003C_003E8__locals3.fleetPanelData);
		}
	}

	private unsafe void KLGADKHPDLJ()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/% 2)
		{
			if (/*Error near IL_000e: Stack underflow*/ == /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
			{
				if ((int)/*Error near IL_0013: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0011: Stack underflow*/))
				{
					if (/*Error near IL_0015: Stack underflow*/ == /*Error near IL_0015: Stack underflow*/)
					{
						if (/*Error near IL_0017: Stack underflow*/ >= /*Error near IL_0017: Stack underflow*/)
						{
							if ((int)/*Error near IL_001a: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0018: Stack underflow*/))
							{
								if (/*Error near IL_001f: Stack underflow*/ == /*Error near IL_001f: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								_ = 0.0007140664f;
								_ = 45;
								/*Error near IL_0026: Unknown opcode: 0xB2*/;
							}
							if (/*Error near IL_0051: Stack underflow*/ == /*Error near IL_0051: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0053: Stack underflow*/ != /*Error near IL_0053: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = 4;
							/*Error: End of method reached without returning.*/;
						}
						_ = /*Error near IL_0031: Stack underflow*// /*Error near IL_0031: Stack underflow*/;
						/*Error near IL_0031: ldarg 2 (out-of-bounds)*/;
						/*Error near IL_0032: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0053: Stack underflow*/ != *(byte*)checked((ulong)/*Error near IL_0050: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ <= /*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004a: Stack underflow*/ > /*Error near IL_004a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (float)/*Error near IL_004b: Stack underflow*/;
				/*Error near IL_004b: Unknown opcode: 0xAD*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ > /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0031: Stack underflow*/ <= /*Error near IL_002f: Stack underflow*/% /*Error near IL_002f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0031: ldarg 2 (out-of-bounds)*/;
			/*Error near IL_0032: Invalid branch target*/;
		}
		if (/*Error near IL_003f: Stack underflow*/ > /*Error near IL_003f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_003f: ldloc 211 (out-of-bounds)*/;
		/*Error near IL_0041: Invalid branch target*/;
	}

	private void LDNHJOFIGAJ()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreQuestRewardDialog, NEEBPPIPBBP.FHONBALIKOL.MMDABBJGEAC);
	}

	private void BKLNOBHICGJ()
	{
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.LGOEHNGANKB, LDNHJOFIGAJ);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.CMILKNCHINC, FALKPCDIJID);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.CLBNEAHKKOF, CEMMAJJGOAA);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.HOIHEDLCLBL, LPIEOEAHMAG);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.EIKAJBFHOLJ, ODECMFPJLIJ);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.KJDJOLEKNMP, ANAGCLGKIFA);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.CMCOFKBEPBN, EIHHNOEONBK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HHHELBLCCEO>(AFKDMDMGOAJ.MsgScDarkZoneGetContract, DHCPIDFPLLO);
	}

	private void ODECMFPJLIJ()
	{
		if (EJJKNHGDALD.HONJFAEFAGK)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreQuestDialog, NEEBPPIPBBP.FHONBALIKOL);
			return;
		}
		IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(EJJKNHGDALD.PBHMMCKPDMH);
		if (dataById != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0} 没有找到配置", EJJKNHGDALD.PBHMMCKPDMH);
		}
	}
}
