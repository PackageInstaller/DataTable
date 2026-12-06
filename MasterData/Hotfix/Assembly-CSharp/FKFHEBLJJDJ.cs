using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.Darkov.LootDisplay;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKFHEBLJJDJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NIENDAEGEKO
	{
		public uint seasonId;

		public FKFHEBLJJDJ _003C_003E4__this;

		public NIENDAEGEKO()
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

		internal bool FIPGDICBBLH(int version)
		{
			PHFFABPKJPF CS_0024_003C_003E8__locals4 = new PHFFABPKJPF();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals4.version = version;
			return Singleton<ELCLECKEIGP>.Instance.DCNNMLINANK(seasonId, (int ret) =>
			{
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals4.version);
			});
		}
	}

	[CompilerGenerated]
	private sealed class PHFFABPKJPF
	{
		public int version;

		public NIENDAEGEKO CS_0024_003C_003E8__locals1;

		public PHFFABPKJPF()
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

		internal void MLJJHMGIHPP(int ret)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, version);
		}
	}

	[CompilerGenerated]
	private sealed class EMBJIPPFAAE
	{
		public FKFHEBLJJDJ _003C_003E4__this;

		public uint wallId;

		public EMBJIPPFAAE()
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

		internal bool PKLKOIJMOMM(int version)
		{
			BOPEJDGAKKH CS_0024_003C_003E8__locals4 = new BOPEJDGAKKH();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals4.version = version;
			return Singleton<ELCLECKEIGP>.Instance.MIBIBHGLLOB(_003C_003E4__this.IIACPNNPBBE.NEHAAJCANMG, wallId, (int ret) =>
			{
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals4.version);
			});
		}

		internal bool GBKHOBFCKEJ(int version)
		{
			LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
			if ((object)lobbyHelper == null)
			{
				return false;
			}
			return lobbyHelper.FurnitureMgr?.MBFGIIKJHPL(wallId) == true;
		}
	}

	[CompilerGenerated]
	private sealed class BOPEJDGAKKH
	{
		public int version;

		public EMBJIPPFAAE CS_0024_003C_003E8__locals1;

		public BOPEJDGAKKH()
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

		internal void JPGAGGMIGEB(int ret)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, version);
		}
	}

	[CompilerGenerated]
	private sealed class PBMIIIPPNNP
	{
		public OEJKMGFOPEF item;

		public FKFHEBLJJDJ _003C_003E4__this;

		public PBMIIIPPNNP()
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

		internal bool EGAMFBFPMGP(int version)
		{
			AMLEIPMLFHE CS_0024_003C_003E8__locals4 = new AMLEIPMLFHE();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals4.version = version;
			return Singleton<ELCLECKEIGP>.Instance.DCNNMLINANK(item.NEHAAJCANMG, (int ret) =>
			{
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals4.version);
			});
		}
	}

	[CompilerGenerated]
	private sealed class AMLEIPMLFHE
	{
		public int version;

		public PBMIIIPPNNP CS_0024_003C_003E8__locals1;

		public AMLEIPMLFHE()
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

		internal void BMAEGIONDEP(int ret)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, version);
		}
	}

	[CompilerGenerated]
	private sealed class DJLBGOAEBME
	{
		public DarkovLootSlotBinding slot;

		public FKFHEBLJJDJ _003C_003E4__this;

		internal bool HBCLPNGOCKC(int version)
		{
			BDIPALKLKBN CS_0024_003C_003E8__locals4 = new BDIPALKLKBN();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals4.version = version;
			return Singleton<ELCLECKEIGP>.Instance.MHOBBCPDKGI(slot.DKFNAKMCHAF.DDJBFOIOGCC, (int ret) =>
			{
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals4.version);
			});
		}

		public DJLBGOAEBME()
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
	private sealed class BDIPALKLKBN
	{
		public int version;

		public DJLBGOAEBME CS_0024_003C_003E8__locals1;

		internal void DAOIFAONNCK(int ret)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, version);
		}

		public BDIPALKLKBN()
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
	private sealed class IJNILFKIDGM
	{
		public FKFHEBLJJDJ _003C_003E4__this;

		public int version;

		public Func<int, bool> startOperation;

		internal void NGMJHBHCLLF()
		{
			if (!_003C_003E4__this.KFJBILDGMPJ && version == _003C_003E4__this.PJGHAIKCLIC && _003C_003E4__this.CLFOFPABCMD.CEMLJLLHLIP)
			{
				_003C_003E4__this.IHPAPBEGDAN = Time.unscaledTime;
				_003C_003E4__this.EAFCILBCGAJ = false;
				_003C_003E4__this.IPPHGLHMOEI();
				if (!startOperation(version))
				{
					_003C_003E4__this.DEAJBGCJOBF(HOHBOKGFIHD: true);
				}
			}
		}

		public IJNILFKIDGM()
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

		internal void MAOPPPGFNAP(object _)
		{
			if (!_003C_003E4__this.KFJBILDGMPJ && version == _003C_003E4__this.PJGHAIKCLIC && _003C_003E4__this.CLFOFPABCMD.CEMLJLLHLIP && _003C_003E4__this.CLFOFPABCMD.NFMDBPDBAAG != OKJODPHGOKP.Closing && !_003C_003E4__this.DFOMDGOMOGB)
			{
				_003C_003E4__this.DEAJBGCJOBF(HOHBOKGFIHD: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class LICCLFFMHHO
	{
		public FKFHEBLJJDJ _003C_003E4__this;

		public int version;

		public LICCLFFMHHO()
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

		internal void CLPFEOAAOAJ()
		{
			if (!_003C_003E4__this.KFJBILDGMPJ && version == _003C_003E4__this.PJGHAIKCLIC && _003C_003E4__this.CLFOFPABCMD.IPCCNDFHGMA())
			{
				_003C_003E4__this.JGCJAGFKLLP();
			}
		}
	}

	[CompilerGenerated]
	private sealed class FBGHGMLFNHO
	{
		public FKFHEBLJJDJ _003C_003E4__this;

		public int version;

		public Action callback;

		internal void OBENHNOMMKF(object _)
		{
			if (!_003C_003E4__this.KFJBILDGMPJ && version == _003C_003E4__this.PJGHAIKCLIC)
			{
				callback();
			}
		}

		public FBGHGMLFNHO()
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

	private const string NBDOGIPFACG = "Open";

	private const float NNMNNEGEAJB = 0.1f;

	private const float AGHBGCBGPFO = 0.3f;

	private const float COIKBOBNFCO = 10f;

	private const float OAMAKJBKCKF = 30f;

	private readonly List<BGKPBIPLNAN> FBMBIGJILIJ = new List<BGKPBIPLNAN>();

	private readonly List<OEJKMGFOPEF> HOMIOBPAIFM = new List<OEJKMGFOPEF>();

	private readonly List<ONDOHEGCJFJ> DGJMGBDFOJD = new List<ONDOHEGCJFJ>();

	private readonly List<RaycastResult> ILMLGGNEKAL = new List<RaycastResult>();

	private readonly RaycastHit[] GJOOCNAHKPN = new RaycastHit[32];

	private KPCACHBODFN CLFOFPABCMD;

	private KPJONADJMLO IIACPNNPBBE;

	private DarkovLootSlotBinding EDFPLGJFAJL;

	private DarkovLootSlotBinding GCBLENEHBCG;

	private bool DFOMDGOMOGB;

	private float JKJCCNDKGJK;

	private float DPPLENEHIKK;

	private bool KFJBILDGMPJ;

	private bool PLLKPCEGPIH;

	private bool EAFCILBCGAJ;

	private bool JNLLHLBNGHO;

	private int PJGHAIKCLIC;

	private uint DHHAPGHMOKP;

	private uint DJOPLKDMMIP;

	private uint PFILOBDLOMG;

	private float IHPAPBEGDAN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private GFButton OFFHNPOJAIG;

	private Button IENJCKBBOAG;

	private GFButton MGPDJBDGGAP;

	private RectTransform OOMFNDCEKIO;

	private Button GGPMFIEAIDD;

	private Animator KNLOEPNJDIK;

	private ScrollListChild KAJIADBBMCL;

	private RectTransform CFKLKJLFDND;

	private ScrollListChild KNDIJFKJOPJ;

	private Text OIIGEEJHMMB;

	private RectTransform EDLNEAJGAKN;

	private Text JBMCICLKKNA;

	private RectTransform NIEIKMGILCG;

	private RectTransform JJCGIKMOGBP;

	private RectTransform OHKMBHIGNEL;

	private RectTransform AHJJMIGJHHO;

	private void JMHJENDNALM()
	{
		if (FBMBIGJILIJ.Count > 0)
		{
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/Lobby/DarkovLoot");
		}
	}

	private void IMODNCKJMOI()
	{
		LICCLFFMHHO CS_0024_003C_003E8__locals8 = new LICCLFFMHHO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (GCBLENEHBCG == null)
		{
			DEAJBGCJOBF(HOHBOKGFIHD: true);
			return;
		}
		CS_0024_003C_003E8__locals8.version = PJGHAIKCLIC;
		DFOMDGOMOGB = true;
		JKJCCNDKGJK = 0f;
		LobbyOutlineEffectController.HDJEOFMOAME hDJEOFMOAME = GCBLENEHBCG.IMODNCKJMOI(() =>
		{
			if (!CS_0024_003C_003E8__locals8._003C_003E4__this.KFJBILDGMPJ && CS_0024_003C_003E8__locals8.version == CS_0024_003C_003E8__locals8._003C_003E4__this.PJGHAIKCLIC && CS_0024_003C_003E8__locals8._003C_003E4__this.CLFOFPABCMD.IPCCNDFHGMA())
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.JGCJAGFKLLP();
			}
		});
		if (DFOMDGOMOGB && CS_0024_003C_003E8__locals8.version == PJGHAIKCLIC)
		{
			DPPLENEHIKK = Mathf.Max(30f, (hDJEOFMOAME?.FHGFCABIMMN ?? 0f) + 10f);
		}
	}

	private void IKGNEMLHMPO()
	{
		HKKJKBHIPPP(0, 0u);
		HKKJKBHIPPP(1, IIACPNNPBBE.HFECNFHCGGM);
		AHJJMIGJHHO.KJKHOEOBEPE(DGJMGBDFOJD.Exists((ONDOHEGCJFJ item) => item.FODBJDFHHJC));
		uint num = CLFOFPABCMD.CFKOFJJEBOO;
		bool flag = num == IIACPNNPBBE.HFECNFHCGGM && !KBPMMEMMFDN(num);
		bool flag2 = IIACPNNPBBE.NEHAAJCANMG == Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML;
		NIEIKMGILCG.KJKHOEOBEPE(flag);
		GGPMFIEAIDD.transform.parent.KJKHOEOBEPE((flag & flag2) && Singleton<MHJIIPMGNOD>.Instance.LNHKANLMMFL());
		BGKPBIPLNAN dataById = LKPKEOCIFAI.IPJACOGDCJK.GetDataById(IIACPNNPBBE.NEHAAJCANMG);
		JBMCICLKKNA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(flag2 ? 805114 : 805119), dataById.HDDBIGLKIGL.EFBNCCHMFCE);
	}

	private bool KBPMMEMMFDN(uint IOFIAEPHKGL)
	{
		return PFNMEBCKAPD.AFJMEIABAHM(IIACPNNPBBE, IOFIAEPHKGL, (uint itemId) =>
		{
			/*Error near IL_0001: Not a type handle*/;
		}) == KOEAGPKHAPC.Owned;
	}

	private void BMDCHEECGFL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!KFJBILDGMPJ && CLFOFPABCMD.CEMLJLLHLIP && CLFOFPABCMD.NFMDBPDBAAG != OKJODPHGOKP.Closing)
		{
			DEAJBGCJOBF(HOHBOKGFIHD: true);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.GHJCBCFCJMO(PPDKKLPAAIC: true);
		BIHCPFCLPHD();
	}

	private void BJHENEAEPJJ()
	{
		FBMBIGJILIJ.Clear();
		LKPKEOCIFAI.IPJACOGDCJK.ForcePreLoadAll();
		FBMBIGJILIJ.AddRange(LKPKEOCIFAI.IPJACOGDCJK.GetList());
		FBMBIGJILIJ.Sort((BGKPBIPLNAN left, BGKPBIPLNAN right) => (left.IEHIOEDNFAH == right.IEHIOEDNFAH) ? left.NEHAAJCANMG.CompareTo(right.NEHAAJCANMG) : left.IEHIOEDNFAH.CompareTo(right.IEHIOEDNFAH));
		for (int num = 0; num < FBMBIGJILIJ.Count; num++)
		{
			OEJKMGFOPEF oEJKMGFOPEF = new OEJKMGFOPEF(KNDIJFKJOPJ.JBJILGPFMHJ());
			oEJKMGFOPEF.PKBKGFGNFBL(FBMBIGJILIJ.get_Item(num), CIEOHEBELHI);
			HOMIOBPAIFM.Add(oEJKMGFOPEF);
		}
	}

	[CompilerGenerated]
	private void CBHIOBFBEPC(GameObject NAPOICNDPCB)
	{
		JIEKJGNMANP();
	}

	private void BIHCPFCLPHD()
	{
		if (!KFJBILDGMPJ && CLFOFPABCMD != null && !CLFOFPABCMD.CEMLJLLHLIP && IIACPNNPBBE != null && ELCOCPPIANL() && IIACPNNPBBE.NEHAAJCANMG == Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML && Singleton<MHJIIPMGNOD>.Instance.LNHKANLMMFL() && LIAFHLEDHLB.LLBFHOCCPKL() == this)
		{
			uint num = IIACPNNPBBE.NEHAAJCANMG;
			if (PFNMEBCKAPD.EIIEKOMJMMB(CLFOFPABCMD.BEFBLFLECFH, IIACPNNPBBE, (uint itemId) =>
			{
				/*Error near IL_0001: Not a type handle*/;
			}, IIACPNNPBBE.JIANKDNPFDG != 0 && Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM != 0, HLEAEKNPPFJ.OOHJLCPMCIP(num)))
			{
				HLEAEKNPPFJ.ANGKJFIBIAH(num);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyESBPBuyDialog, num);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KFJBILDGMPJ = false;
		JNLLHLBNGHO = false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		CLFOFPABCMD = Singleton<ELCLECKEIGP>.Instance.BLCNOPDCMBB();
		KNLOEPNJDIK.SetBool("Open", value: false);
		KNLOEPNJDIK.Play("Open.Open_F", KNLOEPNJDIK.GetLayerIndex("Open"), 1f);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DarkovLootSnapshotChanged, AAHHALHEHBK);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DarkovLootWallChanged, CBFOEDIDGIP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DarkovLootWallLoadFailed, BMDCHEECGFL);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadClick, HAJOBMCMALM);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BEELJPFHPGB);
		OMBLGEKENFA.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			JIEKJGNMANP();
		});
		OFFHNPOJAIG.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			JJAPANDLLAP(!CLFOFPABCMD.HFLCHNOOFEE);
		});
		IENJCKBBOAG.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			DOPDBGDLILC();
		});
		MGPDJBDGGAP.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			NNMMILBGCEE();
		});
		GGPMFIEAIDD.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			EIIHMPEBNHP();
		});
		BJHENEAEPJJ();
		DOGMFGEHMJH();
		IPPHGLHMOEI();
	}

	private void CIEOHEBELHI(OEJKMGFOPEF OIAPNLFMIFI)
	{
		PBMIIIPPNNP CS_0024_003C_003E8__locals8 = new PBMIIIPPNNP();
		CS_0024_003C_003E8__locals8.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (!CLFOFPABCMD.APNMGNJPHNP(CS_0024_003C_003E8__locals8.item.NEHAAJCANMG))
		{
			return;
		}
		OACLDBCOJGL((int version) =>
		{
			AMLEIPMLFHE CS_0024_003C_003E8__locals10 = new AMLEIPMLFHE();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals8;
			CS_0024_003C_003E8__locals10.version = version;
			return Singleton<ELCLECKEIGP>.Instance.DCNNMLINANK(CS_0024_003C_003E8__locals8.item.NEHAAJCANMG, (int ret) =>
			{
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals10.version);
			});
		});
	}

	[CompilerGenerated]
	private void DMBIPIBFIIJ(GameObject NAPOICNDPCB)
	{
		NNMMILBGCEE();
	}

	private void EIIHMPEBNHP()
	{
		if (!Singleton<MHJIIPMGNOD>.Instance.LNHKANLMMFL())
		{
			IPPHGLHMOEI();
			long num = Singleton<MHJIIPMGNOD>.Instance.KKFNLCFCEFE();
			if (num > 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(192230));
			}
		}
		else if (IIACPNNPBBE != null && !CLFOFPABCMD.CEMLJLLHLIP && !KBPMMEMMFDN(IIACPNNPBBE.HFECNFHCGGM) && CLFOFPABCMD.CFKOFJJEBOO == IIACPNNPBBE.HFECNFHCGGM && IIACPNNPBBE.NEHAAJCANMG == Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML && Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM != 0 && Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovPackageDialogV2) != null)
		{
			EELJGMNNLFN(IIACPNNPBBE.NEHAAJCANMG);
		}
	}

	private void NFLKPGBCBDO()
	{
		PEOLFKHJAJA();
		for (int i = 0; i < HOMIOBPAIFM.Count; i++)
		{
			HOMIOBPAIFM.get_Item(i).GCOIBHGFMOC();
		}
		HOMIOBPAIFM.Clear();
		FBMBIGJILIJ.Clear();
		KNDIJFKJOPJ.PNIJEOPHBEE();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		OFFHNPOJAIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ListControl");
		IENJCKBBOAG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnView");
		MGPDJBDGGAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RoomChange");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		CFKLKJLFDND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRoomChangeTypeList");
		KNDIJFKJOPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRoomChangeTypeList");
		OIIGEEJHMMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RoomName");
		EDLNEAJGAKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SeasonRedPoint");
		JBMCICLKKNA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecommendTip");
		NIEIKMGILCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		AHJJMIGJHHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WallRedPoint");
	}

	private void ICLCHLFJFPN(Action JJKNCOLEFOO)
	{
		FBGHGMLFNHO CS_0024_003C_003E8__locals8 = new FBGHGMLFNHO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		float num = 0.3f - (Time.unscaledTime - IHPAPBEGDAN);
		if (KFJBILDGMPJ || num <= 0f)
		{
			CS_0024_003C_003E8__locals8.callback();
			return;
		}
		CS_0024_003C_003E8__locals8.version = PJGHAIKCLIC;
		IBMFJHEBHJN(num, (object _) =>
		{
			if (!CS_0024_003C_003E8__locals8._003C_003E4__this.KFJBILDGMPJ && CS_0024_003C_003E8__locals8.version == CS_0024_003C_003E8__locals8._003C_003E4__this.PJGHAIKCLIC)
			{
				CS_0024_003C_003E8__locals8.callback();
			}
		});
	}

	[CompilerGenerated]
	private bool OHDJEDPAHBF(int CIKJEHLNBCI)
	{
		LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
		if ((object)lobbyHelper == null)
		{
			return false;
		}
		return lobbyHelper.FurnitureMgr?.MBFGIIKJHPL(IIACPNNPBBE.HFECNFHCGGM, JAPFHAKIJPH: true) == true;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		IPPHGLHMOEI();
	}

	[CompilerGenerated]
	private void ABLNEDLJLHE()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void NNMMILBGCEE()
	{
		CLFOFPABCMD.NHJALBCOAGB(!CLFOFPABCMD.GKHDDJMCIDH);
		IPPHGLHMOEI();
	}

	private void DOPDBGDLILC()
	{
		if (IIACPNNPBBE == null)
		{
			return;
		}
		uint dHHAPGHMOKP = CLFOFPABCMD.CFKOFJJEBOO;
		if (CLFOFPABCMD.CIFNKBGNKFM(IIACPNNPBBE.NEHAAJCANMG, IIACPNNPBBE.HFECNFHCGGM))
		{
			DHHAPGHMOKP = dHHAPGHMOKP;
			GAPMLBLOGPH(null);
			OACLDBCOJGL((int CIKJEHLNBCI) =>
			{
				LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
				return (object)lobbyHelper != null && lobbyHelper.FurnitureMgr?.MBFGIIKJHPL(IIACPNNPBBE.HFECNFHCGGM, JAPFHAKIJPH: true) == true;
			});
		}
	}

	[CompilerGenerated]
	private void GDOIABAFILH()
	{
		PLLKPCEGPIH = false;
		DLODMMBEMDK(NGADOECMJMP: true);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.1f, null, Ease.Linear, EECHJBEKAJE: false);
	}

	private bool JGCJAGFKLLP()
	{
		bool flag = CLFOFPABCMD.NFMDBPDBAAG == OKJODPHGOKP.UnlockingLoot;
		if (!CLFOFPABCMD.PNCHEODBCFN())
		{
			return false;
		}
		if (JNLLHLBNGHO)
		{
			CLFOFPABCMD.AHCFJEAEIMB();
			ICLCHLFJFPN(() =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			});
			return true;
		}
		CLFOFPABCMD.ELCEMOJCLKK(Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP);
		NKJHHKMLKHA();
		if (flag)
		{
			KPLKHJNOAHG();
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(800609));
		}
		IPPHGLHMOEI();
		BIHCPFCLPHD();
		return true;
	}

	private void BEELJPFHPGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IPPHGLHMOEI();
		JMHJENDNALM();
	}

	[CompilerGenerated]
	private bool FOBNGEPCLON(int CIKJEHLNBCI)
	{
		if (DHHAPGHMOKP != CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA)
		{
			LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
			if ((object)lobbyHelper == null)
			{
				return false;
			}
			return lobbyHelper.FurnitureMgr?.MBFGIIKJHPL(DHHAPGHMOKP) == true;
		}
		LobbyHelper lobbyHelper2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
		if ((object)lobbyHelper2 == null)
		{
			return false;
		}
		return lobbyHelper2.FurnitureMgr?.PAELKFMKHEM() == true;
	}

	private unsafe void JIEKJGNMANP()
	{
		if (CLFOFPABCMD.CEMLJLLHLIP)
		{
			return;
		}
		if (IIACPNNPBBE == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		if (CLFOFPABCMD.KNFFFHIGLHF)
		{
			if (!CLFOFPABCMD.CANHLAJGBDH(IIACPNNPBBE.NEHAAJCANMG, DHHAPGHMOKP))
			{
				return;
			}
			GAPMLBLOGPH(null);
			OACLDBCOJGL((int CIKJEHLNBCI) =>
			{
				if (DHHAPGHMOKP != CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA)
				{
					LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
					if ((object)lobbyHelper == null)
					{
						return false;
					}
					return lobbyHelper.FurnitureMgr?.MBFGIIKJHPL(DHHAPGHMOKP) == true;
				}
				LobbyHelper lobbyHelper2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
				return (object)lobbyHelper2 != null && lobbyHelper2.FurnitureMgr?.PAELKFMKHEM() == true;
			});
			return;
		}
		if (!CLFOFPABCMD.JFGJOLLGMGK && ELCOCPPIANL())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		uint dJOPLKDMMIP = CLFOFPABCMD.CFKOFJJEBOO;
		uint iOFIAEPHKGL = CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA;
		if (!CLFOFPABCMD.CANHLAJGBDH(IIACPNNPBBE.NEHAAJCANMG, iOFIAEPHKGL))
		{
			return;
		}
		DJOPLKDMMIP = dJOPLKDMMIP;
		JNLLHLBNGHO = true;
		OACLDBCOJGL((int version) =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000c: Invalid comparison between Unknown and I
			//IL_0012: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ == *(ushort*)3)
			{
				if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
				{
					if ((nint)/*Error near IL_0011: Stack underflow*/ >= (nint)(*(IntPtr*)(nint)/*Error near IL_000c: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0014: Stack underflow*/ <= 3)
					{
						/*Error near IL_0014: Unknown opcode: 0x24*/;
					}
					checked
					{
						_ = (uint)/*Error near IL_0026: Stack underflow*/;
						/*Error near IL_0026: Unknown opcode: 0x24*/;
					}
				}
				if (/*Error near IL_0028: Stack underflow*/ <= /*Error near IL_0028: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002f: Stack underflow*/ < /*Error near IL_002f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_002f: Not a type handle*/;
			}
			if (/*Error near IL_0039: Stack underflow*/ != /*Error near IL_0039: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0039: Unknown opcode: 0xF9*/;
		});
	}

	private unsafe void LHGKGFEHGEG(uint IOFIAEPHKGL)
	{
		EMBJIPPFAAE CS_0024_003C_003E8__locals18 = new EMBJIPPFAAE();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.wallId = IOFIAEPHKGL;
		if (CLFOFPABCMD.CEMLJLLHLIP)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals18.wallId != 0 && KBPMMEMMFDN(CS_0024_003C_003E8__locals18.wallId))
		{
			HLEAEKNPPFJ.KKCOPPDCPOL(IIACPNNPBBE.NEHAAJCANMG, CS_0024_003C_003E8__locals18.wallId);
		}
		if (CS_0024_003C_003E8__locals18.wallId == CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA)
		{
			if (!CLFOFPABCMD.JFGJOLLGMGK && ELCOCPPIANL())
			{
				IPPHGLHMOEI();
			}
			else if (CLFOFPABCMD.CANHLAJGBDH(IIACPNNPBBE.NEHAAJCANMG, CS_0024_003C_003E8__locals18.wallId))
			{
				OACLDBCOJGL((int version) =>
				{
					//IL_0002: Invalid comparison between Unknown and I4
					//IL_000c: Invalid comparison between Unknown and I
					//IL_0012: Invalid comparison between Unknown and I4
					if ((int)/*Error near IL_0004: Stack underflow*/ == *(ushort*)3)
					{
						if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
						{
							if ((nint)/*Error near IL_0011: Stack underflow*/ >= (nint)(*(IntPtr*)(nint)/*Error near IL_000c: Stack underflow*/))
							{
								/*Error: Invalid branch target*/;
							}
							if ((int)/*Error near IL_0014: Stack underflow*/ <= 3)
							{
								/*Error near IL_0014: Unknown opcode: 0x24*/;
							}
							checked
							{
								_ = (uint)/*Error near IL_0026: Stack underflow*/;
								/*Error near IL_0026: Unknown opcode: 0x24*/;
							}
						}
						if (/*Error near IL_0028: Stack underflow*/ <= /*Error near IL_0028: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_002f: Stack underflow*/ < /*Error near IL_002f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_002f: Not a type handle*/;
					}
					if (/*Error near IL_0039: Stack underflow*/ != /*Error near IL_0039: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0039: Unknown opcode: 0xF9*/;
				});
			}
			else
			{
				IPPHGLHMOEI();
			}
			return;
		}
		if (KBPMMEMMFDN(CS_0024_003C_003E8__locals18.wallId))
		{
			if (CLFOFPABCMD.HIHIHNAIHKH(CS_0024_003C_003E8__locals18.wallId) && CLFOFPABCMD.GJNPMLNMDLH(IIACPNNPBBE.NEHAAJCANMG, CS_0024_003C_003E8__locals18.wallId))
			{
				OACLDBCOJGL((int version) =>
				{
					BOPEJDGAKKH CS_0024_003C_003E8__locals20 = new BOPEJDGAKKH();
					CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals18;
					CS_0024_003C_003E8__locals20.version = version;
					return Singleton<ELCLECKEIGP>.Instance.MIBIBHGLLOB(CS_0024_003C_003E8__locals18._003C_003E4__this.IIACPNNPBBE.NEHAAJCANMG, CS_0024_003C_003E8__locals18.wallId, (int ret) =>
					{
						CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals20.version);
					});
				});
				return;
			}
		}
		else if (CLFOFPABCMD.CANHLAJGBDH(IIACPNNPBBE.NEHAAJCANMG, CS_0024_003C_003E8__locals18.wallId))
		{
			OACLDBCOJGL((int version) =>
			{
				LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
				return (object)lobbyHelper != null && lobbyHelper.FurnitureMgr?.MBFGIIKJHPL(CS_0024_003C_003E8__locals18.wallId) == true;
			});
			return;
		}
		IPPHGLHMOEI();
	}

	private DarkovLootSlotBinding MKOFCGOLPIM(Vector2 HBNPAMGDNCB)
	{
		if (CLFOFPABCMD == null || CLFOFPABCMD.CEMLJLLHLIP || CLFOFPABCMD.HFLCHNOOFEE || CLFOFPABCMD.GKHDDJMCIDH)
		{
			return null;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE;
		if (camera == null)
		{
			return null;
		}
		Ray ray = camera.ScreenPointToRay(HBNPAMGDNCB);
		int layerMask = (1 << KBEBLHEANKM.KPDAGMPMJAM) | KBEBLHEANKM.CLHJIHFHPBO();
		int num = Physics.RaycastNonAlloc(ray, GJOOCNAHKPN, 100f, layerMask, QueryTriggerInteraction.Collide);
		RaycastHit[] array = GJOOCNAHKPN;
		if (num == array.Length)
		{
			array = Physics.RaycastAll(ray, 100f, layerMask, QueryTriggerInteraction.Collide);
			num = array.Length;
		}
		DarkovLootSlotBinding darkovLootSlotBinding = null;
		bool flag = false;
		float num2 = float.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			bool flag2 = DarkovLootSlotBinding.ANAOKCALPHG(array[i].collider, out var LIIAEDJDEMG);
			if (!flag2)
			{
				LIIAEDJDEMG = array[i].collider.GetComponentInParent<DarkovLootSlotBinding>();
			}
			if (LIIAEDJDEMG != null && LIIAEDJDEMG.NIHCCDEGHHE && LIIAEDJDEMG.isActiveAndEnabled && ((flag2 && !flag) || (flag2 == flag && array[i].distance < num2)))
			{
				darkovLootSlotBinding = LIIAEDJDEMG;
				flag = flag2;
				num2 = array[i].distance;
			}
		}
		if (!(darkovLootSlotBinding != null) || !darkovLootSlotBinding.NIHCCDEGHHE)
		{
			return null;
		}
		return darkovLootSlotBinding;
	}

	private void PEOLFKHJAJA()
	{
		for (int i = 0; i < DGJMGBDFOJD.Count; i++)
		{
			DGJMGBDFOJD.get_Item(i).GCOIBHGFMOC();
		}
		DGJMGBDFOJD.Clear();
		KAJIADBBMCL.PNIJEOPHBEE();
	}

	private void DEAJBGCJOBF(bool HOHBOKGFIHD)
	{
		CLFOFPABCMD.BOHICJPJFCF();
		CLFOFPABCMD.ELCEMOJCLKK(Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP);
		KPLKHJNOAHG();
		if (JNLLHLBNGHO)
		{
			CLFOFPABCMD.HIHIHNAIHKH(DJOPLKDMMIP);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.MBFGIIKJHPL(DJOPLKDMMIP);
			JNLLHLBNGHO = false;
		}
		else
		{
			CLFOFPABCMD.BMDGNBMNKIA();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.PAELKFMKHEM();
		}
		NKJHHKMLKHA();
		IPPHGLHMOEI();
		if (HOHBOKGFIHD)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(593014));
		}
	}

	[CompilerGenerated]
	private void FDJOPHLEEKB(GameObject NAPOICNDPCB)
	{
		EIIHMPEBNHP();
	}

	private bool JKLKCAADPHG()
	{
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return false;
		}
		PointerEventData eventData = new PointerEventData(current)
		{
			position = Input.mousePosition
		};
		ILMLGGNEKAL.Clear();
		current.RaycastAll(eventData, ILMLGGNEKAL);
		for (int i = 0; i < ILMLGGNEKAL.Count; i++)
		{
			if (ILMLGGNEKAL.get_Item(i).gameObject.GetComponentInParent<LobbyTouchPad>() == null)
			{
				return true;
			}
		}
		return false;
	}

	protected override void FALCDMCOLAO()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		KFJBILDGMPJ = true;
		PJGHAIKCLIC++;
		KPLKHJNOAHG();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DarkovLootSnapshotChanged, AAHHALHEHBK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DarkovLootWallChanged, CBFOEDIDGIP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DarkovLootWallLoadFailed, BMDCHEECGFL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadClick, HAJOBMCMALM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, BEELJPFHPGB);
		HJFIHDFHLNM hJFIHDFHLNM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr;
		CLFOFPABCMD?.BOHICJPJFCF();
		CLFOFPABCMD?.AHCFJEAEIMB();
		hJFIHDFHLNM?.GHJCBCFCJMO(PPDKKLPAAIC: false);
		GAPMLBLOGPH(null);
		NKJHHKMLKHA();
		NFLKPGBCBDO();
		base.FALCDMCOLAO();
	}

	public void EELJGMNNLFN(uint ACOMAGONNML)
	{
		if (!KFJBILDGMPJ && IIACPNNPBBE != null && IIACPNNPBBE.NEHAAJCANMG == ACOMAGONNML && !KBPMMEMMFDN(IIACPNNPBBE.HFECNFHCGGM))
		{
			PFILOBDLOMG = IIACPNNPBBE.HFECNFHCGGM;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (DFOMDGOMOGB && DPPLENEHIKK > 0f)
		{
			JKJCCNDKGJK += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
			if (JKJCCNDKGJK >= DPPLENEHIKK)
			{
				DEAJBGCJOBF(HOHBOKGFIHD: true);
			}
		}
		GAPMLBLOGPH((KFJBILDGMPJ || CLFOFPABCMD == null || CLFOFPABCMD.CEMLJLLHLIP || !ELCOCPPIANL() || CLFOFPABCMD.HFLCHNOOFEE || CLFOFPABCMD.GKHDDJMCIDH || LIAFHLEDHLB.LLBFHOCCPKL() != this || JKLKCAADPHG()) ? null : MKOFCGOLPIM(Input.mousePosition));
	}

	private void MKNMNLCJEGP()
	{
		uint pFILOBDLOMG = PFILOBDLOMG;
		if (pFILOBDLOMG != 0 && !KFJBILDGMPJ && !CLFOFPABCMD.CEMLJLLHLIP && LIAFHLEDHLB.LLBFHOCCPKL() == this)
		{
			if (IIACPNNPBBE == null || IIACPNNPBBE.NEHAAJCANMG != CLFOFPABCMD.BEFBLFLECFH.JICINJDPCJL || pFILOBDLOMG != IIACPNNPBBE.HFECNFHCGGM)
			{
				PFILOBDLOMG = 0u;
			}
			else if (CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA == pFILOBDLOMG)
			{
				PFILOBDLOMG = 0u;
			}
			else if (KBPMMEMMFDN(pFILOBDLOMG))
			{
				PFILOBDLOMG = 0u;
				LHGKGFEHGEG(pFILOBDLOMG);
			}
		}
	}

	private void OACLDBCOJGL(Func<int, bool> ALJPLDNFENK, bool GFMIKPGDLNL = true)
	{
		IJNILFKIDGM CS_0024_003C_003E8__locals22 = new IJNILFKIDGM();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.startOperation = ALJPLDNFENK;
		CS_0024_003C_003E8__locals22.version = ++PJGHAIKCLIC;
		PLLKPCEGPIH = GFMIKPGDLNL;
		EAFCILBCGAJ = GFMIKPGDLNL;
		DLODMMBEMDK(NGADOECMJMP: false);
		if (GFMIKPGDLNL)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.1f, () =>
			{
				if (!CS_0024_003C_003E8__locals22._003C_003E4__this.KFJBILDGMPJ && CS_0024_003C_003E8__locals22.version == CS_0024_003C_003E8__locals22._003C_003E4__this.PJGHAIKCLIC && CS_0024_003C_003E8__locals22._003C_003E4__this.CLFOFPABCMD.CEMLJLLHLIP)
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.IHPAPBEGDAN = Time.unscaledTime;
					CS_0024_003C_003E8__locals22._003C_003E4__this.EAFCILBCGAJ = false;
					CS_0024_003C_003E8__locals22._003C_003E4__this.IPPHGLHMOEI();
					if (!CS_0024_003C_003E8__locals22.startOperation(CS_0024_003C_003E8__locals22.version))
					{
						CS_0024_003C_003E8__locals22._003C_003E4__this.DEAJBGCJOBF(HOHBOKGFIHD: true);
					}
				}
			});
		}
		else if (!CS_0024_003C_003E8__locals22.startOperation(CS_0024_003C_003E8__locals22.version))
		{
			DEAJBGCJOBF(HOHBOKGFIHD: true);
		}
		float pBJNMIALFIJ = ((CLFOFPABCMD.NFMDBPDBAAG == OKJODPHGOKP.UnlockingLoot) ? 30f : 10f);
		IBMFJHEBHJN(pBJNMIALFIJ, (object _) =>
		{
			if (!CS_0024_003C_003E8__locals22._003C_003E4__this.KFJBILDGMPJ && CS_0024_003C_003E8__locals22.version == CS_0024_003C_003E8__locals22._003C_003E4__this.PJGHAIKCLIC && CS_0024_003C_003E8__locals22._003C_003E4__this.CLFOFPABCMD.CEMLJLLHLIP && CS_0024_003C_003E8__locals22._003C_003E4__this.CLFOFPABCMD.NFMDBPDBAAG != OKJODPHGOKP.Closing && !CS_0024_003C_003E8__locals22._003C_003E4__this.DFOMDGOMOGB)
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.DEAJBGCJOBF(HOHBOKGFIHD: true);
			}
		});
	}

	private void KPLKHJNOAHG()
	{
		DFOMDGOMOGB = false;
		JKJCCNDKGJK = 0f;
		DPPLENEHIKK = 0f;
		GCBLENEHBCG?.KPLKHJNOAHG();
		GCBLENEHBCG = null;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.DMJLHNABCBM(PLGIJFDHLDK: false);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.GHJCBCFCJMO(PPDKKLPAAIC: true);
		IPPHGLHMOEI();
		MKNMNLCJEGP();
	}

	private void JJAPANDLLAP(bool LNNJAJPDCIK)
	{
		CLFOFPABCMD.NHJALBCOAGB(LNNJAJPDCIK: false);
		CLFOFPABCMD.JJAPANDLLAP(LNNJAJPDCIK);
		IPPHGLHMOEI();
	}

	private void PHJPFBDDDLO()
	{
		bool jLDANEKNAAH = false;
		foreach (BGKPBIPLNAN item in FBMBIGJILIJ)
		{
			if (item.NEHAAJCANMG != CLFOFPABCMD.BEFBLFLECFH.JICINJDPCJL && JHHAMJHEILC.LFADEGHMJCH(item.NEHAAJCANMG, out var LPKBAELNKLH, out var _) && PFNMEBCKAPD.BFOLNCIBOCC(CLFOFPABCMD.BEFBLFLECFH, LPKBAELNKLH, (uint itemId) =>
			{
				/*Error near IL_0001: Not a type handle*/;
			}) > 0)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		EDLNEAJGAKN.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private bool ELCOCPPIANL()
	{
		if (CLFOFPABCMD != null)
		{
			LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
			if ((object)lobbyHelper == null)
			{
				return false;
			}
			return lobbyHelper.FurnitureMgr?.IFLDCGAGFPD(CLFOFPABCMD.BEFBLFLECFH.JICINJDPCJL, CLFOFPABCMD.CFKOFJJEBOO) == true;
		}
		return false;
	}

	private void NKJHHKMLKHA()
	{
		PJGHAIKCLIC++;
		EAFCILBCGAJ = false;
		if (!PLLKPCEGPIH)
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			return;
		}
		ICLCHLFJFPN(() =>
		{
			PLLKPCEGPIH = false;
			DLODMMBEMDK(NGADOECMJMP: true);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.1f, null, Ease.Linear, EECHJBEKAJE: false);
		});
	}

	private void HKKJKBHIPPP(int JFDBEBMJNEE, uint IOFIAEPHKGL)
	{
		if (DGJMGBDFOJD.Count <= JFDBEBMJNEE)
		{
			DGJMGBDFOJD.Add(new ONDOHEGCJFJ(KAJIADBBMCL.JBJILGPFMHJ()));
		}
		ONDOHEGCJFJ oNDOHEGCJFJ = DGJMGBDFOJD.get_Item(JFDBEBMJNEE);
		OIJFLKHENML oEDJAIAEONJ = ((IOFIAEPHKGL == 0) ? null : LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IOFIAEPHKGL, ignoreEmpty: true));
		bool flag = KBPMMEMMFDN(IOFIAEPHKGL);
		bool flag2 = IOFIAEPHKGL == CLFOFPABCMD.CFKOFJJEBOO;
		bool flag3 = ((IOFIAEPHKGL != 0) & flag) && !HLEAEKNPPFJ.DNIJMLCPPKN(IIACPNNPBBE.NEHAAJCANMG, IOFIAEPHKGL);
		bool nGADOECMJMP = !CLFOFPABCMD.CEMLJLLHLIP && ((!flag2 | flag3) || CLFOFPABCMD.KNFFFHIGLHF || !ELCOCPPIANL() || (flag && IOFIAEPHKGL != CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA));
		bool hFMBJJFPGFD = IOFIAEPHKGL == CLFOFPABCMD.BEFBLFLECFH.EAEOPJLJAPA;
		oNDOHEGCJFJ.PKBKGFGNFBL(IOFIAEPHKGL, oEDJAIAEONJ, flag, flag2, hFMBJJFPGFD, nGADOECMJMP, LHGKGFEHGEG, flag3);
	}

	private void AAHHALHEHBK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KFJBILDGMPJ)
		{
			return;
		}
		KDLPIMMJOOH dPDKCKMEOGP = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
		bool flag = false;
		if (CLFOFPABCMD.CEMLJLLHLIP)
		{
			if (CLFOFPABCMD.NGIGJKILOAG(dPDKCKMEOGP) && CLFOFPABCMD.NFMDBPDBAAG == OKJODPHGOKP.UnlockingLoot)
			{
				IMODNCKJMOI();
			}
			flag = JGCJAGFKLLP();
		}
		else
		{
			CLFOFPABCMD.ELCEMOJCLKK(dPDKCKMEOGP);
		}
		if (!flag)
		{
			IPPHGLHMOEI();
		}
		JMHJENDNALM();
		BIHCPFCLPHD();
	}

	private void IPPHGLHMOEI()
	{
		if (KFJBILDGMPJ || CLFOFPABCMD == null || EAFCILBCGAJ)
		{
			return;
		}
		if (CLFOFPABCMD.CEMLJLLHLIP || CLFOFPABCMD.HFLCHNOOFEE || CLFOFPABCMD.GKHDDJMCIDH)
		{
			GAPMLBLOGPH(null);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.MJIAGJILPKJ(!CLFOFPABCMD.HFLCHNOOFEE);
		uint num = CLFOFPABCMD.BEFBLFLECFH.JICINJDPCJL;
		string PGJKIKKCAPJ = null;
		if (num == 0 || !JHHAMJHEILC.LFADEGHMJCH(num, out IIACPNNPBBE, out PGJKIKKCAPJ))
		{
			if (!string.IsNullOrEmpty(PGJKIKKCAPJ))
			{
				LoggerHelper.Error(PGJKIKKCAPJ);
			}
			IIACPNNPBBE = null;
			PEOLFKHJAJA();
			OIIGEEJHMMB.text = string.Empty;
			EDLNEAJGAKN.KJKHOEOBEPE(JLDANEKNAAH: false);
			AHJJMIGJHHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			KNLOEPNJDIK.SetBool("Open", value: false);
			CFKLKJLFDND.KJKHOEOBEPE(JLDANEKNAAH: false);
			NIEIKMGILCG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OMBLGEKENFA.interactable = true;
			OFFHNPOJAIG.interactable = false;
			IENJCKBBOAG.interactable = false;
			MGPDJBDGGAP.interactable = false;
			GGPMFIEAIDD.interactable = false;
			for (int i = 0; i < HOMIOBPAIFM.Count; i++)
			{
				HOMIOBPAIFM.get_Item(i).OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
		}
		else
		{
			BGKPBIPLNAN dataById = LKPKEOCIFAI.IPJACOGDCJK.GetDataById(num);
			OIIGEEJHMMB.text = dataById.HDDBIGLKIGL.EFBNCCHMFCE;
			PHJPFBDDDLO();
			for (int j = 0; j < HOMIOBPAIFM.Count; j++)
			{
				HOMIOBPAIFM.get_Item(j).OCJHPGDFPFE(HOMIOBPAIFM.get_Item(j).NEHAAJCANMG == num);
			}
			IKGNEMLHMPO();
			KNLOEPNJDIK.SetBool("Open", CLFOFPABCMD.HFLCHNOOFEE);
			CFKLKJLFDND.KJKHOEOBEPE(CLFOFPABCMD.GKHDDJMCIDH);
			bool interactable = !CLFOFPABCMD.CEMLJLLHLIP;
			bool flag = PFNMEBCKAPD.NIKGBAMGDHP(CLFOFPABCMD.BEFBLFLECFH, IIACPNNPBBE, CLFOFPABCMD.CFKOFJJEBOO, CLFOFPABCMD.KNFFFHIGLHF);
			OMBLGEKENFA.interactable = interactable;
			OFFHNPOJAIG.interactable = interactable;
			IENJCKBBOAG.interactable = interactable;
			IENJCKBBOAG.KJKHOEOBEPE(!CLFOFPABCMD.HFLCHNOOFEE && !flag);
			MGPDJBDGGAP.interactable = interactable;
			GGPMFIEAIDD.interactable = interactable;
			JJCGIKMOGBP.KJKHOEOBEPE(!CLFOFPABCMD.KNFFFHIGLHF);
			OHKMBHIGNEL.KJKHOEOBEPE(!CLFOFPABCMD.KNFFFHIGLHF);
		}
	}

	public FKFHEBLJJDJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	private void HAJOBMCMALM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DJLBGOAEBME CS_0024_003C_003E8__locals13 = new DJLBGOAEBME();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (KFJBILDGMPJ || CLFOFPABCMD.CEMLJLLHLIP || LIAFHLEDHLB.LLBFHOCCPKL() != this || IIACPNNPBBE == null || !(DKMPBDOFJNA.PGLIFEADPLM is Vector2 hBNPAMGDNCB))
		{
			return;
		}
		if (CLFOFPABCMD.GKHDDJMCIDH)
		{
			CLFOFPABCMD.NHJALBCOAGB(LNNJAJPDCIK: false);
			IPPHGLHMOEI();
		}
		else if (CLFOFPABCMD.HFLCHNOOFEE)
		{
			JJAPANDLLAP(LNNJAJPDCIK: false);
		}
		else
		{
			if (!ELCOCPPIANL())
			{
				return;
			}
			CS_0024_003C_003E8__locals13.slot = MKOFCGOLPIM(hBNPAMGDNCB);
			if (CS_0024_003C_003E8__locals13.slot == null)
			{
				return;
			}
			CGBMGEDJEOK.GIHGGCIHBLK(1020313);
			if (CS_0024_003C_003E8__locals13.slot.BFNMHCFDELN == HHDMCLHLNIG.Locked)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals13.slot.DKFNAKMCHAF.HFECNFHCGGM);
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805118), dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
			else
			{
				if (CS_0024_003C_003E8__locals13.slot.BFNMHCFDELN != HHDMCLHLNIG.Unlockable || !CLFOFPABCMD.EFAJABOBKBP(IIACPNNPBBE.NEHAAJCANMG, CS_0024_003C_003E8__locals13.slot.DKFNAKMCHAF.DDJBFOIOGCC))
				{
					return;
				}
				GAPMLBLOGPH(null);
				GCBLENEHBCG = CS_0024_003C_003E8__locals13.slot;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.DMJLHNABCBM(PLGIJFDHLDK: true);
				OACLDBCOJGL((int version) =>
				{
					BDIPALKLKBN CS_0024_003C_003E8__locals15 = new BDIPALKLKBN();
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals13;
					CS_0024_003C_003E8__locals15.version = version;
					return Singleton<ELCLECKEIGP>.Instance.MHOBBCPDKGI(CS_0024_003C_003E8__locals13.slot.DKFNAKMCHAF.DDJBFOIOGCC, (int ret) =>
					{
						CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals15.version);
					});
				}, GFMIKPGDLNL: false);
				IPPHGLHMOEI();
			}
		}
	}

	private void DOGMFGEHMJH()
	{
		NIENDAEGEKO CS_0024_003C_003E8__locals8 = new NIENDAEGEKO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (!Singleton<ELCLECKEIGP>.Instance.LEJFOMMKKKK)
		{
			return;
		}
		if (!JHHAMJHEILC.DKHBFNCBGMF(out CS_0024_003C_003E8__locals8.seasonId, out var PGJKIKKCAPJ))
		{
			LoggerHelper.Error(PGJKIKKCAPJ);
		}
		else
		{
			if (!CLFOFPABCMD.APNMGNJPHNP(CS_0024_003C_003E8__locals8.seasonId, OBLLNMPDFHG: true))
			{
				return;
			}
			OACLDBCOJGL((int version) =>
			{
				PHFFABPKJPF CS_0024_003C_003E8__locals10 = new PHFFABPKJPF();
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals8;
				CS_0024_003C_003E8__locals10.version = version;
				return Singleton<ELCLECKEIGP>.Instance.DCNNMLINANK(CS_0024_003C_003E8__locals8.seasonId, (int ret) =>
				{
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.HBAEOEGNOCE(ret, CS_0024_003C_003E8__locals10.version);
				});
			}, GFMIKPGDLNL: false);
		}
	}

	[CompilerGenerated]
	private void CAFEPBOLCFI(GameObject NAPOICNDPCB)
	{
		JJAPANDLLAP(!CLFOFPABCMD.HFLCHNOOFEE);
	}

	[CompilerGenerated]
	private void BJADFJONMBL(GameObject NAPOICNDPCB)
	{
		DOPDBGDLILC();
	}

	private void HBAEOEGNOCE(int FBALCCPOKGO, int CIKJEHLNBCI)
	{
		if (!KFJBILDGMPJ && CIKJEHLNBCI == PJGHAIKCLIC && FBALCCPOKGO != -1000001)
		{
			DEAJBGCJOBF(HOHBOKGFIHD: false);
		}
	}

	private void GAPMLBLOGPH(DarkovLootSlotBinding LIIAEDJDEMG)
	{
		if (!(EDFPLGJFAJL == LIIAEDJDEMG))
		{
			if (EDFPLGJFAJL != null)
			{
				EDFPLGJFAJL.DNIOJKPPCDI(CJKGLABBHBE: false);
			}
			EDFPLGJFAJL = LIIAEDJDEMG;
			if (EDFPLGJFAJL != null)
			{
				EDFPLGJFAJL.DNIOJKPPCDI(CJKGLABBHBE: true);
			}
		}
	}

	private void CBFOEDIDGIP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is uint[] array && array.Length >= 2 && !KFJBILDGMPJ)
		{
			bool flag = CLFOFPABCMD.GIABPGDKPCC(array[0], array[1]) && JGCJAGFKLLP();
			if (!(JNLLHLBNGHO | flag))
			{
				IPPHGLHMOEI();
				BIHCPFCLPHD();
			}
		}
	}
}
