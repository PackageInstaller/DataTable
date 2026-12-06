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
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBKEEBDDOFB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class PGKANCBMPBI
	{
		public uint roomId;

		internal void MDEGJAAPHHJ(object confirm)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(roomId, FHLHNHNONFG: true, () =>
			{
			});
		}

		public PGKANCBMPBI()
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
	private sealed class BPPKAHAPLIF
	{
		public bool needDayNightSwitch;

		public bool isToDayScene;

		public FBKEEBDDOFB _003C_003E4__this;

		public KIFAHDCJPML eventSpotData;

		public KNJIPKOPCLH eventData;

		public uint eventAvgId;

		public uint roomId;

		public Action _003C_003E9__8;

		public Action _003C_003E9__7;

		internal void IELLEMPDGHA(object _)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void HGIAPOIFCCP(object cancel)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void AJPBKOEBAFC()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			BIMHIAPDNGO bIMHIAPDNGO = _003C_003E4__this.IGBCAJCJDPD(eventSpotData, eventData, eventAvgId, DPDNKPGMPEI: false, GKOIKBCEOBJ: false);
			bIMHIAPDNGO.KEJBAKJOBOF();
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
		}

		internal void LECOHNIACPM(Action playAvgWithNewMeta)
		{
			OJNJEPDEDMG CS_0024_003C_003E8__locals5 = new OJNJEPDEDMG();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals5.playAvgWithNewMeta = playAvgWithNewMeta;
			if (needDayNightSwitch)
			{
				string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(isToDayScene ? 802301 : 802302);
				MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(279050), fCMKJABEDAA, (object _) =>
				{
					LobbyHelper.EGGCOLENKMM((!CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.isToDayScene) ? 1 : 0);
					Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: false, CBNCMFIAABF: true, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
						CS_0024_003C_003E8__locals5.playAvgWithNewMeta();
					});
				}, (object _) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
			}
			else
			{
				CS_0024_003C_003E8__locals5.playAvgWithNewMeta();
			}
		}

		internal void EMMPCICOJBF()
		{
			_003C_003E4__this.FNFCBFNIDGP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			_003C_003E4__this.DOPDCKHCOBN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().position;
			_003C_003E4__this.KKPLDDJMHDF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().eulerAngles;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(roomId, FHLHNHNONFG: false, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				BIMHIAPDNGO bIMHIAPDNGO = _003C_003E4__this.IGBCAJCJDPD(eventSpotData, eventData, eventAvgId, DPDNKPGMPEI: false, GKOIKBCEOBJ: false);
				bIMHIAPDNGO.KEJBAKJOBOF();
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			});
		}

		internal void MLMJEIGEFCO()
		{
			BIMHIAPDNGO bIMHIAPDNGO = _003C_003E4__this.IGBCAJCJDPD(eventSpotData, eventData, eventAvgId, !needDayNightSwitch, GKOIKBCEOBJ: true);
			bIMHIAPDNGO.KEJBAKJOBOF();
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
		}

		public BPPKAHAPLIF()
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

		internal void BEPJKIIJNPA(object confirm)
		{
			LECOHNIACPM(() =>
			{
				_003C_003E4__this.FNFCBFNIDGP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
				_003C_003E4__this.DOPDCKHCOBN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().position;
				_003C_003E4__this.KKPLDDJMHDF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().eulerAngles;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(roomId, FHLHNHNONFG: false, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
					BIMHIAPDNGO bIMHIAPDNGO = _003C_003E4__this.IGBCAJCJDPD(eventSpotData, eventData, eventAvgId, DPDNKPGMPEI: false, GKOIKBCEOBJ: false);
					bIMHIAPDNGO.KEJBAKJOBOF();
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
				});
			});
		}
	}

	[CompilerGenerated]
	private sealed class OJNJEPDEDMG
	{
		public Action playAvgWithNewMeta;

		public BPPKAHAPLIF CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__4;

		internal void MHLJCLEMBEL(object _)
		{
			LobbyHelper.EGGCOLENKMM((!CS_0024_003C_003E8__locals1.isToDayScene) ? 1 : 0);
			Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: false, CBNCMFIAABF: true, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				playAvgWithNewMeta();
			});
		}

		internal void BNPMNPGCBNC()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			playAvgWithNewMeta();
		}

		public OJNJEPDEDMG()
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
	private sealed class DLEJJMINCCO
	{
		public FBKEEBDDOFB _003C_003E4__this;

		public Action callback;

		public DLEJJMINCCO()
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

		internal void OHFINFAFOGJ()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == _003C_003E4__this.FNFCBFNIDGP)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(_003C_003E4__this.DOPDCKHCOBN, _003C_003E4__this.KKPLDDJMHDF);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = false;
			callback?.Invoke();
			_003C_003E4__this.FNFCBFNIDGP = 0u;
		}
	}

	private EOAGKFMNFEG IEHJGDFOIFB;

	private int GBFDGLCHEBG;

	private List<LNHECHIEIEM> BHKOIAIBCON = new List<LNHECHIEIEM>();

	private List<LHBDNAJDALJ> KDAMABHAHBF = new List<LHBDNAJDALJ>();

	private bool DAPLOMDAHIK;

	private uint FNFCBFNIDGP;

	private Vector3 DOPDCKHCOBN = Vector3.zero;

	private Vector3 KKPLDDJMHDF = Vector3.zero;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private Text BIOCCDKFGHO;

	private Text DCLHIBHKHKB;

	private Button BKEOMHOGJFJ;

	private Text JLANDIPLNBF;

	private ScrollListChild CCEONKNCJIG;

	private ScrollListChild DKCFLAFOKDP;

	private RectTransform BIADDINIJDP;

	private Button HCIAHLFBENI;

	private Button IPBKCPJJOKL;

	private GFButton JOBMMPFMLEE;

	private GFButton NNNPLPJLHIH;

	private Animator FNJLPDJCDEK;

	private RectTransform PKIICNJLGHL;

	private Button GHBHLJNLMFD;

	public FBKEEBDDOFB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as EOAGKFMNFEG;
	}

	protected unsafe override void ALOHINJCNFG()
	{
		//IL_0008: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000a: Stack underflow*/ < *(double*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ <= /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0011: Not a type handle*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 1071209763;
		/*Error near IL_001a: Invalid branch target*/;
	}

	private void KBJMCIKBMLM(uint EBIKBKEKOHI, Action JJKNCOLEFOO = null)
	{
		DLEJJMINCCO CS_0024_003C_003E8__locals8 = new DLEJJMINCCO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		if (FNFCBFNIDGP != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LKJIOCONNNG(FNFCBFNIDGP, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals8._003C_003E4__this.FNFCBFNIDGP)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(CS_0024_003C_003E8__locals8._003C_003E4__this.DOPDCKHCOBN, CS_0024_003C_003E8__locals8._003C_003E4__this.KKPLDDJMHDF);
				}
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = false;
				CS_0024_003C_003E8__locals8.callback?.Invoke();
				CS_0024_003C_003E8__locals8._003C_003E4__this.FNFCBFNIDGP = 0u;
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		}
	}

	private void IPPHGLHMOEI()
	{
		if (GBFDGLCHEBG < 0 || GBFDGLCHEBG >= IEHJGDFOIFB.LOECJGMBAIF.Count)
		{
			return;
		}
		uint num = IEHJGDFOIFB.LOECJGMBAIF.get_Item(GBFDGLCHEBG);
		AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(num);
		KNJIPKOPCLH dataById2 = LKPKEOCIFAI.KFMKALECNJI.GetDataById(dataById.EAHLKOBOILN);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NIHIJHFCHHM("Img_LobbyPartyPlot_Event" + dataById.ONGNCEJOLOF);
		BIOCCDKFGHO.text = JIKEKPMAPCM.NMBKFGCGAHC((AIGIFIDLNLN)dataById.ONGNCEJOLOF);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
		JLANDIPLNBF.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.CKDEHPPKOEB);
		for (int i = 0; i < BHKOIAIBCON.Count; i++)
		{
			BHKOIAIBCON.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < dataById2.AHIMLLJCLLP.Count; j++)
		{
			if (BHKOIAIBCON.Count <= j)
			{
				LNHECHIEIEM item = new LNHECHIEIEM(CCEONKNCJIG.GHHMGPGKEBD());
				BHKOIAIBCON.Add(item);
			}
			BHKOIAIBCON.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
			uint num2 = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(dataById2.AHIMLLJCLLP[j]);
			bool iDJOLHPECMD = true;
			foreach (KeyValuePair<uint, string> item5 in dataById2.NJDNNCLCLDD)
			{
				if (item5.Key == 1)
				{
					iDJOLHPECMD = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById2.AHIMLLJCLLP[j]) == null || num2 != dataById2.AHIMLLJCLLP[j];
				}
				else
				{
					if (item5.Key != 12)
					{
						continue;
					}
					if (num2 == dataById2.AHIMLLJCLLP[j])
					{
						iDJOLHPECMD = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById2.AHIMLLJCLLP[j]) == null;
						continue;
					}
					List<uint> list = CPDDGAGGLLC(dataById2.NJDNNCLCLDD, dataById2.AHIMLLJCLLP[j]);
					if (list.IndexOf(num2) > -1)
					{
						bool flag = false;
						for (int k = 0; k < list.Count; k++)
						{
							flag |= Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(list.get_Item(k)) != null;
						}
						iDJOLHPECMD = !flag;
					}
				}
			}
			if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById2.AHIMLLJCLLP[j]) != null)
			{
				BHKOIAIBCON.get_Item(j).PKBKGFGNFBL(dataById2.AHIMLLJCLLP[j], null);
			}
			else
			{
				BHKOIAIBCON.get_Item(j).DBIHBHBKAKF(dataById2.AHIMLLJCLLP[j]);
			}
			BHKOIAIBCON.get_Item(j).MLHFPCCOMFM(iDJOLHPECMD);
			BHKOIAIBCON.get_Item(j).JCCCOIDAKJJ(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(j).OCJHPGDFPFE(AEGBDPPNNHC: false);
			BHKOIAIBCON.get_Item(j).EMHCKCOAOMA(AEGBDPPNNHC: false);
			BHKOIAIBCON.get_Item(j).KBAKEFCFKAF(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(j).PPKPAOCJDDE(ENJJOABNCPO: false);
			BHKOIAIBCON.get_Item(j).NOCOECGLCHM(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(j).CNDIAJBCCCM(JHCEDHODBOE: false);
			BHKOIAIBCON.get_Item(j).OLMPNMAHAEE(ENJJOABNCPO: false);
		}
		for (int l = dataById2.AHIMLLJCLLP.Count; l < dataById2.AHIMLLJCLLP.Count + dataById2.LKLPMOHMOJM.Count; l++)
		{
			if (BHKOIAIBCON.Count <= l)
			{
				LNHECHIEIEM item2 = new LNHECHIEIEM(CCEONKNCJIG.GHHMGPGKEBD());
				BHKOIAIBCON.Add(item2);
			}
			BHKOIAIBCON.get_Item(l).AGHHMENBCAK(IDJOLHPECMD: true);
			BHKOIAIBCON.get_Item(l).NALGOECJBGN(dataById2.LKLPMOHMOJM[l - dataById2.AHIMLLJCLLP.Count]);
			BHKOIAIBCON.get_Item(l).MLHFPCCOMFM(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(l).JCCCOIDAKJJ(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(l).OCJHPGDFPFE(AEGBDPPNNHC: false);
			BHKOIAIBCON.get_Item(l).EMHCKCOAOMA(AEGBDPPNNHC: false);
			BHKOIAIBCON.get_Item(l).KBAKEFCFKAF(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(l).PPKPAOCJDDE(ENJJOABNCPO: false);
			BHKOIAIBCON.get_Item(l).NOCOECGLCHM(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(l).CNDIAJBCCCM(JHCEDHODBOE: false);
			BHKOIAIBCON.get_Item(l).OLMPNMAHAEE(ENJJOABNCPO: false);
		}
		for (int m = 0; m < KDAMABHAHBF.Count; m++)
		{
			KDAMABHAHBF.get_Item(m).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num3 = 0;
		foreach (KeyValuePair<uint, string> item6 in dataById2.NJDNNCLCLDD)
		{
			if (item6.Key == 10)
			{
				List<uint> list2 = item6.Value.Split('|').Select(uint.Parse).ToList();
				for (int n = 0; n < list2.Count; n++)
				{
					if (num3 >= KDAMABHAHBF.Count)
					{
						LHBDNAJDALJ item3 = new LHBDNAJDALJ(DKCFLAFOKDP.GHHMGPGKEBD());
						KDAMABHAHBF.Add(item3);
					}
					KDAMABHAHBF.get_Item(num3).PKBKGFGNFBL(item6.Key, list2.get_Item(n).ToString());
					KDAMABHAHBF.get_Item(num3).AGHHMENBCAK(IDJOLHPECMD: true);
					num3++;
				}
			}
			else
			{
				if (num3 >= KDAMABHAHBF.Count)
				{
					LHBDNAJDALJ item4 = new LHBDNAJDALJ(DKCFLAFOKDP.GHHMGPGKEBD());
					KDAMABHAHBF.Add(item4);
				}
				KDAMABHAHBF.get_Item(num3).PKBKGFGNFBL(item6.Key, item6.Value);
				KDAMABHAHBF.get_Item(num3).AGHHMENBCAK(IDJOLHPECMD: true);
				num3++;
			}
		}
		HIBECECNPBA();
		EKDBCKPLMCG();
		if (Singleton<ELCLECKEIGP>.Instance.HCHBJEMGAFF.IndexOf(num) < 0)
		{
			Singleton<ELCLECKEIGP>.Instance.ELFEEFCDHJB(new List<uint> { num });
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGDPKBHPHPC();
		DNBBEIKFFEO();
		GBFDGLCHEBG = IEHJGDFOIFB.JGHOMMNALCB;
		IPPHGLHMOEI();
		HJOMJBKODMC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private BIMHIAPDNGO IGBCAJCJDPD(KIFAHDCJPML NGPPLCEHOGN, KNJIPKOPCLH IKDKPBFGCLO, uint CEHEFDHGEGF, bool DPDNKPGMPEI, bool GKOIKBCEOBJ)
	{
		Vector3 oPADFCOKLIM = HJFIHDFHLNM.NFDAGKBGOFP(NGPPLCEHOGN);
		Vector3 vector = HJFIHDFHLNM.JHBLCFGLNKI(NGPPLCEHOGN);
		Quaternion lLKOLAIIBDB = Quaternion.Euler(vector.x, vector.y, vector.z);
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, Vector3.one);
		return new BIMHIAPDNGO(CEHEFDHGEGF, iKBICKDANDO)
		{
			FOPAOAMGKIC = $"EventPlotAvg3D_{IKDKPBFGCLO.BJHIGAPDGBP}",
			IDCDOBMGOKG = BIMHIAPDNGO.IKCKHDHBEIN,
			PMKMNHMBHOP = true,
			HPPLELFEEAN = false,
			IGPJNKMKENC = false,
			BCOELJGOHMO = true,
			LOBDJJIGDGJ = DPDNKPGMPEI,
			FIBCOCMCKBC = GKOIKBCEOBJ
		};
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	private void AKALJJOLODJ(GameObject PJIBLJBPEAO)
	{
		PGKANCBMPBI CS_0024_003C_003E8__locals3 = new PGKANCBMPBI();
		uint num = IEHJGDFOIFB.LOECJGMBAIF.get_Item(GBFDGLCHEBG);
		AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(num);
		CS_0024_003C_003E8__locals3.roomId = dataById.DFIEAENAOEP;
		NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(CS_0024_003C_003E8__locals3.roomId);
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810058), dataById2.NAIMIILIFKG.EFBNCCHMFCE);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object confirm) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(CS_0024_003C_003E8__locals3.roomId, FHLHNHNONFG: true, () =>
			{
			});
		}, (object cancel) =>
		{
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BIOCCDKFGHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Event");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BKEOMHOGJFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mGrpClose");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		CCEONKNCJIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChrContent");
		DKCFLAFOKDP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mConditionContent");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		HCIAHLFBENI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnReview");
		IPBKCPJJOKL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnGoto");
		JOBMMPFMLEE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnLeft");
		NNNPLPJLHIH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnRight");
		FNJLPDJCDEK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mRootAnim");
		PKIICNJLGHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Switch");
		GHBHLJNLMFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto2");
	}

	[CompilerGenerated]
	private void JEOPAKEAHCM(object BPHHALPPCME)
	{
		DAPLOMDAHIK = false;
	}

	private List<uint> CPDDGAGGLLC(MapField<uint, string> DMLAAAJAFLL, uint GLMHFKJLMDP)
	{
		foreach (KeyValuePair<uint, string> item in DMLAAAJAFLL)
		{
			if (item.Key != 12)
			{
				continue;
			}
			string[][] array = (from g in item.Value.Split('|')
				select g.Split('_')).ToArray();
			if (array == null)
			{
				continue;
			}
			for (int num = 0; num < array.Length; num++)
			{
				for (int num2 = 0; num2 < array[num].Length; num2++)
				{
					if (array[num][num2].KBPCOLMMOPB() == GLMHFKJLMDP)
					{
						return array[num].Select((string s) => uint.Parse(s)).ToList();
					}
				}
			}
		}
		return new List<uint>();
	}

	private void CPLGODBOCLK(GameObject PJIBLJBPEAO)
	{
		uint num = IEHJGDFOIFB.LOECJGMBAIF.get_Item(GBFDGLCHEBG);
		AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(num);
		KNJIPKOPCLH dataById2 = LKPKEOCIFAI.KFMKALECNJI.GetDataById(dataById.EAHLKOBOILN);
		GDHAGBLMMFH(dataById2);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DGOOIFLPGHJ(GameObject PJIBLJBPEAO)
	{
		GBFDGLCHEBG--;
		FNJLPDJCDEK.SetTrigger("Previous");
		IPPHGLHMOEI();
	}

	private void EKDBCKPLMCG()
	{
		if (GBFDGLCHEBG <= 0)
		{
			JOBMMPFMLEE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (GBFDGLCHEBG >= IEHJGDFOIFB.LOECJGMBAIF.Count - 1)
		{
			NNNPLPJLHIH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (GBFDGLCHEBG > 0 && GBFDGLCHEBG < IEHJGDFOIFB.LOECJGMBAIF.Count - 1)
		{
			JOBMMPFMLEE.KJKHOEOBEPE(JLDANEKNAAH: true);
			NNNPLPJLHIH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		if (iNLAKKOIMAP.FOPAOAMGKIC.StartsWith("EventPlotAvg3D"))
		{
			uint eBIKBKEKOHI = uint.Parse(iNLAKKOIMAP.FOPAOAMGKIC.Split('_')[1]);
			KBJMCIKBMLM(eBIKBKEKOHI, () =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
				{
					DAPLOMDAHIK = false;
				});
			});
		}
		else
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			DAPLOMDAHIK = false;
		}
	}

	[CompilerGenerated]
	private void NHBIMGAKHLM()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			DAPLOMDAHIK = false;
		});
	}

	private KIFAHDCJPML NFEEKDDIJAI(KNJIPKOPCLH IKDKPBFGCLO)
	{
		uint num = 2000001u;
		uint item = 503u;
		KIFAHDCJPML kIFAHDCJPML = null;
		if (IKDKPBFGCLO.FDDMBOMMIPI != 0)
		{
			kIFAHDCJPML = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num).Clone();
			kIFAHDCJPML.HLNJFOONABA = IKDKPBFGCLO.NHOIFJNFBBJ;
			kIFAHDCJPML.HALJEEBHEHK = IKDKPBFGCLO.MBBACMGANGM;
			kIFAHDCJPML.LPKHEECLCMA.Clear();
			kIFAHDCJPML.LPKHEECLCMA.Add(item);
		}
		else
		{
			kIFAHDCJPML = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(IKDKPBFGCLO.IAIFFMAPALJ);
		}
		return kIFAHDCJPML;
	}

	private void AGDPKBHPHPC()
	{
		DAPLOMDAHIK = false;
		FNFCBFNIDGP = 0u;
		DOPDCKHCOBN = Vector3.zero;
		KKPLDDJMHDF = Vector3.zero;
	}

	private void HIBECECNPBA()
	{
		bool flag = true;
		for (int i = 0; i < KDAMABHAHBF.Count; i++)
		{
			flag &= KDAMABHAHBF.get_Item(i).PCFGJOCDDLI();
		}
		uint num = IEHJGDFOIFB.LOECJGMBAIF.get_Item(GBFDGLCHEBG);
		AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(num);
		IELHAICHKBE iELHAICHKBE = Singleton<ELCLECKEIGP>.Instance.NCLCOOHOLJN(dataById.EAHLKOBOILN);
		if (flag)
		{
			KNJIPKOPCLH dataById2 = LKPKEOCIFAI.KFMKALECNJI.GetDataById(dataById.EAHLKOBOILN);
			bool flag2 = false;
			for (int j = 0; j < dataById2.AHIMLLJCLLP.Count; j++)
			{
				uint num2 = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(dataById2.AHIMLLJCLLP[j]);
				if (num2 != dataById2.AHIMLLJCLLP[j])
				{
					flag2 = CPDDGAGGLLC(dataById2.NJDNNCLCLDD, dataById2.AHIMLLJCLLP[j]).IndexOf(num2) < 0;
					break;
				}
			}
			HCIAHLFBENI.transform.parent.KJKHOEOBEPE(iELHAICHKBE == IELHAICHKBE.Completed && !flag2);
			PKIICNJLGHL.KJKHOEOBEPE(flag2);
			IPBKCPJJOKL.transform.parent.KJKHOEOBEPE(iELHAICHKBE != IELHAICHKBE.Completed && !flag2);
			BIADDINIJDP.KJKHOEOBEPE(iELHAICHKBE == IELHAICHKBE.Disable && !flag2);
		}
		else
		{
			BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: true);
			HCIAHLFBENI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			IPBKCPJJOKL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			PKIICNJLGHL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void EBIIEHEOMKH(GameObject PJIBLJBPEAO)
	{
		GBFDGLCHEBG++;
		FNJLPDJCDEK.SetTrigger("Next");
		IPPHGLHMOEI();
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FEDEEEMEKGJ;
		MHCKECCEIAH.DCCGIKDBLPO(BKEOMHOGJFJ).onClick = FEDEEEMEKGJ;
		MHCKECCEIAH.DCCGIKDBLPO(IPBKCPJJOKL).onClick = AKALJJOLODJ;
		MHCKECCEIAH.DCCGIKDBLPO(HCIAHLFBENI).onClick = CPLGODBOCLK;
		MHCKECCEIAH.DCCGIKDBLPO(JOBMMPFMLEE).onClick = DGOOIFLPGHJ;
		MHCKECCEIAH.DCCGIKDBLPO(NNNPLPJLHIH).onClick = EBIIEHEOMKH;
		MHCKECCEIAH.DCCGIKDBLPO(GHBHLJNLMFD).onClick = EGLAKALOKCA;
	}

	private void EGLAKALOKCA(GameObject PJIBLJBPEAO)
	{
		uint num = IEHJGDFOIFB.LOECJGMBAIF.get_Item(GBFDGLCHEBG);
		LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(num);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyPlotChatSwitchDialog, new DNMPLKKIBAI
		{
			NKNNAHPMMIP = num
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FEDEEEMEKGJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	private void GDHAGBLMMFH(KNJIPKOPCLH IKDKPBFGCLO)
	{
		BPPKAHAPLIF CS_0024_003C_003E8__locals34 = new BPPKAHAPLIF();
		CS_0024_003C_003E8__locals34._003C_003E4__this = this;
		CS_0024_003C_003E8__locals34.eventData = IKDKPBFGCLO;
		if (DAPLOMDAHIK || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		DLODMMBEMDK(NGADOECMJMP: false);
		DAPLOMDAHIK = true;
		FNFCBFNIDGP = 0u;
		DOPDCKHCOBN = Vector3.zero;
		KKPLDDJMHDF = Vector3.zero;
		CS_0024_003C_003E8__locals34.roomId = 0u;
		uint item = CS_0024_003C_003E8__locals34.eventData.IAIFFMAPALJ;
		CS_0024_003C_003E8__locals34.eventSpotData = NFEEKDDIJAI(CS_0024_003C_003E8__locals34.eventData);
		CS_0024_003C_003E8__locals34.eventAvgId = CS_0024_003C_003E8__locals34.eventData.IFMOHDAGFMB;
		foreach (NGGBAOMODNK item2 in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
		{
			if (CS_0024_003C_003E8__locals34.eventData.FDDMBOMMIPI != 0)
			{
				CS_0024_003C_003E8__locals34.roomId = CS_0024_003C_003E8__locals34.eventData.FDDMBOMMIPI;
				break;
			}
			if (item2.GILGJJHPFCJ.Contains(item))
			{
				CS_0024_003C_003E8__locals34.roomId = item2.EJOEJOKBFHH;
				break;
			}
		}
		if (CS_0024_003C_003E8__locals34.roomId == 0)
		{
			CS_0024_003C_003E8__locals34.roomId = 101u;
		}
		CS_0024_003C_003E8__locals34.needDayNightSwitch = ELCLECKEIGP.KMHOIFPNFLC(CS_0024_003C_003E8__locals34.eventAvgId, out CS_0024_003C_003E8__locals34.isToDayScene);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals34.roomId)
		{
			CS_0024_003C_003E8__locals34.LECOHNIACPM(() =>
			{
				BIMHIAPDNGO bIMHIAPDNGO = CS_0024_003C_003E8__locals34._003C_003E4__this.IGBCAJCJDPD(CS_0024_003C_003E8__locals34.eventSpotData, CS_0024_003C_003E8__locals34.eventData, CS_0024_003C_003E8__locals34.eventAvgId, !CS_0024_003C_003E8__locals34.needDayNightSwitch, GKOIKBCEOBJ: true);
				bIMHIAPDNGO.KEJBAKJOBOF();
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			});
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = true;
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(CS_0024_003C_003E8__locals34.roomId);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802419), dataById.NAIMIILIFKG.EFBNCCHMFCE), null, (object confirm) =>
		{
			CS_0024_003C_003E8__locals34.LECOHNIACPM(() =>
			{
				CS_0024_003C_003E8__locals34._003C_003E4__this.FNFCBFNIDGP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
				CS_0024_003C_003E8__locals34._003C_003E4__this.DOPDCKHCOBN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().position;
				CS_0024_003C_003E8__locals34._003C_003E4__this.KKPLDDJMHDF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().eulerAngles;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(CS_0024_003C_003E8__locals34.roomId, FHLHNHNONFG: false, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
					BIMHIAPDNGO bIMHIAPDNGO = CS_0024_003C_003E8__locals34._003C_003E4__this.IGBCAJCJDPD(CS_0024_003C_003E8__locals34.eventSpotData, CS_0024_003C_003E8__locals34.eventData, CS_0024_003C_003E8__locals34.eventAvgId, DPDNKPGMPEI: false, GKOIKBCEOBJ: false);
					bIMHIAPDNGO.KEJBAKJOBOF();
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
				});
			});
		}, (object cancel) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}
}
