using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class NFEBLKDCHJI : Singleton<NFEBLKDCHJI>
{
	[CompilerGenerated]
	private sealed class BJCFGOMIAKP
	{
		public uint partyId;

		public NFEBLKDCHJI _003C_003E4__this;

		public BJCFGOMIAKP()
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

		internal CFOGLNCPGHF OEKDBENIOGC(KeyValuePair<uint, uint> v)
		{
			uint key = v.Key;
			uint value = v.Value;
			CFOGLNCPGHF cFOGLNCPGHF = _003C_003E4__this.EHCCFMPBLHH(partyId, key);
			cFOGLNCPGHF.BPICDOLIBMF((int)value);
			return cFOGLNCPGHF;
		}
	}

	public Dictionary<uint, Dictionary<uint, CFOGLNCPGHF>> BLHGFHOHNFA = new Dictionary<uint, Dictionary<uint, CFOGLNCPGHF>>();

	private Dictionary<uint, uint> GJKDANMMEID = new Dictionary<uint, uint>();

	public void JEBEDOJOAEM(uint PKKBGPMCCOA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGMOGDFGODI iGMOGDFGODI = new IGMOGDFGODI();
		iGMOGDFGODI.MJBLFKOOPJB = PKKBGPMCCOA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iGMOGDFGODI, JJKNCOLEFOO);
	}

	public void HIEEPMPIBJD()
	{
		BLHGFHOHNFA.Clear();
		GJKDANMMEID.Clear();
	}

	public void MCEJPKPAKCN(uint PKKBGPMCCOA, uint KANBFHACCCK, uint NKJCNKBAONH, FPMEMJGMAJF JJKNCOLEFOO = null, bool LELADMBHKGM = true)
	{
		GJLMNDPLNEK gJLMNDPLNEK = new GJLMNDPLNEK();
		gJLMNDPLNEK.MJBLFKOOPJB = PKKBGPMCCOA;
		gJLMNDPLNEK.DMHCKOJOPNN = KANBFHACCCK;
		gJLMNDPLNEK.HJFGHNAKGIA = NKJCNKBAONH;
		if (LELADMBHKGM)
		{
			EHCCFMPBLHH(PKKBGPMCCOA, KANBFHACCCK).BPICDOLIBMF((int)NKJCNKBAONH);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gJLMNDPLNEK, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JEBBGGNHCHA>(AFKDMDMGOAJ.MsgScLobbyPartyInfo, OIODOFMILEI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MDOMNINEAIF>(AFKDMDMGOAJ.MsgScLobbyPartyAvgSelect, HJPANJMLIAM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMMKOEJKGIG>(AFKDMDMGOAJ.MsgScLobbyPartyGetAvgSelectionRate, DAJFNJLMOND);
	}

	public CFOGLNCPGHF EHCCFMPBLHH(uint PKKBGPMCCOA, uint KANBFHACCCK)
	{
		if (BLHGFHOHNFA.ContainsKey(PKKBGPMCCOA))
		{
			if (BLHGFHOHNFA.get_Item(PKKBGPMCCOA).ContainsKey(KANBFHACCCK))
			{
				return BLHGFHOHNFA.get_Item(PKKBGPMCCOA).get_Item(KANBFHACCCK);
			}
			CFOGLNCPGHF cFOGLNCPGHF = new CFOGLNCPGHF(KANBFHACCCK);
			BLHGFHOHNFA.get_Item(PKKBGPMCCOA).set_Item(KANBFHACCCK, cFOGLNCPGHF);
			return cFOGLNCPGHF;
		}
		CFOGLNCPGHF cFOGLNCPGHF2 = new CFOGLNCPGHF(KANBFHACCCK);
		BLHGFHOHNFA.set_Item(PKKBGPMCCOA, new Dictionary<uint, CFOGLNCPGHF> { { KANBFHACCCK, cFOGLNCPGHF2 } });
		return cFOGLNCPGHF2;
	}

	private void HJPANJMLIAM(MDOMNINEAIF HPGIOLDJHMG)
	{
		if (HPGIOLDJHMG != null)
		{
			EHCCFMPBLHH(HPGIOLDJHMG.MJBLFKOOPJB, HPGIOLDJHMG.DMHCKOJOPNN).BPICDOLIBMF((int)HPGIOLDJHMG.HJFGHNAKGIA);
		}
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JEBBGGNHCHA>(AFKDMDMGOAJ.MsgScLobbyPartyInfo, OIODOFMILEI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MDOMNINEAIF>(AFKDMDMGOAJ.MsgScLobbyPartyAvgSelect, HJPANJMLIAM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FMMKOEJKGIG>(AFKDMDMGOAJ.MsgScLobbyPartyGetAvgSelectionRate, DAJFNJLMOND);
	}

	private void DAJFNJLMOND(FMMKOEJKGIG HPGIOLDJHMG)
	{
		if (HPGIOLDJHMG == null)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = HPGIOLDJHMG.LOKAJHAJNPJ.ToDictionary((KeyValuePair<uint, uint> k) => k.Key, (KeyValuePair<uint, uint> v) => v.Value);
		foreach (KeyValuePair<uint, HFHKNAIFFPE> item in HPGIOLDJHMG.PHLGLILIGEJ)
		{
			uint key = item.Key;
			Dictionary<uint, ulong> dNPFGDDMAEJ = ((IEnumerable<KeyValuePair<uint, ulong>>)item.Value.CFAGEAGKLIM).ToDictionary((Func<KeyValuePair<uint, ulong>, uint>)((KeyValuePair<uint, ulong> k) => k.Key), (Func<KeyValuePair<uint, ulong>, ulong>)((KeyValuePair<uint, ulong> v) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: Invalid branch target*/;
			}));
			if (dictionary.TryGetValue(key, out var value))
			{
				EHCCFMPBLHH(HPGIOLDJHMG.MJBLFKOOPJB, key).OINCPAGPICM(value, dNPFGDDMAEJ);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41700u, this);
	}

	public bool OMPKAGDNAEG(uint KANBFHACCCK)
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_avg_cps_{KANBFHACCCK}") == 1;
	}

	private void OIODOFMILEI(JEBBGGNHCHA HPGIOLDJHMG)
	{
		if (HPGIOLDJHMG == null)
		{
			return;
		}
		BLHGFHOHNFA.Clear();
		foreach (KeyValuePair<uint, GBFJCKGNEJP> item in HPGIOLDJHMG.JFPOJBGBCDM)
		{
			BJCFGOMIAKP CS_0024_003C_003E8__locals5 = new BJCFGOMIAKP();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.partyId = item.Key;
			if (item.Value != null && item.Value.PINONLILILJ != null && item.Value.PINONLILILJ.BNGMEMKFBKJ != null)
			{
				BLHGFHOHNFA.set_Item(CS_0024_003C_003E8__locals5.partyId, item.Value.PINONLILILJ.BNGMEMKFBKJ.ToDictionary((KeyValuePair<uint, uint> k) => k.Key, (KeyValuePair<uint, uint> v) =>
				{
					uint key = v.Key;
					uint value = v.Value;
					CFOGLNCPGHF cFOGLNCPGHF = CS_0024_003C_003E8__locals5._003C_003E4__this.EHCCFMPBLHH(CS_0024_003C_003E8__locals5.partyId, key);
					cFOGLNCPGHF.BPICDOLIBMF((int)value);
					return cFOGLNCPGHF;
				}));
			}
		}
	}

	public void JLBCHPELHEA(uint KANBFHACCCK)
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_avg_cps_{KANBFHACCCK}", 1);
	}

	public Dictionary<uint, CFOGLNCPGHF> OAEIBMFIPKK(uint PKKBGPMCCOA)
	{
		if (!BLHGFHOHNFA.ContainsKey(PKKBGPMCCOA))
		{
			BLHGFHOHNFA.set_Item(PKKBGPMCCOA, new Dictionary<uint, CFOGLNCPGHF>());
		}
		return BLHGFHOHNFA.get_Item(PKKBGPMCCOA);
	}

	public uint OCCLIKDDPHB(uint KANBFHACCCK)
	{
		if (GJKDANMMEID.Count == 0)
		{
			foreach (PGHHLLCJJJH item in LKPKEOCIFAI.EBBBJOHEIII.GetList())
			{
				foreach (uint item2 in item.ODNCPBIPDNK)
				{
					GJKDANMMEID.set_Item(item2, item.BJHIGAPDGBP);
				}
			}
		}
		if (GJKDANMMEID.ContainsKey(KANBFHACCCK))
		{
			return GJKDANMMEID.get_Item(KANBFHACCCK);
		}
		return 0u;
	}
}
