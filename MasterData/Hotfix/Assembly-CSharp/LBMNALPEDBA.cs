using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LobbyEventManager;
using LogEngine;
using UnityEngine;

public class LBMNALPEDBA : PNIJFNJEHDI
{
	[CompilerGenerated]
	private sealed class ILPLEFFMEBO
	{
		public LBMNALPEDBA _003C_003E4__this;

		public uint roomId;

		public ILPLEFFMEBO()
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

		internal void GALLGFHNFOA(object a)
		{
			_003C_003E4__this.AHOGEALDJKG = null;
			_003C_003E4__this.MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(roomId));
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			_003C_003E4__this.AGHEPICFMBJ = true;
			if (_003C_003E4__this.APBCEIEMFPP)
			{
				_003C_003E4__this.MIBPEAMAHKI.GCLHOLIDLLP(roomId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HICENBHGKPC
	{
		public LBMNALPEDBA _003C_003E4__this;

		public uint roomId;

		internal void LMGJGIKHACH(object a)
		{
			LoggerHelper.Info("[LobbyEventManager] OnRoomUnlockTimer executed start");
			Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
			_003C_003E4__this.MIBPEAMAHKI.CKLCOEJHIBK();
			_003C_003E4__this.POIMCOJDIDD?.OFCHJEBIIKP();
			_003C_003E4__this.POIMCOJDIDD = null;
			_003C_003E4__this.MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(roomId));
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(roomId);
			_003C_003E4__this.MIBPEAMAHKI.GCLHOLIDLLP(roomId);
			LoggerHelper.Info("[LobbyEventManager] OnRoomUnlockTimer executed end");
		}

		public HICENBHGKPC()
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
	private sealed class AHEBCEOFHGB
	{
		public uint partId;

		public LBMNALPEDBA _003C_003E4__this;

		public AHEBCEOFHGB()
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

		internal void MNCGIMGHADP(object a)
		{
			LoggerHelper.Info("[LobbyEventManager] OnFurnitureUnlockedTimer executed start");
			uint num = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(partId)?.FDDMBOMMIPI ?? 0;
			uint num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager?.EEIEEAHLPLH ?? 0;
			if (num != 0 && num == num2)
			{
				LoggerHelper.Info($"[LobbyEventManager] Refresh Room[{num}]'s Event cuz part unlocked");
				Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
				_003C_003E4__this.MIBPEAMAHKI.CKLCOEJHIBK();
				_003C_003E4__this.LFEFIHFLEFM?.OFCHJEBIIKP();
				_003C_003E4__this.LFEFIHFLEFM = null;
				_003C_003E4__this.MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(num));
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(num);
				_003C_003E4__this.MIBPEAMAHKI.GCLHOLIDLLP(num);
			}
			LoggerHelper.Info("[LobbyEventManager] OnFurnitureUnlockedTimer executed end");
		}
	}

	private bool GGPCNLGBNII;

	public GameObject EJMHAJEAJJK;

	public GameObject AAGHJLFKKCE;

	public GameObject LCMIFIKKPNA;

	private List<BaseLobbyEvent> NMAGKNIKLDM = new List<BaseLobbyEvent>();

	private LobbyEventManagerData MIBPEAMAHKI;

	public bool HCGAAHFKMGH;

	private bool KKIHPMALLCB;

	private AJKNCHEJGEA CGDNKOGJEMJ;

	private AJKNCHEJGEA JLHKHLANNKD;

	private AJKNCHEJGEA AHOGEALDJKG;

	private AJKNCHEJGEA FKPNFJBPNPH;

	private AJKNCHEJGEA KAFECLEGNHE;

	private AJKNCHEJGEA DLNMOKKMODC;

	private AJKNCHEJGEA POIMCOJDIDD;

	private AJKNCHEJGEA LFEFIHFLEFM;

	private AJKNCHEJGEA JDEGGNPJCHF;

	private AJKNCHEJGEA CDEGFNLABHL;

	private bool PMNMKLECBBH;

	private bool BHJKLDOPBGK;

	private bool AGHEPICFMBJ;

	private bool APBCEIEMFPP;

	private List<uint> JKKOGKPBBHK = new List<uint>();

	private bool DKPAKIBOHCI;

	private bool EKGAGJIGFPE;

	private bool NNILKJNLMAN;

	private AJKNCHEJGEA GAJNGAGGPIJ;

	public LobbyEventManagerData KAALFCONENL => MIBPEAMAHKI;

	public bool PABMNOPOPGP
	{
		get
		{
			return KKIHPMALLCB;
		}
		set
		{
			KKIHPMALLCB = value;
		}
	}

	public void MLFDDCJFJMM(uint FGGOFDJBDKM, bool MJGPOGGHDLM)
	{
		if (!ICFFHLCGGLG())
		{
			return;
		}
		if (!JKKOGKPBBHK.Contains(FGGOFDJBDKM))
		{
			JKKOGKPBBHK.Add(FGGOFDJBDKM);
		}
		if (JDEGGNPJCHF != null)
		{
			JDEGGNPJCHF.OFCHJEBIIKP();
		}
		JDEGGNPJCHF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
		{
			List<uint> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			foreach (uint item in JKKOGKPBBHK)
			{
				if (!list.Contains(item))
				{
					MIBPEAMAHKI.IOCAOCHFDNC(new List<uint> { item });
				}
			}
			JKKOGKPBBHK.Clear();
		});
	}

	[CompilerGenerated]
	private void FHAFENBPMHP(object ACCGGGPIHAM)
	{
		List<uint> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		foreach (uint item in JKKOGKPBBHK)
		{
			if (!list.Contains(item))
			{
				MIBPEAMAHKI.IOCAOCHFDNC(new List<uint> { item });
			}
		}
		JKKOGKPBBHK.Clear();
	}

	public void DDDDOPHFLOI(uint HEFNDHNDOCP, uint GIGHBJDICDN)
	{
		if (ICFFHLCGGLG())
		{
			APBCEIEMFPP = true;
			if (AGHEPICFMBJ)
			{
				MIBPEAMAHKI.GCLHOLIDLLP(GIGHBJDICDN);
			}
		}
	}

	private void GANEFENADLL()
	{
		if (Singleton<ELCLECKEIGP>.Instance != null && !(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null) && !GGPCNLGBNII)
		{
			GGPCNLGBNII = true;
			HCGAAHFKMGH = false;
			MIBPEAMAHKI = Singleton<ELCLECKEIGP>.Instance.KAALFCONENL;
			MIBPEAMAHKI.OENGMPFEKOL(this);
			FBIBJMDICPO();
			EJMHAJEAJJK = new GameObject("[LobbyEventSpotRoot]");
			EJMHAJEAJJK.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
			EJMHAJEAJJK.transform.localPosition = Vector3.zero;
			AAGHJLFKKCE = new GameObject("[Running]");
			AAGHJLFKKCE.transform.SetParent(EJMHAJEAJJK.transform);
			AAGHJLFKKCE.transform.localPosition = Vector3.zero;
			LCMIFIKKPNA = new GameObject("[Pending]");
			LCMIFIKKPNA.transform.SetParent(EJMHAJEAJJK.transform);
			LCMIFIKKPNA.transform.localPosition = Vector3.zero;
			OCPKOJOMJJE.IBHLNCGFODE(EJMHAJEAJJK, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			NNILKJNLMAN = false;
		}
	}

	public void BCLIBOLDEJM(uint EBIKBKEKOHI)
	{
		if (ICFFHLCGGLG())
		{
			MIBPEAMAHKI.NENEJEAMDKJ(EBIKBKEKOHI);
		}
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null) && LobbyHelper.CPNLJKGNMAK() && ICFFHLCGGLG() && (!(DKMPBDOFJNA.NGKDJOAJPGD is int num) || num != 40002))
		{
			CDEGFNLABHL?.OFCHJEBIIKP();
			CDEGFNLABHL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
			{
				CDEGFNLABHL = null;
				CJOFPPCELBN();
			});
		}
	}

	private void EEPDPPBBOIG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = DKMPBDOFJNA.PGLIFEADPLM;
		uint key = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (KAALFCONENL.EventId2Event.TryGetValue(key, out var value) && value.DNDOBEEJKNA())
		{
			value.HPEMFOAJBLD();
		}
	}

	public void HBAEDNPMFAO(BaseLobbyEvent KKCAMPFJIIM)
	{
		if (NMAGKNIKLDM.Contains(KKCAMPFJIIM))
		{
			NMAGKNIKLDM.Remove(KKCAMPFJIIM);
		}
	}

	[CompilerGenerated]
	private void OOJDNLGBCJC(object ACCGGGPIHAM)
	{
		CDEGFNLABHL = null;
		CJOFPPCELBN();
	}

	private void KBIFGICJPLF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			if (GAJNGAGGPIJ != null)
			{
				GAJNGAGGPIJ.OFCHJEBIIKP();
			}
			GAJNGAGGPIJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
			{
				uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
				Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
				MIBPEAMAHKI.CKLCOEJHIBK();
				GAJNGAGGPIJ = null;
				MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(fGGOFDJBDKM));
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
				MIBPEAMAHKI.GCLHOLIDLLP(fGGOFDJBDKM);
			});
		}
	}

	private void KENDMIKPAJD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ICFFHLCGGLG() && IHIJNGMLPPK != null && IHIJNGMLPPK.NGKDJOAJPGD != null)
		{
			LNLBGHFDECJ lNLBGHFDECJ = (LNLBGHFDECJ)IHIJNGMLPPK.NGKDJOAJPGD;
			if (lNLBGHFDECJ.OMPKIALFHKL != 0)
			{
				MIBPEAMAHKI.EPGHKBKIOLE(lNLBGHFDECJ.OMPKIALFHKL);
			}
		}
	}

	private void OAGCCDEDIFJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = DKMPBDOFJNA.PGLIFEADPLM;
		List<uint> list = (List<uint>)DKMPBDOFJNA.NGKDJOAJPGD;
		uint key = list.get_Item(0);
		list.get_Item(1);
		if (KAALFCONENL.EventId2Event.TryGetValue(key, out var value))
		{
			value.JBOIJIJMKMO();
			if (value.Priority == LDLFGDNEKJI.Core)
			{
				Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
				MIBPEAMAHKI.CKLCOEJHIBK();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			}
		}
	}

	public List<uint> GHJBDMBPKOF(uint FGGOFDJBDKM)
	{
		List<uint> list = new List<uint>();
		foreach (BaseLobbyEvent @event in MIBPEAMAHKI.Events)
		{
			if (@event.DNDOBEEJKNA() && @event.EventRoomId == FGGOFDJBDKM)
			{
				list.AddRange(@event.EventGuns.ToList());
			}
		}
		return list;
	}

	public bool EJECNEKDCLK(uint LHIDNGKLHBP)
	{
		if (MIBPEAMAHKI == null)
		{
			LoggerHelper.Error("LobbyEventManager CheckEventIsFinished _eventData = null " + LHIDNGKLHBP);
			return false;
		}
		BaseLobbyEvent baseLobbyEvent = MIBPEAMAHKI.JCHGNBBGDJO(LHIDNGKLHBP);
		if (baseLobbyEvent == null)
		{
			LoggerHelper.Error("LobbyEventManager CheckEventIsFinished evt = null " + LHIDNGKLHBP);
			return false;
		}
		return baseLobbyEvent.ANCLLGMIGPE();
	}

	private void IJDBJPJHKLJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyEventStart, EEPDPPBBOIG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyEventFinished, PGACBNDKIFM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyEventAvgCheckPoint, OAGCCDEDIFJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, EEPOBLHPDAI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(300006u, KBIFGICJPLF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41505u, HAICGMDONOO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41504u, KENDMIKPAJD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41507u, BBAOMPCFBON);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyPartUnlock, HOMKCAMJEGL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
	}

	public override void DBACAELENFL()
	{
		NNILKJNLMAN = false;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GNLNCPBEFCH -= GNLNCPBEFCH;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= MLFDDCJFJMM;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGDOHCBPJHH -= NGDOHCBPJHH;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.DDDDOPHFLOI += DDDDOPHFLOI;
		}
		if (CGDNKOGJEMJ != null)
		{
			CGDNKOGJEMJ.OFCHJEBIIKP();
		}
		CGDNKOGJEMJ = null;
		if (JLHKHLANNKD != null)
		{
			JLHKHLANNKD.OFCHJEBIIKP();
		}
		JLHKHLANNKD = null;
		AGHEPICFMBJ = false;
		if (AHOGEALDJKG != null)
		{
			AHOGEALDJKG.OFCHJEBIIKP();
		}
		AHOGEALDJKG = null;
		POIMCOJDIDD?.OFCHJEBIIKP();
		POIMCOJDIDD = null;
		LFEFIHFLEFM?.OFCHJEBIIKP();
		LFEFIHFLEFM = null;
		if (KAFECLEGNHE != null)
		{
			KAFECLEGNHE.OFCHJEBIIKP();
		}
		KAFECLEGNHE = null;
		if (DLNMOKKMODC != null)
		{
			DLNMOKKMODC.OFCHJEBIIKP();
		}
		DLNMOKKMODC = null;
		if (GAJNGAGGPIJ != null)
		{
			GAJNGAGGPIJ.OFCHJEBIIKP();
		}
		GAJNGAGGPIJ = null;
		if (CDEGFNLABHL != null)
		{
			CDEGFNLABHL.OFCHJEBIIKP();
		}
		CDEGFNLABHL = null;
		DKPAKIBOHCI = true;
		KAALFCONENL.ABMBLJHEBGN();
		NMAGKNIKLDM.Clear();
		IJDBJPJHKLJ();
		GGPCNLGBNII = false;
		JKKOGKPBBHK.Clear();
	}

	public uint MMHNFNCIDLJ(uint GLMHFKJLMDP)
	{
		if (!MIBPEAMAHKI.LockedGunIds2RoomId.ContainsKey(GLMHFKJLMDP))
		{
			return 0u;
		}
		return MIBPEAMAHKI.LockedGunIds2RoomId.get_Item(GLMHFKJLMDP);
	}

	public override void CLOLOIGJNFF()
	{
		GANEFENADLL();
	}

	public bool AGGJONELHOE(uint GLMHFKJLMDP)
	{
		return MIBPEAMAHKI.LockedGunIds.Contains(GLMHFKJLMDP);
	}

	public void GHDKBELONEM(uint GLMHFKJLMDP)
	{
		if (ICFFHLCGGLG())
		{
			MIBPEAMAHKI.EPGHKBKIOLE(GLMHFKJLMDP);
		}
	}

	public void BDMHEJLIFBL()
	{
		PMNMKLECBBH = true;
		if (ICFFHLCGGLG())
		{
			HIBAIPBEILH();
		}
	}

	private void HIBAIPBEILH()
	{
		if (PMNMKLECBBH && BHJKLDOPBGK)
		{
			if (KAFECLEGNHE != null)
			{
				KAFECLEGNHE.OFCHJEBIIKP();
			}
			KAFECLEGNHE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
			{
				PMNMKLECBBH = false;
				BHJKLDOPBGK = false;
				KAFECLEGNHE = null;
				uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
				MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(fGGOFDJBDKM));
				MIBPEAMAHKI.GCLHOLIDLLP(fGGOFDJBDKM);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(fGGOFDJBDKM);
			});
		}
	}

	[CompilerGenerated]
	private void GHOJAPHALKI(object ACCGGGPIHAM)
	{
		uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
		MIBPEAMAHKI.CKLCOEJHIBK();
		GAJNGAGGPIJ = null;
		MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(fGGOFDJBDKM));
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		MIBPEAMAHKI.GCLHOLIDLLP(fGGOFDJBDKM);
	}

	public void BLEHEJLPIHE(bool LLJMCIFGKLM = false)
	{
		if (EKGAGJIGFPE && (LLJMCIFGKLM || LobbyHelper.PGNKHAHKBGE) && MIBPEAMAHKI != null && (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null) || !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.OtherPanel) && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			if (CGDNKOGJEMJ != null)
			{
				CGDNKOGJEMJ.OFCHJEBIIKP();
			}
			CGDNKOGJEMJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPHHALPPCME) =>
			{
				MIBPEAMAHKI.DBODOPFKCOH();
			});
		}
	}

	public override void HIMGLOBHPPI()
	{
		GANEFENADLL();
		foreach (BaseLobbyEvent item in NMAGKNIKLDM)
		{
			item?.LKOLLIOIEBI();
		}
	}

	private void CJOFPPCELBN()
	{
		if (MIBPEAMAHKI == null)
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF == null || !(mCCHHLJGDBF is MLICAFOJDLO))
		{
			return;
		}
		uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		foreach (BaseLobbyEvent item in KPJBCGCJAKD(fGGOFDJBDKM))
		{
			if (item.IsActivated && item.EventAlivetype == NHKMFJNKABH.Auto && HJFIHDFHLNM.PDBKILLJELK(item.EventSpotData, out var _))
			{
				item.ICMNGAMEHMG();
			}
		}
		foreach (BaseLobbyEvent @event in MIBPEAMAHKI.Events)
		{
			if (@event.IsActivated && @event.EventAlivetype == NHKMFJNKABH.EnterLobby)
			{
				@event.GCLHOLIDLLP();
			}
		}
	}

	private void BNMKMLDABAE()
	{
		if (ICFFHLCGGLG() && DKPAKIBOHCI && EKGAGJIGFPE)
		{
			if (DLNMOKKMODC != null)
			{
				DLNMOKKMODC.OFCHJEBIIKP();
			}
			DLNMOKKMODC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object ACCGGGPIHAM) =>
			{
				DLNMOKKMODC = null;
				MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH));
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
				MIBPEAMAHKI.GCLHOLIDLLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
				BLEHEJLPIHE(LLJMCIFGKLM: true);
			});
		}
	}

	private void EEPOBLHPDAI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is uint)
		{
			uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			if (num != 0 && num == 44011)
			{
				Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
				MIBPEAMAHKI.CKLCOEJHIBK();
				HDHBPLBCFEH();
			}
		}
	}

	private void FBIBJMDICPO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyEventStart, EEPDPPBBOIG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyEventFinished, PGACBNDKIFM);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyEventAvgCheckPoint, OAGCCDEDIFJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, EEPOBLHPDAI);
		Singleton<MessageSystemEx>.Instance.AddListener(300006u, KBIFGICJPLF);
		Singleton<MessageSystemEx>.Instance.AddListener(41505u, HAICGMDONOO);
		Singleton<MessageSystemEx>.Instance.AddListener(41504u, KENDMIKPAJD);
		Singleton<MessageSystemEx>.Instance.AddListener(41507u, BBAOMPCFBON);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyPartUnlock, HOMKCAMJEGL);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
	}

	public void KMFGKDFFKDC()
	{
		EKGAGJIGFPE = true;
		BNMKMLDABAE();
	}

	public void GNLNCPBEFCH(uint FGGOFDJBDKM)
	{
		ILPLEFFMEBO CS_0024_003C_003E8__locals9 = new ILPLEFFMEBO();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.roomId = FGGOFDJBDKM;
		if (!ICFFHLCGGLG())
		{
			return;
		}
		if (AHOGEALDJKG != null)
		{
			AHOGEALDJKG.OFCHJEBIIKP();
		}
		AGHEPICFMBJ = false;
		APBCEIEMFPP = false;
		AHOGEALDJKG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object a) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.AHOGEALDJKG = null;
			CS_0024_003C_003E8__locals9._003C_003E4__this.MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(CS_0024_003C_003E8__locals9.roomId));
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			CS_0024_003C_003E8__locals9._003C_003E4__this.AGHEPICFMBJ = true;
			if (CS_0024_003C_003E8__locals9._003C_003E4__this.APBCEIEMFPP)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.MIBPEAMAHKI.GCLHOLIDLLP(CS_0024_003C_003E8__locals9.roomId);
			}
		});
	}

	public override void HDHBPLBCFEH()
	{
		if (ICFFHLCGGLG())
		{
			Singleton<ELCLECKEIGP>.Instance.FHEHFHKMEEN(null);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			if (!NNILKJNLMAN && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GNLNCPBEFCH += GNLNCPBEFCH;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += MLFDDCJFJMM;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGDOHCBPJHH += NGDOHCBPJHH;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.DDDDOPHFLOI += DDDDOPHFLOI;
				NNILKJNLMAN = true;
			}
		}
	}

	public void NGDOHCBPJHH(uint FGGOFDJBDKM)
	{
		BHJKLDOPBGK = true;
		if (ICFFHLCGGLG())
		{
			HIBAIPBEILH();
		}
	}

	[CompilerGenerated]
	private void AGIKABDIELG(object ACCGGGPIHAM)
	{
		PMNMKLECBBH = false;
		BHJKLDOPBGK = false;
		KAFECLEGNHE = null;
		uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(fGGOFDJBDKM));
		MIBPEAMAHKI.GCLHOLIDLLP(fGGOFDJBDKM);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(fGGOFDJBDKM);
	}

	public void HOMKCAMJEGL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AHEBCEOFHGB CS_0024_003C_003E8__locals10 = new AHEBCEOFHGB();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.partId = 0u;
		if (IHIJNGMLPPK?.NGKDJOAJPGD is uint partId)
		{
			CS_0024_003C_003E8__locals10.partId = partId;
		}
		if (CS_0024_003C_003E8__locals10.partId == 0)
		{
			return;
		}
		if (!ICFFHLCGGLG())
		{
			LoggerHelper.Info("[LobbyEventManager] OnFurnitureUnlocked STOP cuz EventSystem Is locked");
			return;
		}
		LFEFIHFLEFM?.OFCHJEBIIKP();
		LFEFIHFLEFM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object a) =>
		{
			LoggerHelper.Info("[LobbyEventManager] OnFurnitureUnlockedTimer executed start");
			uint num = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals10.partId)?.FDDMBOMMIPI ?? 0;
			uint num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager?.EEIEEAHLPLH ?? 0;
			if (num != 0 && num == num2)
			{
				LoggerHelper.Info($"[LobbyEventManager] Refresh Room[{num}]'s Event cuz part unlocked");
				Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
				CS_0024_003C_003E8__locals10._003C_003E4__this.MIBPEAMAHKI.CKLCOEJHIBK();
				CS_0024_003C_003E8__locals10._003C_003E4__this.LFEFIHFLEFM?.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals10._003C_003E4__this.LFEFIHFLEFM = null;
				CS_0024_003C_003E8__locals10._003C_003E4__this.MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(num));
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(num);
				CS_0024_003C_003E8__locals10._003C_003E4__this.MIBPEAMAHKI.GCLHOLIDLLP(num);
			}
			LoggerHelper.Info("[LobbyEventManager] OnFurnitureUnlockedTimer executed end");
		});
	}

	public void BBAOMPCFBON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HICENBHGKPC CS_0024_003C_003E8__locals13 = new HICENBHGKPC();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.roomId = 0u;
		if (IHIJNGMLPPK?.NGKDJOAJPGD is uint roomId)
		{
			CS_0024_003C_003E8__locals13.roomId = roomId;
		}
		LoggerHelper.Info($"[LobbyEventManager] OnRoomUnlocked {CS_0024_003C_003E8__locals13.roomId}");
		if (CS_0024_003C_003E8__locals13.roomId == 0)
		{
			return;
		}
		if (!ICFFHLCGGLG())
		{
			LoggerHelper.Info("[LobbyEventManager] OnRoomUnlocked STOP cuz EventSystem Is locked");
			return;
		}
		POIMCOJDIDD?.OFCHJEBIIKP();
		POIMCOJDIDD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object a) =>
		{
			LoggerHelper.Info("[LobbyEventManager] OnRoomUnlockTimer executed start");
			Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
			CS_0024_003C_003E8__locals13._003C_003E4__this.MIBPEAMAHKI.CKLCOEJHIBK();
			CS_0024_003C_003E8__locals13._003C_003E4__this.POIMCOJDIDD?.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals13._003C_003E4__this.POIMCOJDIDD = null;
			CS_0024_003C_003E8__locals13._003C_003E4__this.MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(CS_0024_003C_003E8__locals13.roomId));
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(CS_0024_003C_003E8__locals13.roomId);
			CS_0024_003C_003E8__locals13._003C_003E4__this.MIBPEAMAHKI.GCLHOLIDLLP(CS_0024_003C_003E8__locals13.roomId);
			LoggerHelper.Info("[LobbyEventManager] OnRoomUnlockTimer executed end");
		});
	}

	public void GPJFFOAIJOO(uint FGGOFDJBDKM)
	{
		if (ICFFHLCGGLG())
		{
			MIBPEAMAHKI.GABMHHPDOLJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(FGGOFDJBDKM));
		}
	}

	private void PGACBNDKIFM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = DKMPBDOFJNA.PGLIFEADPLM;
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (KAALFCONENL.EventId2Event.TryGetValue(num, out var value))
		{
			value.JBOIJIJMKMO();
			Singleton<ELCLECKEIGP>.Instance.PFJPGOONCCG(num);
			Singleton<ELCLECKEIGP>.Instance.BFFFMELBDIK(LBMFLFFFNIL: false);
			MIBPEAMAHKI.CKLCOEJHIBK();
			Singleton<FHBNACNALEO>.Instance.JJNBKAACNCA();
			MIBPEAMAHKI.DBODOPFKCOH(num);
		}
	}

	private bool ICFFHLCGGLG()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyEvent) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && !KKIHPMALLCB)
		{
			return true;
		}
		return false;
	}

	private void HAICGMDONOO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DKPAKIBOHCI = true;
		BNMKMLDABAE();
	}

	public void FNHKMHEJIOO(BaseLobbyEvent KKCAMPFJIIM)
	{
		if (NMAGKNIKLDM.Contains(KKCAMPFJIIM))
		{
			KKCAMPFJIIM.IDGAAPLLMEB();
		}
		NMAGKNIKLDM.Add(KKCAMPFJIIM);
	}

	[CompilerGenerated]
	private void LHBHBOFBJEF(object ACCGGGPIHAM)
	{
		DLNMOKKMODC = null;
		MIBPEAMAHKI.PLAKOPLDFLN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH));
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		MIBPEAMAHKI.GCLHOLIDLLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		BLEHEJLPIHE(LLJMCIFGKLM: true);
	}

	public void KIBOCMJGDOK(bool KGLHBNLBMMA)
	{
		LCMIFIKKPNA.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void BGDBIELGLEN(bool KGLHBNLBMMA)
	{
		EJMHAJEAJJK.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public List<BaseLobbyEvent> KPJBCGCJAKD(uint FGGOFDJBDKM)
	{
		List<BaseLobbyEvent> list = new List<BaseLobbyEvent>();
		foreach (BaseLobbyEvent @event in MIBPEAMAHKI.Events)
		{
			if (@event.DNDOBEEJKNA() && @event.EventRoomId == FGGOFDJBDKM)
			{
				list.Add(@event);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void DKNJADPODDF(object BPHHALPPCME)
	{
		MIBPEAMAHKI.DBODOPFKCOH();
	}
}
