using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;

public class KOBBPNOHLFJ : Singleton<KOBBPNOHLFJ>
{
	[CompilerGenerated]
	private sealed class KHFAFMAEDBF
	{
		public KOBBPNOHLFJ _003C_003E4__this;

		public ulong weaponId;

		public KHFAFMAEDBF()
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

		internal void ONDAOICPOKC(int ret)
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301071u, _003C_003E4__this.HGDIFEELNNH(weaponId)?.CMJCEJMNODO);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FHHIECIHCMM
	{
		public KOBBPNOHLFJ _003C_003E4__this;

		public ulong id;

		internal void DBEGILLCGDL(int ret)
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301073u, _003C_003E4__this.HGDIFEELNNH(id)?.CMJCEJMNODO);
			}
		}

		public FHHIECIHCMM()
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

	private Dictionary<long, CCLIEPEBJPB> HEIDKAFDMDM = new Dictionary<long, CCLIEPEBJPB>();

	private Dictionary<ulong, CCLIEPEBJPB> IMECNIOMOPN = new Dictionary<ulong, CCLIEPEBJPB>();

	public Dictionary<uint, ulong> NLJKKHHDFEF = new Dictionary<uint, ulong>();

	private List<CCLIEPEBJPB> CFEFJKFPIOG = new List<CCLIEPEBJPB>();

	private Dictionary<uint, bool> CJCIMKAIFNJ = new Dictionary<uint, bool>();

	private List<PIMBOIHDNAI> PHFJAPFILCH;

	private bool HEBPOICEIJN = true;

	private ulong KPKDIOIKJAB;

	private Dictionary<uint, uint> HPANKNHPOEM = new Dictionary<uint, uint>();

	public const string GBPEEHHAINJ = "WeaponBreakKey";

	public const byte MCIKEPLHMHF = 60;

	public const byte OOCDMDPOHIG = 61;

	private bool LHJNKBAHGDC;

	private Dictionary<uint, bool> ABBPCCOIFCD = new Dictionary<uint, bool>();

	private List<uint> DAJDMFHFFMI = new List<uint>();

	public const string IPIHNONPHHI = "WeaponSkinKey";

	private static Dictionary<uint, List<LCMFCFOBDHD>> HPEDCLEFCHK;

	public static List<uint> GFLAAKAJJCP;

	public static Dictionary<uint, uint> HPAKNFOIOFF;

	public Dictionary<uint, bool> NMHKGLNGIAF => ABBPCCOIFCD;

	public List<uint> DFDLLEPAEKG => DAJDMFHFFMI;

	public CCLIEPEBJPB HGDIFEELNNH(ulong IHCHOJFOAAJ)
	{
		CCLIEPEBJPB value = null;
		if (IMECNIOMOPN.TryGetValue(IHCHOJFOAAJ, out value))
		{
			return value;
		}
		return null;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHIHFHIKMHH>(AFKDMDMGOAJ.MsgScGunWeapons, KCPKABPLHHL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLNPCPJODCH>(AFKDMDMGOAJ.MsgScNewGunWeapon, PPPMNFKAHCK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGLEJEFHBKJ>(AFKDMDMGOAJ.MsgScRemoveGunWeapon, EHEDBGFDLDP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AJBADKFDDBL>(AFKDMDMGOAJ.MsgScGunWeaponLockUnlock, GMJNHIEMPPI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CMDGFBICAPE>(AFKDMDMGOAJ.MsgScGunWeaponUp, ILHEEAPCANL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BCJIKHODHDA>(AFKDMDMGOAJ.MsgScGunWeaponBreak, BGPMAPHBHGC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IBPKBBMGCPD>(AFKDMDMGOAJ.MsgScGunWeaponBelong, BAHEFOBJHAP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FLADKPEPGMN>(AFKDMDMGOAJ.MsgScGunWeaponEvolution, BBHGKJOBAOB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMBDODJPEEF>(AFKDMDMGOAJ.MsgScGunWeaponDismantle, HNAOLFGEJMH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DPOMLJGOHAF>(AFKDMDMGOAJ.MsgScWeaponCompose, IKKGNDBGBEB);
		Singleton<MessageSystemEx>.Instance.AddListener(541u, KPGMIPEDLLD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIFINIOKOAM>(AFKDMDMGOAJ.MsgScUnlockGunWeaponSkin, IPIMNMNJPCJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JLKEFOFACPN>(AFKDMDMGOAJ.MsgScReplaceGunWeaponSkin, ADKEGHJPBPB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JJLAPMLJAFL>(AFKDMDMGOAJ.MsgScUseGunWeaponSkin, GJPKEHGCBKA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ANIBEFEANKH>(AFKDMDMGOAJ.MsgScBuyGunWeaponSkin, EADKJJALMOK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KOELDJAMBID>(AFKDMDMGOAJ.MsgScGunWeaponSkinItems, BHFGGMCIEMD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OFGDPFOKCCD>(AFKDMDMGOAJ.MsgScUpdateGunWeaponSkinItem, PONEJOFLMGI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AADPLMDLOEE>(AFKDMDMGOAJ.MsgScUnlockAllWeaponAndModSkin, PLJBALJDHKC);
		CAHAFEMGCDN();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EEFEJAGNDGE>(AFKDMDMGOAJ.MsgScGetCustomFormation, DJNLJGGPNGG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OGEBCKPPDCJ>(AFKDMDMGOAJ.MsgScCustomFormationModifyName, HKKIEHNPPOP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EHDAPHIHACC>(AFKDMDMGOAJ.MsgScCustomFormationModify, JBHHHGHEHOL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IOHHEIGOPMJ>(AFKDMDMGOAJ.MsgScCustomFormationCopy, PLDBFMKFNNC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ADHOOBIABJF>(AFKDMDMGOAJ.MsgScFormationAiPresetModify, GFFAACGGCBH);
	}

	public CCLIEPEBJPB FAEAMLEAFAJ(uint CMJCEJMNODO)
	{
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CMJCEJMNODO);
		CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(new PBFKEBDAPEC
		{
			BJHIGAPDGBP = 0u,
			MCGAGLHLLPG = CMJCEJMNODO,
			CBLHHMLLKCE = dataById.DMFEPJHFONI
		});
		cCLIEPEBJPB.NDIFJBIDMCL();
		return cCLIEPEBJPB;
	}

	public void PPPMNFKAHCK(LLNPCPJODCH DCAPJGFNDFA)
	{
		if (IMECNIOMOPN.ContainsKey(DCAPJGFNDFA.HHCCPINIOMA.BJHIGAPDGBP))
		{
			IMECNIOMOPN.set_Item((ulong)DCAPJGFNDFA.HHCCPINIOMA.BJHIGAPDGBP, new CCLIEPEBJPB(DCAPJGFNDFA.HHCCPINIOMA));
			CCLIEPEBJPB cCLIEPEBJPB = HGDIFEELNNH(DCAPJGFNDFA.HHCCPINIOMA.BJHIGAPDGBP);
			if (cCLIEPEBJPB != null)
			{
				CFEFJKFPIOG.Remove(cCLIEPEBJPB);
				CFEFJKFPIOG.Add(IMECNIOMOPN.get_Item((ulong)DCAPJGFNDFA.HHCCPINIOMA.BJHIGAPDGBP));
			}
		}
		else
		{
			CCLIEPEBJPB cCLIEPEBJPB2 = new CCLIEPEBJPB(DCAPJGFNDFA.HHCCPINIOMA);
			KEOLMABFGNN(cCLIEPEBJPB2);
			IMECNIOMOPN.Add(cCLIEPEBJPB2.IHCHOJFOAAJ, cCLIEPEBJPB2);
			CFEFJKFPIOG.Add(cCLIEPEBJPB2);
			if (!CJCIMKAIFNJ.ContainsKey(cCLIEPEBJPB2.CMJCEJMNODO))
			{
				CJCIMKAIFNJ.Add(cCLIEPEBJPB2.CMJCEJMNODO, value: true);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29008u, DCAPJGFNDFA.HHCCPINIOMA.BJHIGAPDGBP);
		LCLOPMJDNJM(DCAPJGFNDFA.HHCCPINIOMA.MCGAGLHLLPG);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void PONEJOFLMGI(OFGDPFOKCCD FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.KAGCMEKLHIP)
		{
			LJAOEIMMNHO(item.Value);
			Singleton<IDIKFEAIMIJ>.Instance.KJPAMNFHMNJ(item.Value);
		}
	}

	private void EHEDBGFDLDP(PGLEJEFHBKJ DCAPJGFNDFA)
	{
		LELBAINCEDC(DCAPJGFNDFA.BJHIGAPDGBP);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void JBBKFODMOON(uint EICKOKPLAJM, uint JCLIANGLPBP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GBBMLLGBJGL gBBMLLGBJGL = new GBBMLLGBJGL();
		gBBMLLGBJGL.BJHIGAPDGBP = EICKOKPLAJM;
		gBBMLLGBJGL.PPELAJBDGDG = JCLIANGLPBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gBBMLLGBJGL, JJKNCOLEFOO);
	}

	public void OFFOOCNNIHG(ulong IHCHOJFOAAJ)
	{
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(IHCHOJFOAAJ);
		if (cCLIEPEBJPB != null && Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP == cCLIEPEBJPB.KOPEKKOAHAD)
		{
			Singleton<KPAPOJAFCEN>.Instance.FJOFADIHJPL(cCLIEPEBJPB.IHCHOJFOAAJ);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GAAMHCAECAA(fGGOFDJBDKM);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FHLMMPFMAIN(fGGOFDJBDKM);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.MKDIAKHFBIM();
		}
	}

	public bool DKNLENBBHBE(MKMOGDHAEGO HKBLCAEKJDP)
	{
		if (!CCLIEPEBJPB.KGAPDNJNAKC)
		{
			return false;
		}
		if (!CCLIEPEBJPB.JPEPBGGBHNB)
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("WeaponSkinKey" + HKBLCAEKJDP.IHCHOJFOAAJ) == 1)
		{
			return false;
		}
		HPEDCLEFCHK.TryGetValue(HKBLCAEKJDP.PAPJDGEPNMB, out var value);
		if (value == null || value.Count == 0)
		{
			return false;
		}
		LCMFCFOBDHD item = new LCMFCFOBDHD(HKBLCAEKJDP);
		return value.Contains(item);
	}

	private void HNAOLFGEJMH(FMBDODJPEEF DCAPJGFNDFA)
	{
		foreach (uint item in DCAPJGFNDFA.MFOOFDCCHFI)
		{
			if (IMECNIOMOPN.ContainsKey(item))
			{
				LELBAINCEDC(item);
			}
		}
	}

	public MLKDHFOFLBM OBHGFMAMLEA()
	{
		if (PHFJAPFILCH == null)
		{
			KHGNDDGMFND();
		}
		if (PHFJAPFILCH == null)
		{
			return null;
		}
		foreach (PIMBOIHDNAI item in PHFJAPFILCH)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item))
			{
				return null;
			}
		}
		return LKPKEOCIFAI.KLJENOKHPAH.GetDataById((long)PHFJAPFILCH.get_Item(0));
	}

	private void KHGNDDGMFND()
	{
		PHFJAPFILCH = new List<PIMBOIHDNAI>
		{
			PIMBOIHDNAI.WeaponUpgrade,
			PIMBOIHDNAI.WeaponClass
		};
		PHFJAPFILCH.Sort(Singleton<AccountNetCmdHandler>.Instance.DPNNGKCCOLO);
	}

	public List<CCLIEPEBJPB> MMBPLMEBFAA(uint CCHKHABFNNM)
	{
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		foreach (CCLIEPEBJPB item in CFEFJKFPIOG)
		{
			if (item.CMJCEJMNODO == CCHKHABFNNM)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<CCLIEPEBJPB> NFHIBJJKPID(uint PAPJDGEPNMB = 0u, int HOIDOONBHGG = 0, bool FDBFDGGMCBG = true)
	{
		List<CCLIEPEBJPB> cFEFJKFPIOG = CFEFJKFPIOG;
		if (PAPJDGEPNMB == 0 && HOIDOONBHGG == 0)
		{
			return cFEFJKFPIOG;
		}
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		foreach (CCLIEPEBJPB item in cFEFJKFPIOG)
		{
			if (item.NLCEOGLCJCH == PAPJDGEPNMB)
			{
				list.Add(item);
			}
		}
		if (HOIDOONBHGG == 0)
		{
			return list;
		}
		if (PAPJDGEPNMB == 0)
		{
			list = cFEFJKFPIOG;
		}
		if (FDBFDGGMCBG)
		{
			return HOIDOONBHGG switch
			{
				1 => list.OrderBy((CCLIEPEBJPB d) => d.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				})).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}))
					.ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid branch target*/;
					}))
					.ToList(), 
				2 => ((IEnumerable<CCLIEPEBJPB>)list).OrderBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				})).ThenByDescending((CCLIEPEBJPB d) => d.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}))
					.ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid branch target*/;
					}))
					.ToList(), 
				_ => ((IEnumerable<CCLIEPEBJPB>)list).OrderBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				})).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid branch target*/;
				})).ToList(), 
			};
		}
		return HOIDOONBHGG switch
		{
			1 => list.OrderByDescending((CCLIEPEBJPB d) => d.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			})).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}))
				.ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid branch target*/;
				}))
				.ToList(), 
			2 => ((IEnumerable<CCLIEPEBJPB>)list).OrderByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			})).ThenByDescending((CCLIEPEBJPB d) => d.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}))
				.ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid branch target*/;
				}))
				.ToList(), 
			_ => ((IEnumerable<CCLIEPEBJPB>)list).OrderByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
			})).ToList(), 
		};
	}

	private void PLJBALJDHKC(AADPLMDLOEE FJIJPJEHALB)
	{
	}

	private void NNBJIJDDDEF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AFNFGDEDMIL(null);
		MPIMEFFJIMN();
	}

	private void GJPKEHGCBKA(JJLAPMLJAFL FJIJPJEHALB)
	{
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(FJIJPJEHALB.BJHIGAPDGBP);
		if (cCLIEPEBJPB == null)
		{
			LoggerHelper.Error("使用武器皮肤错误，武器不存在，武器id：" + FJIJPJEHALB.BJHIGAPDGBP);
			return;
		}
		cCLIEPEBJPB.NCMMGGJODLD(FJIJPJEHALB.KMNBBJDOEHN);
		OFFOOCNNIHG(cCLIEPEBJPB.IHCHOJFOAAJ);
	}

	private void IKKGNDBGBEB(DPOMLJGOHAF DCAPJGFNDFA)
	{
		foreach (KeyValuePair<uint, uint> item in DCAPJGFNDFA.GJBHBNKIADB)
		{
			LCLOPMJDNJM(item.Key);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void GFFAACGGCBH(ADHOOBIABJF FJIJPJEHALB)
	{
		if (FJIJPJEHALB.BOFNDDFNGMD != 0)
		{
			return;
		}
		foreach (ONBLJMJKPGA item in FJIJPJEHALB.OMKMEFEFCGA)
		{
			NIJLDNHPHPK(item);
		}
	}

	private int GJDNMPGBIHF(uint CLEJHENANDK)
	{
		int num = 0;
		uint num2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CLEJHENANDK).GGGAFIJGAEI;
		if (num2 != 0)
		{
			num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
		}
		IOrderedEnumerable<CCLIEPEBJPB> orderedEnumerable = MPEHHHJKIPN(CLEJHENANDK);
		int num3 = 0;
		if (orderedEnumerable != null && orderedEnumerable.Any())
		{
			num3 = orderedEnumerable.Count();
		}
		return num3 + num;
	}

	public IOrderedEnumerable<CCLIEPEBJPB> MPEHHHJKIPN(uint CLEJHENANDK)
	{
		List<CCLIEPEBJPB> list = Singleton<KOBBPNOHLFJ>.Instance.MMBPLMEBFAA(CLEJHENANDK);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return ((IEnumerable<CCLIEPEBJPB>)list.FindAll((CCLIEPEBJPB data) => !data.KNNMIFGJDHH)).OrderBy((Func<CCLIEPEBJPB, int>)((CCLIEPEBJPB o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_000a: Read out of bounds.*/;
		})).ThenBy((Func<CCLIEPEBJPB, uint>)checked((CCLIEPEBJPB o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (long)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		})).ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}))
			.ThenBy((Func<CCLIEPEBJPB, int>)((CCLIEPEBJPB o) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEA*/;
			}));
	}

	private void BGPMAPHBHGC(BCJIKHODHDA DCAPJGFNDFA)
	{
		if (!IMECNIOMOPN.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
		{
			LoggerHelper.Error("服务器返回[移除]了一个不存在/未存储的武器！ id = " + DCAPJGFNDFA.BJHIGAPDGBP);
			return;
		}
		CCLIEPEBJPB cCLIEPEBJPB = IMECNIOMOPN.get_Item((ulong)DCAPJGFNDFA.BJHIGAPDGBP);
		cCLIEPEBJPB.LNFLJEKNLOI.ABNCCEFKMDP = DCAPJGFNDFA.ABNCCEFKMDP;
		Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)cCLIEPEBJPB.KOPEKKOAHAD);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void KOKBDGMBDCF(uint OIOBOGBHJII, uint EICKOKPLAJM)
	{
		if (!HPANKNHPOEM.ContainsKey(OIOBOGBHJII))
		{
			HPANKNHPOEM.Add(OIOBOGBHJII, EICKOKPLAJM);
		}
	}

	private bool CKOHMKADMPH(uint LCNCFIPHIMH)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("WeaponSkinKey" + LCNCFIPHIMH) == 1;
	}

	public List<CCLIEPEBJPB> OEMFMNJCDFD(uint GLMHFKJLMDP)
	{
		return BHKENDACEGN(GLMHFKJLMDP);
	}

	public List<CCLIEPEBJPB> EMGAKHHAMOA()
	{
		return CFEFJKFPIOG;
	}

	public int AAIHAEGBOPE(ulong EICKOKPLAJM)
	{
		return HGDIFEELNNH(EICKOKPLAJM)?.DFFGLBNPFIP() ?? 0;
	}

	public bool LKCBFNPCALL(uint LKJJDDCIOML)
	{
		if (!CCLIEPEBJPB.KGAPDNJNAKC)
		{
			return false;
		}
		if (!CCLIEPEBJPB.JPEPBGGBHNB)
		{
			return false;
		}
		HPEDCLEFCHK.TryGetValue(LKJJDDCIOML, out var value);
		if (value != null)
		{
			return value.Count > 0;
		}
		return false;
	}

	public int NBMPLFBFHLI(ulong EICKOKPLAJM)
	{
		return HGDIFEELNNH(EICKOKPLAJM)?.BGIFEBEIHHJ() ?? 0;
	}

	private void DJNLJGGPNGG(EEFEJAGNDGE FJIJPJEHALB)
	{
		DMAIBPDOCDD.PLFEPCEOJHB.HDNDJOLFMJB(FJIJPJEHALB.OMKMEFEFCGA);
	}

	public void PEAEKJOLDPO(ulong IMBDBDFDNLH)
	{
		KPKDIOIKJAB = IMBDBDFDNLH;
	}

	private void HKKIEHNPPOP(OGEBCKPPDCJ FJIJPJEHALB)
	{
		DMAIBPDOCDD.PLFEPCEOJHB.DAKGBBBAFLB(FJIJPJEHALB);
	}

	public void KCPCLICGEJG()
	{
		ABBPCCOIFCD = new Dictionary<uint, bool>();
		DAJDMFHFFMI = new List<uint>();
		HPEDCLEFCHK = new Dictionary<uint, List<LCMFCFOBDHD>>();
		GFLAAKAJJCP = new List<uint>();
		HPAKNFOIOFF = new Dictionary<uint, uint>();
		LHJNKBAHGDC = false;
	}

	private void APLAKANGPIF()
	{
		HPEDCLEFCHK = new Dictionary<uint, List<LCMFCFOBDHD>>();
		GFLAAKAJJCP = new List<uint>();
		HPAKNFOIOFF = new Dictionary<uint, uint>();
		foreach (AEBEOICEDBL item in LKPKEOCIFAI.GJJPBCEOEGG.GetList())
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				if (!JHJOMMOLECF(item2) && !CKOHMKADMPH(item2))
				{
					MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item2);
					switch (dataById.PLHCMMLOBOE)
					{
					case 1u:
						GFLAAKAJJCP.Add(dataById.IHCHOJFOAAJ);
						break;
					case 3u:
						HPAKNFOIOFF.Add(dataById.FABHGKBLCDP, dataById.IHCHOJFOAAJ);
						break;
					}
				}
			}
		}
	}

	public RepeatedField<uint> IFNELFLJMFK(uint LKJJDDCIOML)
	{
		AEBEOICEDBL dataById = LKPKEOCIFAI.GJJPBCEOEGG.GetDataById(LKJJDDCIOML);
		if (dataById == null || dataById.BJHIGAPDGBP.Count <= 0)
		{
			return null;
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			MKMOGDHAEGO dataById2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item, ignoreEmpty: true);
			if (dataById2 == null || !ENEOPKLONDH(item) || JHJOMMOLECF(item))
			{
				continue;
			}
			if (dataById2.CHNGIMPJNKH != 0)
			{
				EJNIMGOPKGL dataById3 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(dataById2.CHNGIMPJNKH);
				if (dataById3 != null && !dataById3.BDOACHPHOKE && AOCOOLDHOKA(dataById3.IHCHOJFOAAJ))
				{
					repeatedField.Add(item);
				}
			}
			else
			{
				repeatedField.Add(item);
			}
		}
		return repeatedField;
	}

	private void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KeyValuePair<ulong, CCLIEPEBJPB> item in IMECNIOMOPN)
		{
			item.Value.EAEJMJIFLOE = 0;
			item.Value.MFFBKACMPJA = false;
		}
	}

	private void MPIMEFFJIMN()
	{
		foreach (AEBEOICEDBL item in LKPKEOCIFAI.GJJPBCEOEGG.GetList())
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				if (!JHJOMMOLECF(item2) && !CKOHMKADMPH(item2) && LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item2).PLHCMMLOBOE == 2)
				{
					int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(60u, item2);
					bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(60u, item2);
					if ((num == 1) & flag)
					{
						NFGONNDHODL(item2);
					}
				}
			}
		}
	}

	public void LELFLEJAAID(List<uint> AHACNDHNDJK, List<uint> PJCFACDJLFD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GBLICCJNGMN gBLICCJNGMN = new GBLICCJNGMN();
		gBLICCJNGMN.HOAMFKGHPFJ.AddRange(AHACNDHNDJK);
		gBLICCJNGMN.GHHHNLFNOHF.AddRange(PJCFACDJLFD);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gBLICCJNGMN, JJKNCOLEFOO);
	}

	private void BBHGKJOBAOB(FLADKPEPGMN DCAPJGFNDFA)
	{
		if (IMECNIOMOPN.TryGetValue(DCAPJGFNDFA.BJHIGAPDGBP, out var value))
		{
			value.MBCDEIIMBHI(DCAPJGFNDFA.FKIEKOCGHNP);
		}
	}

	public void HIEEPMPIBJD()
	{
		IMECNIOMOPN.Clear();
		CFEFJKFPIOG.Clear();
		CJCIMKAIFNJ.Clear();
		KCPCLICGEJG();
		BBHMDCAMHIJ.GCOIBHGFMOC();
	}

	public void CLGDIFCFAFL(uint LCNCFIPHIMH, uint LKJJDDCIOML = 0u)
	{
		if (LKJJDDCIOML == 0)
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(LCNCFIPHIMH);
			if (dataById == null)
			{
				return;
			}
			LKJJDDCIOML = dataById.NLCEOGLCJCH;
		}
		HPEDCLEFCHK.TryGetValue(LKJJDDCIOML, out var value);
		if (value == null || value.Count == 0)
		{
			return;
		}
		LCMFCFOBDHD item = new LCMFCFOBDHD(LCNCFIPHIMH);
		if (value.Contains(item))
		{
			value.Remove(item);
			switch (item.JIELCEJALFO.PLHCMMLOBOE)
			{
			case 1u:
				GFLAAKAJJCP.Remove(item.JIELCEJALFO.IHCHOJFOAAJ);
				break;
			case 3u:
				HPAKNFOIOFF.Remove(item.JIELCEJALFO.FABHGKBLCDP);
				break;
			}
			PGCDLFJOLEL.JLMFMPLFJFL("WeaponSkinKey" + LCNCFIPHIMH, 1);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
		if (value.Count == 0)
		{
			HPEDCLEFCHK.Remove(LKJJDDCIOML);
		}
	}

	private void GMJNHIEMPPI(AJBADKFDDBL DCAPJGFNDFA)
	{
		if (!IMECNIOMOPN.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
		{
			LoggerHelper.Error("服务器返回[移除]了一个不存在/未存储的武器！ id = " + DCAPJGFNDFA.BJHIGAPDGBP);
			return;
		}
		IMECNIOMOPN.get_Item((ulong)DCAPJGFNDFA.BJHIGAPDGBP).OCPCPAPOHFG = DCAPJGFNDFA.AEKKIFDNCHB;
		Singleton<MessageSystemEx>.Instance.SendMessage(29021u, null, DCAPJGFNDFA.BJHIGAPDGBP);
	}

	public void OJBCPHOAENL(uint EICKOKPLAJM, bool OPFGKJHDMHC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AFIBGINKGAK aFIBGINKGAK = new AFIBGINKGAK();
		aFIBGINKGAK.BJHIGAPDGBP = EICKOKPLAJM;
		aFIBGINKGAK.KMNBBJDOEHN = OPFGKJHDMHC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aFIBGINKGAK, JJKNCOLEFOO);
	}

	public void JHAEIECOHMO(ulong IHCHOJFOAAJ)
	{
		if (IMECNIOMOPN.ContainsKey(IHCHOJFOAAJ))
		{
			CCLIEPEBJPB cCLIEPEBJPB = IMECNIOMOPN.get_Item(IHCHOJFOAAJ);
			cCLIEPEBJPB.MFFBKACMPJA = false;
			cCLIEPEBJPB.EAAEKNOHFIF = 0u;
			cCLIEPEBJPB.AFHLBNHMDCK = false;
			cCLIEPEBJPB.NBJCNGIFPPC(1u, 0u);
			Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)cCLIEPEBJPB.KOPEKKOAHAD);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public BDDICLOEIAF ANFDELIIEHL(PGHELPOPBDP.BNDAEIADJFA KFLIBHFGKKC, uint JCLIANGLPBP)
	{
		switch (KFLIBHFGKKC)
		{
		case PGHELPOPBDP.BNDAEIADJFA.Weapon:
		{
			MKMOGDHAEGO dataById2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(JCLIANGLPBP);
			uint bGODAFHIKFL = dataById2.PLHCMMLOBOE;
			uint eICKOKPLAJM = dataById2.CHNGIMPJNKH;
			MapField<uint, uint> dOIGOCDGIPI = dataById2.CICBJAGANKJ;
			uint cDKEJCCFJEC = dataById2.FABHGKBLCDP;
			return Singleton<KOBBPNOHLFJ>.Instance.ANFDELIIEHL(PGHELPOPBDP.BNDAEIADJFA.Weapon, dataById2.IHCHOJFOAAJ, bGODAFHIKFL, eICKOKPLAJM, dOIGOCDGIPI, cDKEJCCFJEC);
		}
		case PGHELPOPBDP.BNDAEIADJFA.WeaponPart:
		{
			IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(JCLIANGLPBP);
			uint bGODAFHIKFL = dataById.PLHCMMLOBOE;
			uint eICKOKPLAJM = dataById.KDFAOOPHBDJ;
			MapField<uint, uint> dOIGOCDGIPI = dataById.CICBJAGANKJ;
			uint cDKEJCCFJEC = dataById.FABHGKBLCDP;
			return Singleton<KOBBPNOHLFJ>.Instance.ANFDELIIEHL(PGHELPOPBDP.BNDAEIADJFA.WeaponPart, dataById.IHCHOJFOAAJ, bGODAFHIKFL, eICKOKPLAJM, dOIGOCDGIPI, cDKEJCCFJEC);
		}
		default:
			throw new ArgumentOutOfRangeException("weaponSkinPanelType", KFLIBHFGKKC, null);
		}
	}

	public bool ICGPNPPILII(uint JCLIANGLPBP)
	{
		bool result = false;
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(JCLIANGLPBP);
		if (HPEDCLEFCHK.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			LCMFCFOBDHD item = new LCMFCFOBDHD(JCLIANGLPBP);
			result = value.Contains(item);
		}
		return result;
	}

	private void KEOLMABFGNN(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		if (GCJKPDLBMCJ.KOPEKKOAHAD != 0L)
		{
			HEIDKAFDMDM.set_Item(GCJKPDLBMCJ.KOPEKKOAHAD, GCJKPDLBMCJ);
		}
	}

	public void JIMJAFIEBDG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FBNNFHGNLKL dKMPBDOFJNA = new FBNNFHGNLKL();
		NLJKKHHDFEF.Clear();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void NAGGGFLLAGE(ulong IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GFDBHKJCJIF gFDBHKJCJIF = new GFDBHKJCJIF();
		gFDBHKJCJIF.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gFDBHKJCJIF, JJKNCOLEFOO);
	}

	private void HNBEJLIHLEG(uint CLEJHENANDK)
	{
		int iMBDBDFDNLH = ((GJDNMPGBIHF(CLEJHENANDK) <= 0) ? 1 : 0);
		PGCDLFJOLEL.JLMFMPLFJFL("WeaponBreakKey" + CLEJHENANDK, iMBDBDFDNLH);
	}

	private void ANJCCLHAMFH(ulong EICKOKPLAJM)
	{
		Dictionary<long, CCLIEPEBJPB>.Enumerator enumerator = HEIDKAFDMDM.GetEnumerator();
		long num = 0L;
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.IHCHOJFOAAJ == EICKOKPLAJM)
			{
				num = enumerator.Current.Key;
			}
		}
		enumerator.Dispose();
		if (num != 0L)
		{
			HEIDKAFDMDM.Remove(num);
		}
	}

	public static bool JHJOMMOLECF(uint JCLIANGLPBP)
	{
		if (JCLIANGLPBP == 0)
		{
			return false;
		}
		KMNNAKMEPGJ dataById = LKPKEOCIFAI.MGADKEJCHOL.GetDataById(JCLIANGLPBP, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById.OAPKIFLIIBC == 1;
		}
		return false;
	}

	public CCLIEPEBJPB NJBJFGMJPPJ(uint CMJCEJMNODO, bool ELNBJLMGBIP)
	{
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CMJCEJMNODO);
		CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(new PBFKEBDAPEC
		{
			BJHIGAPDGBP = 0u,
			MCGAGLHLLPG = CMJCEJMNODO,
			CBLHHMLLKCE = ((!ELNBJLMGBIP) ? 1u : dataById.DMFEPJHFONI),
			ABNCCEFKMDP = ((!ELNBJLMGBIP) ? 1u : dataById.HEGDNLGBFNK)
		});
		cCLIEPEBJPB.NDIFJBIDMCL();
		return cCLIEPEBJPB;
	}

	public void NKFDLMIPAPL(byte JJHIEGJDPCP, uint IHCHOJFOAAJ)
	{
		EAIMDDBJIDF eAIMDDBJIDF = Singleton<BJMKLHLNMJL>.Instance.MFLEFIDAANF(JJHIEGJDPCP);
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(IHCHOJFOAAJ))
		{
			eAIMDDBJIDF.JPDMBBLKAOK[IHCHOJFOAAJ] = false;
		}
	}

	public void EMIMBIIGCLO(uint EICKOKPLAJM, ulong GLMHFKJLMDP)
	{
		NLJKKHHDFEF.set_Item(EICKOKPLAJM, GLMHFKJLMDP);
	}

	public void EKCPMHNBIHL(ulong IHCHOJFOAAJ, ulong ONHBPAFOENC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FHHIECIHCMM CS_0024_003C_003E8__locals5 = new FHHIECIHCMM();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.id = IHCHOJFOAAJ;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301073u, CS_0024_003C_003E8__locals5._003C_003E4__this.HGDIFEELNNH(CS_0024_003C_003E8__locals5.id)?.CMJCEJMNODO);
			}
		}));
		FEIMEDHLACG fEIMEDHLACG = new FEIMEDHLACG();
		fEIMEDHLACG.BJHIGAPDGBP = (uint)CS_0024_003C_003E8__locals5.id;
		if (ONHBPAFOENC != 0L)
		{
			fEIMEDHLACG.HIKCLBCGJHP = (uint)ONHBPAFOENC;
			CCLIEPEBJPB cCLIEPEBJPB = HGDIFEELNNH(ONHBPAFOENC);
			fEIMEDHLACG.JMGBPHJKAFO = cCLIEPEBJPB.OCPCPAPOHFG;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fEIMEDHLACG, JJKNCOLEFOO);
	}

	public bool AOCOOLDHOKA(uint CLEJHENANDK)
	{
		if (CLEJHENANDK == 0)
		{
			return false;
		}
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CLEJHENANDK);
		if (dataById == null)
		{
			return false;
		}
		return HOMJKCMHFCE.LCKCNCHCODK(CLEJHENANDK, HOMJKCMHFCE.AMIMOHLAOML.Weapon);
	}

	public void BIBMAPEJBBD(ulong EICKOKPLAJM, uint JCLIANGLPBP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CHJMBHELGDL cHJMBHELGDL = new CHJMBHELGDL();
		cHJMBHELGDL.BJHIGAPDGBP = EICKOKPLAJM;
		cHJMBHELGDL.PPELAJBDGDG = JCLIANGLPBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cHJMBHELGDL, JJKNCOLEFOO);
	}

	public bool PIIHPIFMHJJ()
	{
		return HEBPOICEIJN;
	}

	public void KCLAFHFFHBB()
	{
		HEBPOICEIJN = false;
	}

	public void MAJGJEJJLLP(List<uint> NAEGAPEOPEP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HHHNCBDJNJG hHHNCBDJNJG = new HHHNCBDJNJG();
		hHHNCBDJNJG.MFOOFDCCHFI.AddRange(NAEGAPEOPEP);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hHHNCBDJNJG, JJKNCOLEFOO);
	}

	private void BAHEFOBJHAP(IBPKBBMGCPD DCAPJGFNDFA)
	{
		if (IMECNIOMOPN.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
		{
			CCLIEPEBJPB cCLIEPEBJPB = IMECNIOMOPN.get_Item((ulong)DCAPJGFNDFA.BJHIGAPDGBP);
			EMIMBIIGCLO(DCAPJGFNDFA.BJHIGAPDGBP, DCAPJGFNDFA.OMPKIALFHKL);
			Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)cCLIEPEBJPB.KOPEKKOAHAD);
		}
		if (DCAPJGFNDFA.OMPKIALFHKL != 0)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DCAPJGFNDFA.OMPKIALFHKL);
			if (eOICOPLMKAL == null)
			{
				LoggerHelper.Error("服务器返回[移除]了一个不存在/未存储的人形！ id = " + DCAPJGFNDFA.OMPKIALFHKL);
				return;
			}
			eOICOPLMKAL.OJKBDANOAGH(DCAPJGFNDFA.BJHIGAPDGBP);
			Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH(DCAPJGFNDFA.OMPKIALFHKL);
		}
		if (DCAPJGFNDFA.OMPKIALFHKL != 0 && DCAPJGFNDFA.BJHIGAPDGBP != 0)
		{
			Singleton<KPAPOJAFCEN>.Instance.FJOFADIHJPL(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public ulong KFAIAIJABBO(uint EICKOKPLAJM)
	{
		NLJKKHHDFEF.TryGetValue(EICKOKPLAJM, out var value);
		return value;
	}

	private void ILHEEAPCANL(CMDGFBICAPE DCAPJGFNDFA)
	{
		if (!IMECNIOMOPN.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
		{
			LoggerHelper.Error("服务器返回[移除]了一个不存在/未存储的武器！ id = " + DCAPJGFNDFA.BJHIGAPDGBP);
			return;
		}
		CCLIEPEBJPB cCLIEPEBJPB = IMECNIOMOPN.get_Item((ulong)DCAPJGFNDFA.BJHIGAPDGBP);
		cCLIEPEBJPB.MFFBKACMPJA = cCLIEPEBJPB.CBLHHMLLKCE != DCAPJGFNDFA.CBLHHMLLKCE;
		uint num = cCLIEPEBJPB.LCALDOGBCPL(cCLIEPEBJPB.CBLHHMLLKCE) + cCLIEPEBJPB.LDGIGHCJCIM;
		uint num2 = cCLIEPEBJPB.LCALDOGBCPL(DCAPJGFNDFA.CBLHHMLLKCE) + DCAPJGFNDFA.LDGIGHCJCIM;
		cCLIEPEBJPB.EAAEKNOHFIF = num2 - num;
		if (Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK())
		{
			cCLIEPEBJPB.EAEJMJIFLOE = (int)(num2 - num);
			if (cCLIEPEBJPB.EAEJMJIFLOE == 0)
			{
				cCLIEPEBJPB.EAEJMJIFLOE = -1;
			}
		}
		cCLIEPEBJPB.AFHLBNHMDCK = DCAPJGFNDFA.AFHLBNHMDCK;
		cCLIEPEBJPB.NBJCNGIFPPC(DCAPJGFNDFA.CBLHHMLLKCE, DCAPJGFNDFA.LDGIGHCJCIM);
		Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)cCLIEPEBJPB.KOPEKKOAHAD);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public int BGNEPHLPGPF(uint CLEJHENANDK, ulong EICKOKPLAJM)
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE("WeaponBreakKey" + CLEJHENANDK) == 1)
		{
			return 0;
		}
		HNBEJLIHLEG(CLEJHENANDK);
		List<CCLIEPEBJPB> list = MPEHHHJKIPN(CLEJHENANDK)?.ToList();
		CCLIEPEBJPB cCLIEPEBJPB = HGDIFEELNNH(EICKOKPLAJM);
		list?.Remove(cCLIEPEBJPB);
		int num = cCLIEPEBJPB.GPPBCOEFIHG();
		return list?.Count ?? num;
	}

	public void NFGONNDHODL(uint LCNCFIPHIMH, uint LKJJDDCIOML = 0u)
	{
		if (LKJJDDCIOML == 0)
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(LCNCFIPHIMH);
			if (dataById == null)
			{
				return;
			}
			LKJJDDCIOML = dataById.NLCEOGLCJCH;
		}
		HPEDCLEFCHK.TryGetValue(LKJJDDCIOML, out var value);
		if (value == null)
		{
			value = new List<LCMFCFOBDHD>();
			HPEDCLEFCHK.Add(LKJJDDCIOML, value);
		}
		LCMFCFOBDHD item = new LCMFCFOBDHD(LCNCFIPHIMH);
		if (!value.Contains(item))
		{
			value.Add(item);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public void LCLOPMJDNJM(uint CLEJHENANDK)
	{
		HNBEJLIHLEG(CLEJHENANDK);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void IPIMNMNJPCJ(NIFINIOKOAM BPNAMLNEDMJ)
	{
	}

	public void NPOKELKBNEE(uint JCLIANGLPBP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LPNPNFOJHLI lPNPNFOJHLI = new LPNPNFOJHLI();
		lPNPNFOJHLI.PPELAJBDGDG = JCLIANGLPBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lPNPNFOJHLI, JJKNCOLEFOO);
	}

	private void BHFGGMCIEMD(KOELDJAMBID FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.KAGCMEKLHIP)
		{
			LJAOEIMMNHO(item.Value);
			Singleton<IDIKFEAIMIJ>.Instance.KJPAMNFHMNJ(item.Value);
		}
	}

	public void CAHAFEMGCDN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(5008u, NNBJIJDDDEF);
	}

	private void JBHHHGHEHOL(EHDAPHIHACC FJIJPJEHALB)
	{
		DMAIBPDOCDD.PLFEPCEOJHB.FOCBKFMICPA(FJIJPJEHALB);
	}

	private void KCPKABPLHHL(AHIHFHIKMHH DCAPJGFNDFA)
	{
		foreach (PBFKEBDAPEC item in DCAPJGFNDFA.ACIDBBLGGGK)
		{
			CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(item);
			IMECNIOMOPN.set_Item((ulong)item.BJHIGAPDGBP, cCLIEPEBJPB);
			if (!CJCIMKAIFNJ.ContainsKey(item.MCGAGLHLLPG))
			{
				CJCIMKAIFNJ.Add(item.MCGAGLHLLPG, value: true);
			}
			KEOLMABFGNN(cCLIEPEBJPB);
		}
		CFEFJKFPIOG = IMECNIOMOPN.Values.ToList();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		foreach (KeyValuePair<uint, uint> item2 in DCAPJGFNDFA.CIONHHIPDAC)
		{
			NLJKKHHDFEF.Add(item2.Key, item2.Value);
		}
		CFKOCPGDHNJ();
	}

	public void OONDAOABAFE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100001) == 1)
		{
			IPMPKBGAMKK dKMPBDOFJNA = new IPMPKBGAMKK();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void GHPCMFOGBIE(ulong IHCHOJFOAAJ, uint KOPEKKOAHAD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DIHHGNKHBKH dIHHGNKHBKH = new DIHHGNKHBKH();
		dIHHGNKHBKH.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
		dIHHGNKHBKH.OMPKIALFHKL = KOPEKKOAHAD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dIHHGNKHBKH, JJKNCOLEFOO);
	}

	public List<CCLIEPEBJPB> BHKENDACEGN(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		if (dataById == null)
		{
			LoggerHelper.Error($"mylog:gun表未找到gunId：{GLMHFKJLMDP}的人形");
			return null;
		}
		foreach (uint item in LKPKEOCIFAI.HPDDIGJLPNE.GetDataById(dataById.CFMHCDOJPNJ).BJHIGAPDGBP)
		{
			List<CCLIEPEBJPB> list2 = MMBPLMEBFAA(item);
			if (list2 != null)
			{
				list.AddRange(list2);
			}
		}
		return list;
	}

	public int DELHDAAOGJI(ulong OCFOPBKDHDE, uint GLMHFKJLMDP, bool EFHMLPBLBNG = true)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.WeaponBelong))
		{
			return 0;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeapon))
		{
			return 0;
		}
		CCLIEPEBJPB cCLIEPEBJPB = HGDIFEELNNH(OCFOPBKDHDE);
		if (cCLIEPEBJPB == null)
		{
			return 0;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			LoggerHelper.Error($"mylog:gun表未找到gunId：{GLMHFKJLMDP}的人形");
			return 0;
		}
		OEOINNCDNLE dataById2 = LKPKEOCIFAI.HPDDIGJLPNE.GetDataById(dataById.CFMHCDOJPNJ);
		int num = 0;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			foreach (CCLIEPEBJPB item2 in CFEFJKFPIOG)
			{
				if (item2.CMJCEJMNODO == item && item2.GJFLGIJOGHH() && item2.IHCHOJFOAAJ != OCFOPBKDHDE && !item2.KNNMIFGJDHH && item2.IILPPJKCLIO > cCLIEPEBJPB.IILPPJKCLIO)
				{
					if (EFHMLPBLBNG)
					{
						return 1;
					}
					num++;
				}
			}
		}
		return num;
	}

	public void DOENJCHHOHD(uint CLEJHENANDK)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("WeaponBreakKey" + CLEJHENANDK, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void ADKEGHJPBPB(JLKEFOFACPN FJIJPJEHALB)
	{
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(FJIJPJEHALB.BJHIGAPDGBP);
		if (cCLIEPEBJPB == null)
		{
			LoggerHelper.Error("替换了不存在的武器皮肤，武器id：" + FJIJPJEHALB.BJHIGAPDGBP);
			return;
		}
		cCLIEPEBJPB.LLEBKFAMJOA(FJIJPJEHALB.PPELAJBDGDG);
		cCLIEPEBJPB.NDIFJBIDMCL();
		OFFOOCNNIHG(cCLIEPEBJPB.IHCHOJFOAAJ);
	}

	private void PLDBFMKFNNC(IOHHEIGOPMJ FJIJPJEHALB)
	{
		DMAIBPDOCDD.PLFEPCEOJHB.OHAOEDBOOPM(FJIJPJEHALB);
	}

	public void LMGJOGHNPEP(uint OIOBOGBHJII)
	{
		HPANKNHPOEM.TryGetValue(OIOBOGBHJII, out var value);
		if (value != 0)
		{
			LCLOPMJDNJM(value);
		}
	}

	public unsafe void CFKOCPGDHNJ()
	{
		if (LHJNKBAHGDC)
		{
			return;
		}
		ABBPCCOIFCD = new Dictionary<uint, bool>();
		DAJDMFHFFMI = new List<uint>();
		List<AEBEOICEDBL> list = LKPKEOCIFAI.GJJPBCEOEGG.GetList();
		List<MKMOGDHAEGO> list2 = new List<MKMOGDHAEGO>();
		foreach (AEBEOICEDBL item in list)
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				if (!JHJOMMOLECF(item2))
				{
					ABBPCCOIFCD.Add(item2, value: false);
					MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item2);
					if (dataById != null)
					{
						list2.Add(dataById);
					}
				}
			}
		}
		foreach (MKMOGDHAEGO item3 in ((IEnumerable<MKMOGDHAEGO>)list2).OrderBy((Func<MKMOGDHAEGO, uint>)((MKMOGDHAEGO o) =>
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Expected I4, but got Unknown
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = 0 - /*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})))
		{
			DAJDMFHFFMI.Add(item3.IHCHOJFOAAJ);
		}
		LHJNKBAHGDC = true;
		APLAKANGPIF();
	}

	public CCLIEPEBJPB MCCIABBBANE(uint CMJCEJMNODO)
	{
		CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(CMJCEJMNODO);
		cCLIEPEBJPB.NDIFJBIDMCL();
		return cCLIEPEBJPB;
	}

	private void HLJFIKLLHDF(uint CLEJHENANDK)
	{
		bool flag = false;
		foreach (CCLIEPEBJPB item in CFEFJKFPIOG)
		{
			if (item.CMJCEJMNODO == CLEJHENANDK)
			{
				flag = true;
				break;
			}
		}
		if (!flag && CJCIMKAIFNJ.ContainsKey(CLEJHENANDK))
		{
			CJCIMKAIFNJ.Remove(CLEJHENANDK);
		}
	}

	private void NIJLDNHPHPK(ONBLJMJKPGA EOECCPNBACE)
	{
		uint num = EOECCPNBACE.OMPKIALFHKL;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.Clear();
			eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.AddRange(EOECCPNBACE.IPBAKPFEIOL);
			eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.Clear();
			eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.AddRange(EOECCPNBACE.FMJKKLNJBLA);
			eOICOPLMKAL.DHANAGEHHOM.HEBPKOOKFJM = EOECCPNBACE.GCIOIBPMONH;
		}
	}

	public void LJAOEIMMNHO(uint KOKKEMABOMA)
	{
		if (HPAKNFOIOFF == null || HPAKNFOIOFF.Count == 0)
		{
			CFKOCPGDHNJ();
		}
		HPAKNFOIOFF.TryGetValue(KOKKEMABOMA, out var value);
		if (value != 0)
		{
			NFGONNDHODL(value);
		}
	}

	public void OLFFHDBLFGM(uint CLEJHENANDK)
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE("WeaponBreakKey" + CLEJHENANDK) == 0)
		{
			HNBEJLIHLEG(CLEJHENANDK);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OONDAOABAFE();
		if (HPEDCLEFCHK == null || HPEDCLEFCHK.Count == 0)
		{
			CFKOCPGDHNJ();
		}
		foreach (uint item in GFLAAKAJJCP)
		{
			if (Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(60u, item))
			{
				NFGONNDHODL(item);
			}
		}
	}

	public void EMNFHLDLBGO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(5008u, NNBJIJDDDEF);
	}

	public BDDICLOEIAF ANFDELIIEHL(PGHELPOPBDP.BNDAEIADJFA KFLIBHFGKKC, uint JCLIANGLPBP, uint BGODAFHIKFL, uint EICKOKPLAJM, MapField<uint, uint> DOIGOCDGIPI, uint CDKEJCCFJEC)
	{
		LGKMAACCKOO lGKMAACCKOO;
		byte pAPJDGEPNMB;
		switch (KFLIBHFGKKC)
		{
		case PGHELPOPBDP.BNDAEIADJFA.Weapon:
			lGKMAACCKOO = LGKMAACCKOO.WeaponSkin;
			pAPJDGEPNMB = 60;
			break;
		case PGHELPOPBDP.BNDAEIADJFA.WeaponPart:
			lGKMAACCKOO = LGKMAACCKOO.WeaponModSkin;
			pAPJDGEPNMB = 61;
			break;
		default:
			throw new ArgumentOutOfRangeException("weaponSkinPanelType", KFLIBHFGKKC, null);
		}
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)lGKMAACCKOO, JCLIANGLPBP);
		bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(pAPJDGEPNMB, JCLIANGLPBP);
		if (num == 1)
		{
			if (!flag)
			{
				return BDDICLOEIAF.Unlock;
			}
			return BDDICLOEIAF.CanUnlock;
		}
		switch (BGODAFHIKFL)
		{
		case 1u:
			if (!Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC((byte)lGKMAACCKOO, EICKOKPLAJM))
			{
				return BDDICLOEIAF.Lock;
			}
			return BDDICLOEIAF.CanUnlock;
		case 2u:
			return BDDICLOEIAF.GoBuy;
		case 3u:
		{
			bool flag2 = false;
			switch (lGKMAACCKOO)
			{
			case LGKMAACCKOO.WeaponSkin:
				flag2 = ICGPNPPILII(JCLIANGLPBP);
				break;
			case LGKMAACCKOO.WeaponModSkin:
				flag2 = Singleton<IDIKFEAIMIJ>.Instance.EPIKBPIPEIB(JCLIANGLPBP);
				break;
			}
			if (!flag2)
			{
				return BDDICLOEIAF.Lock;
			}
			return BDDICLOEIAF.CanUnlock;
		}
		default:
			return BDDICLOEIAF.Lock;
		}
	}

	public void EHOGMKMHAKA(List<uint> NAEGAPEOPEP, List<uint> JAJMANNGAIC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AABPPNLNANN aABPPNLNANN = new AABPPNLNANN();
		for (int i = 0; i < NAEGAPEOPEP.Count; i++)
		{
			aABPPNLNANN.GJBHBNKIADB[NAEGAPEOPEP.get_Item(i)] = JAJMANNGAIC.get_Item(i);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aABPPNLNANN, JJKNCOLEFOO);
	}

	public void JEFDIAANKAA(ulong EICKOKPLAJM, uint JJDBINEHHEK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KHFAFMAEDBF CS_0024_003C_003E8__locals5 = new KHFAFMAEDBF();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.weaponId = EICKOKPLAJM;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301071u, CS_0024_003C_003E8__locals5._003C_003E4__this.HGDIFEELNNH(CS_0024_003C_003E8__locals5.weaponId)?.CMJCEJMNODO);
			}
		}));
		JMFHNLFHLBC jMFHNLFHLBC = new JMFHNLFHLBC();
		jMFHNLFHLBC.BJHIGAPDGBP = (uint)CS_0024_003C_003E8__locals5.weaponId;
		jMFHNLFHLBC.CBLHHMLLKCE = JJDBINEHHEK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jMFHNLFHLBC, JJKNCOLEFOO);
	}

	public void LELBAINCEDC(uint IHCHOJFOAAJ)
	{
		if (IMECNIOMOPN.ContainsKey(IHCHOJFOAAJ))
		{
			CCLIEPEBJPB cCLIEPEBJPB = HGDIFEELNNH(IHCHOJFOAAJ);
			if (cCLIEPEBJPB != null)
			{
				CFEFJKFPIOG.Remove(cCLIEPEBJPB);
				HLJFIKLLHDF(cCLIEPEBJPB.CMJCEJMNODO);
				OLFFHDBLFGM(cCLIEPEBJPB.CMJCEJMNODO);
			}
			IMECNIOMOPN.Remove(IHCHOJFOAAJ);
			ANJCCLHAMFH(IHCHOJFOAAJ);
		}
		if (NLJKKHHDFEF.ContainsKey(IHCHOJFOAAJ))
		{
			NLJKKHHDFEF.Remove(IHCHOJFOAAJ);
		}
	}

	public bool ENEOPKLONDH(uint DJPIENLODCA)
	{
		if (DJPIENLODCA == 0)
		{
			return false;
		}
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(DJPIENLODCA);
		if (dataById == null)
		{
			return false;
		}
		return HOMJKCMHFCE.LCKCNCHCODK(DJPIENLODCA, HOMJKCMHFCE.AMIMOHLAOML.WeaponSkin);
	}

	public bool GDMBCIKIHIP(uint CLEJHENANDK)
	{
		CJCIMKAIFNJ.TryGetValue(CLEJHENANDK, out var value);
		return value;
	}

	public ulong FMOBADCBDJF()
	{
		return KPKDIOIKJAB;
	}

	private void EADKJJALMOK(ANIBEFEANKH FJIJPJEHALB)
	{
	}
}
