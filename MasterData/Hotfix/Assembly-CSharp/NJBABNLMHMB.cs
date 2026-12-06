using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class NJBABNLMHMB : global::IDMLPJNFGGC<NJBABNLMHMB>
{
	[CompilerGenerated]
	private sealed class INPFCHOMHMB
	{
		public NJBABNLMHMB _003C_003E4__this;

		public FPMEMJGMAJF callback;

		public INPFCHOMHMB()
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

		internal void AFAILHMKIGJ(int errorCode)
		{
			_003C_003E4__this.CIMEFHJEDGJ(errorCode);
			callback(errorCode);
		}
	}

	[CompilerGenerated]
	private sealed class AGPCJJIMKEA
	{
		public NJBABNLMHMB _003C_003E4__this;

		public FPMEMJGMAJF callback;

		internal void AFAILHMKIGJ(int errorCode)
		{
			_003C_003E4__this.CIMEFHJEDGJ(errorCode);
			callback(errorCode);
		}

		public AGPCJJIMKEA()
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

	private Dictionary<uint, IIMAMLOJAMM> EDINLEAJCLO = new Dictionary<uint, IIMAMLOJAMM>();

	private void JAHGGNPOHHP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u) == 52)
		{
			LPMJBJNIIGE();
		}
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLEGEGBLHFN>(AFKDMDMGOAJ.MsgScActivityNewSystemReward, OHDHFEIHFKJ);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, JAHGGNPOHHP);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.NewSystemMission;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		APEHDDDIHCN(BBADBPKMNDA);
		if (EDINLEAJCLO.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (value.LMJNFBEDHLO())
			{
				return value.BBBIBGDDHBL();
			}
			return value.KMHCGJFBKIG();
		}
		return false;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LLEGEGBLHFN>(AFKDMDMGOAJ.MsgScActivityNewSystemReward, OHDHFEIHFKJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, JAHGGNPOHHP);
	}

	private void OHDHFEIHFKJ(LLEGEGBLHFN IHIJNGMLPPK)
	{
		Singleton<AGGGDPHMFMI>.Instance.LMNLENEMPIG(IHIJNGMLPPK.KPHCPDGPJBC, IHIJNGMLPPK.OLHCEDOOEKK);
		LPMJBJNIIGE();
	}

	public override void PDMONGPIPCG()
	{
	}

	public override void HIEEPMPIBJD()
	{
		foreach (KeyValuePair<uint, IIMAMLOJAMM> item in EDINLEAJCLO)
		{
			item.Value.HIEEPMPIBJD();
		}
		EDINLEAJCLO.Clear();
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/NewSystemMission";
	}

	public void NDHNIOLLOCP(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JLCFBGNKNGE dKMPBDOFJNA = new JLCFBGNKNGE
		{
			KPHCPDGPJBC = BBADBPKMNDA
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override bool MNDOCNPDAIJ(uint BBADBPKMNDA)
	{
		if (Singleton<AGGGDPHMFMI>.Instance.MHLMOEBFOCN(BBADBPKMNDA) <= 0)
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
			if (dataById != null)
			{
				return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.INGKKACELNO;
			}
		}
		return false;
	}

	public void HOPPAOLLMHI(uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		INPFCHOMHMB CS_0024_003C_003E8__locals5 = new INPFCHOMHMB();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals5.callback == null)
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.NewSystem, EMOAEIIAJCD, CIMEFHJEDGJ);
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.NewSystem, EMOAEIIAJCD, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.CIMEFHJEDGJ(errorCode);
			CS_0024_003C_003E8__locals5.callback(errorCode);
		});
	}

	public void HOPPAOLLMHI(uint[] EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AGPCJJIMKEA CS_0024_003C_003E8__locals5 = new AGPCJJIMKEA();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals5.callback == null)
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.NewSystem, EMOAEIIAJCD, CIMEFHJEDGJ);
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.NewSystem, EMOAEIIAJCD, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.CIMEFHJEDGJ(errorCode);
			CS_0024_003C_003E8__locals5.callback(errorCode);
		});
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		APEHDDDIHCN(BBADBPKMNDA);
		if (EDINLEAJCLO.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (!value.JNDMKGADLOC())
			{
				return 0u;
			}
			return 1u;
		}
		return 0u;
	}

	private void CIMEFHJEDGJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			LPMJBJNIIGE();
		}
	}

	private void APEHDDDIHCN(uint BBADBPKMNDA)
	{
		if (!EDINLEAJCLO.ContainsKey(BBADBPKMNDA))
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
			if (dataById != null && (ulong)dataById.NLCEOGLCJCH == (ulong)BBEDDENLMAH() && !EDINLEAJCLO.ContainsKey(dataById.BJHIGAPDGBP))
			{
				IIMAMLOJAMM iIMAMLOJAMM = new IIMAMLOJAMM();
				iIMAMLOJAMM.LPGHBBNLIFA(dataById.BJHIGAPDGBP);
				EDINLEAJCLO.Add(dataById.BJHIGAPDGBP, iIMAMLOJAMM);
			}
		}
	}

	public IIMAMLOJAMM LJEFMIOKHNP(uint BBADBPKMNDA)
	{
		APEHDDDIHCN(BBADBPKMNDA);
		if (EDINLEAJCLO.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value;
		}
		return null;
	}

	public override void FCJANODCMOJ()
	{
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		for (int i = 0; i < list.Count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = list.get_Item(i);
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aBODIJCIPCF.BJHIGAPDGBP);
			if ((ulong)dataById.NLCEOGLCJCH == (ulong)BBEDDENLMAH() && !EDINLEAJCLO.ContainsKey(dataById.BJHIGAPDGBP))
			{
				IIMAMLOJAMM iIMAMLOJAMM = new IIMAMLOJAMM();
				iIMAMLOJAMM.LPGHBBNLIFA(dataById.BJHIGAPDGBP);
				EDINLEAJCLO.Add(dataById.BJHIGAPDGBP, iIMAMLOJAMM);
			}
		}
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
