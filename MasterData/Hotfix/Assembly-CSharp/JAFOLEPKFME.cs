using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;

public class JAFOLEPKFME : Singleton<JAFOLEPKFME>
{
	[CompilerGenerated]
	private sealed class BEMHPIBMDJO
	{
		public List<ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH> pendingUninstalls;

		public JAFOLEPKFME _003C_003E4__this;

		public RepeatedField<uint> handmadeInfo;

		public RepeatedField<uint> lobbyHandmadeInfo;

		public bool _inLobby;

		public RepeatedField<NKONNFBHNPD> lobbyHandmadeGift;

		public Action successCallback;

		public Action finishCallback;

		internal void OJAGFEPPAGL(int errCode)
		{
			if (errCode == -1000001)
			{
				foreach (ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH item in pendingUninstalls)
				{
					Singleton<ELCLECKEIGP>.Instance.POFNKEMFOFB(item.IDCDOBMGOKG, item.EEKPIJAHOFK);
					_003C_003E4__this.FDAHPFBLOCI.Remove(item);
				}
				_003C_003E4__this.KJPKHLONHNO(new RepeatedField<uint> { handmadeInfo }, new RepeatedField<uint> { lobbyHandmadeInfo }, _inLobby);
				_003C_003E4__this.NFIOCHNAAKK(new RepeatedField<NKONNFBHNPD> { lobbyHandmadeGift }, _inLobby);
				Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK();
				successCallback?.Invoke();
				Singleton<MessageSystemEx>.Instance.SendMessage(42500u);
			}
			finishCallback?.Invoke();
		}

		public BEMHPIBMDJO()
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
	private sealed class KBFGCPDMNEI
	{
		public JAFOLEPKFME _003C_003E4__this;

		public MapField<ulong, uint> weaponDataInLobby;

		public Action successCallback;

		public Action finishCallback;

		public KBFGCPDMNEI()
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

		internal void KPBEOKGELJO(int errCode)
		{
			if (errCode == -1000001)
			{
				_003C_003E4__this.CHBFJPDILDL(new RepeatedField<ulong> { _003C_003E4__this.KMLFDNKNNPH }, new MapField<ulong, uint> { weaponDataInLobby });
				successCallback?.Invoke();
			}
			finishCallback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class HDHEBCILKKN
	{
		public Action successCallback;

		internal void BPLLCLLKAAC(int errCode)
		{
			if (errCode == -1000001)
			{
				successCallback?.Invoke();
			}
		}

		public HDHEBCILKKN()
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
	private sealed class FOHFGDIBEMO
	{
		public uint roomId;

		public uint placementId;

		internal bool LIBLMMALJDC(ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH item)
		{
			if (item.IDCDOBMGOKG == roomId)
			{
				return item.EEKPIJAHOFK == placementId;
			}
			return false;
		}

		public FOHFGDIBEMO()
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

	public List<LJPHMKHDDBJ> LMLODIPKEGL = new List<LJPHMKHDDBJ>();

	private List<ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH> FDAHPFBLOCI = new List<ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH>();

	public RepeatedField<uint> HGCPNCBCDID = new RepeatedField<uint>();

	public RepeatedField<uint> DPDBKPCDNHJ = new RepeatedField<uint>();

	public RepeatedField<uint> AHECBGOILFI = new RepeatedField<uint>();

	public RepeatedField<uint> LLMLMKPKNNE = new RepeatedField<uint>();

	public RepeatedField<NKONNFBHNPD> PCPOGGFAINE = new RepeatedField<NKONNFBHNPD>();

	public RepeatedField<NKONNFBHNPD> BCDLCHJEEEB = new RepeatedField<NKONNFBHNPD>();

	public uint MFBBLNDDNGC;

	public uint OPLJIBBDCDE;

	private MapField<uint, DAFJBIAPLNJ> PKMNOCDJKPG = new MapField<uint, DAFJBIAPLNJ>();

	private MapField<uint, string> AGIFDHHCLKN = new MapField<uint, string>();

	public List<uint> NGNOGMOAOKE = new List<uint>();

	public RepeatedField<ulong> KIJAKJIHCGP = new RepeatedField<ulong>();

	public RepeatedField<ulong> KMLFDNKNNPH = new RepeatedField<ulong>();

	public MapField<ulong, uint> PCBJBPKBINN = new MapField<ulong, uint>();

	public MapField<ulong, uint> DFLMMPKPAOL = new MapField<ulong, uint>();

	public List<uint> PIELGHEAJII = new List<uint>();

	public Dictionary<uint, ulong> JNAMGDKCLJG()
	{
		Dictionary<uint, ulong> dictionary = new Dictionary<uint, ulong>();
		for (int i = 0; i < KIJAKJIHCGP.Count; i++)
		{
			ulong value = KIJAKJIHCGP[i];
			dictionary.Add((uint)i, value);
		}
		return dictionary;
	}

	private void NMFBECDIKKO(NAOOBPOIPCA IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnHandmadeLetterGet, true, IHIJNGMLPPK.HDHMIKAJJJD);
	}

	private void CHFBEPAPOKI(CKGDGEBLHJD IHIJNGMLPPK)
	{
		if (!AGIFDHHCLKN.ContainsKey(IHIJNGMLPPK.ACIBPBNJPFD))
		{
			AGIFDHHCLKN.Add(IHIJNGMLPPK.ACIBPBNJPFD, IHIJNGMLPPK.HDHMIKAJJJD);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnHandmadeLetterGet, false, IHIJNGMLPPK.HDHMIKAJJJD);
	}

	public bool NHHMGBMCLFK(int DLENGHKMLKF)
	{
		bool result = true;
		if (PIELGHEAJII.Contains((uint)DLENGHKMLKF))
		{
			result = false;
		}
		return result;
	}

	public bool ACHONMAOOHH()
	{
		if (KMLFDNKNNPH.Equals(KIJAKJIHCGP))
		{
			return !DFLMMPKPAOL.Equals(PCBJBPKBINN);
		}
		return true;
	}

	public List<Vector2Int> PONCANNCDOM()
	{
		List<Vector2Int> list = new List<Vector2Int>();
		foreach (ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH item in FDAHPFBLOCI)
		{
			list.Add(new Vector2Int((int)item.IDCDOBMGOKG, (int)item.EEKPIJAHOFK));
		}
		return list;
	}

	public void GDFBNAMINCO(FFOKLPLMDBJ OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !BCDLCHJEEEB.Contains(OIAPNLFMIFI.EJNJEKKMDMC))
		{
			BCDLCHJEEEB.Add(OIAPNLFMIFI.EJNJEKKMDMC);
		}
		FOECHHPCAFN();
	}

	public bool IPFIJHKHLJA(ulong EICKOKPLAJM)
	{
		if (KMLFDNKNNPH != null)
		{
			return KMLFDNKNNPH.Contains(EICKOKPLAJM);
		}
		return false;
	}

	public void LIECKMJFODD(uint KOKKEMABOMA)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		GameSettingConfig.SetBool($"HandmadeGift_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{KOKKEMABOMA}_{dateTime.Month}_{dateTime.Day}", value: true);
	}

	public void NFBKIINOMCG(IList<uint> BCDJDILOPBJ, IList<uint> LEINACBJIGP, IList<uint> PFJGIOPGCFO)
	{
		foreach (uint item in BCDJDILOPBJ)
		{
			if (DPDBKPCDNHJ.Contains(item))
			{
				DPDBKPCDNHJ.Remove(item);
			}
			if (HGCPNCBCDID.Contains(item))
			{
				HGCPNCBCDID.Remove(item);
			}
		}
		foreach (uint item2 in LEINACBJIGP)
		{
			if (LLMLMKPKNNE.Contains(item2))
			{
				LLMLMKPKNNE.Remove(item2);
			}
			if (AHECBGOILFI.Contains(item2))
			{
				AHECBGOILFI.Remove(item2);
			}
		}
		foreach (uint item3 in PFJGIOPGCFO)
		{
			for (int num = BCDLCHJEEEB.Count - 1; num >= 0; num--)
			{
				if (BCDLCHJEEEB[num].ACIBPBNJPFD == item3)
				{
					BCDLCHJEEEB.RemoveAt(num);
				}
			}
			for (int num2 = PCPOGGFAINE.Count - 1; num2 >= 0; num2--)
			{
				if (PCPOGGFAINE[num2].ACIBPBNJPFD == item3)
				{
					PCPOGGFAINE.RemoveAt(num2);
				}
			}
		}
		Singleton<ELCLECKEIGP>.Instance.CGBKAIECHOD(LLMLMKPKNNE);
		Singleton<ELCLECKEIGP>.Instance.LAFGICPDECN(BCDLCHJEEEB);
		Singleton<OCOKBDONLOK>.Instance.CGAICNLHOAN(DPDBKPCDNHJ, LLMLMKPKNNE, MFBBLNDDNGC, OPLJIBBDCDE);
		Singleton<OCOKBDONLOK>.Instance.NPNLGGBPPOH(BCDLCHJEEEB);
	}

	public void BBHIHKJEHOB(int JFDBEBMJNEE)
	{
		KMLFDNKNNPH[JFDBEBMJNEE] = 0uL;
	}

	public bool HIIEBPJCGFN(uint KOKKEMABOMA)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return GameSettingConfig.GetBool($"HandmadeGift_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{KOKKEMABOMA}_{dateTime.Month}_{dateTime.Day}");
	}

	public void MPCCGLAKFJH(JNJGMKLLICE OIAPNLFMIFI, uint MELKPIBOHNJ = 0u, uint PKGAFKCKDCJ = 0u)
	{
		if (MELKPIBOHNJ != 0 && LLMLMKPKNNE.Contains(MELKPIBOHNJ))
		{
			LLMLMKPKNNE.Remove(MELKPIBOHNJ);
		}
		else if (PKGAFKCKDCJ != 0 && DPDBKPCDNHJ.Contains(PKGAFKCKDCJ))
		{
			DPDBKPCDNHJ.Remove(PKGAFKCKDCJ);
		}
		if (OIAPNLFMIFI != null && !LLMLMKPKNNE.Contains(OIAPNLFMIFI.EJNJEKKMDMC))
		{
			LLMLMKPKNNE.Add(OIAPNLFMIFI.EJNJEKKMDMC);
		}
		FOECHHPCAFN();
	}

	public List<LJPHMKHDDBJ> DMGCMOLOGHC()
	{
		foreach (LJPHMKHDDBJ item in LMLODIPKEGL)
		{
			item.OOBMAFNFHCM();
		}
		return LMLODIPKEGL;
	}

	private void MFFNEEJEBLL(GCMEIEFNOOG IHIJNGMLPPK)
	{
		if (!PKMNOCDJKPG.ContainsKey(IHIJNGMLPPK.ACIBPBNJPFD))
		{
			PKMNOCDJKPG.Add(IHIJNGMLPPK.ACIBPBNJPFD, IHIJNGMLPPK.NGGBHGDCFFG);
		}
		if (!AGIFDHHCLKN.ContainsKey(IHIJNGMLPPK.ACIBPBNJPFD))
		{
			AGIFDHHCLKN.Add(IHIJNGMLPPK.ACIBPBNJPFD, IHIJNGMLPPK.HDHMIKAJJJD);
		}
		HKCKGKPNLKC();
	}

	public void HKCKGKPNLKC()
	{
		NGNOGMOAOKE = PKMNOCDJKPG.Keys.ToList();
		NGNOGMOAOKE.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
		{
			if (PKMNOCDJKPG[ACCGGGPIHAM].OMPKIALFHKL != PKMNOCDJKPG[FMDHHEJLPML].OMPKIALFHKL)
			{
				if (PKMNOCDJKPG[ACCGGGPIHAM].OMPKIALFHKL >= PKMNOCDJKPG[FMDHHEJLPML].OMPKIALFHKL)
				{
					return 1;
				}
				return -1;
			}
			return (ACCGGGPIHAM >= FMDHHEJLPML) ? 1 : (-1);
		});
	}

	public void COKECCCMNEA(uint HCGPJEEKLPB)
	{
		if (DPDBKPCDNHJ.Contains(HCGPJEEKLPB))
		{
			DPDBKPCDNHJ.Remove(HCGPJEEKLPB);
		}
		Singleton<OCOKBDONLOK>.Instance.OADCGABLHFG(DPDBKPCDNHJ);
	}

	public bool AKBCPHFDMFM(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		FOHFGDIBEMO CS_0024_003C_003E8__locals4 = new FOHFGDIBEMO();
		CS_0024_003C_003E8__locals4.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals4.placementId = FGCKOBMEKBH;
		return FDAHPFBLOCI.Any((ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH item) => item.IDCDOBMGOKG == CS_0024_003C_003E8__locals4.roomId && item.EEKPIJAHOFK == CS_0024_003C_003E8__locals4.placementId);
	}

	private void AHFJJLFBNPF(DMBLBKBPPOC IHIJNGMLPPK)
	{
		if (PKMNOCDJKPG.ContainsKey(IHIJNGMLPPK.ACIBPBNJPFD))
		{
			PKMNOCDJKPG.Remove(IHIJNGMLPPK.ACIBPBNJPFD);
		}
		HKCKGKPNLKC();
		int num = -1;
		for (int i = 0; i < PCPOGGFAINE.Length; i++)
		{
			if (PCPOGGFAINE[i].ACIBPBNJPFD == IHIJNGMLPPK.ACIBPBNJPFD)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			PCPOGGFAINE.RemoveAt(num);
		}
		KJPKHLONHNO(HGCPNCBCDID, AHECBGOILFI);
		NFIOCHNAAKK(PCPOGGFAINE);
		Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK();
		uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FHLMMPFMAIN(fGGOFDJBDKM);
	}

	public Dictionary<uint, ulong> MAGMHAOILNO()
	{
		Dictionary<uint, ulong> dictionary = new Dictionary<uint, ulong>();
		for (int i = 0; i < KMLFDNKNNPH.Count; i++)
		{
			if (KMLFDNKNNPH[i] != 0L)
			{
				dictionary.Add((uint)i, KMLFDNKNNPH[i]);
			}
		}
		return dictionary;
	}

	public void CHBFJPDILDL(RepeatedField<ulong> CIPOLOCMOPP, MapField<ulong, uint> MNJKLPOOLAF)
	{
		BKGILDKNGEG(CIPOLOCMOPP);
		HOJJMCMHMOO(MNJKLPOOLAF);
		if (null != MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB && null != MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.LHMGIHOPGHN(KIJAKJIHCGP);
		}
	}

	public void NLBDEICANJF(uint KOKKEMABOMA, string DJNKPIAEFBL, uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BNGAOCAOLNF bNGAOCAOLNF = new BNGAOCAOLNF();
		bNGAOCAOLNF.HFECNFHCGGM = KOKKEMABOMA;
		bNGAOCAOLNF.HDHMIKAJJJD = DJNKPIAEFBL;
		bNGAOCAOLNF.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bNGAOCAOLNF, JJKNCOLEFOO);
	}

	public void MHJKMFFJIKM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BMNANNMJHHN dKMPBDOFJNA = new BMNANNMJHHN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void MPBAJBKABOH(RepeatedField<uint> JPFCMHEDDEJ)
	{
		PIELGHEAJII.Clear();
		PIELGHEAJII.AddRange(JPFCMHEDDEJ);
	}

	public void HOPLMAKLCFM()
	{
		FDAHPFBLOCI.Clear();
		DPDBKPCDNHJ.Clear();
		DPDBKPCDNHJ.AddRange(HGCPNCBCDID);
		LLMLMKPKNNE.Clear();
		LLMLMKPKNNE.AddRange(AHECBGOILFI);
		BCDLCHJEEEB.Clear();
		BCDLCHJEEEB.AddRange(PCPOGGFAINE);
		FOECHHPCAFN();
	}

	public DAFJBIAPLNJ DDADDHHOIML(uint FODFCDFMHCG)
	{
		if (PKMNOCDJKPG.ContainsKey(FODFCDFMHCG))
		{
			return PKMNOCDJKPG[FODFCDFMHCG];
		}
		return null;
	}

	public void KMNOMLHMCPK(uint KOKKEMABOMA, string DJNKPIAEFBL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JNLAKMPMCPG jNLAKMPMCPG = new JNLAKMPMCPG();
		jNLAKMPMCPG.HFECNFHCGGM = KOKKEMABOMA;
		jNLAKMPMCPG.HDHMIKAJJJD = DJNKPIAEFBL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jNLAKMPMCPG, JJKNCOLEFOO);
	}

	public void EFJJKNONALL(uint MAPBNAFHLBB)
	{
		ulong num = 0uL;
		foreach (KeyValuePair<ulong, uint> item in DFLMMPKPAOL)
		{
			if (new KGKELGJCHDC(item.Key, item.Value).NDOJOCLFNJM == MAPBNAFHLBB)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0L)
		{
			DFLMMPKPAOL.Remove(num);
		}
		Singleton<ELCLECKEIGP>.Instance.MAOFCALMGAM(DFLMMPKPAOL);
	}

	public void FOECHHPCAFN()
	{
		Singleton<ELCLECKEIGP>.Instance.CGBKAIECHOD(LLMLMKPKNNE);
		Singleton<ELCLECKEIGP>.Instance.LAFGICPDECN(BCDLCHJEEEB);
		Singleton<OCOKBDONLOK>.Instance.CGAICNLHOAN(DPDBKPCDNHJ, LLMLMKPKNNE, MFBBLNDDNGC, OPLJIBBDCDE);
		Singleton<OCOKBDONLOK>.Instance.NPNLGGBPPOH(BCDLCHJEEEB);
		Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK();
	}

	public void JJDONBNMAPJ(Dictionary<uint, ulong> MOANMLEOMAE, MapField<ulong, uint> BICLEMPHCNO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PLGHFNNAOBC pLGHFNNAOBC = new PLGHFNNAOBC();
		pLGHFNNAOBC.GLHHFBJECMD.Add(MOANMLEOMAE);
		pLGHFNNAOBC.LOIGJGJHIAN.Add(BICLEMPHCNO);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLGHFNNAOBC, JJKNCOLEFOO);
	}

	public List<LJPHMKHDDBJ> FDOCAJKIKFN()
	{
		LMLODIPKEGL.Clear();
		foreach (CCLIEPEBJPB item in Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA())
		{
			LMLODIPKEGL.Add(new LJPHMKHDDBJ(item));
		}
		return LMLODIPKEGL;
	}

	public void AEBADNIDNDA(OLADCEFKDHF DMLAAAJAFLL)
	{
		MFBBLNDDNGC = DMLAAAJAFLL.MFBBLNDDNGC;
		OPLJIBBDCDE = DMLAAAJAFLL.OPLJIBBDCDE;
		KJPKHLONHNO(DMLAAAJAFLL.ABMPPHLKAPF, DMLAAAJAFLL.AHECBGOILFI);
		NFIOCHNAAKK(DMLAAAJAFLL.OEJFAPGEMLF);
		CHBFJPDILDL(DMLAAAJAFLL.GOCKJDCIHMA, DMLAAAJAFLL.LOIGJGJHIAN);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeSaveSuccess, null, null);
	}

	public void OIKMAGHHLPJ()
	{
		KMLFDNKNNPH.Clear();
		KMLFDNKNNPH.AddRange(KIJAKJIHCGP);
		DFLMMPKPAOL.Clear();
		DFLMMPKPAOL.Add(PCBJBPKBINN);
		Singleton<ELCLECKEIGP>.Instance.MAOFCALMGAM(DFLMMPKPAOL);
	}

	public bool EEAFBDOGEIN(ulong EICKOKPLAJM)
	{
		if (DFLMMPKPAOL != null)
		{
			return DFLMMPKPAOL.ContainsKey(EICKOKPLAJM);
		}
		return false;
	}

	public LJPHMKHDDBJ HCHCPPPHFMD(ulong IHCHOJFOAAJ)
	{
		foreach (LJPHMKHDDBJ item in LMLODIPKEGL)
		{
			if (item.HOHEFNPLCLH == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public void AICJHDNPFOO(uint FODFCDFMHCG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (AGIFDHHCLKN.ContainsKey(FODFCDFMHCG))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnHandmadeLetterGet, false, AGIFDHHCLKN[FODFCDFMHCG]);
			return;
		}
		GJLHNCCEIPC gJLHNCCEIPC = new GJLHNCCEIPC();
		gJLHNCCEIPC.ACIBPBNJPFD = FODFCDFMHCG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gJLHNCCEIPC, JJKNCOLEFOO);
	}

	public void EFNINAIMOOF(uint KLPEHBEGGGG)
	{
		OPLJIBBDCDE = KLPEHBEGGGG;
	}

	public void EBKKIKEMKBE(JNJGMKLLICE HKIDDMFJHPM)
	{
		if (HKIDDMFJHPM != null && LLMLMKPKNNE.Contains(HKIDDMFJHPM.EJNJEKKMDMC))
		{
			LLMLMKPKNNE.Remove(HKIDDMFJHPM.EJNJEKKMDMC);
		}
		FOECHHPCAFN();
	}

	private void AOOIDNOINOG(LKFODLPGCGG DMLAAAJAFLL)
	{
		MFBBLNDDNGC = DMLAAAJAFLL.GNLIGLGICJE.MFBBLNDDNGC;
		OPLJIBBDCDE = DMLAAAJAFLL.GNLIGLGICJE.OPLJIBBDCDE;
		KJPKHLONHNO(DMLAAAJAFLL.GNLIGLGICJE.ABMPPHLKAPF, DMLAAAJAFLL.GNLIGLGICJE.AHECBGOILFI);
		NFIOCHNAAKK(DMLAAAJAFLL.GNLIGLGICJE.OEJFAPGEMLF);
		CHBFJPDILDL(DMLAAAJAFLL.GNLIGLGICJE.GOCKJDCIHMA, DMLAAAJAFLL.GNLIGLGICJE.LOIGJGJHIAN);
		MPBAJBKABOH(DMLAAAJAFLL.LINNPCKLKMP);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeSaveSuccess, null, null);
	}

	public void KMBNMONJJBI(RepeatedField<NKONNFBHNPD> JHLAKGCENHM)
	{
		PCPOGGFAINE = JHLAKGCENHM;
		BCDLCHJEEEB.Clear();
		BCDLCHJEEEB.AddRange(PCPOGGFAINE);
		Singleton<ELCLECKEIGP>.Instance.LAFGICPDECN(BCDLCHJEEEB);
	}

	public void NFIOCHNAAKK(RepeatedField<NKONNFBHNPD> JHLAKGCENHM, bool PKMOINEKCNC = true)
	{
		KMBNMONJJBI(JHLAKGCENHM);
		if (PKMOINEKCNC && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			Singleton<OCOKBDONLOK>.Instance.NPNLGGBPPOH(JHLAKGCENHM);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LKFODLPGCGG>(AFKDMDMGOAJ.MsgScControlRoomScheme, AOOIDNOINOG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CIBIKMCNBCN>(AFKDMDMGOAJ.MsgScControlRoomSetWeaponExhibition, NGBPBAIJFMD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CANLPIKCEJD>(AFKDMDMGOAJ.MsgScLobbyHandmadeGiftInfo, EBDDLIIINCB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GCMEIEFNOOG>(AFKDMDMGOAJ.MsgScLobbyHandwrittenGiftAdd, MFFNEEJEBLL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NAOOBPOIPCA>(AFKDMDMGOAJ.MsgScLobbyHandmadeGiftWordsCheck, NMFBECDIKKO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CKGDGEBLHJD>(AFKDMDMGOAJ.MsgScLobbyHandwrittenGiftGetWords, CHFBEPAPOKI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DMBLBKBPPOC>(AFKDMDMGOAJ.MsgScLobbyHandmadeDelete, AHFJJLFBNPF);
	}

	public void LCCKMHPJABB(uint EFLEKIENMMF)
	{
		MFBBLNDDNGC = EFLEKIENMMF;
	}

	private void BKGILDKNGEG(RepeatedField<ulong> ENKEAOJHMPA)
	{
		KIJAKJIHCGP = new RepeatedField<ulong>();
		if (ENKEAOJHMPA != null)
		{
			KIJAKJIHCGP.AddRange(ENKEAOJHMPA);
		}
		while (KIJAKJIHCGP.Count < 9)
		{
			KIJAKJIHCGP.Add(0uL);
		}
		KMLFDNKNNPH.Clear();
		KMLFDNKNNPH.AddRange(KIJAKJIHCGP);
	}

	public void BNFBNGILFME(uint ACJCNAEDBAE = 0u, Action EMOKKBAOCPE = null)
	{
		HDHEBCILKKN CS_0024_003C_003E8__locals2 = new HDHEBCILKKN();
		CS_0024_003C_003E8__locals2.successCallback = EMOKKBAOCPE;
		if (!Singleton<ELCLECKEIGP>.Instance.MKIODLAGNAD(ACJCNAEDBAE))
		{
			return;
		}
		ANPEJKABBJA pAAMEFLHNON = Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM();
		Singleton<ELCLECKEIGP>.Instance.KFOACCOJONM(pAAMEFLHNON, (int errCode) =>
		{
			if (errCode == -1000001)
			{
				CS_0024_003C_003E8__locals2.successCallback?.Invoke();
			}
		});
	}

	public bool JMGOECLMJII()
	{
		if (FDAHPFBLOCI.Count <= 0 && DPDBKPCDNHJ.Equals(HGCPNCBCDID) && LLMLMKPKNNE.Equals(AHECBGOILFI))
		{
			return !BCDLCHJEEEB.Equals(PCPOGGFAINE);
		}
		return true;
	}

	public void JOIKCEJELBK(Dictionary<uint, Dictionary<uint, HGOCGFLJGEH>> JIBBIPLIHJD)
	{
		if (JIBBIPLIHJD == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in JIBBIPLIHJD)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (HGOCGFLJGEH value in item.Value.Values)
			{
				if (!AKBCPHFDMFM(item.Key, value.FGCKOBMEKBH))
				{
					if (value.ALOAMFEFOGN != 0)
					{
						Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(value.ALOAMFEFOGN)?.BMPACPECLBM();
					}
					else if (value.DIFPDBHBDAA != 0)
					{
						Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(value.DIFPDBHBDAA)?.BMPACPECLBM();
					}
				}
			}
		}
	}

	public void IHMDJEHCIBP(ulong EICKOKPLAJM, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < KMLFDNKNNPH.Count)
		{
			if (EEAFBDOGEIN(EICKOKPLAJM))
			{
				DFLMMPKPAOL.Remove(EICKOKPLAJM);
				KMLFDNKNNPH[JFDBEBMJNEE] = EICKOKPLAJM;
				Singleton<ELCLECKEIGP>.Instance.MAOFCALMGAM(DFLMMPKPAOL);
			}
			else if (IPFIJHKHLJA(EICKOKPLAJM))
			{
				int index = KMLFDNKNNPH.IndexOf(EICKOKPLAJM);
				KMLFDNKNNPH[index] = 0uL;
				KMLFDNKNNPH[JFDBEBMJNEE] = EICKOKPLAJM;
			}
			else
			{
				KMLFDNKNNPH[JFDBEBMJNEE] = EICKOKPLAJM;
			}
		}
	}

	public void GGEGOOGOIFA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LCBNCNOHKBH dKMPBDOFJNA = new LCBNCNOHKBH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void HOJJMCMHMOO(MapField<ulong, uint> MPAJFOBBIJE)
	{
		PCBJBPKBINN = MPAJFOBBIJE;
		DFLMMPKPAOL.Clear();
		DFLMMPKPAOL.Add(PCBJBPKBINN);
		Singleton<ELCLECKEIGP>.Instance.MAOFCALMGAM(DFLMMPKPAOL);
		FDOCAJKIKFN();
	}

	public void GLFGOPOJCNA(uint HCGPJEEKLPB, uint MELKPIBOHNJ = 0u, uint PKGAFKCKDCJ = 0u)
	{
		if (MELKPIBOHNJ != 0 && LLMLMKPKNNE.Contains(MELKPIBOHNJ))
		{
			LLMLMKPKNNE.Remove(MELKPIBOHNJ);
			Singleton<ELCLECKEIGP>.Instance.CGBKAIECHOD(LLMLMKPKNNE);
		}
		else if (PKGAFKCKDCJ != 0 && DPDBKPCDNHJ.Contains(PKGAFKCKDCJ))
		{
			DPDBKPCDNHJ.Remove(PKGAFKCKDCJ);
		}
		if (!DPDBKPCDNHJ.Contains(HCGPJEEKLPB))
		{
			DPDBKPCDNHJ.Add(HCGPJEEKLPB);
		}
		if (MELKPIBOHNJ != 0)
		{
			Singleton<OCOKBDONLOK>.Instance.CGAICNLHOAN(DPDBKPCDNHJ, LLMLMKPKNNE, MFBBLNDDNGC, OPLJIBBDCDE);
			Singleton<OCOKBDONLOK>.Instance.NPNLGGBPPOH(BCDLCHJEEEB);
		}
		else
		{
			Singleton<OCOKBDONLOK>.Instance.OADCGABLHFG(DPDBKPCDNHJ);
		}
	}

	public void GGPIBIFGPOC(RepeatedField<uint> DHDLCINHFED)
	{
		AHECBGOILFI = DHDLCINHFED;
		LLMLMKPKNNE.Clear();
		LLMLMKPKNNE.AddRange(AHECBGOILFI);
		Singleton<ELCLECKEIGP>.Instance.CGBKAIECHOD(LLMLMKPKNNE);
	}

	public bool IMJBMOIMKKP(uint MKCJOCBBDMM)
	{
		if (DPDBKPCDNHJ != null)
		{
			return DPDBKPCDNHJ.Contains(MKCJOCBBDMM);
		}
		return false;
	}

	public RepeatedField<uint> OOEAEOEMGAP()
	{
		return DPDBKPCDNHJ;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LKFODLPGCGG>(AFKDMDMGOAJ.MsgScControlRoomScheme, AOOIDNOINOG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CIBIKMCNBCN>(AFKDMDMGOAJ.MsgScControlRoomSetWeaponExhibition, NGBPBAIJFMD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CANLPIKCEJD>(AFKDMDMGOAJ.MsgScLobbyHandmadeGiftInfo, EBDDLIIINCB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GCMEIEFNOOG>(AFKDMDMGOAJ.MsgScLobbyHandwrittenGiftAdd, MFFNEEJEBLL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NAOOBPOIPCA>(AFKDMDMGOAJ.MsgScLobbyHandmadeGiftWordsCheck, NMFBECDIKKO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CKGDGEBLHJD>(AFKDMDMGOAJ.MsgScLobbyHandwrittenGiftGetWords, CHFBEPAPOKI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DMBLBKBPPOC>(AFKDMDMGOAJ.MsgScLobbyHandmadeDelete, AHFJJLFBNPF);
	}

	public void ANAEMPFJBPE(ulong EICKOKPLAJM)
	{
		DFLMMPKPAOL.Remove(EICKOKPLAJM);
		Singleton<ELCLECKEIGP>.Instance.MAOFCALMGAM(DFLMMPKPAOL);
	}

	public void KJPKHLONHNO(RepeatedField<uint> EHGFCKGNIJI, RepeatedField<uint> DHDLCINHFED, bool PKMOINEKCNC = true)
	{
		NNNBBOICGNJ(EHGFCKGNIJI);
		GGPIBIFGPOC(DHDLCINHFED);
		if (PKMOINEKCNC && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.HandmadeRoom))
		{
			Singleton<OCOKBDONLOK>.Instance.CGAICNLHOAN(EHGFCKGNIJI, DHDLCINHFED, MFBBLNDDNGC, OPLJIBBDCDE);
		}
	}

	public void GHELDCDKOHB(FFOKLPLMDBJ OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && BCDLCHJEEEB.Contains(OIAPNLFMIFI.EJNJEKKMDMC))
		{
			BCDLCHJEEEB.Remove(OIAPNLFMIFI.EJNJEKKMDMC);
		}
		FOECHHPCAFN();
	}

	public void FBBKKCLCABL(uint KOKKEMABOMA)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (uint item in LLMLMKPKNNE)
		{
			if (item >> 16 == KOKKEMABOMA)
			{
				repeatedField.Add(item);
			}
		}
		foreach (uint item2 in repeatedField)
		{
			LLMLMKPKNNE.Remove(item2);
		}
		FOECHHPCAFN();
	}

	public void JIMDLBGOBOB(uint ACJCNAEDBAE = 0u, bool KPOADNAGJPC = true, Action EMOKKBAOCPE = null, Action MPKADOCJKHE = null)
	{
		BEMHPIBMDJO CS_0024_003C_003E8__locals24 = new BEMHPIBMDJO();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24._inLobby = KPOADNAGJPC;
		CS_0024_003C_003E8__locals24.successCallback = EMOKKBAOCPE;
		CS_0024_003C_003E8__locals24.finishCallback = MPKADOCJKHE;
		if (!JMGOECLMJII())
		{
			CS_0024_003C_003E8__locals24.finishCallback?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals24.handmadeInfo = OOEAEOEMGAP();
		CS_0024_003C_003E8__locals24.lobbyHandmadeInfo = Singleton<ELCLECKEIGP>.Instance.APAGCCFHDAB(ACJCNAEDBAE);
		CS_0024_003C_003E8__locals24.lobbyHandmadeGift = Singleton<ELCLECKEIGP>.Instance.NIOLMNACBJE(ACJCNAEDBAE);
		CS_0024_003C_003E8__locals24.pendingUninstalls = FDAHPFBLOCI.ToList();
		Singleton<OCOKBDONLOK>.Instance.CGPBDEGOBAL(CS_0024_003C_003E8__locals24.handmadeInfo, CS_0024_003C_003E8__locals24.lobbyHandmadeInfo, CS_0024_003C_003E8__locals24.lobbyHandmadeGift, CS_0024_003C_003E8__locals24.pendingUninstalls, (int errCode) =>
		{
			if (errCode == -1000001)
			{
				foreach (ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH item in CS_0024_003C_003E8__locals24.pendingUninstalls)
				{
					Singleton<ELCLECKEIGP>.Instance.POFNKEMFOFB(item.IDCDOBMGOKG, item.EEKPIJAHOFK);
					CS_0024_003C_003E8__locals24._003C_003E4__this.FDAHPFBLOCI.Remove(item);
				}
				CS_0024_003C_003E8__locals24._003C_003E4__this.KJPKHLONHNO(new RepeatedField<uint> { CS_0024_003C_003E8__locals24.handmadeInfo }, new RepeatedField<uint> { CS_0024_003C_003E8__locals24.lobbyHandmadeInfo }, CS_0024_003C_003E8__locals24._inLobby);
				CS_0024_003C_003E8__locals24._003C_003E4__this.NFIOCHNAAKK(new RepeatedField<NKONNFBHNPD> { CS_0024_003C_003E8__locals24.lobbyHandmadeGift }, CS_0024_003C_003E8__locals24._inLobby);
				Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK();
				CS_0024_003C_003E8__locals24.successCallback?.Invoke();
				Singleton<MessageSystemEx>.Instance.SendMessage(42500u);
			}
			CS_0024_003C_003E8__locals24.finishCallback?.Invoke();
		});
	}

	private void NGBPBAIJFMD(CIBIKMCNBCN BPNAMLNEDMJ)
	{
	}

	[CompilerGenerated]
	private int FJMKEFOBBOL(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		if (PKMNOCDJKPG[ACCGGGPIHAM].OMPKIALFHKL != PKMNOCDJKPG[FMDHHEJLPML].OMPKIALFHKL)
		{
			if (PKMNOCDJKPG[ACCGGGPIHAM].OMPKIALFHKL >= PKMNOCDJKPG[FMDHHEJLPML].OMPKIALFHKL)
			{
				return 1;
			}
			return -1;
		}
		if (ACCGGGPIHAM >= FMDHHEJLPML)
		{
			return 1;
		}
		return -1;
	}

	public void AGBCJFGLIMO(uint ACJCNAEDBAE = 0u, Action EMOKKBAOCPE = null, Action MPKADOCJKHE = null)
	{
		KBFGCPDMNEI CS_0024_003C_003E8__locals11 = new KBFGCPDMNEI();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.successCallback = EMOKKBAOCPE;
		CS_0024_003C_003E8__locals11.finishCallback = MPKADOCJKHE;
		if (!ACHONMAOOHH())
		{
			CS_0024_003C_003E8__locals11.finishCallback?.Invoke();
			return;
		}
		Dictionary<uint, ulong> mOANMLEOMAE = MAGMHAOILNO();
		CS_0024_003C_003E8__locals11.weaponDataInLobby = Singleton<ELCLECKEIGP>.Instance.MPKIFBNKHCE(ACJCNAEDBAE);
		JJDONBNMAPJ(mOANMLEOMAE, CS_0024_003C_003E8__locals11.weaponDataInLobby, (int errCode) =>
		{
			if (errCode == -1000001)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.CHBFJPDILDL(new RepeatedField<ulong> { CS_0024_003C_003E8__locals11._003C_003E4__this.KMLFDNKNNPH }, new MapField<ulong, uint> { CS_0024_003C_003E8__locals11.weaponDataInLobby });
				CS_0024_003C_003E8__locals11.successCallback?.Invoke();
			}
			CS_0024_003C_003E8__locals11.finishCallback?.Invoke();
		});
	}

	private void EBDDLIIINCB(CANLPIKCEJD IHIJNGMLPPK)
	{
		PKMNOCDJKPG = IHIJNGMLPPK.NGNOGMOAOKE;
		HKCKGKPNLKC();
	}

	public bool CBDCBBELDMH(ulong EICKOKPLAJM)
	{
		if (KMLFDNKNNPH == null || !KMLFDNKNNPH.Contains(EICKOKPLAJM))
		{
			if (DFLMMPKPAOL != null)
			{
				return DFLMMPKPAOL.ContainsKey(EICKOKPLAJM);
			}
			return false;
		}
		return true;
	}

	public void NNNBBOICGNJ(RepeatedField<uint> EHGFCKGNIJI)
	{
		HGCPNCBCDID = EHGFCKGNIJI;
		DPDBKPCDNHJ.Clear();
		DPDBKPCDNHJ.AddRange(HGCPNCBCDID);
	}

	public bool DPNDAIGAHIC()
	{
		int num = 0;
		foreach (KeyValuePair<uint, int> item in Singleton<EEDEOLNDCFF>.Instance.ELBPONJNNOP(LGKMAACCKOO.LobbyHandmadeGift))
		{
			num += item.Value;
		}
		foreach (KeyValuePair<uint, int> item2 in Singleton<EEDEOLNDCFF>.Instance.ELBPONJNNOP(LGKMAACCKOO.LobbyHandmadeGift2))
		{
			num += item2.Value;
		}
		return num > 0;
	}

	public void HIEEPMPIBJD()
	{
		FDAHPFBLOCI.Clear();
		KIJAKJIHCGP = null;
		PCBJBPKBINN = null;
	}

	public void PAAKBPOICIM(ulong EICKOKPLAJM, uint CNBGFGJEDHG)
	{
		if (IPFIJHKHLJA(EICKOKPLAJM))
		{
			int index = KMLFDNKNNPH.IndexOf(EICKOKPLAJM);
			KMLFDNKNNPH[index] = 0uL;
		}
		if (EEAFBDOGEIN(EICKOKPLAJM))
		{
			DFLMMPKPAOL.Remove(EICKOKPLAJM);
		}
		KGKELGJCHDC kGKELGJCHDC = new KGKELGJCHDC(EICKOKPLAJM, CNBGFGJEDHG);
		ulong num = 0uL;
		foreach (KeyValuePair<ulong, uint> item in DFLMMPKPAOL)
		{
			KGKELGJCHDC kGKELGJCHDC2 = new KGKELGJCHDC(item.Key, item.Value);
			if (kGKELGJCHDC.NDOJOCLFNJM == kGKELGJCHDC2.NDOJOCLFNJM)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0L)
		{
			DFLMMPKPAOL.Remove(num);
		}
		DFLMMPKPAOL[EICKOKPLAJM] = CNBGFGJEDHG;
		Singleton<ELCLECKEIGP>.Instance.MAOFCALMGAM(DFLMMPKPAOL);
	}

	public bool IAAPHMJKFHA(uint MKCJOCBBDMM)
	{
		if (LLMLMKPKNNE != null)
		{
			return LLMLMKPKNNE.Contains(MKCJOCBBDMM);
		}
		return false;
	}

	public void AAKIDIEMLKA(uint LIEBKFOMIHG = 0u)
	{
		if (LIEBKFOMIHG != 0)
		{
			if (DPDBKPCDNHJ.Contains(LIEBKFOMIHG))
			{
				DPDBKPCDNHJ.Remove(LIEBKFOMIHG);
			}
			if (HGCPNCBCDID.Contains(LIEBKFOMIHG))
			{
				HGCPNCBCDID.Remove(LIEBKFOMIHG);
			}
		}
	}

	public int IKBFPPLDPLJ(uint DIFPDBHBDAA)
	{
		int num = 0;
		foreach (KeyValuePair<uint, DAFJBIAPLNJ> item in PKMNOCDJKPG)
		{
			if (item.Value.GCOIMLPPGIH == DIFPDBHBDAA)
			{
				num++;
			}
		}
		return num;
	}

	public void BIBJADDAENJ(ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH OIAPNLFMIFI)
	{
		if (!AKBCPHFDMFM(OIAPNLFMIFI.IDCDOBMGOKG, OIAPNLFMIFI.EEKPIJAHOFK))
		{
			FDAHPFBLOCI.Add(OIAPNLFMIFI);
		}
	}
}
