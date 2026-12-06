using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;

public class COGHNFFEMCF : Singleton<COGHNFFEMCF>
{
	[CompilerGenerated]
	private sealed class IHPNAJPKPPG
	{
		public Action callBack;

		internal void CPKHHPIMMDF(int code)
		{
			if (code == -1000001)
			{
				callBack?.Invoke();
			}
		}

		public IHPNAJPKPPG()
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

	private JMHJOAALMLL NEBAJPJGIEP;

	private List<uint> CNOGIJPGJJJ = new List<uint>();

	private List<uint> EAEGGPAGKPD = new List<uint>();

	public MapField<uint, bool> CGCPPLPALDB = new MapField<uint, bool>();

	public JMHJOAALMLL DBKKEGMMMHP => NEBAJPJGIEP;

	public List<uint> PKJJGCHPCJG => CNOGIJPGJJJ;

	public List<uint> FKAGOEDJEBM => EAEGGPAGKPD;

	public void LPIJKPKLDHK(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CGBMAKNACGN cGBMAKNACGN = new CGBMAKNACGN();
		cGBMAKNACGN.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cGBMAKNACGN, JJKNCOLEFOO);
	}

	public void DELMMHJEOLO(uint GLMHFKJLMDP)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(DBPINAANMKC(GLMHFKJLMDP), 1);
	}

	private void OEFPAAPFPJE(JNADHAKHPFB BPNAMLNEDMJ)
	{
		if (!CGCPPLPALDB.ContainsKey(BPNAMLNEDMJ.LCGJGHODNLB))
		{
			CGCPPLPALDB.Add(BPNAMLNEDMJ.LCGJGHODNLB, value: false);
		}
	}

	private void FJHFHLDCFGA(JMHJOAALMLL BPNAMLNEDMJ)
	{
		NEBAJPJGIEP = BPNAMLNEDMJ;
		if (BPNAMLNEDMJ == null || BPNAMLNEDMJ.EMMIDNDODPD == null)
		{
			return;
		}
		PKJJGCHPCJG.Clear();
		foreach (uint item in BPNAMLNEDMJ.EMMIDNDODPD)
		{
			PKJJGCHPCJG.Add(item);
		}
		FKAGOEDJEBM.Clear();
		foreach (uint item2 in BPNAMLNEDMJ.PCACHMDFEKC)
		{
			FKAGOEDJEBM.Add(item2);
		}
		CGCPPLPALDB = BPNAMLNEDMJ.ACMGFKILNHI;
	}

	public bool KBEPLPLPNDL(uint KMAEHLLIODO)
	{
		LKPKEOCIFAI.MLFLPKAFHGM.ForcePreLoadAll();
		foreach (IFDEINKBFDD item in LKPKEOCIFAI.MLFLPKAFHGM.GetList())
		{
			if (item.BBHADLCJJBB == KMAEHLLIODO)
			{
				return FONGCBLMMJL(item.KOPEKKOAHAD);
			}
		}
		return true;
	}

	public static void DMEFBDBJABD(List<int> JPFCMHEDDEJ, uint IDGHOJCEIKI, RepeatedField<uint> FICABANBCKJ)
	{
		int num = JPFCMHEDDEJ.Count;
		while (num > 1)
		{
			num--;
			int index = UnityEngine.Random.Range(0, num);
			int value = JPFCMHEDDEJ.get_Item(index);
			JPFCMHEDDEJ.set_Item(index, JPFCMHEDDEJ.get_Item(num));
			JPFCMHEDDEJ.set_Item(num, value);
		}
		if (FICABANBCKJ[JPFCMHEDDEJ.get_Item(0)] == IDGHOJCEIKI)
		{
			int count = JPFCMHEDDEJ.Count;
			int index2 = UnityEngine.Random.Range(1, count);
			int value2 = JPFCMHEDDEJ.get_Item(index2);
			JPFCMHEDDEJ.set_Item(index2, JPFCMHEDDEJ.get_Item(0));
			JPFCMHEDDEJ.set_Item(0, value2);
		}
	}

	private void CLCKDBAAHLP(ODCGOMHAPGM BPNAMLNEDMJ)
	{
		if (CGCPPLPALDB.ContainsKey(BPNAMLNEDMJ.LCGJGHODNLB))
		{
			CGCPPLPALDB[BPNAMLNEDMJ.LCGJGHODNLB] = true;
		}
	}

	public static void KHGMCOKBBNE(List<int> JPFCMHEDDEJ)
	{
		int num = JPFCMHEDDEJ.Count;
		while (num > 1)
		{
			num--;
			int index = UnityEngine.Random.Range(0, num);
			int value = JPFCMHEDDEJ.get_Item(index);
			JPFCMHEDDEJ.set_Item(index, JPFCMHEDDEJ.get_Item(num));
			JPFCMHEDDEJ.set_Item(num, value);
		}
	}

	public void LBJMHNBNODJ(uint AGKADOCAFLD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DEPJLEEHCEA dKMPBDOFJNA = new DEPJLEEHCEA
		{
			EJOEJOKBFHH = AGKADOCAFLD
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void BIOEAMNAIDB(EIKDDHGKGID BPNAMLNEDMJ)
	{
		PKJJGCHPCJG.Add(BPNAMLNEDMJ.EJOEJOKBFHH);
		Singleton<MessageSystemEx>.Instance.SendMessage(41317u, BPNAMLNEDMJ.EJOEJOKBFHH);
	}

	public bool FIFGMGOLMDN(uint GLMHFKJLMDP)
	{
		if (!Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(GLMHFKJLMDP))
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE(MGHDIMBFEIL(GLMHFKJLMDP), 0) == 0)
		{
			return true;
		}
		return false;
	}

	public void AIIHCNLPMEA(uint AGKADOCAFLD)
	{
		foreach (uint item in LKPKEOCIFAI.HFHLFPFBNEK.GetDataById(AGKADOCAFLD).GHCJAJHFNLD)
		{
			DELMMHJEOLO(item);
			OLBAKJKFDJI(item);
		}
	}

	private void IDBCNOPBAOC(IFECHBKDLAM BPNAMLNEDMJ)
	{
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JMHJOAALMLL>(AFKDMDMGOAJ.MsgScLobbyAsmrInfo, FJHFHLDCFGA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EIKDDHGKGID>(AFKDMDMGOAJ.MsgScLobbyAsmrUnlockScene, BIOEAMNAIDB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KKGABCBAHDN>(AFKDMDMGOAJ.MsgScLobbyAsmrUnlockGun, FFDDBKAJKFH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ODKDDEACFHF>(AFKDMDMGOAJ.MsgScLobbyAsmrBegin, FFGGNPCMHOF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFECHBKDLAM>(AFKDMDMGOAJ.MsgScLobbyAsmrEnd, IDBCNOPBAOC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JNADHAKHPFB>(AFKDMDMGOAJ.MsgScLobbyWeddingAsmrWatched, OEFPAAPFPJE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ODCGOMHAPGM>(AFKDMDMGOAJ.MsgScLobbyWeddingAsmrClaimReward, CLCKDBAAHLP);
	}

	public List<uint> LCONLJJAKOJ(RepeatedField<uint> JDNHMBLMGCC, int INBEPFFJIJG, uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < JDNHMBLMGCC.Count; i++)
		{
			list2.Add(i);
		}
		uint num = 0u;
		List<uint> list3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.ELFGAKHLHPL(GLMHFKJLMDP, (uint)JDNHMBLMGCC.Count);
		bool flag = INBEPFFJIJG + list3.Count <= JDNHMBLMGCC.Count && list3.Count > 0;
		if (list3.Count >= 1 && !flag)
		{
			num = list3.get_Item(0);
		}
		list.Clear();
		int num2 = 0;
		int num3 = 0;
		while (INBEPFFJIJG > num2 && num3 < 10)
		{
			num3++;
			if (num == 0 && num3 == 1)
			{
				KHGMCOKBBNE(list2);
			}
			else
			{
				DMEFBDBJABD(list2, num, JDNHMBLMGCC);
			}
			for (int j = 0; j < list2.Count; j++)
			{
				if (num2 >= INBEPFFJIJG)
				{
					break;
				}
				uint num4 = JDNHMBLMGCC[list2.get_Item(j)];
				if (!flag || !list3.Contains(num4) || num3 != 1)
				{
					list.Add(JDNHMBLMGCC[list2.get_Item(j)]);
					num2++;
					num = num4;
				}
			}
		}
		return list;
	}

	public void GGPCGFIGDGM(uint JACONMNICNN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (CGCPPLPALDB.ContainsKey(JACONMNICNN) && !CGCPPLPALDB[JACONMNICNN])
		{
			DPCNIJIOCIN dKMPBDOFJNA = new DPCNIJIOCIN
			{
				LCGJGHODNLB = JACONMNICNN
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public Sprite NBLMFCAFKHL(uint OPOPAOCPOBN, string MICLJJNHJEA)
	{
		LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OPOPAOCPOBN);
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(OPOPAOCPOBN);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OPOPAOCPOBN);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(OPOPAOCPOBN);
		}
		string text = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.KHPNDKKKENF.LOOJIMMPAKK).CLPIBAHMDDP;
		uint num = eOICOPLMKAL.BHPPBAAOGMK;
		if (dataById.NFNNCOGKONI == num)
		{
			text = eOICOPLMKAL.DDPHOIPCKLG;
		}
		return APCFNMEIDEM.HFBKNACNAAJ("Img_LobbyASMR_" + text + "_" + MICLJJNHJEA);
	}

	public bool CPIHPIMHCJP(uint GLMHFKJLMDP)
	{
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.CICBJAGANKJ == 0)
		{
			return true;
		}
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) > 0;
	}

	public void CFDOPCDBOAG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (ELCLECKEIGP.PCLGMFHGCAL() && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			ELEJJFIBJIB();
		}
	}

	public void KKBBENLHFEP(uint JACONMNICNN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!CGCPPLPALDB.ContainsKey(JACONMNICNN))
		{
			FBMNEIMAJHM dKMPBDOFJNA = new FBMNEIMAJHM
			{
				LCGJGHODNLB = JACONMNICNN
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void ELEJJFIBJIB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NDBJLIJFEDP dKMPBDOFJNA = new NDBJLIJFEDP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool MNJLMKCHJGG(uint AGKADOCAFLD)
	{
		return true;
	}

	public IFDEINKBFDD GJJIIPPEIFO(uint KMAEHLLIODO)
	{
		LKPKEOCIFAI.MLFLPKAFHGM.ForcePreLoadAll();
		foreach (IFDEINKBFDD item in LKPKEOCIFAI.MLFLPKAFHGM.GetList())
		{
			if (item.BBHADLCJJBB == KMAEHLLIODO)
			{
				return item;
			}
		}
		return null;
	}

	public void DMPKKPBBBNO(uint GLMHFKJLMDP, Action LBMGENDDBAI)
	{
		IHPNAJPKPPG CS_0024_003C_003E8__locals3 = new IHPNAJPKPPG();
		CS_0024_003C_003E8__locals3.callBack = LBMGENDDBAI;
		if (FKAGOEDJEBM.Contains(GLMHFKJLMDP))
		{
			CS_0024_003C_003E8__locals3.callBack?.Invoke();
			return;
		}
		FJFDINAFECK(GLMHFKJLMDP, (int code) =>
		{
			if (code == -1000001)
			{
				CS_0024_003C_003E8__locals3.callBack?.Invoke();
			}
		});
	}

	public void OLBAKJKFDJI(uint GLMHFKJLMDP)
	{
		if (Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(GLMHFKJLMDP))
		{
			PGCDLFJOLEL.JLMFMPLFJFL(MGHDIMBFEIL(GLMHFKJLMDP), 1);
		}
	}

	public void FJFDINAFECK(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LAGNDOGBLGM dKMPBDOFJNA = new LAGNDOGBLGM
		{
			OMPKIALFHKL = GLMHFKJLMDP
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool EHDHLJFCMGO(uint JACONMNICNN)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return false;
		}
		bool flag = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.AHIMLLJCLLP) != null;
		if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(JACONMNICNN) & flag)
		{
			if (CGCPPLPALDB.ContainsKey(JACONMNICNN))
			{
				return !CGCPPLPALDB[JACONMNICNN];
			}
			return true;
		}
		return false;
	}

	public string MGHDIMBFEIL(uint GLMHFKJLMDP)
	{
		return $"AsmrGun_{GLMHFKJLMDP}_RedAsmrFlag";
	}

	public bool FOJAAAAHNPE(uint GLMHFKJLMDP)
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE(DBPINAANMKC(GLMHFKJLMDP), 0) == 0)
		{
			return true;
		}
		return false;
	}

	public int MGCGKAOKEEI(uint AGKADOCAFLD)
	{
		OJOMBBPEAGF dataById = LKPKEOCIFAI.HFHLFPFBNEK.GetDataById(AGKADOCAFLD);
		int result = 0;
		foreach (uint item in dataById.GHCJAJHFNLD)
		{
			bool flag = FOJAAAAHNPE(item);
			bool flag2 = FIFGMGOLMDN(item);
			if (flag)
			{
				result = 2;
			}
			if (flag2 && Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(item))
			{
				return 1;
			}
		}
		return result;
	}

	public bool LAALKEDPJOP(uint JACONMNICNN)
	{
		if (CGCPPLPALDB.ContainsKey(JACONMNICNN))
		{
			return !CGCPPLPALDB[JACONMNICNN];
		}
		return false;
	}

	public string DBPINAANMKC(uint GLMHFKJLMDP)
	{
		return $"AsmrGun_{GLMHFKJLMDP}_NewAsmrFlag";
	}

	public void HIEEPMPIBJD()
	{
		NEBAJPJGIEP = null;
		CNOGIJPGJJJ.Clear();
		EAEGGPAGKPD.Clear();
	}

	private void FFDDBKAJKFH(KKGABCBAHDN BPNAMLNEDMJ)
	{
		FKAGOEDJEBM.Add(BPNAMLNEDMJ.OMPKIALFHKL);
		Singleton<MessageSystemEx>.Instance.SendMessage(41316u, BPNAMLNEDMJ.OMPKIALFHKL);
	}

	public bool FONGCBLMMJL(uint GLMHFKJLMDP)
	{
		return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) != null;
	}

	public void BFDGCPFNCKN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FHHAAJJPDPL dKMPBDOFJNA = new FHHAAJJPDPL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool CNBGIMDLMLG(uint JACONMNICNN)
	{
		if (CGCPPLPALDB.ContainsKey(JACONMNICNN))
		{
			return CGCPPLPALDB[JACONMNICNN];
		}
		return false;
	}

	private void FFGGNPCMHOF(ODKDDEACFHF BPNAMLNEDMJ)
	{
	}
}
