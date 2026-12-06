using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;

public class INJOENDPKPA : Singleton<INJOENDPKPA>
{
	[CompilerGenerated]
	private sealed class EMGMDMHIEBM
	{
		public AGHCPJJAOJM lobbyInterTypeData;

		public EMGMDMHIEBM()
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

		internal void GAADKLGFNAD()
		{
			IOKLAPKIICI.PJGMCHGLMAD(lobbyInterTypeData);
		}
	}

	public List<uint> ABONKNPBHOO = new List<uint>();

	public MapField<uint, IDDCPLALBNL.HNKOLBJAOEE.INHFFMIMLMD> BADHABIEAPK = new MapField<uint, IDDCPLALBNL.HNKOLBJAOEE.INHFFMIMLMD>();

	public void HIEEPMPIBJD()
	{
	}

	private void JAOAIKBPHIK()
	{
	}

	private int EGCCPAHKJDF(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		int num = 0;
		for (int i = 0; i < LKPKEOCIFAI.IHMIGPPBMCB.EHKCIHGKCAE.Count; i++)
		{
			if (ANBLLJCOING(LKPKEOCIFAI.IHMIGPPBMCB.EHKCIHGKCAE[i]))
			{
				num++;
			}
		}
		return num;
	}

	private void AKNPFALFICJ(MEICGPEPCCH IALCNEAMIKK)
	{
		ABONKNPBHOO = IALCNEAMIKK.MBFMPGDLIKN.ToList();
		List<JJMMCMGCCEC> content = JEMANPNGFNJ(ABONKNPBHOO, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.DENEADNFHLI, JOFMILILBAA: true, JAOAIKBPHIK);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ChangeMaylingChooseInterTypes, null, content);
	}

	public void LDLFKINPAHO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MCFONJOEDEF dKMPBDOFJNA = new MCFONJOEDEF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool ANBLLJCOING(uint IHCHOJFOAAJ)
	{
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(IHCHOJFOAAJ);
		if (dataById != null && dataById.OBFLGGFFPNH)
		{
			if (BADHABIEAPK.TryGetValue(1u, out var value))
			{
				return !value.AILLJFKNAEJ.Contains(IHCHOJFOAAJ);
			}
			return true;
		}
		return false;
	}

	public void FNCCKCKLDPA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ANKPNJKELND dKMPBDOFJNA = new ANKPNJKELND();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void FHBOCMDDALD(List<uint> OAJKGOFFLOC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KPFGJLEOGEH kPFGJLEOGEH = new KPFGJLEOGEH();
		for (int i = 0; i < OAJKGOFFLOC.Count; i++)
		{
			kPFGJLEOGEH.MBFMPGDLIKN.Add(OAJKGOFFLOC.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kPFGJLEOGEH, JJKNCOLEFOO);
	}

	private void IKOHOEFKAHE(JPNNHLJJPOF IALCNEAMIKK)
	{
		if (BADHABIEAPK.TryGetValue((uint)IALCNEAMIKK.NLCEOGLCJCH, out var value))
		{
			value.AILLJFKNAEJ.AddRange(IALCNEAMIKK.ECOIFIJDAPI.AILLJFKNAEJ);
		}
		else
		{
			BADHABIEAPK.Add((uint)IALCNEAMIKK.NLCEOGLCJCH, IALCNEAMIKK.ECOIFIJDAPI);
		}
	}

	private void PJLOBLONFAL(LBDNHOJFBJN IALCNEAMIKK)
	{
		BADHABIEAPK = IALCNEAMIKK.DFGMFOHMBBI.GOCAMJAKBHG;
	}

	public void HGAJAFKIFIM(BCJFMOOFIGA PAPJDGEPNMB, List<uint> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IPLJKHDDHAL iPLJKHDDHAL = new IPLJKHDDHAL();
		iPLJKHDDHAL.NLCEOGLCJCH = PAPJDGEPNMB;
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			iPLJKHDDHAL.AILLJFKNAEJ.Add(CJNGNFKPNBF.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iPLJKHDDHAL, JJKNCOLEFOO);
	}

	public List<JJMMCMGCCEC> JEMANPNGFNJ(List<uint> KCBAPABMOID, IHHBMCADHEK KLEKEKBHFIK, bool JOFMILILBAA = true, Action JFCDIDAFEJB = null)
	{
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		for (int i = 0; i < KCBAPABMOID.Count; i++)
		{
			EMGMDMHIEBM CS_0024_003C_003E8__locals2 = new EMGMDMHIEBM();
			CS_0024_003C_003E8__locals2.lobbyInterTypeData = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(KCBAPABMOID.get_Item(i));
			list.Add(new JJMMCMGCCEC(KLEKEKBHFIK, () =>
			{
				IOKLAPKIICI.PJGMCHGLMAD(CS_0024_003C_003E8__locals2.lobbyInterTypeData);
			}, KCBAPABMOID.get_Item(i)));
		}
		if (JOFMILILBAA)
		{
			list.Add(new JJMMCMGCCEC(null, JFCDIDAFEJB, 999u));
		}
		return (from o in (from p in list
				group p by p.JCKKEMPFJOB).Select((Func<IGrouping<string, JJMMCMGCCEC>, JJMMCMGCCEC>)((IGrouping<string, JJMMCMGCCEC> g) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}))
			orderby o.DGHHDPMHDAG
			select o).ToList();
	}

	private void NMJDEKMKENG(KFMLCHGPEBD IALCNEAMIKK)
	{
		ABONKNPBHOO = IALCNEAMIKK.MBFMPGDLIKN.ToList();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KFMLCHGPEBD>(AFKDMDMGOAJ.MsgScGetLobbyMeilingConfig, NMJDEKMKENG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MEICGPEPCCH>(AFKDMDMGOAJ.MsgScSetLobbyMeilingConfig, AKNPFALFICJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBDNHOJFBJN>(AFKDMDMGOAJ.MsgScRedDotInfo, PJLOBLONFAL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JPNNHLJJPOF>(AFKDMDMGOAJ.MsgScRedDotRead, IKOHOEFKAHE);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/MayLingTopIcon", EGCCPAHKJDF);
	}
}
