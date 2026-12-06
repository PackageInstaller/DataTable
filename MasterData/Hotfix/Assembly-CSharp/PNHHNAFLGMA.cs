using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;

public class PNHHNAFLGMA : IHHBMCADHEK
{
	[CompilerGenerated]
	private sealed class KPALMPHOOBI
	{
		public LOAFHNPIJMJ curAvg3DPlotData;

		public PNHHNAFLGMA _003C_003E4__this;

		internal void LCDDPPFNHHE()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogTwoInteract, null, null);
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(BIMHIAPDNGO.JKGACNJEDDG(curAvg3DPlotData));
			bIMHIAPDNGO.FOPAOAMGKIC = "LobbyDual";
			bIMHIAPDNGO.BHCJDEABDCM = true;
			bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
			{
				new BIMHIAPDNGO.NKPEAEEOLKI(_003C_003E4__this.AJOLKBDEEKI, _003C_003E4__this.DLMPFOGOPCG)
			});
			if (!AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor)
			{
				bIMHIAPDNGO.PGLJAGLMHGK = false;
				bIMHIAPDNGO.HBBLFJKELIK = false;
				bIMHIAPDNGO.OOELFJLFGBK = false;
				AVG3DMainSystem.IMEHFOJFKKB.ALBHKINJFIK(bIMHIAPDNGO);
			}
			else
			{
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			}
			Singleton<BNBBMLJDNKF>.Instance.KGCDBEOOLKF(201u, _003C_003E4__this.AJOLKBDEEKI);
		}

		public KPALMPHOOBI()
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
	private sealed class HNNOOGABJGJ
	{
		public GAFMNKPDBBB storyData;

		public bool unlocked;

		public Action _003C_003E9__1;

		public HNNOOGABJGJ()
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

		internal void GIOMFCFOAKD()
		{
			Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(storyData.IHCHOJFOAAJ, BABCMDDDGOA: true, FNAMHDNENNE: true);
			Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(storyData.IHCHOJFOAAJ);
		}

		internal void DOHAOALDIEO()
		{
			if (storyData == null)
			{
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogTwoInteract, null, null);
			if (unlocked)
			{
				Singleton<ELCLECKEIGP>.Instance.AMIKIKKOGLK(storyData.IHCHOJFOAAJ, () =>
				{
					Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(storyData.IHCHOJFOAAJ, BABCMDDDGOA: true, FNAMHDNENNE: true);
					Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(storyData.IHCHOJFOAAJ);
				});
				return;
			}
			uint kMGKKJLEHLP = 0u;
			uint cCFNJIAIHMB = 0u;
			foreach (KeyValuePair<uint, uint> item in storyData.FNCPCBDIIOM)
			{
				kMGKKJLEHLP = item.Key;
				cCFNJIAIHMB = item.Value;
			}
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(storyData.GDMDMCICIJE);
			bIMHIAPDNGO.FOPAOAMGKIC = $"FrontAVG_{storyData.IHCHOJFOAAJ}";
			bIMHIAPDNGO.LHOGBEONJCM(kMGKKJLEHLP, (int)cCFNJIAIHMB);
			if (!AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor)
			{
				bIMHIAPDNGO.PGLJAGLMHGK = false;
				bIMHIAPDNGO.HBBLFJKELIK = false;
				bIMHIAPDNGO.OOELFJLFGBK = false;
				AVG3DMainSystem.IMEHFOJFKKB.ALBHKINJFIK(bIMHIAPDNGO);
			}
			else
			{
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			}
		}
	}

	private GPDCPOHFKPD DLMPFOGOPCG;

	private KIFAHDCJPML OBAKCHAMGHH;

	private uint AJOLKBDEEKI;

	private bool MOCBKKFAJLN;

	private JJMMCMGCCEC LLHMDMCLMNB;

	private bool JKHAHMBHCMG;

	private LPOKFKHMMPO OHNIINNFADE;

	public JJMMCMGCCEC MPFFDDBHMKB
	{
		get
		{
			LLHMDMCLMNB = new JJMMCMGCCEC(null, () =>
			{
				if (!AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor)
				{
					AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
			}, 999u);
			return LLHMDMCLMNB;
		}
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, GPDCPOHFKPD GAHAKGEJNBO)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		DLMPFOGOPCG = GAHAKGEJNBO;
	}

	private JJMMCMGCCEC MIGDCCEKDKP()
	{
		HNNOOGABJGJ CS_0024_003C_003E8__locals11 = new HNNOOGABJGJ();
		uint num = Singleton<ELCLECKEIGP>.Instance.LMHDMIIJAPK(AJOLKBDEEKI, out CS_0024_003C_003E8__locals11.unlocked);
		if (num == 0)
		{
			return default;
		}
		CS_0024_003C_003E8__locals11.storyData = LKPKEOCIFAI.JKHDOMDDFHL.GetDataById(num);
		return new JJMMCMGCCEC(this, () =>
		{
			if (CS_0024_003C_003E8__locals11.storyData != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogTwoInteract, null, null);
				if (CS_0024_003C_003E8__locals11.unlocked)
				{
					Singleton<ELCLECKEIGP>.Instance.AMIKIKKOGLK(CS_0024_003C_003E8__locals11.storyData.IHCHOJFOAAJ, () =>
					{
						Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(CS_0024_003C_003E8__locals11.storyData.IHCHOJFOAAJ, BABCMDDDGOA: true, FNAMHDNENNE: true);
						Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(CS_0024_003C_003E8__locals11.storyData.IHCHOJFOAAJ);
					});
				}
				else
				{
					uint kMGKKJLEHLP = 0u;
					uint cCFNJIAIHMB = 0u;
					foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals11.storyData.FNCPCBDIIOM)
					{
						kMGKKJLEHLP = item.Key;
						cCFNJIAIHMB = item.Value;
					}
					BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(CS_0024_003C_003E8__locals11.storyData.GDMDMCICIJE);
					bIMHIAPDNGO.FOPAOAMGKIC = $"FrontAVG_{CS_0024_003C_003E8__locals11.storyData.IHCHOJFOAAJ}";
					bIMHIAPDNGO.LHOGBEONJCM(kMGKKJLEHLP, (int)cCFNJIAIHMB);
					if (!AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor)
					{
						bIMHIAPDNGO.PGLJAGLMHGK = false;
						bIMHIAPDNGO.HBBLFJKELIK = false;
						bIMHIAPDNGO.OOELFJLFGBK = false;
						AVG3DMainSystem.IMEHFOJFKKB.ALBHKINJFIK(bIMHIAPDNGO);
					}
					else
					{
						AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
					}
				}
			}
		}, 202u, CS_0024_003C_003E8__locals11.storyData.CNKMHFKCNMJ.EFBNCCHMFCE);
	}

	public PNHHNAFLGMA()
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

	public void DMHKKDLPIBK()
	{
	}

	public uint LDIAODDCMCN()
	{
		return AJOLKBDEEKI;
	}

	public GameObject GCOOLHFBGDC()
	{
		return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(AJOLKBDEEKI)?.LLJMDMEOLKJ;
	}

	public uint IJGFCLHOGPL()
	{
		return OBAKCHAMGHH?.IEFEGJGGKMH ?? 0;
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
		OBAKCHAMGHH = DKAFGABDJLJ;
	}

	public uint ECPJNEDJIEA()
	{
		return AJOLKBDEEKI * 100000;
	}

	private List<JJMMCMGCCEC> EJBMNHDCAJD()
	{
		if (DLMPFOGOPCG == null)
		{
			return null;
		}
		List<string> ENMJPDMMPNH = new List<string>();
		List<uint> EHOPHMNOFJL = new List<uint>();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunDialogManager.ADDFFFDELEC(DLMPFOGOPCG.HBEHIPAIAFG, out ENMJPDMMPNH, out EHOPHMNOFJL);
		if (ENMJPDMMPNH.Count > 0)
		{
			List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
			for (int i = 0; i < ENMJPDMMPNH.Count && i < EHOPHMNOFJL.Count; i++)
			{
				KPALMPHOOBI CS_0024_003C_003E8__locals7 = new KPALMPHOOBI();
				CS_0024_003C_003E8__locals7._003C_003E4__this = this;
				string text = ENMJPDMMPNH.get_Item(i);
				uint num = EHOPHMNOFJL.get_Item(i);
				CS_0024_003C_003E8__locals7.curAvg3DPlotData = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(num, ignoreEmpty: true);
				if (CS_0024_003C_003E8__locals7.curAvg3DPlotData == null)
				{
					continue;
				}
				string gKLHMFMBJBG = text;
				JJMMCMGCCEC item = new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogTwoInteract, null, null);
					BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(BIMHIAPDNGO.JKGACNJEDDG(CS_0024_003C_003E8__locals7.curAvg3DPlotData));
					bIMHIAPDNGO.FOPAOAMGKIC = "LobbyDual";
					bIMHIAPDNGO.BHCJDEABDCM = true;
					bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
					{
						new BIMHIAPDNGO.NKPEAEEOLKI(CS_0024_003C_003E8__locals7._003C_003E4__this.AJOLKBDEEKI, CS_0024_003C_003E8__locals7._003C_003E4__this.DLMPFOGOPCG)
					});
					if (!AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor)
					{
						bIMHIAPDNGO.PGLJAGLMHGK = false;
						bIMHIAPDNGO.HBBLFJKELIK = false;
						bIMHIAPDNGO.OOELFJLFGBK = false;
						AVG3DMainSystem.IMEHFOJFKKB.ALBHKINJFIK(bIMHIAPDNGO);
					}
					else
					{
						AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
					}
					Singleton<BNBBMLJDNKF>.Instance.KGCDBEOOLKF(201u, CS_0024_003C_003E8__locals7._003C_003E4__this.AJOLKBDEEKI);
				}, 201u, gKLHMFMBJBG);
				list.Add(item);
			}
			return list;
		}
		return null;
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = new EOICOPLMKAL();
			eOICOPLMKAL.BLOJHAHFPEI(AJOLKBDEEKI);
		}
		string gKLHMFMBJBG = eOICOPLMKAL.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
		if (BNBIEELLEML.BAPPFLKMIFO(OBAKCHAMGHH).IndexOf(901u) > -1)
		{
			list.Add(new JJMMCMGCCEC(this, () =>
			{
			}, 901u));
			return list;
		}
		JKHAHMBHCMG = BKNNEBLNEDH();
		if (!JKHAHMBHCMG)
		{
			return list;
		}
		JJMMCMGCCEC item = new JJMMCMGCCEC(this, PJGMCHGLMAD, 201u, gKLHMFMBJBG);
		item.OPABBBKBKBE(900u);
		list.Add(item);
		return list;
	}

	public bool BGEKJGFPAPK()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			return false;
		}
		if (DLMPFOGOPCG != null)
		{
			if (DLMPFOGOPCG.IDCDOBMGOKG != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
			{
				return false;
			}
			bool flag = HJFIHDFHLNM.DMAJDNGIHPD(DLMPFOGOPCG, out var _);
			if (flag != MOCBKKFAJLN)
			{
				if (flag)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnAddCompoundAnimGunInteract, AJOLKBDEEKI, null);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnRemoveCompoundAnimGunInteract, AJOLKBDEEKI, null);
				}
				MOCBKKFAJLN = flag;
			}
			return flag;
		}
		return false;
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public GPDCPOHFKPD ADOGOPOIJNF()
	{
		return DLMPFOGOPCG;
	}

	[CompilerGenerated]
	private void KMBKJKKNMBG()
	{
		_ = AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendDialog, new LJCLNCFCLFE.DPGCEOGLKIB(AJOLKBDEEKI), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void PJGMCHGLMAD()
	{
		if (!JKHAHMBHCMG)
		{
			return;
		}
		if (OBAKCHAMGHH != null)
		{
			RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(OBAKCHAMGHH);
			if (repeatedField.IndexOf(901u) > -1)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnClickLobbyInterTutorialGun, this, null);
				return;
			}
			if (repeatedField.IndexOf(201u) > -1)
			{
				Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(OBAKCHAMGHH, KLDJMLMACHB.Dialogue);
			}
			if (Singleton<FHBNACNALEO>.Instance.PMLOGKEHDIH().TryGetValue(OBAKCHAMGHH.ENJFAHGNLKK, out var value) && value == AJOLKBDEEKI)
			{
				DJGINOBGDMO dataById = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(OBAKCHAMGHH.ENJFAHGNLKK);
				LHLEPCBIIMM lHLEPCBIIMM = new LHLEPCBIIMM
				{
					IEFEGJGGKMH = OBAKCHAMGHH.ENJFAHGNLKK,
					CBNANIEIDMO = dataById.HNIDJCFPKDO,
					OMPKIALFHKL = value,
					KPHCPDGPJBC = dataById.DLPENACKIEB
				};
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyOutfitActionLog, null, lHLEPCBIIMM);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteract, this, null);
	}

	public List<JJMMCMGCCEC> NHBBBPEOBAJ()
	{
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		List<JJMMCMGCCEC> list2 = EJBMNHDCAJD();
		if (list2 != null)
		{
			foreach (JJMMCMGCCEC item3 in list2)
			{
				if (item3.LFOBCGNGCPB != null)
				{
					list.Add(item3);
				}
			}
		}
		JJMMCMGCCEC item = MIGDCCEKDKP();
		if (item.LFOBCGNGCPB != null)
		{
			list.Add(item);
		}
		if (KODADNOCELN.DDJOICBAOMO(631u))
		{
			JJMMCMGCCEC item2 = BHPOCMGFFEN();
			if (item2.LFOBCGNGCPB != null)
			{
				list.Add(item2);
			}
		}
		if (list.Count > 0)
		{
			list.Add(MPFFDDBHMKB);
			list = list.OrderBy((JJMMCMGCCEC o) => o.DGHHDPMHDAG).ToList();
		}
		return list;
	}

	private bool BKNNEBLNEDH()
	{
		return NHBBBPEOBAJ().Count > 0;
	}

	private JJMMCMGCCEC BHPOCMGFFEN()
	{
		JJMMCMGCCEC result = new JJMMCMGCCEC(this, () =>
		{
			_ = AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendDialog, new LJCLNCFCLFE.DPGCEOGLKIB(AJOLKBDEEKI), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}, 631u, HOMJKCMHFCE.OEFJKLGKDEC(803234));
		result.OKBPIPLKONN(new JJMMCMGCCEC.EAHEPHNDKCP(FFLNAHPLBCJ: false));
		return result;
	}

	public void BLPDIPMOJAA()
	{
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
