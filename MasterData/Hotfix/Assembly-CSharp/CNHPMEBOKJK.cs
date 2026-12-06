using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class CNHPMEBOKJK : IHHBMCADHEK
{
	[CompilerGenerated]
	private sealed class LBNCFPPONNF
	{
		public PBGJJLLMIJO partyItemData;

		public CNHPMEBOKJK _003C_003E4__this;

		public Action<object> _003C_003E9__3;

		public Action _003C_003E9__2;

		public LBNCFPPONNF()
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

		internal void EGFGAAAIBAA(object obj)
		{
			_003C_003E4__this.EGFBLDJIDPD.OFCHJEBIIKP();
			_003C_003E4__this.EGFBLDJIDPD = null;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
			{
				if (_003C_003E4__this.HOPFLKKLKHJ != null)
				{
					ParticleSystem[] componentsInChildren = _003C_003E4__this.HOPFLKKLKHJ.GetComponentsInChildren<ParticleSystem>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (!componentsInChildren[i].isPlaying)
						{
							componentsInChildren[i].Play();
						}
					}
					_003C_003E4__this.BMOFJPFNDAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object obj2) =>
					{
						_003C_003E4__this.BGDOEJPLCHN(partyItemData.NLGFOCJEPIF);
					});
				}
				else
				{
					_003C_003E4__this.BGDOEJPLCHN(partyItemData.NLGFOCJEPIF);
				}
			});
		}

		internal void JCEGBHECNLB(object obj1)
		{
			_003C_003E4__this.BGDOEJPLCHN(partyItemData.NLGFOCJEPIF);
		}

		internal void NBOGINMHNML()
		{
			if (_003C_003E4__this.HOPFLKKLKHJ != null)
			{
				ParticleSystem[] componentsInChildren = _003C_003E4__this.HOPFLKKLKHJ.GetComponentsInChildren<ParticleSystem>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (!componentsInChildren[i].isPlaying)
					{
						componentsInChildren[i].Play();
					}
				}
				_003C_003E4__this.BMOFJPFNDAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object obj1) =>
				{
					_003C_003E4__this.BGDOEJPLCHN(partyItemData.NLGFOCJEPIF);
				});
			}
			else
			{
				_003C_003E4__this.BGDOEJPLCHN(partyItemData.NLGFOCJEPIF);
			}
		}
	}

	[CompilerGenerated]
	private sealed class PGGLGIKGENA
	{
		public CNHPMEBOKJK _003C_003E4__this;

		public uint itemId;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__1;

		internal void MCANHMBPENG(object obj)
		{
			_003C_003E4__this.ENEHPOLHIEH.OFCHJEBIIKP();
			_003C_003E4__this.ENEHPOLHIEH = null;
			if (_003C_003E4__this.EDHILBOKABN())
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, _003C_003E4__this.NNOFDHGAFAH);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
				});
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, _003C_003E4__this.NNOFDHGAFAH);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
			}
		}

		public PGGLGIKGENA()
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

		internal void BHDAGFDKBPG()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemEnd, null, _003C_003E4__this.NNOFDHGAFAH);
			if (itemId != 0)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OODNFEJIGCK(_003C_003E4__this.NNOFDHGAFAH, itemId, ALNHMLCPNBP: false);
			}
			if (!_003C_003E4__this.BAIAMPOMJPJ.NOLHKMOOKEI)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(_003C_003E4__this.BAIAMPOMJPJ);
			}
			if (_003C_003E4__this.HOPFLKKLKHJ != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_003C_003E4__this.HOPFLKKLKHJ);
			}
			_003C_003E4__this.ENEHPOLHIEH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				_003C_003E4__this.ENEHPOLHIEH.OFCHJEBIIKP();
				_003C_003E4__this.ENEHPOLHIEH = null;
				if (_003C_003E4__this.EDHILBOKABN())
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, _003C_003E4__this.NNOFDHGAFAH);
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
					});
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, _003C_003E4__this.NNOFDHGAFAH);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
				}
			});
		}

		internal void DDKLAGECKKC()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, _003C_003E4__this.NNOFDHGAFAH);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
		}
	}

	private uint NNOFDHGAFAH;

	private uint PJKJJMPGAJL;

	private uint PGNFDDEDGJO;

	private GameObject KBOHPOCFKBN;

	private IPBKBCBBFKC AOIBDNGNBLE;

	private AADILEOKBAK BAIAMPOMJPJ;

	private AJKNCHEJGEA BMOFJPFNDAC;

	private GameObject HOPFLKKLKHJ;

	private AJKNCHEJGEA EGFBLDJIDPD;

	private AJKNCHEJGEA ENEHPOLHIEH;

	private uint ACJCNAEDBAE;

	public GameObject GCOOLHFBGDC()
	{
		return KBOHPOCFKBN;
	}

	public void BLPDIPMOJAA()
	{
	}

	public void DMHKKDLPIBK()
	{
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	public void PJGMCHGLMAD()
	{
		BAIAMPOMJPJ.CDIHMOADEBH(IDJOLHPECMD: false);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
		{
			LBNCFPPONNF CS_0024_003C_003E8__locals13 = new LBNCFPPONNF();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItem, KBOHPOCFKBN, NNOFDHGAFAH);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, false);
			CS_0024_003C_003E8__locals13.partyItemData = LKPKEOCIFAI.AFHEMICCHMO.GetDataById(PJKJJMPGAJL);
			if (CS_0024_003C_003E8__locals13.partyItemData.OHGPADNABCB.Length > 0)
			{
				HOPFLKKLKHJ = Singleton<JIHMNDGPNMF>.Instance.CNAFAPODFNF(CS_0024_003C_003E8__locals13.partyItemData.OHGPADNABCB);
				if (BAIAMPOMJPJ.NOLHKMOOKEI)
				{
					HOPFLKKLKHJ.transform.parent = KBOHPOCFKBN.transform.parent;
					HOPFLKKLKHJ.transform.localPosition = KBOHPOCFKBN.transform.localPosition;
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(BAIAMPOMJPJ);
				}
				else
				{
					HOPFLKKLKHJ.transform.parent = KBOHPOCFKBN.transform;
					HOPFLKKLKHJ.transform.localPosition = Vector3.zero;
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemDes, null, PJKJJMPGAJL);
			EGFBLDJIDPD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.EGFBLDJIDPD.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals13._003C_003E4__this.EGFBLDJIDPD = null;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
				{
					if (CS_0024_003C_003E8__locals13._003C_003E4__this.HOPFLKKLKHJ != null)
					{
						ParticleSystem[] componentsInChildren = CS_0024_003C_003E8__locals13._003C_003E4__this.HOPFLKKLKHJ.GetComponentsInChildren<ParticleSystem>();
						for (int i = 0; i < componentsInChildren.Length; i++)
						{
							if (!componentsInChildren[i].isPlaying)
							{
								componentsInChildren[i].Play();
							}
						}
						CS_0024_003C_003E8__locals13._003C_003E4__this.BMOFJPFNDAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object obj2) =>
						{
							CS_0024_003C_003E8__locals13._003C_003E4__this.BGDOEJPLCHN(CS_0024_003C_003E8__locals13.partyItemData.NLGFOCJEPIF);
						});
					}
					else
					{
						CS_0024_003C_003E8__locals13._003C_003E4__this.BGDOEJPLCHN(CS_0024_003C_003E8__locals13.partyItemData.NLGFOCJEPIF);
					}
				});
			});
		});
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, false);
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void NHBONHGKDMC()
	{
		LBNCFPPONNF CS_0024_003C_003E8__locals13 = new LBNCFPPONNF();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItem, KBOHPOCFKBN, NNOFDHGAFAH);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, false);
		CS_0024_003C_003E8__locals13.partyItemData = LKPKEOCIFAI.AFHEMICCHMO.GetDataById(PJKJJMPGAJL);
		if (CS_0024_003C_003E8__locals13.partyItemData.OHGPADNABCB.Length > 0)
		{
			HOPFLKKLKHJ = Singleton<JIHMNDGPNMF>.Instance.CNAFAPODFNF(CS_0024_003C_003E8__locals13.partyItemData.OHGPADNABCB);
			if (BAIAMPOMJPJ.NOLHKMOOKEI)
			{
				HOPFLKKLKHJ.transform.parent = KBOHPOCFKBN.transform.parent;
				HOPFLKKLKHJ.transform.localPosition = KBOHPOCFKBN.transform.localPosition;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(BAIAMPOMJPJ);
			}
			else
			{
				HOPFLKKLKHJ.transform.parent = KBOHPOCFKBN.transform;
				HOPFLKKLKHJ.transform.localPosition = Vector3.zero;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemDes, null, PJKJJMPGAJL);
		EGFBLDJIDPD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.EGFBLDJIDPD.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals13._003C_003E4__this.EGFBLDJIDPD = null;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
			{
				if (CS_0024_003C_003E8__locals13._003C_003E4__this.HOPFLKKLKHJ != null)
				{
					ParticleSystem[] componentsInChildren = CS_0024_003C_003E8__locals13._003C_003E4__this.HOPFLKKLKHJ.GetComponentsInChildren<ParticleSystem>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (!componentsInChildren[i].isPlaying)
						{
							componentsInChildren[i].Play();
						}
					}
					CS_0024_003C_003E8__locals13._003C_003E4__this.BMOFJPFNDAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object obj2) =>
					{
						CS_0024_003C_003E8__locals13._003C_003E4__this.BGDOEJPLCHN(CS_0024_003C_003E8__locals13.partyItemData.NLGFOCJEPIF);
					});
				}
				else
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.BGDOEJPLCHN(CS_0024_003C_003E8__locals13.partyItemData.NLGFOCJEPIF);
				}
			});
		});
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool BGEKJGFPAPK()
	{
		if (ACJCNAEDBAE != 0 && ACJCNAEDBAE != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.IGNMLHMBPNO(KBOHPOCFKBN, out MEEPBPJJGMN);
	}

	public void PKBKGFGNFBL(AADILEOKBAK OGJHGIIAFKB, uint PEHAAICBIDH)
	{
		BAIAMPOMJPJ = OGJHGIIAFKB;
		AOIBDNGNBLE = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(BAIAMPOMJPJ.OMLLHNECHED, ignoreEmpty: true);
		if (AOIBDNGNBLE == null)
		{
			GKCBAPJODHF dataById = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(BAIAMPOMJPJ.OMLLHNECHED, ignoreEmpty: true);
			if (dataById != null)
			{
				ACJCNAEDBAE = dataById.FDDMBOMMIPI;
			}
		}
		else
		{
			ACJCNAEDBAE = AOIBDNGNBLE.FDDMBOMMIPI;
		}
		NNOFDHGAFAH = BAIAMPOMJPJ.OMLLHNECHED;
		PJKJJMPGAJL = BAIAMPOMJPJ.HFECNFHCGGM;
		PGNFDDEDGJO = PEHAAICBIDH;
		KBOHPOCFKBN = BAIAMPOMJPJ.AMGEEMKONGM;
	}

	public uint ECPJNEDJIEA()
	{
		return NNOFDHGAFAH * 10000;
	}

	private void BGDOEJPLCHN(uint KOKKEMABOMA = 0u)
	{
		PGGLGIKGENA CS_0024_003C_003E8__locals16 = new PGGLGIKGENA();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.itemId = KOKKEMABOMA;
		BMOFJPFNDAC?.OFCHJEBIIKP();
		BMOFJPFNDAC = null;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemEnd, null, CS_0024_003C_003E8__locals16._003C_003E4__this.NNOFDHGAFAH);
			if (CS_0024_003C_003E8__locals16.itemId != 0)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OODNFEJIGCK(CS_0024_003C_003E8__locals16._003C_003E4__this.NNOFDHGAFAH, CS_0024_003C_003E8__locals16.itemId, ALNHMLCPNBP: false);
			}
			if (!CS_0024_003C_003E8__locals16._003C_003E4__this.BAIAMPOMJPJ.NOLHKMOOKEI)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(CS_0024_003C_003E8__locals16._003C_003E4__this.BAIAMPOMJPJ);
			}
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.HOPFLKKLKHJ != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals16._003C_003E4__this.HOPFLKKLKHJ);
			}
			CS_0024_003C_003E8__locals16._003C_003E4__this.ENEHPOLHIEH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.ENEHPOLHIEH.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals16._003C_003E4__this.ENEHPOLHIEH = null;
				if (CS_0024_003C_003E8__locals16._003C_003E4__this.EDHILBOKABN())
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, CS_0024_003C_003E8__locals16._003C_003E4__this.NNOFDHGAFAH);
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
					});
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractItemFadeInEnd, null, CS_0024_003C_003E8__locals16._003C_003E4__this.NNOFDHGAFAH);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowOrHideInteractBtn, null, true);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ShowLobbyMainFadeIn, null, true);
				}
			});
		});
	}

	public bool EDHILBOKABN()
	{
		if (AOIBDNGNBLE == null)
		{
			return true;
		}
		if (AOIBDNGNBLE.LFKFLCEBIGO != null && AOIBDNGNBLE.LFKFLCEBIGO.Count > 0)
		{
			return true;
		}
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(NNOFDHGAFAH + 1);
		if (dataById != null && dataById.HKJNMIBOJOJ.Count == 1 && dataById.HKJNMIBOJOJ[0] == NNOFDHGAFAH && dataById.MEOBLINMHAE == 1)
		{
			return false;
		}
		return true;
	}

	public CNHPMEBOKJK()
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

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		string arg = string.Empty;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			arg = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.OGNKAADGDPK.DJHKCIMONGH;
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			arg = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.NAHEPDAHGII.DJHKCIMONGH;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(521L);
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, PJGMCHGLMAD, PGNFDDEDGJO, JPKBLHJDOAI.MEKONCAOKFG(AOIBDNGNBLE.DDHPKJBACAD), LNMAFCEEAKK.None, dataById.KGEGBMIBGFD)
			};
		}
		AGHCPJJAOJM dataById2 = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(PGNFDDEDGJO);
		string gKLHMFMBJBG = string.Empty;
		string fMEGPAFPPMG = "Lobby_Inter_Durability_01";
		if (AOIBDNGNBLE != null)
		{
			gKLHMFMBJBG = JPKBLHJDOAI.MEKONCAOKFG(AOIBDNGNBLE.DDHPKJBACAD);
			fMEGPAFPPMG = string.Format(dataById2.KGEGBMIBGFD, arg);
		}
		else
		{
			GKCBAPJODHF dataById3 = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(NNOFDHGAFAH);
			if (dataById3 != null)
			{
				gKLHMFMBJBG = dataById3.DDHPKJBACAD.EFBNCCHMFCE;
			}
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, PGNFDDEDGJO, gKLHMFMBJBG, LNMAFCEEAKK.None, fMEGPAFPPMG)
		};
	}
}
