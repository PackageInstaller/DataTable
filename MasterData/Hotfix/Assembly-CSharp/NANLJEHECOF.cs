using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using LogEngine;
using Sirenix.Utilities;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NANLJEHECOF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KNNNCDJHEIN
	{
		public OPJAJFONHAG item;

		public NANLJEHECOF _003C_003E4__this;

		internal void IINLGGMDKDF(uint roomId)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.JPCDKDEOKMG.OMPKIALFHKL);
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(roomId);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyShowCommanderSingleTalk, 1001, new string[2]
			{
				eOICOPLMKAL?.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE,
				dataById?.NAIMIILIFKG.EFBNCCHMFCE
			});
		}

		public KNNNCDJHEIN()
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

		internal void FIOFGKHIPAL(object obj)
		{
			uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.MMHNFNCIDLJ(item.JPCDKDEOKMG.OMPKIALFHKL);
			if (num != 0)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LKJIOCONNNG(num);
			}
			_003C_003E4__this.OBBAHOMKLNP();
		}

		internal void BCOBMCACHBP(uint roomId)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.JPCDKDEOKMG.OMPKIALFHKL);
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(roomId);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyShowCommanderSingleTalk, 1002, new string[2]
			{
				eOICOPLMKAL?.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE,
				dataById?.NAIMIILIFKG.EFBNCCHMFCE
			});
		}
	}

	[CompilerGenerated]
	private sealed class EGPJPFBJGGG
	{
		public string itemName;

		public EGPJPFBJGGG()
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

		internal void DKMOACMBJNH(KeyValuePair<uint, uint> cost)
		{
			itemName = JPKBLHJDOAI.MEKONCAOKFG(HOMJKCMHFCE.OMFPOKKFHHO(cost.Key).MOLMKCBPIAH);
		}
	}

	[CompilerGenerated]
	private sealed class JODMGAKAJAA
	{
		public OPJAJFONHAG item;

		public NANLJEHECOF _003C_003E4__this;

		internal void IBBMMEBPDCG()
		{
			AKIDPAJPOKK = 0u;
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			_003C_003E4__this.DAPLOMDAHIK = false;
		}

		internal void CAONNHEDAEF()
		{
			Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(item.JPCDKDEOKMG.BJHIGAPDGBP, BABCMDDDGOA: true, FNAMHDNENNE: true, BFLJIHBIHIG: true);
		}

		public JODMGAKAJAA()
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

	private uint IMOJDBGBFMP;

	private uint LABCFFDIPMO;

	private uint MOFDBCFJEBP;

	private bool FNPBLIJHJDI;

	private uint HGKMOHKMAHH;

	private bool DAPLOMDAHIK;

	private EOICOPLMKAL GAEBPEDEMPL;

	private CJNEAOIJNMH ALICBLFEGDC;

	private OPGEFOJDONL GCHCKKHHMLD;

	private List<uint> JEIBFKMCJOA = new List<uint>();

	private Dictionary<uint, List<EOICOPLMKAL>> MJJNBIDIBBG = new Dictionary<uint, List<EOICOPLMKAL>>();

	private List<EOICOPLMKAL> GDOBIKKNFPJ = new List<EOICOPLMKAL>();

	private List<GAFMNKPDBBB> AELPKJJDEGP = new List<GAFMNKPDBBB>();

	private List<OPJAJFONHAG> LGOAONLCJCO = new List<OPJAJFONHAG>();

	private GHJAHBMLBML OHOIMFIHEGF;

	private static uint AKIDPAJPOKK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IBKPJCGFPHD;

	private GFButton NEEGJIJOBOH;

	private RectTransform NNDBJLHDKLG;

	private RectTransform HFKJCFGNNGM;

	private SuperChatScrollerController NIAKOIJOMCC;

	private RectTransform ABDALNLHEPI;

	private RectTransform EGOMFPFAKDE;

	private Image JLAOPHIJGLJ;

	private Text DCLHIBHKHKB;

	private Text CEDEEIFELEG;

	private Text FAAIAPONOAI;

	private Image EFEGNMHMMLE;

	private RectTransform PBKKJKIHBLC;

	private RectTransform OOMFNDCEKIO;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text LDIMAGLOLCN;

	private GFButton MFOACPGPPMN;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Animator KNLOEPNJDIK;

	private GFButton KICJAPHIJOG;

	private Animator FFONLPNBOLO;

	private ScrollListChild CAGOOGALKNF;

	private Text PEHKFKHPNAL;

	private Text DMBMPPLJEBK;

	private Image GEJDEBKKECA;

	private RectTransform OKKDAIBFEOP;

	private IdToIndexMapper GKALCFIAMLB;

	private GFButton DDEOABANBJP;

	private RectTransform CDJGOMODJAB;

	[CompilerGenerated]
	private void JHJEHEMJKKC(GameObject PJIBLJBPEAO)
	{
		AIIDELDCHBK();
	}

	private void GPCBEFBEBBC(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		OPJAJFONHAG obj = OIAPNLFMIFI.DMLAAAJAFLL as OPJAJFONHAG;
		GAFMNKPDBBB dOIHOGIHGIF = AELPKJJDEGP.get_Item(JFDBEBMJNEE);
		obj.PKBKGFGNFBL(dOIHOGIHGIF, JFDBEBMJNEE, CCAHNDHCIDO, IJFJNLNDABH);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		AJNMOEOAKHG();
		GCHCKKHHMLD?.BFGDLCJNHGK(ALICBLFEGDC.EOICOPLMKAL.OMPKIALFHKL);
		EDBANNKDLKC();
	}

	[CompilerGenerated]
	private void DHCPJKPFPHK(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void NNPKDHJHCPL(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			FNPBLIJHJDI = !FNPBLIJHJDI;
			DMBMPPLJEBK.text = HOMJKCMHFCE.OEFJKLGKDEC(FNPBLIJHJDI ? 800518 : 800501);
			FFONLPNBOLO.SetBool("Liked", FNPBLIJHJDI);
			if (ALICBLFEGDC != null && ALICBLFEGDC.EOICOPLMKAL.OMPKIALFHKL == LABCFFDIPMO)
			{
				ALICBLFEGDC.CNDIAJBCCCM(FNPBLIJHJDI);
			}
			NGOKFGKIDNF();
			if (IMOJDBGBFMP == 1)
			{
				BBAHFHJFANH();
			}
		}
	}

	[CompilerGenerated]
	private void AIIBLHJNPFJ()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			if (AKIDPAJPOKK != 0 && LABCFFDIPMO != AKIDPAJPOKK)
			{
				LABCFFDIPMO = AKIDPAJPOKK;
				GAEBPEDEMPL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
				AJNMOEOAKHG();
				GCHCKKHHMLD?.BFGDLCJNHGK(LABCFFDIPMO);
			}
			AKIDPAJPOKK = 0u;
			EDBANNKDLKC();
			DAPLOMDAHIK = false;
		});
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGachaExit, null, null);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (OHOIMFIHEGF != null)
		{
			OHOIMFIHEGF.GCOIBHGFMOC();
		}
		MOFDBCFJEBP = 0u;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	private void BBAHFHJFANH()
	{
		if (LABCFFDIPMO == 0)
		{
			LABCFFDIPMO = MJJNBIDIBBG.get_Item(JEIBFKMCJOA.get_Item(0)).get_Item(0).OMPKIALFHKL;
			GAEBPEDEMPL = MJJNBIDIBBG.get_Item(JEIBFKMCJOA.get_Item(0)).get_Item(0);
		}
		if (IMOJDBGBFMP == 0)
		{
			if (JEIBFKMCJOA.Count > 0)
			{
				ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
				EGOMFPFAKDE.KJKHOEOBEPE(JLDANEKNAAH: true);
				NIAKOIJOMCC.NDHGHLJMJKB = JEIBFKMCJOA.Count;
				NIAKOIJOMCC.OOBMAFNFHCM();
			}
			else
			{
				ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
				EGOMFPFAKDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else if (IMOJDBGBFMP == 1)
		{
			if (GDOBIKKNFPJ.Count > 0)
			{
				ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
				EGOMFPFAKDE.KJKHOEOBEPE(JLDANEKNAAH: true);
				NIAKOIJOMCC.NDHGHLJMJKB = 1;
				NIAKOIJOMCC.OOBMAFNFHCM();
			}
			else
			{
				ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
				EGOMFPFAKDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	[CompilerGenerated]
	private void NMGOFPIFEDM(GameObject PJIBLJBPEAO)
	{
		MMKJHHEGNCF();
	}

	private void IJFJNLNDABH(OPJAJFONHAG OIAPNLFMIFI)
	{
		JODMGAKAJAA CS_0024_003C_003E8__locals9 = new JODMGAKAJAA();
		CS_0024_003C_003E8__locals9.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (!DAPLOMDAHIK && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			LoggerHelper.Info($"Play avg = {CS_0024_003C_003E8__locals9.item.JPCDKDEOKMG.BJHIGAPDGBP}");
			if (CS_0024_003C_003E8__locals9.item.AKNJKOFMJOE == CDMDIBCMDIF.Unlocked)
			{
				Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(CS_0024_003C_003E8__locals9.item.JPCDKDEOKMG.BJHIGAPDGBP);
			}
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			DLODMMBEMDK(NGADOECMJMP: false);
			DAPLOMDAHIK = true;
			AKIDPAJPOKK = LABCFFDIPMO;
			Singleton<ELCLECKEIGP>.Instance.AMIKIKKOGLK(CS_0024_003C_003E8__locals9.item.JPCDKDEOKMG.BJHIGAPDGBP, () =>
			{
				Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(CS_0024_003C_003E8__locals9.item.JPCDKDEOKMG.BJHIGAPDGBP, BABCMDDDGOA: true, FNAMHDNENNE: true, BFLJIHBIHIG: true);
			}, () =>
			{
				AKIDPAJPOKK = 0u;
				CS_0024_003C_003E8__locals9._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				CS_0024_003C_003E8__locals9._003C_003E4__this.DAPLOMDAHIK = false;
			});
		}
	}

	private void IONBPLBKDGG(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		OPGEFOJDONL oPGEFOJDONL = OIAPNLFMIFI.DMLAAAJAFLL as OPGEFOJDONL;
		oPGEFOJDONL.DDEPFNGEKFL(GKALCFIAMLB, JFDBEBMJNEE);
		if (IMOJDBGBFMP == 0)
		{
			oPGEFOJDONL.PKBKGFGNFBL((int)JEIBFKMCJOA.get_Item(JFDBEBMJNEE), MJJNBIDIBBG.get_Item(JEIBFKMCJOA.get_Item(JFDBEBMJNEE)), LABCFFDIPMO, FGEBHJHHHFI);
		}
		else
		{
			oPGEFOJDONL.PKBKGFGNFBL(-1, GDOBIKKNFPJ, LABCFFDIPMO, FGEBHJHHHFI);
		}
	}

	private void MMKJHHEGNCF()
	{
		uint num = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(LABCFFDIPMO);
		if (num == 0)
		{
			return;
		}
		if (GCHCKKHHMLD != null)
		{
			int num2 = -1;
			for (int i = 0; i < GDOBIKKNFPJ.Count; i++)
			{
				if (GDOBIKKNFPJ.get_Item(i).OMPKIALFHKL == LABCFFDIPMO)
				{
					num2 = i;
					break;
				}
			}
			int num3 = -1;
			MJJNBIDIBBG.TryGetValue(GAEBPEDEMPL.FFHKAFDGNAD.DBBFDDOMHKG, out var value);
			if (value != null)
			{
				for (int j = 0; j < value.Count; j++)
				{
					if (value.get_Item(j).OMPKIALFHKL == LABCFFDIPMO)
					{
						num3 = j;
						break;
					}
				}
			}
			LABCFFDIPMO = num;
			MOFDBCFJEBP = num;
			GAEBPEDEMPL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			if (num2 >= 0)
			{
				GDOBIKKNFPJ.set_Item(num2, GAEBPEDEMPL);
			}
			if (num3 >= 0)
			{
				value.set_Item(num3, GAEBPEDEMPL);
			}
			if (GCHCKKHHMLD.NLNIODAMACF == -1)
			{
				GCHCKKHHMLD.OONPFEHKJFE(GDOBIKKNFPJ);
				GCHCKKHHMLD.BFGDLCJNHGK(LABCFFDIPMO, LBOHAHPMCJI: false);
			}
			else if (GAEBPEDEMPL.FFHKAFDGNAD.DBBFDDOMHKG == GCHCKKHHMLD.NLNIODAMACF)
			{
				GCHCKKHHMLD.OONPFEHKJFE(value);
				GCHCKKHHMLD.BFGDLCJNHGK(LABCFFDIPMO, LBOHAHPMCJI: false);
			}
		}
		KNLOEPNJDIK.SetTrigger("Switch");
		AJNMOEOAKHG();
		EDBANNKDLKC();
	}

	private void LOJCPOEKNPN()
	{
		IBKPJCGFPHD.interactable = false;
		NEEGJIJOBOH.interactable = true;
		IMOJDBGBFMP = 0u;
		BBAHFHJFANH();
	}

	private void CCAHNDHCIDO(OPJAJFONHAG OIAPNLFMIFI)
	{
		KNNNCDJHEIN CS_0024_003C_003E8__locals20 = new KNNNCDJHEIN();
		CS_0024_003C_003E8__locals20.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals20.item.AKNJKOFMJOE == CDMDIBCMDIF.Locked)
		{
			PDOCNHDPILG.LMNJKPJOPIG(800502);
		}
		else if (CS_0024_003C_003E8__locals20.item.AKNJKOFMJOE == CDMDIBCMDIF.LackUnlock)
		{
			EGPJPFBJGGG CS_0024_003C_003E8__locals16 = new EGPJPFBJGGG();
			CS_0024_003C_003E8__locals16.itemName = "";
			CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.FNCPCBDIIOM.ForEach((KeyValuePair<uint, uint> cost) =>
			{
				CS_0024_003C_003E8__locals16.itemName = JPKBLHJDOAI.MEKONCAOKFG(HOMJKCMHFCE.OMFPOKKFHHO(cost.Key).MOLMKCBPIAH);
			});
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800511), CS_0024_003C_003E8__locals16.itemName));
		}
		else if (!Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL))
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160214), eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE));
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AGGJONELHOE(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL))
		{
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL);
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800512), eOICOPLMKAL2.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object obj) =>
			{
				uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.MMHNFNCIDLJ(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL);
				if (num != 0)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LKJIOCONNNG(num);
				}
				CS_0024_003C_003E8__locals20._003C_003E4__this.OBBAHOMKLNP();
			});
		}
		else if (Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL) != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLNGNDGKCJP(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL, (uint roomId) =>
			{
				EOICOPLMKAL eOICOPLMKAL3 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL);
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(roomId);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyShowCommanderSingleTalk, 1001, new string[2]
				{
					eOICOPLMKAL3?.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE,
					dataById?.NAIMIILIFKG.EFBNCCHMFCE
				});
			});
			OBBAHOMKLNP();
		}
		else
		{
			Singleton<FHBNACNALEO>.Instance.ALCBAMAJLJA(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLNGNDGKCJP(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL, (uint roomId) =>
			{
				EOICOPLMKAL eOICOPLMKAL3 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals20.item.JPCDKDEOKMG.OMPKIALFHKL);
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(roomId);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyShowCommanderSingleTalk, 1002, new string[2]
				{
					eOICOPLMKAL3?.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE,
					dataById?.NAIMIILIFKG.EFBNCCHMFCE
				});
			});
			OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private void JOFFAINCAJA(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF(LABCFFDIPMO))
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160214), eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE));
		}
		else
		{
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
			Singleton<CBKFICBBIIB>.Instance.HJKOBMIENGD(LABCFFDIPMO);
		}
	}

	[CompilerGenerated]
	private void NNLNPEGLIJP(object BPHHALPPCME)
	{
		if (AKIDPAJPOKK != 0 && LABCFFDIPMO != AKIDPAJPOKK)
		{
			LABCFFDIPMO = AKIDPAJPOKK;
			GAEBPEDEMPL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
			AJNMOEOAKHG();
			GCHCKKHHMLD?.BFGDLCJNHGK(LABCFFDIPMO);
		}
		AKIDPAJPOKK = 0u;
		EDBANNKDLKC();
		DAPLOMDAHIK = false;
	}

	[CompilerGenerated]
	private void EIOEONCHBHN(GameObject PJIBLJBPEAO)
	{
		LOJCPOEKNPN();
	}

	private void NGOKFGKIDNF()
	{
		int num = -1;
		for (int i = 0; i < GDOBIKKNFPJ.Count; i++)
		{
			if (GDOBIKKNFPJ.get_Item(i).OMPKIALFHKL == LABCFFDIPMO)
			{
				num = i;
				break;
			}
		}
		if (Singleton<ELCLECKEIGP>.Instance.NKHPANDHAGB(LABCFFDIPMO))
		{
			if (num == -1)
			{
				GDOBIKKNFPJ.Add(GAEBPEDEMPL);
			}
		}
		else if (num != -1)
		{
			GDOBIKKNFPJ.RemoveAt(num);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void KLGJDHLCLHE(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		uint gLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(LABCFFDIPMO);
		Singleton<ELCLECKEIGP>.Instance.EIBNKMNMGLD(gLMHFKJLMDP, !FNPBLIJHJDI, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				FNPBLIJHJDI = !FNPBLIJHJDI;
				DMBMPPLJEBK.text = HOMJKCMHFCE.OEFJKLGKDEC(FNPBLIJHJDI ? 800518 : 800501);
				FFONLPNBOLO.SetBool("Liked", FNPBLIJHJDI);
				if (ALICBLFEGDC != null && ALICBLFEGDC.EOICOPLMKAL.OMPKIALFHKL == LABCFFDIPMO)
				{
					ALICBLFEGDC.CNDIAJBCCCM(FNPBLIJHJDI);
				}
				NGOKFGKIDNF();
				if (IMOJDBGBFMP == 1)
				{
					BBAHFHJFANH();
				}
			}
		});
	}

	private void LNDMOHPBNIG(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new OPJAJFONHAG(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		if (iNLAKKOIMAP.FOPAOAMGKIC.StartsWith("RosterGachaAVG"))
		{
			uint iPOPMAMCKGL = uint.Parse(iNLAKKOIMAP.FOPAOAMGKIC.Split('_')[1]);
			Singleton<ELCLECKEIGP>.Instance.FNHBDOBFPCD(iPOPMAMCKGL);
			Singleton<ELCLECKEIGP>.Instance.KGKMIJCLIGA(() =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
				Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
				{
					if (AKIDPAJPOKK != 0 && LABCFFDIPMO != AKIDPAJPOKK)
					{
						LABCFFDIPMO = AKIDPAJPOKK;
						GAEBPEDEMPL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
						AJNMOEOAKHG();
						GCHCKKHHMLD?.BFGDLCJNHGK(LABCFFDIPMO);
					}
					AKIDPAJPOKK = 0u;
					EDBANNKDLKC();
					DAPLOMDAHIK = false;
				});
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGachaExit, null, null);
			});
		}
		else
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			DAPLOMDAHIK = false;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IBKPJCGFPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabLeft");
		NEEGJIJOBOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabRight");
		NNDBJLHDKLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointLeft");
		HFKJCFGNNGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointRight");
		NIAKOIJOMCC = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_Trans_GrpChrList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		EGOMFPFAKDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrList");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CEDEEIFELEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Troop");
		FAAIAPONOAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		PBKKJKIHBLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty_1");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KICJAPHIJOG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Like");
		FFONLPNBOLO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Like");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		PEHKFKHPNAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Room");
		DMBMPPLJEBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Like");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		OKKDAIBFEOP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRoom");
		GKALCFIAMLB = EBPOFLJGDIC.GMBACJEEACH<IdToIndexMapper>("mIdToIndexMapper_Trans_GrpChrList");
		DDEOABANBJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Change");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		MPCNKJNKGOL();
		if (AKIDPAJPOKK != 0)
		{
			LABCFFDIPMO = AKIDPAJPOKK;
			GAEBPEDEMPL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
		}
		LOJCPOEKNPN();
		if (AKIDPAJPOKK != 0 && GAEBPEDEMPL != null)
		{
			AJNMOEOAKHG();
			EDBANNKDLKC();
		}
	}

	private void MPCNKJNKGOL()
	{
		JEIBFKMCJOA.Clear();
		MJJNBIDIBBG.Clear();
		GDOBIKKNFPJ.Clear();
		DAPLOMDAHIK = false;
		foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.JCCCFGDBOPE())
		{
			if (Singleton<ELCLECKEIGP>.Instance.NKHPANDHAGB(item.OMPKIALFHKL))
			{
				GDOBIKKNFPJ.Add(item);
			}
			if (!MJJNBIDIBBG.ContainsKey(item.FFHKAFDGNAD.HJLEABKMCNM))
			{
				JEIBFKMCJOA.Add(item.FFHKAFDGNAD.HJLEABKMCNM);
				MJJNBIDIBBG.Add(item.FFHKAFDGNAD.HJLEABKMCNM, new List<EOICOPLMKAL>());
			}
			MJJNBIDIBBG.get_Item(item.FFHKAFDGNAD.HJLEABKMCNM).Add(item);
		}
		JEIBFKMCJOA.Sort();
	}

	private void NFLKHEMFGHI()
	{
		OHOIMFIHEGF.FCHGPGONDMM(HGKMOHKMAHH != 0);
		if (HGKMOHKMAHH != 0)
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(HGKMOHKMAHH, MDNIILLFDAD: false, 0L);
			OHOIMFIHEGF.PKBKGFGNFBL((HGKMOHKMAHH, num.ToString()));
			OHOIMFIHEGF.OOBMAFNFHCM();
		}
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

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		DINJOGNEFDI();
		NIAKOIJOMCC.OOBMAFNFHCM();
		NIAKOIJOMCC.NEFJKEMKFAH(GCHCKKHHMLD?.KJKOMEADLKD() ?? 0);
	}

	private void EDBANNKDLKC()
	{
		AELPKJJDEGP.Clear();
		OOMFNDCEKIO.KJKHOEOBEPE(JLDANEKNAAH: false);
		PBKKJKIHBLC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EHLDLLAJEFM dataById = LKPKEOCIFAI.FMCCBHAGNNM.GetDataById(LABCFFDIPMO, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count <= 0)
		{
			PBKKJKIHBLC.KJKHOEOBEPE(JLDANEKNAAH: true);
			OHOIMFIHEGF.FCHGPGONDMM(KGLHBNLBMMA: false);
			return;
		}
		HGKMOHKMAHH = 0u;
		OOMFNDCEKIO.KJKHOEOBEPE(JLDANEKNAAH: true);
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GAFMNKPDBBB dataById2 = LKPKEOCIFAI.JKHDOMDDFHL.GetDataById(item);
			AELPKJJDEGP.Add(dataById2);
			foreach (KeyValuePair<uint, uint> item2 in dataById2.FNCPCBDIIOM)
			{
				HGKMOHKMAHH = item2.Key;
			}
		}
		CMKMNMPAKDE.NDHGHLJMJKB = AELPKJJDEGP.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		CMKMNMPAKDE.CHMBEHKCGJE(0);
		NFLKHEMFGHI();
	}

	private void FGEBHJHHHFI(CJNEAOIJNMH OIAPNLFMIFI, OPGEFOJDONL NLOLBPOBECB)
	{
		if (ALICBLFEGDC != null)
		{
			ALICBLFEGDC.PBAPOINLKED(AEGBDPPNNHC: false);
		}
		OIAPNLFMIFI.PBAPOINLKED(AEGBDPPNNHC: true);
		GAEBPEDEMPL = OIAPNLFMIFI.EOICOPLMKAL;
		LABCFFDIPMO = GAEBPEDEMPL.OMPKIALFHKL;
		if (MOFDBCFJEBP != LABCFFDIPMO)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
			AJNMOEOAKHG();
			MOFDBCFJEBP = LABCFFDIPMO;
		}
		ALICBLFEGDC = OIAPNLFMIFI;
		GCHCKKHHMLD = NLOLBPOBECB;
	}

	private void DINJOGNEFDI()
	{
		for (int i = 0; i < AELPKJJDEGP.Count; i++)
		{
			(CMKMNMPAKDE.LKJODPPBHEN(i).DMLAAAJAFLL as OPJAJFONHAG).BFGDLCJNHGK(AELPKJJDEGP.get_Item(i));
		}
		NFLKHEMFGHI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void AJNMOEOAKHG()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
		if (eOICOPLMKAL != null)
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE(eOICOPLMKAL.DDPHOIPCKLG);
			DCLHIBHKHKB.text = eOICOPLMKAL.FFHKAFDGNAD.MOLMKCBPIAH.EFBNCCHMFCE;
			GEJDEBKKECA.color = HOMJKCMHFCE.BNKHNBLJLLJ(eOICOPLMKAL.GOPBIHCCKAD.LLHOLOLDGHL);
			bool flag = Singleton<JPNCPBHPNLA>.Instance.BPIBNCCDKOJ(LABCFFDIPMO);
			DDEOABANBJP.KJKHOEOBEPE(flag);
			List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(LABCFFDIPMO);
			bool jLDANEKNAAH = flag && LABCFFDIPMO == list.get_Item(0) && Singleton<ELCLECKEIGP>.Instance.LMHDMIIJAPK(list.get_Item(1), out var _) != 0;
			CDJGOMODJAB.KJKHOEOBEPE(jLDANEKNAAH);
			LLEFLKPGING dataById = LKPKEOCIFAI.GJJDMNDDNGB.GetDataById(eOICOPLMKAL.FFHKAFDGNAD.HJLEABKMCNM);
			if (dataById != null)
			{
				CEDEEIFELEG.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				EFEGNMHMMLE.sprite = APCFNMEIDEM.MIOBIINPFNP(dataById.GPCAEFFCAME);
			}
			EHIMLDNAFOP eHIMLDNAFOP = new EHIMLDNAFOP();
			DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, (ulong)eOICOPLMKAL.DHANAGEHHOM.PMBNHFBBLDJ);
			string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800517), eHIMLDNAFOP.KOEPFFMKOGI + "/" + eHIMLDNAFOP.DIABDOHFGNK + "/" + eHIMLDNAFOP.HKGOGPJKHJK);
			FAAIAPONOAI.text = text;
			FNPBLIJHJDI = Singleton<ELCLECKEIGP>.Instance.NKHPANDHAGB(LABCFFDIPMO);
			FFONLPNBOLO.SetBool("Liked", FNPBLIJHJDI);
			DMBMPPLJEBK.text = HOMJKCMHFCE.OEFJKLGKDEC(FNPBLIJHJDI ? 800518 : 800501);
			LDIMAGLOLCN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800507), eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE);
			uint num = Singleton<FHBNACNALEO>.Instance.KGDAIKBLKFF(LABCFFDIPMO, FODHLGFKKOA: true);
			NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num, ignoreEmpty: true);
			PEHKFKHPNAL.text = ((dataById2 != null) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800515), dataById2.NAIMIILIFKG.EFBNCCHMFCE) : "");
			OKKDAIBFEOP.KJKHOEOBEPE(dataById2 != null);
			EDBANNKDLKC();
		}
	}

	public NANLJEHECOF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void AIIDELDCHBK()
	{
		IBKPJCGFPHD.interactable = true;
		NEEGJIJOBOH.interactable = false;
		IMOJDBGBFMP = 1u;
		BBAHFHJFANH();
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		IBKPJCGFPHD.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LOJCPOEKNPN();
		});
		NEEGJIJOBOH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			AIIDELDCHBK();
		});
		DDEOABANBJP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MMKJHHEGNCF();
		});
		MFOACPGPPMN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (!Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF(LABCFFDIPMO))
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(LABCFFDIPMO);
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160214), eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE));
			}
			else
			{
				Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
				Singleton<CBKFICBBIIB>.Instance.HJKOBMIENGD(LABCFFDIPMO);
			}
		});
		KICJAPHIJOG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				uint gLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(LABCFFDIPMO);
				Singleton<ELCLECKEIGP>.Instance.EIBNKMNMGLD(gLMHFKJLMDP, !FNPBLIJHJDI, (int JDDALMNFPKL) =>
				{
					if (JDDALMNFPKL == -1000001)
					{
						FNPBLIJHJDI = !FNPBLIJHJDI;
						DMBMPPLJEBK.text = HOMJKCMHFCE.OEFJKLGKDEC(FNPBLIJHJDI ? 800518 : 800501);
						FFONLPNBOLO.SetBool("Liked", FNPBLIJHJDI);
						if (ALICBLFEGDC != null && ALICBLFEGDC.EOICOPLMKAL.OMPKIALFHKL == LABCFFDIPMO)
						{
							ALICBLFEGDC.CNDIAJBCCCM(FNPBLIJHJDI);
						}
						NGOKFGKIDNF();
						if (IMOJDBGBFMP == 1)
						{
							BBAHFHJFANH();
						}
					}
				});
			}
		});
		if (OHOIMFIHEGF == null)
		{
			OHOIMFIHEGF = new GHJAHBMLBML(CAGOOGALKNF.AGKMMNILDEP());
		}
		NIAKOIJOMCC.FNDPOPNPFMI = MIDPEEFECMP;
		NIAKOIJOMCC.PLPAJEHLGFB = IONBPLBKDGG;
		CMKMNMPAKDE.FNDPOPNPFMI = LNDMOHPBNIG;
		CMKMNMPAKDE.PLPAJEHLGFB = GPCBEFBEBBC;
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	private void MIDPEEFECMP(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new OPGEFOJDONL(OIAPNLFMIFI.HEBBAPGFALO);
	}
}
