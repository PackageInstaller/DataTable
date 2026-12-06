using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;

public class CECLLHOIFED : Singleton<CECLLHOIFED>
{
	public List<GKKGPDNIMGM> AHPFINMBLJB;

	public Dictionary<uint, List<uint>> CPDFEKMNBMP;

	public Dictionary<uint, List<uint>> BPMCGHOONAF;

	public List<ONMKKFBGJFB> LIPPIDFFMAH;

	private Dictionary<uint, List<ONMKKFBGJFB>> NNOCJCHMMPC;

	public void KBGONFAJIEJ()
	{
		CPDFEKMNBMP = new Dictionary<uint, List<uint>>();
		BPMCGHOONAF = new Dictionary<uint, List<uint>>();
		foreach (GKKGPDNIMGM item in LKPKEOCIFAI.DLAABDDFDDB.GetList())
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.GILKJABBCCK);
			uint key = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item.GILKJABBCCK).HFEHAIICHFN;
			if (!BPMCGHOONAF.ContainsKey(key))
			{
				BPMCGHOONAF.Add(key, new List<uint>());
			}
			BPMCGHOONAF.get_Item(key).Add(item.BJHIGAPDGBP);
			if (eOICOPLMKAL != null || item.AKJFLNJEBCF != 2)
			{
				if (!CPDFEKMNBMP.ContainsKey(key))
				{
					CPDFEKMNBMP.Add(key, new List<uint>());
				}
				CPDFEKMNBMP.get_Item(key).Add(item.BJHIGAPDGBP);
			}
		}
	}

	public void BGFJDIMJHML(uint HMCLMGKCIKI, uint JJCOFKMCCJE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (HMCLMGKCIKI == 0)
		{
			HMCLMGKCIKI = AFHMNIFCAEB(1).HGFLMHGBAJC.BJHIGAPDGBP;
		}
		if (JJCOFKMCCJE == 0)
		{
			JJCOFKMCCJE = AFHMNIFCAEB(2).HGFLMHGBAJC.BJHIGAPDGBP;
		}
		JLJHBMJBKLF dKMPBDOFJNA = new JLJHBMJBKLF
		{
			BJKGJBFGLDC = HMCLMGKCIKI,
			NIDMGIMJIJA = JJCOFKMCCJE
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void HIEEPMPIBJD()
	{
	}

	private void CGCCFONCHKA(FEHFPKKBFMP IGPMPOOAOAI)
	{
		_ = IGPMPOOAOAI.NMBKJALOFNH.IENFAKKIPEM;
		AHPFINMBLJB = new List<GKKGPDNIMGM>();
		foreach (uint item in IGPMPOOAOAI.NMBKJALOFNH.EAIDKDPDABO)
		{
			AHPFINMBLJB.Add((item != 0) ? LKPKEOCIFAI.DLAABDDFDDB.GetDataById(item) : null);
		}
	}

	public int JNKNFIOPMLP()
	{
		return Enumerable.Count(EPPFBFFFLGN(2u), (ONMKKFBGJFB backgroundData) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0009: Stack underflow*/ == 3)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Read out of bounds.*/;
		});
	}

	public uint LALFHKANGBO(uint EKAICMDIJDF)
	{
		return CPDFEKMNBMP.get_Item(EKAICMDIJDF).get_Item(0);
	}

	private bool APHHDAGFIDG(uint PEINIIEDMOK, uint LMLAAPJHDLG)
	{
		uint num = LKPKEOCIFAI.DLAABDDFDDB.GetDataById(PEINIIEDMOK).GILKJABBCCK;
		uint num2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).HFEHAIICHFN;
		uint num3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LMLAAPJHDLG).HFEHAIICHFN;
		return num2 == num3;
	}

	public ONMKKFBGJFB AFHMNIFCAEB(int PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB > 2)
		{
			return null;
		}
		return LIPPIDFFMAH.get_Item(PAPJDGEPNMB - 1);
	}

	public void JNJKDLCMFBC(uint OPFOGJCJJGL)
	{
		if (OPFOGJCJJGL / 70 == 1000)
		{
			CIIDDEJMMJO();
		}
	}

	public void OIMIPOFNEBE(ONMKKFBGJFB OFJIEAHBFBC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!OFJIEAHBFBC.HLBCDBOJHLJ && OFJIEAHBFBC.HGFLMHGBAJC.AKJFLNJEBCF == 1)
		{
			Singleton<MGBNOPPFPEK>.Instance.CPDJPDMOCMF(new uint[1] { OFJIEAHBFBC.HGFLMHGBAJC.FJOHFBDLKDH }, JJKNCOLEFOO);
		}
	}

	public void CIIDDEJMMJO()
	{
		NNOCJCHMMPC = new Dictionary<uint, List<ONMKKFBGJFB>>();
		foreach (PFBGCEMMBHO item in Singleton<EBENCENPCAO>.Instance.HJOHKENJFPK())
		{
			if (!NNOCJCHMMPC.ContainsKey(item.PAPJDGEPNMB))
			{
				NNOCJCHMMPC.Add(item.PAPJDGEPNMB, new List<ONMKKFBGJFB>());
			}
			ONMKKFBGJFB oNMKKFBGJFB = new ONMKKFBGJFB
			{
				HGFLMHGBAJC = item
			};
			if (item.AKJFLNJEBCF == 0)
			{
				oNMKKFBGJFB.HLBCDBOJHLJ = true;
				NNOCJCHMMPC.get_Item(item.PAPJDGEPNMB).Add(oNMKKFBGJFB);
			}
			else if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item.FJOHFBDLKDH))
			{
				DBLBIMMFHMH dMLAAAJAFLL = Singleton<MGBNOPPFPEK>.Instance.DMHEKKHNCIP(item.FJOHFBDLKDH);
				oNMKKFBGJFB.HLBCDBOJHLJ = Singleton<MGBNOPPFPEK>.Instance.CKEMKFBCMPG(dMLAAAJAFLL);
				NNOCJCHMMPC.get_Item(item.PAPJDGEPNMB).Add(oNMKKFBGJFB);
			}
		}
	}

	public uint BEIOLCBMBFF(uint PEINIIEDMOK)
	{
		uint num = LKPKEOCIFAI.DLAABDDFDDB.GetDataById(PEINIIEDMOK).GILKJABBCCK;
		return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).LOOJIMMPAKK;
	}

	public void EFOBIFDONIJ(uint HMCLMGKCIKI, uint JJCOFKMCCJE)
	{
		if (HMCLMGKCIKI != 0)
		{
			LIPPIDFFMAH.get_Item(0).HGFLMHGBAJC = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(HMCLMGKCIKI);
		}
		if (JJCOFKMCCJE != 0)
		{
			LIPPIDFFMAH.get_Item(1).HGFLMHGBAJC = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(JJCOFKMCCJE);
		}
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CIIDDEJMMJO();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FEHFPKKBFMP>(AFKDMDMGOAJ.MsgScAdjutantInfo, CGCCFONCHKA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BENEDKFHIIO>(AFKDMDMGOAJ.MsgScBackgroundChange, OFACDMNNEFP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JLNCGBCLOPN>(AFKDMDMGOAJ.MsgScBackAdjutantSet, BBNJLGELBEK);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
	}

	public List<ONMKKFBGJFB> EPPFBFFFLGN(uint PAPJDGEPNMB)
	{
		if (NNOCJCHMMPC.ContainsKey(PAPJDGEPNMB))
		{
			return NNOCJCHMMPC.get_Item(PAPJDGEPNMB);
		}
		return null;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FEHFPKKBFMP>(AFKDMDMGOAJ.MsgScAdjutantInfo, CGCCFONCHKA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BENEDKFHIIO>(AFKDMDMGOAJ.MsgScBackgroundChange, OFACDMNNEFP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JLNCGBCLOPN>(AFKDMDMGOAJ.MsgScBackAdjutantSet, BBNJLGELBEK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
	}

	private void BBNJLGELBEK(JLNCGBCLOPN CNKPCPPIGHM)
	{
	}

	public int DLBKIADAKBO()
	{
		return Enumerable.Count(EPPFBFFFLGN(1u), (ONMKKFBGJFB backgroundData) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0009: Stack underflow*/ == 3)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Read out of bounds.*/;
		});
	}

	public int AHAHEKFFPAB(uint PEINIIEDMOK)
	{
		for (int i = 0; i < AHPFINMBLJB.Count; i++)
		{
			if (AHPFINMBLJB.get_Item(i) != null && APHHDAGFIDG(PEINIIEDMOK, AHPFINMBLJB.get_Item(i).GILKJABBCCK))
			{
				return i;
			}
		}
		return -1;
	}

	public void KPFLAKLEJIP(int HIBJHKBGELE, uint PEINIIEDMOK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HGAAMAFFCHM hGAAMAFFCHM = new HGAAMAFFCHM();
		for (int i = 0; i < AHPFINMBLJB.Count; i++)
		{
			if (AHPFINMBLJB.get_Item(i) != null && APHHDAGFIDG(PEINIIEDMOK, AHPFINMBLJB.get_Item(i).GILKJABBCCK))
			{
				AHPFINMBLJB.set_Item(i, (GKKGPDNIMGM)null);
			}
		}
		for (int j = 0; j < AHPFINMBLJB.Count; j++)
		{
			if (HIBJHKBGELE == j)
			{
				hGAAMAFFCHM.LDFJMMCOIOK.Add(PEINIIEDMOK);
			}
			else if (AHPFINMBLJB.get_Item(j) != null)
			{
				hGAAMAFFCHM.LDFJMMCOIOK.Add(AHPFINMBLJB.get_Item(j).IHCHOJFOAAJ);
			}
			else
			{
				hGAAMAFFCHM.LDFJMMCOIOK.Add(0u);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hGAAMAFFCHM, JJKNCOLEFOO);
	}

	private void OFACDMNNEFP(BENEDKFHIIO LAJMPNPACJG)
	{
	}
}
