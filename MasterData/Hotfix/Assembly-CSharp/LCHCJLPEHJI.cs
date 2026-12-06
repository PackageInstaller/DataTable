using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class LCHCJLPEHJI : Singleton<LCHCJLPEHJI>
{
	[CompilerGenerated]
	private sealed class MIBHALBCIHN
	{
		public FIIHKPPPKLA chapterData;

		public LCHCJLPEHJI _003C_003E4__this;

		public MIBHALBCIHN()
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

		internal void FHIBCNODMHF(object x)
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= chapterData.PJGLDKEOBNI)
			{
				_003C_003E4__this.HEBMAIBMKEF();
				Singleton<MessageSystemEx>.Instance.SendMessage(1910u, null, chapterData.FJOHFBDLKDH[0]);
				_003C_003E4__this.NMOGGOGCFPJ.RemoveAt(0);
				_003C_003E4__this.BPKPNCAFNED();
			}
		}
	}

	private readonly Dictionary<EAOCDGOHLLM, AHEBENACDJF> FLMFKGLJACG = new Dictionary<EAOCDGOHLLM, AHEBENACDJF>();

	private AHEBENACDJF CBMCFJHICAJ;

	private List<GJMOCMIDCCI> FLLFAIHOOKO = new List<GJMOCMIDCCI>();

	private List<FIIHKPPPKLA> NMOGGOGCFPJ = new List<FIIHKPPPKLA>();

	private AJKNCHEJGEA NKGAGEIGCGF;

	private Dictionary<uint, int> HBGFCIGKDLI = new Dictionary<uint, int>
	{
		[1u] = 2,
		[2u] = 2,
		[3u] = 1
	};

	private static Dictionary<KGPJPBIOJOH, LODPNJFOIBN> FKMGEDNGMDL = new Dictionary<KGPJPBIOJOH, LODPNJFOIBN>
	{
		{
			KGPJPBIOJOH.LaiYa,
			LODPNJFOIBN.UIWinterActivityMainPanel
		},
		{
			KGPJPBIOJOH.Anniversary,
			LODPNJFOIBN.UIAnniversaryMainPanel
		},
		{
			KGPJPBIOJOH.KeLuKai,
			LODPNJFOIBN.UISummerActivityMainPanel
		},
		{
			KGPJPBIOJOH.Anniversary1st,
			LODPNJFOIBN.UIAnniversary1stMainPanel
		},
		{
			KGPJPBIOJOH.Summer2025os,
			LODPNJFOIBN.UISummerMainPanel
		},
		{
			KGPJPBIOJOH.Alva,
			LODPNJFOIBN.UIAlvaMainPanel
		},
		{
			KGPJPBIOJOH.LennaOverSea,
			LODPNJFOIBN.UILennaMainPanel
		},
		{
			KGPJPBIOJOH.Helen,
			LODPNJFOIBN.UIHelenMainPanel
		},
		{
			KGPJPBIOJOH.Anniversary2,
			LODPNJFOIBN.UIAnniversary2stMainPanel
		},
		{
			KGPJPBIOJOH.OTs14,
			LODPNJFOIBN.UIOTs14MainPanel
		},
		{
			KGPJPBIOJOH.Koleda,
			LODPNJFOIBN.UIKoledaMainPanel
		},
		{
			KGPJPBIOJOH.Agent,
			LODPNJFOIBN.UIAgentMainPanel
		}
	};

	private DALANANJKPD BNBKPBFONBE(uint KDABBICNPDJ)
	{
		DALANANJKPD result = null;
		for (int i = 0; i < LKPKEOCIFAI.FHBIFFBLIIF.Count; i++)
		{
			DALANANJKPD dALANANJKPD = LKPKEOCIFAI.FHBIFFBLIIF[i];
			for (int j = 0; j < dALANANJKPD.DJLAMPPNPGE.Count; j++)
			{
				if (dALANANJKPD.DJLAMPPNPGE[j] == KDABBICNPDJ && dALANANJKPD.DHKENHGHDHA == 1)
				{
					result = dALANANJKPD;
					break;
				}
			}
		}
		return result;
	}

	public List<GJMOCMIDCCI> ILMDMPDIOIO()
	{
		FLLFAIHOOKO.Clear();
		for (int i = 0; i < LKPKEOCIFAI.PIEAMNLKCIF.Count; i++)
		{
			GJMOCMIDCCI gJMOCMIDCCI = LKPKEOCIFAI.PIEAMNLKCIF[i];
			if (!gJMOCMIDCCI.POEDAONIJLD && (gJMOCMIDCCI.DEFHJKLNAAJ == 0 || IKCMPCMLOIO(gJMOCMIDCCI.DEFHJKLNAAJ) != null) && (gJMOCMIDCCI.IHCHOJFOAAJ != 4 || (!PHJINAIHFOK(1001) && !DCLLBKHHCDG())))
			{
				FLLFAIHOOKO.Add(gJMOCMIDCCI);
			}
		}
		if (FLLFAIHOOKO.Count > 1)
		{
			FLLFAIHOOKO.Sort((GJMOCMIDCCI x, GJMOCMIDCCI y) => x.LLHOLOLDGHL.CompareTo(y.LLHOLOLDGHL));
		}
		return FLLFAIHOOKO;
	}

	public bool PHJINAIHFOK(int OOFEBNNHGLJ)
	{
		GJNKHDLMOBD dataById = LKPKEOCIFAI.IBKLCKOALGM.GetDataById(OOFEBNNHGLJ);
		if (dataById == null)
		{
			return true;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num > dataById.OLFFCCHBKAN)
		{
			return num >= dataById.OLHCEDOOEKK;
		}
		return true;
	}

	public DALANANJKPD[] HCNCKMFNIHA()
	{
		List<DALANANJKPD> list = new List<DALANANJKPD>();
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RecentActivity))
		{
			return list.ToArray();
		}
		MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(5L);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num2, ignoreEmpty: true);
			if (num >= dataById2.PJGLDKEOBNI && num <= dataById2.DPNEGCDHJHI)
			{
				KCGABDGICPG dataById3 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById2.FJOHFBDLKDH[0]);
				if (LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById3.FNFIJGALEAC) != null && (num2 == dataById3.ADDDNOBGJDJ || (dataById3.ADDDNOBGJDJ == 0 && num2 == dataById3.JCBIJCJMMHJ)))
				{
					list.Add(BNBKPBFONBE(dataById2.FJOHFBDLKDH[0]));
				}
			}
		}
		list.Sort((DALANANJKPD x1, DALANANJKPD x2) =>
		{
			KCGABDGICPG dataById4 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(x1.FOPMADAGIDE[0]);
			KCGABDGICPG dataById5 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(x2.FOPMADAGIDE[0]);
			return 1 - dataById4.OFEAMDIDEMG.CompareTo(dataById5.OFEAMDIDEMG);
		});
		return list.ToArray();
	}

	public bool DCLLBKHHCDG()
	{
		return PHJINAIHFOK(1001);
	}

	public void HIEEPMPIBJD()
	{
		CBMCFJHICAJ = null;
		FLMFKGLJACG.Clear();
		FLLFAIHOOKO.Clear();
	}

	public bool LMCKGAPCBEI()
	{
		if (!DCLLBKHHCDG() && NJCJHFOMOIL.MPKCMJILAJE())
		{
			return true;
		}
		return false;
	}

	public List<KCGABDGICPG> PFBMKBOEJLI()
	{
		List<KCGABDGICPG> list = new List<KCGABDGICPG>();
		if (!FLMFKGLJACG.ContainsKey(EAOCDGOHLLM.PlanFunctionActivityThematic))
		{
			LoggerHelper.Error("PlanActivity没有请求数据!!!");
			return list;
		}
		foreach (uint item in FLMFKGLJACG.get_Item(EAOCDGOHLLM.PlanFunctionActivityThematic).JJHDGILECMH)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item);
			if (dataById == null || dataById.JJJJFNFNCAI.Count == 0)
			{
				continue;
			}
			foreach (uint item2 in dataById.JJJJFNFNCAI)
			{
				if (item2 != 0)
				{
					KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(item2, ignoreEmpty: true);
					if (dataById2 != null)
					{
						list.Add(dataById2);
					}
				}
			}
		}
		list.Sort((KCGABDGICPG x, KCGABDGICPG y) => -x.GMMDDKGEFAI.CompareTo(y.GMMDDKGEFAI));
		return list;
	}

	public bool CDCOLGGJPLI()
	{
		return LMCKGAPCBEI();
	}

	private void DMJLAIDGHCN(AHEBENACDJF PPNAPAGLOLK)
	{
		CBMCFJHICAJ = PPNAPAGLOLK;
		EAOCDGOHLLM eAOCDGOHLLM = (EAOCDGOHLLM)PPNAPAGLOLK.NLCEOGLCJCH;
		FLMFKGLJACG.set_Item(eAOCDGOHLLM, PPNAPAGLOLK);
		switch (eAOCDGOHLLM)
		{
		case EAOCDGOHLLM.PlanFunctionOperation:
			Singleton<AGGGDPHMFMI>.Instance.GJOGBMFPBPL(PPNAPAGLOLK);
			return;
		case EAOCDGOHLLM.PlanFunctionActivityStory:
			ACFFMDCIHEP();
			return;
		case EAOCDGOHLLM.PlanFunctionActivityThematic:
			Singleton<FDBHFFLALCK>.Instance.NOFPCCOALKP();
			Singleton<MGAKAMGODCN>.Instance.LIHCILDLAAC(PPNAPAGLOLK.JJHDGILECMH);
			Singleton<HNODGCDADKL>.Instance.KHKBLAPHDOF(PPNAPAGLOLK.JJHDGILECMH);
			break;
		}
		BLDPJLIGPPC();
	}

	private void ACFFMDCIHEP()
	{
		NMOGGOGCFPJ.Clear();
		MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(13L);
		if (dataById == null)
		{
			return;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (num < dataById2.DPNEGCDHJHI)
			{
				if (num > dataById2.PJGLDKEOBNI)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1910u, null, dataById2.FJOHFBDLKDH[0]);
				}
				else
				{
					NMOGGOGCFPJ.Add(dataById2);
				}
			}
		}
		if (NMOGGOGCFPJ.Count > 1)
		{
			NMOGGOGCFPJ.Sort((FIIHKPPPKLA x, FIIHKPPPKLA y) => x.PJGLDKEOBNI.CompareTo(y.PJGLDKEOBNI));
		}
		BPKPNCAFNED();
	}

	public AHEBENACDJF LDJKJCIJNKE(EAOCDGOHLLM APGDGKACBNH)
	{
		if (FLMFKGLJACG.ContainsKey(APGDGKACBNH))
		{
			return FLMFKGLJACG.get_Item(APGDGKACBNH);
		}
		return null;
	}

	private void HEBMAIBMKEF()
	{
		if (NKGAGEIGCGF != null)
		{
			NKGAGEIGCGF.OFCHJEBIIKP();
			NKGAGEIGCGF = null;
		}
	}

	public FIIHKPPPKLA IKCMPCMLOIO(uint OAAKLNNDLNH)
	{
		MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(OAAKLNNDLNH, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (num >= dataById2.PJGLDKEOBNI && num < dataById2.DPNEGCDHJHI)
			{
				return dataById2;
			}
		}
		return null;
	}

	public bool PDLINEKPMDL(uint FNAGALHDMIC = 0u)
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (FNAGALHDMIC == 0)
		{
			MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(5L);
			if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
			{
				for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
				{
					FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.BJHIGAPDGBP[i]);
					if (num >= dataById2.INGKKACELNO && num <= dataById2.ONICPOLHFEP)
					{
						FNAGALHDMIC = dataById2.FJOHFBDLKDH[0];
						break;
					}
				}
			}
		}
		if (FNAGALHDMIC != 0)
		{
			KCGABDGICPG dataById3 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(FNAGALHDMIC);
			if (dataById3 == null)
			{
				return false;
			}
			FIIHKPPPKLA dataById4 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById3.PFINJNBFBFG);
			if (dataById4 == null)
			{
				return false;
			}
			if (num >= dataById4.INGKKACELNO)
			{
				return num < dataById4.ONICPOLHFEP;
			}
			return false;
		}
		return false;
	}

	public long LIIFAMDCGII()
	{
		return LKPKEOCIFAI.IBKLCKOALGM.GetDataById(1001L)?.GINCOJIAGKC ?? 0;
	}

	public uint BLDPJLIGPPC()
	{
		uint result = 0u;
		if (!FLMFKGLJACG.TryGetValue(EAOCDGOHLLM.PlanFunctionDarkzone, out var value))
		{
			LoggerHelper.Error("PlanActivity没有请求数据!!!");
		}
		foreach (uint item in value.JJHDGILECMH)
		{
			if (item == 0)
			{
				continue;
			}
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			result = item;
			foreach (uint item2 in dataById.JJJJFNFNCAI)
			{
				if (item2 != 0)
				{
					Singleton<PLNBFFABBEE>.Instance.AANCLOGKAAO(item2);
				}
			}
		}
		Singleton<PLNBFFABBEE>.Instance.LBJAEIMJHJF();
		return result;
	}

	private void BPKPNCAFNED()
	{
		MIBHALBCIHN CS_0024_003C_003E8__locals8 = new MIBHALBCIHN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		HEBMAIBMKEF();
		if (NMOGGOGCFPJ.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.chapterData = NMOGGOGCFPJ.get_Item(0);
		int num = Convert.ToInt32(CS_0024_003C_003E8__locals8.chapterData.PJGLDKEOBNI - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (num <= 0)
		{
			return;
		}
		NKGAGEIGCGF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object x) =>
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals8.chapterData.PJGLDKEOBNI)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.HEBMAIBMKEF();
				Singleton<MessageSystemEx>.Instance.SendMessage(1910u, null, CS_0024_003C_003E8__locals8.chapterData.FJOHFBDLKDH[0]);
				CS_0024_003C_003E8__locals8._003C_003E4__this.NMOGGOGCFPJ.RemoveAt(0);
				CS_0024_003C_003E8__locals8._003C_003E4__this.BPKPNCAFNED();
			}
		}, null, num);
	}

	public void NAGOBFAKCBE(EAOCDGOHLLM BNHLEHDDEHI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AHBHIDCKPOH dKMPBDOFJNA = new AHBHIDCKPOH
		{
			NLCEOGLCJCH = (uint)BNHLEHDDEHI
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void OBBKBPCKKBI(uint BBADBPKMNDA)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		DPPFKGFJEBB lCHDHKPOFMB = new DPPFKGFJEBB(BBADBPKMNDA, dataById.DJLAMPPNPGE[0]);
		if (FKMGEDNGMDL.TryGetValue((KGPJPBIOJOH)BBADBPKMNDA, out var value))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(value, lCHDHKPOFMB);
		}
		else if (BBADBPKMNDA == 15001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIQiuhuaMainPanel, BBADBPKMNDA);
		}
		else if (Singleton<MGAKAMGODCN>.Instance.LBCGMCHNNDE(BBADBPKMNDA))
		{
			KCGABDGICPG kCGABDGICPG = Singleton<MGAKAMGODCN>.Instance.LLMDBLIPCGK(BBADBPKMNDA);
			CDPIKJODCFN.CJOBGLMBHBN cJOBGLMBHBN = Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(BBADBPKMNDA);
			if (cJOBGLMBHBN == CDPIKJODCFN.CJOBGLMBHBN.WarmUp || cJOBGLMBHBN == CDPIKJODCFN.CJOBGLMBHBN.Official)
			{
				Singleton<FDBHFFLALCK>.Instance.MMIBMDOEGJH(kCGABDGICPG.IHCHOJFOAAJ);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBMainPanel, BBADBPKMNDA);
		}
	}

	public DALANANJKPD OEDPLAPDJAL()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RecentActivity))
		{
			return null;
		}
		DALANANJKPD dALANANJKPD = null;
		long num = 0L;
		int num2 = 0;
		MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(5L);
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (num3 < dataById2.PJGLDKEOBNI || num3 > dataById2.DPNEGCDHJHI)
			{
				continue;
			}
			KCGABDGICPG dataById3 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById2.FJOHFBDLKDH[0]);
			MFNFLIEADHP dataById4 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById3.FNFIJGALEAC);
			if (dALANANJKPD == null)
			{
				dALANANJKPD = BNBKPBFONBE(dataById2.FJOHFBDLKDH[0]);
				num = dataById2.PJGLDKEOBNI;
				num2 = HBGFCIGKDLI.get_Item(dataById4.BHOIKAIOJIH);
			}
			else
			{
				if (dataById4 == null)
				{
					continue;
				}
				if (num2 == HBGFCIGKDLI.get_Item(dataById4.BHOIKAIOJIH))
				{
					if (num < dataById2.PJGLDKEOBNI)
					{
						dALANANJKPD = BNBKPBFONBE(dataById2.FJOHFBDLKDH[0]);
						num = dataById2.PJGLDKEOBNI;
						num2 = HBGFCIGKDLI.get_Item(dataById4.BHOIKAIOJIH);
					}
				}
				else if (HBGFCIGKDLI.get_Item(dataById4.BHOIKAIOJIH) > num2)
				{
					dALANANJKPD = BNBKPBFONBE(dataById2.FJOHFBDLKDH[0]);
					num = dataById2.PJGLDKEOBNI;
					num2 = HBGFCIGKDLI.get_Item(dataById4.BHOIKAIOJIH);
				}
			}
		}
		return dALANANJKPD;
	}

	public List<uint> GMAAPHPKCEL()
	{
		List<KCGABDGICPG> list = PFBMKBOEJLI();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < list.Count; i++)
		{
			DALANANJKPD dALANANJKPD = Singleton<MGAKAMGODCN>.Instance.GGIPCNNLFNO(list.get_Item(i).IHCHOJFOAAJ);
			if (dALANANJKPD != null)
			{
				list2.Add(dALANANJKPD.IHCHOJFOAAJ);
			}
		}
		return list2;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/RecentActivity", IFMOHMHBBGH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHEBENACDJF>(AFKDMDMGOAJ.MsgScPlanActivity, DMJLAIDGHCN);
	}

	private int IFMOHMHBBGH(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (CDCOLGGJPLI())
		{
			return 1;
		}
		if (Singleton<MGAKAMGODCN>.Instance.OHOCEAENMAO() == 1)
		{
			return 1;
		}
		return 0;
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AHEBENACDJF>(AFKDMDMGOAJ.MsgScPlanActivity, DMJLAIDGHCN);
	}
}
