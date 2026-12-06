using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class PJMOLOHOKKN : global::IBIHIBBAFBC<NIKMKOBNCJD.PMKBABBEOLF, MILDNKNFHDD>, KIGECPKDJKK
{
	private class NBNHIOHACGG
	{
		private Transform NIMMFOPDCAG;

		public NBNHIOHACGG(Transform IIHMKDNGOAA)
		{
			NIMMFOPDCAG = IIHMKDNGOAA.GetChild(1);
		}

		public void LPPAJJGAGKC(bool KNEJDHGPNOO)
		{
			NIMMFOPDCAG.gameObject.SetActive(KNEJDHGPNOO);
		}
	}

	[CompilerGenerated]
	private sealed class KGNPPMNACHH
	{
		public string str;

		public KGNPPMNACHH()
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

		internal void FCGLEKBHLPH(object o)
		{
			PDOCNHDPILG.LMKOMGKCLJH(str);
		}
	}

	private static readonly int HBPBJFCBMGG = Animator.StringToHash("Bool");

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private const string PIGPCANKEJF = "{0}InfoComplete";

	private NIBLCCJPCGH AOHPEPFBHNM;

	private NIKMKOBNCJD LCHJEOPGGJH;

	private List<NBNHIOHACGG> CBAFNLDEDFI = new List<NBNHIOHACGG>(3);

	private void BLNADMDHGNK()
	{
		GJMKAIIMBJG();
		if (PNOCAGFGFKB.BHJMNHPMLHE())
		{
			uint num = EDHAMJHELMD.IMEHFOJFKKB.KHFHFEAMABC();
			if (CBAFNLDEDFI.Count != EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD)
			{
				for (int i = CBAFNLDEDFI.Count; i < EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD; i++)
				{
					NBNHIOHACGG item = new NBNHIOHACGG(AJEIKDPGGEK.KEEDGEOLHLF.JBJILGPFMHJ());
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
		AJEIKDPGGEK.FBGAJDMFIEB.gameObject.SetActive(!flag && NEEBPPIPBBP.FHONBALIKOL.KIBCPEMIPII > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		AJEIKDPGGEK.APKMODOBDAM.GMBABDPHHIL(NEEBPPIPBBP.FHONBALIKOL.KIBCPEMIPII);
		AJEIKDPGGEK.EIKAJBFHOLJ.KJKHOEOBEPE(EJJKNHGDALD.HONJFAEFAGK);
	}

	private void LDNHJOFIGAJ()
	{
	}

	public PJMOLOHOKKN(NIKMKOBNCJD DOOKDDOEPED)
	{
		LCHJEOPGGJH = DOOKDDOEPED;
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

	public override void HNPFKHLMMMD(NIKMKOBNCJD.PMKBABBEOLF DMLAAAJAFLL)
	{
		base.HNPFKHLMMMD(DMLAAAJAFLL);
		BLNADMDHGNK();
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		base.FALCDMCOLAO(KOIOGLNOFPH);
		MODICEEOPPK();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CPMCPDJBPBJ>(AFKDMDMGOAJ.MsgScDarkZoneSetWeeklyDifficulty, OLCGJLHOKKK);
		AJEIKDPGGEK.KEEDGEOLHLF.PNIJEOPHBEE();
	}

	public void CFHCDPHLFGL()
	{
		if (AOHPEPFBHNM != null && AOHPEPFBHNM.JFAKNMMMKPG)
		{
			KGNPPMNACHH CS_0024_003C_003E8__locals2 = new KGNPPMNACHH();
			int iPHIGCPAMGO = 240811;
			AOHPEPFBHNM.JFAKNMMMKPG = false;
			CS_0024_003C_003E8__locals2.str = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
			{
				PDOCNHDPILG.LMKOMGKCLJH(CS_0024_003C_003E8__locals2.str);
			});
		}
	}

	private void GJMKAIIMBJG()
	{
		NEEBPPIPBBP.FHONBALIKOL.IMEPAHJKDBN.TryGetValue(1u, out var _);
		NEEBPPIPBBP.FHONBALIKOL.JPLCCEAMKEF.TryGetValue(1u, out var _);
		NEEBPPIPBBP.FHONBALIKOL.IMEPAHJKDBN.TryGetValue(2u, out var value3);
		NEEBPPIPBBP.FHONBALIKOL.JPLCCEAMKEF.TryGetValue(2u, out var value4);
		AJEIKDPGGEK.PKCPIBKLOBC.text = $"<color=#68599F>{value3}</color>/{value4}";
		NEEBPPIPBBP.FHONBALIKOL.IMEPAHJKDBN.TryGetValue(3u, out var _);
		NEEBPPIPBBP.FHONBALIKOL.JPLCCEAMKEF.TryGetValue(3u, out var _);
	}

	public void NLAGBDOLLEK(uint DHIALHLNLFH)
	{
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(DHIALHLNLFH);
		if (dataById != null)
		{
			AJEIKDPGGEK.MOJIIMBADDB(dataById.MOLMKCBPIAH.EFBNCCHMFCE);
		}
	}

	private void ODECMFPJLIJ()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovSysQuestDialog, NEEBPPIPBBP.FHONBALIKOL);
	}

	private void MOPJMBJOKAI(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExplorePutPanel, NEEBPPIPBBP.FHONBALIKOL.KHDOMIMNGLK);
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

	private void MODICEEOPPK()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.LGOEHNGANKB, LDNHJOFIGAJ);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.EIKAJBFHOLJ, ODECMFPJLIJ);
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.CLBNEAHKKOF, CEMMAJJGOAA);
	}

	public override void KHKKOIACPJF(NIKMKOBNCJD.PMKBABBEOLF DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		AJEIKDPGGEK.DBGJIKMPGNC.GMBABDPHHIL(PLFFLBMABNE.IIJCIMDACOC());
		AOHPEPFBHNM = DMAIBPDOCDD.PFHNHIIOKBJ.ODCBCLAGCEA<NIBLCCJPCGH>();
		BKLNOBHICGJ();
		AJEIKDPGGEK.GNKMDMIOKIA.gameObject.SetActive(value: true);
		for (int i = 0; i < EDHAMJHELMD.IMEHFOJFKKB.PFCJGBCDGFD; i++)
		{
			NBNHIOHACGG item = new NBNHIOHACGG(AJEIKDPGGEK.KEEDGEOLHLF.JBJILGPFMHJ());
			CBAFNLDEDFI.Add(item);
		}
		BLNADMDHGNK();
	}

	private void BKLNOBHICGJ()
	{
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.LGOEHNGANKB, LDNHJOFIGAJ);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.EIKAJBFHOLJ, ODECMFPJLIJ);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.CLBNEAHKKOF, CEMMAJJGOAA);
	}

	private void CEMMAJJGOAA()
	{
		NKLLDOHAHLD lCHDHKPOFMB = NKLLDOHAHLD.KKODDOJLHMJ(NEEBPPIPBBP.FHONBALIKOL.BHCPLFPBBBL);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamPanel, lCHDHKPOFMB);
	}
}
