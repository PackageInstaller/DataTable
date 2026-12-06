using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public sealed class IHNMOEOLPGL : Singleton<IHNMOEOLPGL>
{
	[CompilerGenerated]
	private sealed class GEHBOPKEAKC
	{
		public Action confirm;

		public GEHBOPKEAKC()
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
	private sealed class BABBDLJMMOO
	{
		public JILGJAOINLB rogue;

		public GEHBOPKEAKC CS_0024_003C_003E8__locals1;

		internal void NKNILEJMOAG(object param)
		{
			CS_0024_003C_003E8__locals1.confirm?.Invoke();
			HECCFFFHAPH(rogue.PFINJNBFBFG);
			uint num = rogue.NLCEOGLCJCH;
			if (num == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueMainPanel);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2MainPanel);
			}
		}

		public BABBDLJMMOO()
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
	private sealed class DNPDHCLPJGC
	{
		public uint planId;

		internal void OCBGANLIEJI(int o)
		{
			if (IKNJDCOHGPN.GMBACJEEACH(planId).EJCBONLLKJL?.DPPEPBPBADN == null)
			{
				OKPECGKGFLA.PNMDJKKDNNF(planId);
			}
		}

		internal void FIKCBOHGAPO(int o)
		{
			if (PBHNNFLPLEH.GMBACJEEACH(planId).EJCBONLLKJL?.DPPEPBPBADN == null)
			{
				PBHNNFLPLEH.ANFGIGBKMGF(planId);
			}
		}

		public DNPDHCLPJGC()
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

	public readonly List<uint> AANNPDJKDCL = new List<uint>();

	private readonly Dictionary<uint, JILGJAOINLB> JENFDLMJFAA = new Dictionary<uint, JILGJAOINLB>();

	private readonly PBHNNFLPLEH CJPNEFPEFHL = new PBHNNFLPLEH();

	private uint CILOLBFHGEB;

	public static uint BBMMCEIGDCP => Singleton<IHNMOEOLPGL>.Instance.CILOLBFHGEB;

	private void HGPCNGJHDAB(NBBFILJPBFP DCAPJGFNDFA)
	{
		AANNPDJKDCL.Clear();
		foreach (uint key in DCAPJGFNDFA.AANNPDJKDCL.Keys)
		{
			AANNPDJKDCL.Add(key);
		}
		AANNPDJKDCL.Sort();
		using List<uint>.Enumerator enumerator2 = AANNPDJKDCL.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			DNPDHCLPJGC CS_0024_003C_003E8__locals8 = new DNPDHCLPJGC();
			CS_0024_003C_003E8__locals8.planId = enumerator2.Current;
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(CS_0024_003C_003E8__locals8.planId);
			if (dataById == null)
			{
				continue;
			}
			if (dataById.HBGJFAHPLDI < EAOCDGOHLLM.PlanFunctionRogue2)
			{
				PBHNNFLPLEH.BMPCFCGMHDN(CS_0024_003C_003E8__locals8.planId, (int o) =>
				{
					if (PBHNNFLPLEH.GMBACJEEACH(CS_0024_003C_003E8__locals8.planId).EJCBONLLKJL?.DPPEPBPBADN == null)
					{
						PBHNNFLPLEH.ANFGIGBKMGF(CS_0024_003C_003E8__locals8.planId);
					}
				});
				continue;
			}
			OKPECGKGFLA.JNAAJAMMLMF(CS_0024_003C_003E8__locals8.planId, (int o) =>
			{
				if (IKNJDCOHGPN.GMBACJEEACH(CS_0024_003C_003E8__locals8.planId).EJCBONLLKJL?.DPPEPBPBADN == null)
				{
					OKPECGKGFLA.PNMDJKKDNNF(CS_0024_003C_003E8__locals8.planId);
				}
			});
		}
	}

	public void PJMAOHGEHLA()
	{
		FDFDHOILDHL();
	}

	public static void FDFDHOILDHL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NHOEPGEJHDD dKMPBDOFJNA = new NHOEPGEJHDD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static void HECCFFFHAPH(uint OAENJCJJELG)
	{
		Singleton<IHNMOEOLPGL>.Instance.CILOLBFHGEB = OAENJCJJELG;
	}

	public static void FGKLIMNOBDB(uint OAENJCJJELG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JILGJAOINLB jILGJAOINLB = NBALAEIFIEO(OAENJCJJELG);
		if (jILGJAOINLB.NLCEOGLCJCH == 1)
		{
			PBHNNFLPLEH.ANFGIGBKMGF(OAENJCJJELG, JJKNCOLEFOO);
		}
		else if (jILGJAOINLB.NLCEOGLCJCH == 2)
		{
			OKPECGKGFLA.PNMDJKKDNNF(OAENJCJJELG, JJKNCOLEFOO);
		}
	}

	public void HIEEPMPIBJD()
	{
		AANNPDJKDCL.Clear();
		foreach (JILGJAOINLB value in JENFDLMJFAA.Values)
		{
			value.NIJCKENBIHJ();
		}
		JENFDLMJFAA.Clear();
		CILOLBFHGEB = 0u;
	}

	public void AFFIHOGGFNA()
	{
		HIEEPMPIBJD();
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NBBFILJPBFP>(AFKDMDMGOAJ.MsgScRougeAllPlans, HGPCNGJHDAB);
		CJPNEFPEFHL.DHANMJGGAFN();
	}

	public static uint AOIBHBJHGID()
	{
		foreach (JILGJAOINLB value in Singleton<IHNMOEOLPGL>.Instance.JENFDLMJFAA.Values)
		{
			if (!value.CHBHOPHEGHL())
			{
				return value.PFINJNBFBFG;
			}
		}
		return 0u;
	}

	public static JILGJAOINLB NBALAEIFIEO(uint OAENJCJJELG = 0u, bool NDDDAAMFJBO = true)
	{
		if (OAENJCJJELG == 0)
		{
			OAENJCJJELG = Singleton<IHNMOEOLPGL>.Instance.CILOLBFHGEB;
		}
		if (OAENJCJJELG == 0)
		{
			OAENJCJJELG = AOIBHBJHGID();
		}
		if (Singleton<IHNMOEOLPGL>.Instance.JENFDLMJFAA.TryGetValue(OAENJCJJELG, out var value))
		{
			return value;
		}
		if (!NDDDAAMFJBO)
		{
			return null;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (dataById != null && dataById.HBGJFAHPLDI < EAOCDGOHLLM.PlanFunctionRogue2)
		{
			value = new CINNJNOFAJP();
			Singleton<IHNMOEOLPGL>.Instance.JENFDLMJFAA.Add(OAENJCJJELG, value);
		}
		else
		{
			value = new IKNJDCOHGPN();
			Singleton<IHNMOEOLPGL>.Instance.JENFDLMJFAA.Add(OAENJCJJELG, value);
		}
		value.PFINJNBFBFG = OAENJCJJELG;
		return value;
	}

	public static T NBALAEIFIEO<T>(uint OAENJCJJELG = 0u, bool NDDDAAMFJBO = true) where T : class, JILGJAOINLB
	{
		JILGJAOINLB jILGJAOINLB = NBALAEIFIEO(OAENJCJJELG, NDDDAAMFJBO);
		if (jILGJAOINLB == null)
		{
			return null;
		}
		if (jILGJAOINLB is T)
		{
			return jILGJAOINLB as T;
		}
		LoggerHelper.Error("肉鸽类型不匹配" + typeof(T).Name);
		return null;
	}

	public static bool DPEMABFIJNJ(uint DOGCBAEDJEO, bool AKDCDBBMJIM = true, Action GJLMBIAACPN = null)
	{
		GEHBOPKEAKC gEHBOPKEAKC = new GEHBOPKEAKC();
		gEHBOPKEAKC.confirm = GJLMBIAACPN;
		using (Dictionary<uint, JILGJAOINLB>.ValueCollection.Enumerator enumerator = Singleton<IHNMOEOLPGL>.Instance.JENFDLMJFAA.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				BABBDLJMMOO CS_0024_003C_003E8__locals8 = new BABBDLJMMOO();
				CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = gEHBOPKEAKC;
				CS_0024_003C_003E8__locals8.rogue = enumerator.Current;
				if (CS_0024_003C_003E8__locals8.rogue.PFINJNBFBFG == DOGCBAEDJEO || CS_0024_003C_003E8__locals8.rogue.CHBHOPHEGHL())
				{
					continue;
				}
				if (AKDCDBBMJIM)
				{
					string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382013), CS_0024_003C_003E8__locals8.rogue.NFOHNMBCPAM());
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object param) =>
					{
						CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.confirm?.Invoke();
						HECCFFFHAPH(CS_0024_003C_003E8__locals8.rogue.PFINJNBFBFG);
						uint num = CS_0024_003C_003E8__locals8.rogue.NLCEOGLCJCH;
						if (num == 1)
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueMainPanel);
						}
						else
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2MainPanel);
						}
					});
				}
				return true;
			}
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NBBFILJPBFP>(AFKDMDMGOAJ.MsgScRougeAllPlans, HGPCNGJHDAB);
		CJPNEFPEFHL.LPGHBBNLIFA();
	}
}
