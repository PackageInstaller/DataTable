using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using Lobby.World.Scenes;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDICICPIMKF : NNAPBEDHDPI
{
	[CompilerGenerated]
	private sealed class CCEPONNCEJO
	{
		public EDICICPIMKF _003C_003E4__this;

		public BNAIHFKJIPK item;

		internal void PLNNELPDMNO(JKJKJPEBPNI selectItem)
		{
			if (_003C_003E4__this.KMFACKFJPEF != null)
			{
				if (_003C_003E4__this.KMFACKFJPEF.COACHGFPJNP == _003C_003E4__this.CIJLHHNOLOJ)
				{
					_003C_003E4__this.KMFACKFJPEF.NKKEJDKGIKJ(GFDABLKFBKG: false);
					_003C_003E4__this.KMFACKFJPEF.DALBAEIBJGM(EMBMPACLNEE: false);
				}
				else if (_003C_003E4__this.CIJLHHNOLOJ == -1 && _003C_003E4__this.OOMFHHOPPEB != null)
				{
					_003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.CBHNBBGNINH--;
					_003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.BFLCCLKBBIK = false;
				}
				else
				{
					_003C_003E4__this.PMDCAELMDIE.get_Item(_003C_003E4__this.CIJLHHNOLOJ).CBHNBBGNINH--;
					_003C_003E4__this.PMDCAELMDIE.get_Item(_003C_003E4__this.CIJLHHNOLOJ).BFLCCLKBBIK = false;
				}
			}
			_003C_003E4__this.CIJLHHNOLOJ = item.COACHGFPJNP;
			_003C_003E4__this.KMFACKFJPEF = item;
			_003C_003E4__this.KMFACKFJPEF.NKKEJDKGIKJ(GFDABLKFBKG: true);
			_003C_003E4__this.KMFACKFJPEF.DALBAEIBJGM(EMBMPACLNEE: true);
			if (item.JPCDKDEOKMG.EJPJFEAICKE)
			{
				if (_003C_003E4__this.OOMFHHOPPEB != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.MOCBAFNAEGF(_003C_003E4__this.HHEPPGBKIHC, _003C_003E4__this.OOMFHHOPPEB);
					_003C_003E4__this.OOMFHHOPPEB = null;
				}
				_003C_003E4__this.MKKLPBALIKN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				item.JPCDKDEOKMG.FBFCHIFCLBO();
				item.EGCABCJFMEL();
				if (_003C_003E4__this.OOMFHHOPPEB != null)
				{
					if (_003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.GCOIMLPPGIH != item.JPCDKDEOKMG.GCOIMLPPGIH || _003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.OEEJMMKLOLE != item.JPCDKDEOKMG.OEEJMMKLOLE)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GCPEAJFMMLN(_003C_003E4__this.OOMFHHOPPEB, item.JPCDKDEOKMG, _003C_003E4__this.JLBBLLIBELB.CLALBDDEFAK);
					}
				}
				else
				{
					_003C_003E4__this.OOMFHHOPPEB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GHNNMNBIHLN(_003C_003E4__this.HHEPPGBKIHC, _003C_003E4__this.JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, item.JPCDKDEOKMG, _003C_003E4__this.JLBBLLIBELB.OPADFCOKLIM, _003C_003E4__this.JLBBLLIBELB.CLALBDDEFAK);
				}
				_003C_003E4__this.MKKLPBALIKN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			_003C_003E4__this.ACFHPFKDOAP(selectItem);
		}

		public CCEPONNCEJO()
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
	private sealed class BJEDEFLIBEP
	{
		public LEADEDPDEGB item;

		public EDICICPIMKF _003C_003E4__this;

		internal void BOEIBDEBEKH()
		{
			bool bFLCCLKBBIK = item.JPAHKPKANOG.BFLCCLKBBIK;
			if (_003C_003E4__this.OIPGNKMBIIG != null)
			{
				if (_003C_003E4__this.OIPGNKMBIIG.COACHGFPJNP == _003C_003E4__this.CIJLHHNOLOJ)
				{
					_003C_003E4__this.OIPGNKMBIIG.NKKEJDKGIKJ(GFDABLKFBKG: false);
					_003C_003E4__this.OIPGNKMBIIG.DALBAEIBJGM(EMBMPACLNEE: false);
				}
				else if (_003C_003E4__this.CIJLHHNOLOJ == -1 && _003C_003E4__this.IFPDICJGHCH != null)
				{
					_003C_003E4__this.IFPDICJGHCH.MEOHIBDHJDK.BFLCCLKBBIK = false;
					_003C_003E4__this.IFPDICJGHCH.MEOHIBDHJDK.IHAEACFHEEJ = false;
				}
				else
				{
					_003C_003E4__this.GIGHLNKBDKJ.get_Item(_003C_003E4__this.CIJLHHNOLOJ).BFLCCLKBBIK = false;
					_003C_003E4__this.GIGHLNKBDKJ.get_Item(_003C_003E4__this.CIJLHHNOLOJ).IHAEACFHEEJ = false;
				}
			}
			_003C_003E4__this.OIPGNKMBIIG = item;
			_003C_003E4__this.CIJLHHNOLOJ = item.COACHGFPJNP;
			_003C_003E4__this.OIPGNKMBIIG.NKKEJDKGIKJ(GFDABLKFBKG: true);
			_003C_003E4__this.OIPGNKMBIIG.DALBAEIBJGM(EMBMPACLNEE: true);
			if (item.JPAHKPKANOG.EJPJFEAICKE)
			{
				if (_003C_003E4__this.IFPDICJGHCH != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LDKOOJIPNPH(_003C_003E4__this.HHEPPGBKIHC, _003C_003E4__this.IFPDICJGHCH);
					_003C_003E4__this.IFPDICJGHCH = null;
				}
				_003C_003E4__this.PIJANGMBPPK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				if (_003C_003E4__this.IFPDICJGHCH != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.KJEJBOBMFCC(_003C_003E4__this.IFPDICJGHCH, item.JPAHKPKANOG);
				}
				else
				{
					_003C_003E4__this.IFPDICJGHCH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LNCNHLGJKMC(_003C_003E4__this.HHEPPGBKIHC, _003C_003E4__this.JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, item.JPAHKPKANOG, _003C_003E4__this.JLBBLLIBELB.AIMCDNPIIOC, _003C_003E4__this.JLBBLLIBELB.OPADFCOKLIM, _003C_003E4__this.JLBBLLIBELB.FNKJOCINKBI);
				}
				KGKELGJCHDC kGKELGJCHDC = Singleton<ELCLECKEIGP>.Instance.IDGBHMMFBCO(item.JPAHKPKANOG.HOHEFNPLCLH);
				if (kGKELGJCHDC != null && kGKELGJCHDC.NDOJOCLFNJM != _003C_003E4__this.JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO && kGKELGJCHDC.IDCDOBMGOKG == _003C_003E4__this.HHEPPGBKIHC)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JHOIPFDPFKF(kGKELGJCHDC.IDCDOBMGOKG, kGKELGJCHDC.NDOJOCLFNJM);
				}
				_003C_003E4__this.PIJANGMBPPK.transform.parent.KJKHOEOBEPE(_003C_003E4__this.JLBBLLIBELB.FNKJOCINKBI && !_003C_003E4__this.JLBBLLIBELB.CHAOKAMHDMG);
			}
			if (!bFLCCLKBBIK)
			{
				_003C_003E4__this.NEANMDHEJLO(item.JPAHKPKANOG);
			}
		}

		public BJEDEFLIBEP()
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

	public OHAGNHFDOPF BGLEBMBBFAL;

	private List<uint> BNHKFJHDEPL = new List<uint>();

	private PCNPPKINBJC GINJOODGOBC;

	private int NBADJLKKHNO;

	private const uint FPDGHLPLBAG = 4u;

	private int GAPEOIAHLJF;

	private LEHLFIHMDPK KKMLBLMDDEK;

	private List<LEHLFIHMDPK> OHCMMDAJEEL = new List<LEHLFIHMDPK>();

	private LPELGLHDAAG KPOLOLBHBGI;

	private List<LPELGLHDAAG> FGMOLDOMLHI = new List<LPELGLHDAAG>();

	private List<HDBDOJNLIMC> OOOAKGGMEBN = new List<HDBDOJNLIMC>();

	private List<FHHBLLGNONB> EEOOHAGHGJN = new List<FHHBLLGNONB>();

	private int PDCGCIOKPLG;

	private float OHKJMEFJMOI = 0.4f;

	private AJKNCHEJGEA LHOHBODNCDL;

	private int CIJLHHNOLOJ;

	private uint HBBOHIPDBCE;

	private bool CNNFNHEDIBM;

	private HDCAPEDCBCO DOJEBIKILLM;

	private OrnamentBinding PDLNGOCJBMP;

	private bool LJCFPKFCIAC;

	private DFDNPMADLBC JLBBLLIBELB;

	private int[] HPHPFHILFFE = new int[3] { 810126, 810127, 810128 };

	private const uint FJGPIHHGKLA = 999u;

	private Dictionary<int, HDCAPEDCBCO> EJJDCMOEJKG = new Dictionary<int, HDCAPEDCBCO>();

	private List<EHHOIKPPCHM> PMDCAELMDIE = new List<EHHOIKPPCHM>();

	private ComScreenItemV2 NCPICIMFLIE;

	private JPHIEDAEGFF OOMFHHOPPEB;

	private BNAIHFKJIPK KMFACKFJPEF;

	private List<LJPHMKHDDBJ> GIGHLNKBDKJ = new List<LJPHMKHDDBJ>();

	private ComScreenItemV2 DLMBAHEONPA;

	private LEADEDPDEGB OIPGNKMBIIG;

	private FDDINJKFHHA IFPDICJGHCH;

	private float FLJAEMNBJOJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform KENOAKPIGME;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text HOCBFALEKIO;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private SuperGridScrollerController FHMKJFDLDBP;

	private RectTransform PNEMAAGGBOJ;

	private RectTransform FOMMMAPCENC;

	private SuperGridScrollerController PCNPLKIFIDE;

	private RectTransform MJHKNHAJFGI;

	private Button MKKLPBALIKN;

	private Button OGGINFIDPLA;

	private RectTransform EIPNIIOPMDA;

	private Button EFNGIBDCLCK;

	private Button LGABHCHHAKH;

	private RectTransform AJEAPNKJAAM;

	private RectTransform FCEJJLAMGAF;

	private RectTransform HIDJDJLEMPJ;

	private RectTransform GKAONMGKJKB;

	private SuperGridScrollerController OHLGHBMPEHA;

	private RectTransform GEBMJJGPHGK;

	private Button PIJANGMBPPK;

	private Button NDHLENDKJHD;

	private RectTransform OGMAMEIPADH;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild CEIPFGDAMAD;

	private Text IMKIHMAHPHJ;

	private RectTransform DDKJEHBNIIB;

	private IdToIndexMapper MKDGBIGOHFL;

	private IdToIndexMapper IJPCIJAKODG;

	private GFButton OMBLGEKENFA;

	private Text DBJLKFBMCCI;

	private RectTransform ADKCDEJCBNM;

	private SuperGridScrollerController CJLFLCEKHPO;

	private bool LAPGNPADBAH
	{
		get
		{
			if (JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA != 1)
			{
				return JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA == 2;
			}
			return true;
		}
	}

	private bool MELKELBPEEA => JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA == 3;

	[CompilerGenerated]
	private void DDMAOJMLPJG(GameObject PJIBLJBPEAO)
	{
		HFIOCGNBCAJ();
		BGLEBMBBFAL = OHAGNHFDOPF.Point;
		FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		EIPNIIOPMDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnShowTopAndLeftUI, null, null);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
	}

	public void EPFHLBNFOCL(LoopGridViewItem FJBGLHBOJJI)
	{
		LEADEDPDEGB iMBDBDFDNLH = new LEADEDPDEGB(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OKBDCBDGKPM(GameObject PJIBLJBPEAO)
	{
		Singleton<OILGONAIODM>.Instance.IFBKMKBPLLI();
	}

	public override void BNMIMODLHDJ()
	{
		BGLEBMBBFAL = OHAGNHFDOPF.Main;
		GAPEOIAHLJF = 0;
		PDCGCIOKPLG = 0;
		CIJLHHNOLOJ = 0;
		NBADJLKKHNO = 0;
		KKMLBLMDDEK = null;
		IIOABMACGMK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		OAEEMACHMPN();
		if (OHCMMDAJEEL != null)
		{
			foreach (LEHLFIHMDPK item in OHCMMDAJEEL)
			{
				if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item.HGDCIDANMCL))
				{
					Singleton<ELCLECKEIGP>.Instance.MIOMKGDAFMA(item.ONFNKGIOIAH);
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLockCameraStartMove, IGEDFGGMAEJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLockCameraEndMove, EMDNMOJBKCG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadClick, HAJOBMCMALM);
	}

	private bool HBCPEPKHPBD(RectTransform DKLAFDIEJHH, Camera NBKOHMKKJII)
	{
		Vector3[] array = new Vector3[4];
		DKLAFDIEJHH.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(NBKOHMKKJII, array[i]);
			if (!RectTransformUtility.RectangleContainsScreenPoint(DDKJEHBNIIB, screenPoint, NBKOHMKKJII))
			{
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private void MCKALBAGHIM(GameObject PJIBLJBPEAO)
	{
		MHLBNNHMPOG(-1);
	}

	private void KHBIMBMPNKA(uint IBABPPPKDJB)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(HHEPPGBKIHC);
		if (dataById == null || dataById.OFDHGCNOHGB != 1)
		{
			return;
		}
		OHCMMDAJEEL.Clear();
		foreach (uint item in LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.EIOGAFCGGAF).HGDCIDANMCL)
		{
			LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
			if (dataById2 == null || dataById2.MFFJBBCMHMP == 0)
			{
				continue;
			}
			ICINGNDDFEK dataById3 = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(dataById2.MFFJBBCMHMP);
			if (dataById3 == null)
			{
				continue;
			}
			foreach (uint item2 in dataById3.NDOJOCLFNJM)
			{
				HDBDOJNLIMC dataById4 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item2);
				if (IBABPPPKDJB == 999 || IBABPPPKDJB == dataById4.AFIBIPACKNA)
				{
					OHCMMDAJEEL.Add(dataById2);
					break;
				}
			}
		}
		OHCMMDAJEEL.Sort((LEHLFIHMDPK a, LEHLFIHMDPK b) =>
		{
			bool flag2 = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(a.ONFNKGIOIAH);
			bool flag3 = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(b.ONFNKGIOIAH);
			if (flag2 != flag3)
			{
				if (!flag2)
				{
					return 0;
				}
				return -1;
			}
			if (a.PHBHEOMDJAE != b.PHBHEOMDJAE)
			{
				if (a.PHBHEOMDJAE >= b.PHBHEOMDJAE)
				{
					return 0;
				}
				return -1;
			}
			return (a.ONFNKGIOIAH < b.ONFNKGIOIAH) ? (-1) : 0;
		});
		GAPEOIAHLJF = 0;
		if (CGHKNKKJHKK != null)
		{
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(CGHKNKKJHKK.HGDCIDANMCL, CGHKNKKJHKK.GMOJKPOMCNN))
			{
				return;
			}
			for (int num = 0; num < OHCMMDAJEEL.Count; num++)
			{
				if (OHCMMDAJEEL.get_Item(num).ONFNKGIOIAH == CGHKNKKJHKK.HGDCIDANMCL)
				{
					GAPEOIAHLJF = num;
					break;
				}
			}
		}
		else if (KKMLBLMDDEK != null)
		{
			for (int num2 = 0; num2 < OHCMMDAJEEL.Count; num2++)
			{
				if (OHCMMDAJEEL.get_Item(num2).ONFNKGIOIAH == KKMLBLMDDEK.HGDCIDANMCL)
				{
					GAPEOIAHLJF = num2;
					break;
				}
			}
		}
		bool flag = true;
		foreach (LEHLFIHMDPK item3 in OHCMMDAJEEL)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item3.HGDCIDANMCL))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			GAPEOIAHLJF = -1;
			OAEEMACHMPN();
			if (LJCFPKFCIAC)
			{
				MEILPKNECHC gCHJIGEGKLP = new MEILPKNECHC(new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]), new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]));
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP);
				LJCFPKFCIAC = false;
			}
		}
	}

	public void IJBNEMOOADI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HDCAPEDCBCO hDCAPEDCBCO = OIAPNLFMIFI.DMLAAAJAFLL as HDCAPEDCBCO;
		hDCAPEDCBCO.PKBKGFGNFBL(JFDBEBMJNEE, OOOAKGGMEBN.get_Item(JFDBEBMJNEE), CCPKECNLHJD);
		EJJDCMOEJKG.set_Item(JFDBEBMJNEE, hDCAPEDCBCO);
		if (PDCGCIOKPLG == JFDBEBMJNEE)
		{
			CCPKECNLHJD(hDCAPEDCBCO);
		}
	}

	private void MHLBNNHMPOG(int IMBDBDFDNLH)
	{
		uint num = (uint)(HBBOHIPDBCE + IMBDBDFDNLH);
		if (num < 1)
		{
			num = JLBBLLIBELB.JCGDMDKOILB;
		}
		if (num > JLBBLLIBELB.JCGDMDKOILB)
		{
			num = 1u;
		}
		PDCGCIOKPLG = 0;
		for (int i = 0; i < OOOAKGGMEBN.Count; i++)
		{
			if (OOOAKGGMEBN.get_Item(i).CJNEODFGAGP == num)
			{
				PDCGCIOKPLG = i;
				break;
			}
		}
		LoopGridViewItem loopGridViewItem = FHMKJFDLDBP.LKJODPPBHEN(PDCGCIOKPLG);
		HDCAPEDCBCO value;
		if (loopGridViewItem == null || !HBCPEPKHPBD(loopGridViewItem.HEBBAPGFALO, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA))
		{
			FHMKJFDLDBP.CHMBEHKCGJE(PDCGCIOKPLG, IBNEEGGFFAD: false, () =>
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
				{
					if (EJJDCMOEJKG.TryGetValue(PDCGCIOKPLG, out var value2))
					{
						CCPKECNLHJD(value2);
					}
				});
			});
		}
		else if (EJJDCMOEJKG.TryGetValue(PDCGCIOKPLG, out value))
		{
			CCPKECNLHJD(value);
		}
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		LPELGLHDAAG iMBDBDFDNLH = new LPELGLHDAAG(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void JKBMOPKLEIC()
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			if (EJJDCMOEJKG.TryGetValue(PDCGCIOKPLG, out var value))
			{
				CCPKECNLHJD(value);
			}
		});
	}

	private void BDKNOKGCHKB()
	{
		PKGODDACMFP(ECCBINKPIJM: false);
	}

	private void ACMHAIHLOAA(BNAIHFKJIPK OIAPNLFMIFI)
	{
		CCEPONNCEJO CS_0024_003C_003E8__locals47 = new CCEPONNCEJO();
		CS_0024_003C_003E8__locals47._003C_003E4__this = this;
		CS_0024_003C_003E8__locals47.item = OIAPNLFMIFI;
		Action<JKJKJPEBPNI> action = (JKJKJPEBPNI selectItem) =>
		{
			if (CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF != null)
			{
				if (CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF.COACHGFPJNP == CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ)
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF.NKKEJDKGIKJ(GFDABLKFBKG: false);
					CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF.DALBAEIBJGM(EMBMPACLNEE: false);
				}
				else if (CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ == -1 && CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB != null)
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.CBHNBBGNINH--;
					CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.BFLCCLKBBIK = false;
				}
				else
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.PMDCAELMDIE.get_Item(CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ).CBHNBBGNINH--;
					CS_0024_003C_003E8__locals47._003C_003E4__this.PMDCAELMDIE.get_Item(CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ).BFLCCLKBBIK = false;
				}
			}
			CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ = CS_0024_003C_003E8__locals47.item.COACHGFPJNP;
			CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF = CS_0024_003C_003E8__locals47.item;
			CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF.NKKEJDKGIKJ(GFDABLKFBKG: true);
			CS_0024_003C_003E8__locals47._003C_003E4__this.KMFACKFJPEF.DALBAEIBJGM(EMBMPACLNEE: true);
			if (CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG.EJPJFEAICKE)
			{
				if (CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.MOCBAFNAEGF(CS_0024_003C_003E8__locals47._003C_003E4__this.HHEPPGBKIHC, CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB);
					CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB = null;
				}
				CS_0024_003C_003E8__locals47._003C_003E4__this.MKKLPBALIKN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG.FBFCHIFCLBO();
				CS_0024_003C_003E8__locals47.item.EGCABCJFMEL();
				if (CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB != null)
				{
					if (CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.GCOIMLPPGIH != CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG.GCOIMLPPGIH || CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB.OJCCFPONFAC.OEEJMMKLOLE != CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG.OEEJMMKLOLE)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GCPEAJFMMLN(CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB, CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.CLALBDDEFAK);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.OOMFHHOPPEB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GHNNMNBIHLN(CS_0024_003C_003E8__locals47._003C_003E4__this.HHEPPGBKIHC, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.OPADFCOKLIM, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.CLALBDDEFAK);
				}
				CS_0024_003C_003E8__locals47._003C_003E4__this.MKKLPBALIKN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			CS_0024_003C_003E8__locals47._003C_003E4__this.ACFHPFKDOAP(selectItem);
		};
		EHHOIKPPCHM eHHOIKPPCHM = PMDCAELMDIE.get_Item(CS_0024_003C_003E8__locals47.item.COACHGFPJNP);
		if (eHHOIKPPCHM.MPHHMBBAMOB > 0 && eHHOIKPPCHM.CBHNBBGNINH == eHHOIKPPCHM.MPHHMBBAMOB && !CS_0024_003C_003E8__locals47.item.JPCDKDEOKMG.BFLCCLKBBIK)
		{
			KGHFDNJDFGA.NGNIEJMMAJH nGNIEJMMAJH = new KGHFDNJDFGA.NGNIEJMMAJH();
			nGNIEJMMAJH.HMMAMFGIOOA = eHHOIKPPCHM;
			nGNIEJMMAJH.EKNGGLBKLLF = action;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyOrnamentChangeDialog, nGNIEJMMAJH);
		}
		else
		{
			action(null);
		}
	}

	private void EMDNMOJBKCG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GAPEOIAHLJF != -1)
		{
			IGIADNIKEOO();
		}
	}

	public override void FIJNILJIAJB()
	{
		base.FIJNILJIAJB();
		if (BGLEBMBBFAL == OHAGNHFDOPF.Main)
		{
			OOMFHHOPPEB = null;
			IFPDICJGHCH = null;
			BLNADMDHGNK();
		}
		else if (BGLEBMBBFAL == OHAGNHFDOPF.Point)
		{
			PJPLIMHMDOI();
		}
	}

	private void NDJMFEGLIBB()
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(HHEPPGBKIHC);
		if (dataById == null || dataById.OFDHGCNOHGB != 1)
		{
			return;
		}
		AGAHMDALJKE dataById2 = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.EIOGAFCGGAF);
		if (dataById2 == null)
		{
			return;
		}
		BNHKFJHDEPL.Clear();
		foreach (uint item in dataById2.HGDCIDANMCL)
		{
			LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
			if (dataById3 == null || dataById3.MFFJBBCMHMP == 0)
			{
				continue;
			}
			ICINGNDDFEK dataById4 = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(dataById3.MFFJBBCMHMP);
			if (dataById4 == null)
			{
				continue;
			}
			foreach (uint item2 in dataById4.NDOJOCLFNJM)
			{
				HDBDOJNLIMC dataById5 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item2);
				if (!BNHKFJHDEPL.Contains(dataById5.AFIBIPACKNA))
				{
					BNHKFJHDEPL.Add(dataById5.AFIBIPACKNA);
				}
			}
		}
		BNHKFJHDEPL.Sort();
		BNHKFJHDEPL.Insert(0, 999u);
	}

	private void PKGODDACMFP(bool ECCBINKPIJM = true)
	{
		OAEEMACHMPN();
		KENOAKPIGME.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		HIDJDJLEMPJ.KJKHOEOBEPE(LAPGNPADBAH);
		AJEAPNKJAAM.KJKHOEOBEPE(MELKELBPEEA);
		MJHKNHAJFGI.KJKHOEOBEPE(LAPGNPADBAH);
		GEBMJJGPHGK.KJKHOEOBEPE(MELKELBPEEA);
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
		HOCBFALEKIO.KJKHOEOBEPE(LAPGNPADBAH);
		NDHJMEADGPD.KJKHOEOBEPE(JLBBLLIBELB.JCGDMDKOILB > 1);
		NMLPJKFKOEG.KJKHOEOBEPE(JLBBLLIBELB.JCGDMDKOILB > 1);
		if (LAPGNPADBAH)
		{
			string text = "";
			for (int i = 0; i < 3; i++)
			{
				if ((JLBBLLIBELB.MHNNHNFHLOM & (1 << i)) != 0L)
				{
					text = text + HOMJKCMHFCE.OEFJKLGKDEC(HPHPFHILFFE[i]) + "/";
				}
			}
			text = text.Remove(text.Length - 1, 1);
			string arg = ((JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA == 1) ? HOMJKCMHFCE.OEFJKLGKDEC(800229) : HOMJKCMHFCE.OEFJKLGKDEC(800230));
			string text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810125), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810062), JLBBLLIBELB.AHBANKAGNMO), text, arg);
			HOCBFALEKIO.text = text2;
		}
		DBJLKFBMCCI.text = JLBBLLIBELB.PGLMLJODELL.JOAPNCJEPOL.EFBNCCHMFCE;
		if (ECCBINKPIJM)
		{
			PDCGCIOKPLG = 0;
			for (int j = 0; j < OOOAKGGMEBN.Count; j++)
			{
				if (OOOAKGGMEBN.get_Item(j).CJNEODFGAGP == HBBOHIPDBCE)
				{
					PDCGCIOKPLG = j;
					break;
				}
			}
			FHMKJFDLDBP.NDHGHLJMJKB = OOOAKGGMEBN.Count;
			FHMKJFDLDBP.OOBMAFNFHCM();
			FHMKJFDLDBP.PMJBFFBCHJI = (float)PDCGCIOKPLG / (float)OOOAKGGMEBN.Count;
		}
		if (LAPGNPADBAH)
		{
			PMDCAELMDIE.Clear();
			if (NCPICIMFLIE.FNOOFEDENDP() is List<EHHOIKPPCHM> collection)
			{
				PMDCAELMDIE.AddRange(collection);
			}
			PMDCAELMDIE.Insert(0, new EHHOIKPPCHM());
			uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IDPKIGAPKGD(JLBBLLIBELB.FPOFINPHCPF.NDOJOCLFNJM);
			PMDCAELMDIE.get_Item(0).BFLCCLKBBIK = num == 0;
			MKKLPBALIKN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			FOMMMAPCENC.KJKHOEOBEPE(PMDCAELMDIE.Count > 1);
			PNEMAAGGBOJ.KJKHOEOBEPE(PMDCAELMDIE.Count == 1);
			OGGINFIDPLA.transform.parent.KJKHOEOBEPE(PMDCAELMDIE.Count == 1 && JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA == 2);
			IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC((JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA == 1) ? 810099 : 810100);
			CIJLHHNOLOJ = 0;
			OOMFHHOPPEB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JLBBLLIBELB.FPOFINPHCPF.NDOJOCLFNJM);
			if (OOMFHHOPPEB != null)
			{
				CIJLHHNOLOJ = -1;
				for (int k = 0; k < PMDCAELMDIE.Count; k++)
				{
					if (!PMDCAELMDIE.get_Item(k).EJPJFEAICKE && PMDCAELMDIE.get_Item(k).GCOIMLPPGIH == OOMFHHOPPEB.OJCCFPONFAC.GCOIMLPPGIH)
					{
						CIJLHHNOLOJ = k;
						break;
					}
				}
			}
			PCNPLKIFIDE.NDHGHLJMJKB = PMDCAELMDIE.Count;
			PCNPLKIFIDE.PMJBFFBCHJI = 0f;
			PCNPLKIFIDE.OOBMAFNFHCM();
		}
		else
		{
			if (!MELKELBPEEA)
			{
				return;
			}
			GIGHLNKBDKJ.Clear();
			if (DLMBAHEONPA.FNOOFEDENDP() is List<LJPHMKHDDBJ> collection2)
			{
				GIGHLNKBDKJ.AddRange(collection2);
			}
			GIGHLNKBDKJ.Insert(0, new LJPHMKHDDBJ());
			ulong num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.EPNIPEANFIM(JLBBLLIBELB.FPOFINPHCPF.NDOJOCLFNJM);
			GIGHLNKBDKJ.get_Item(0).BFLCCLKBBIK = num2 == 0;
			NDHLENDKJHD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			CIJLHHNOLOJ = 0;
			IFPDICJGHCH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FGEMCFANFAG(JLBBLLIBELB.FPOFINPHCPF.NDOJOCLFNJM);
			if (IFPDICJGHCH != null)
			{
				CIJLHHNOLOJ = -1;
				for (int l = 0; l < GIGHLNKBDKJ.Count; l++)
				{
					if (!GIGHLNKBDKJ.get_Item(l).EJPJFEAICKE && GIGHLNKBDKJ.get_Item(l).HOHEFNPLCLH == IFPDICJGHCH.MEOHIBDHJDK.HOHEFNPLCLH)
					{
						CIJLHHNOLOJ = l;
						break;
					}
				}
			}
			OHLGHBMPEHA.NDHGHLJMJKB = GIGHLNKBDKJ.Count;
			OHLGHBMPEHA.PMJBFFBCHJI = 0f;
			OHLGHBMPEHA.OOBMAFNFHCM();
		}
	}

	public EDICICPIMKF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void FJCKNDEFDKB()
	{
		BGLEBMBBFAL = OHAGNHFDOPF.Main;
		IIOABMACGMK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CCPKECNLHJD(HDCAPEDCBCO OIAPNLFMIFI)
	{
		if (DOJEBIKILLM != null)
		{
			DOJEBIKILLM.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		}
		DOJEBIKILLM = OIAPNLFMIFI;
		DOJEBIKILLM.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		PDCGCIOKPLG = OIAPNLFMIFI.COACHGFPJNP;
		if (HBBOHIPDBCE != OIAPNLFMIFI.BNNMMNGIJHF.CJNEODFGAGP)
		{
			HBBOHIPDBCE = OIAPNLFMIFI.BNNMMNGIJHF.CJNEODFGAGP;
			HDBDOJNLIMC hDBDOJNLIMC = OOOAKGGMEBN.get_Item(PDCGCIOKPLG);
			JLBBLLIBELB.FPOFINPHCPF = hDBDOJNLIMC;
			JLBBLLIBELB.AHBANKAGNMO = HBBOHIPDBCE;
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(JLBBLLIBELB.PGLMLJODELL.ONFNKGIOIAH);
			Transform transform = kOALNCOOKKG.CBAOPPPPHLO(hDBDOJNLIMC.CJNEODFGAGP);
			JLBBLLIBELB.OPADFCOKLIM = transform.position;
			JLBBLLIBELB.AIMCDNPIIOC = kOALNCOOKKG.CBAOPPPPHLO(JLBBLLIBELB.AHBANKAGNMO);
			JLBBLLIBELB.MHNNHNFHLOM = kOALNCOOKKG.AIKMAGMNIGP(hDBDOJNLIMC.CJNEODFGAGP, out var IEELGIJIDAL);
			JLBBLLIBELB.FNKJOCINKBI = JLBBLLIBELB.AIMCDNPIIOC.localEulerAngles == Vector3.zero;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(IEELGIJIDAL);
			JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
			if (jPHIEDAEGFF != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.DJDALMEOJHN(jPHIEDAEGFF.LLJMDMEOLKJ);
			}
			if (LAPGNPADBAH)
			{
				CBJFHHKBFEI();
			}
			else if (MELKELBPEEA)
			{
				EGBJFJGCLAB();
			}
			PKGODDACMFP(ECCBINKPIJM: false);
		}
	}

	private void NEANMDHEJLO(LJPHMKHDDBJ MEOHIBDHJDK)
	{
		if (MEOHIBDHJDK != null)
		{
			KGKELGJCHDC kGKELGJCHDC = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DHPBOGOMHLD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
			if (kGKELGJCHDC != null)
			{
				Singleton<JAFOLEPKFME>.Instance.PAAKBPOICIM(MEOHIBDHJDK.HOHEFNPLCLH, kGKELGJCHDC.EJNJEKKMDMC);
			}
			else
			{
				Singleton<JAFOLEPKFME>.Instance.EFJJKNONALL(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
			}
			return;
		}
		KGKELGJCHDC kGKELGJCHDC2 = Singleton<ELCLECKEIGP>.Instance.OIOKMBJKLKD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
		KGKELGJCHDC kGKELGJCHDC3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DHPBOGOMHLD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
		if (kGKELGJCHDC2 != null && kGKELGJCHDC3 != null)
		{
			Singleton<JAFOLEPKFME>.Instance.PAAKBPOICIM(kGKELGJCHDC2.HOHEFNPLCLH, kGKELGJCHDC3.EJNJEKKMDMC);
		}
	}

	[CompilerGenerated]
	private void HABDCHKGLNC(GameObject PJIBLJBPEAO)
	{
		MHLBNNHMPOG(1);
	}

	private void CBJFHHKBFEI()
	{
		PMDCAELMDIE.Clear();
		foreach (EHHOIKPPCHM item in Singleton<OCOKBDONLOK>.Instance.PHGIHMLDDHF)
		{
			int num = (int)(item.JDCOBDCNKLP.MICLJJNHJEA - 1);
			if ((JLBBLLIBELB.MHNNHNFHLOM & (1 << num)) != 0L && item.JDCOBDCNKLP.PAPJDGEPNMB == JLBBLLIBELB.FPOFINPHCPF.AFIBIPACKNA)
			{
				PMDCAELMDIE.Add(item);
			}
		}
		uint num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IDPKIGAPKGD(JLBBLLIBELB.FPOFINPHCPF.NDOJOCLFNJM);
		foreach (EHHOIKPPCHM item2 in PMDCAELMDIE)
		{
			item2.BFLCCLKBBIK = (item2.EJPJFEAICKE && num2 == 0) || (!item2.EJPJFEAICKE && ((item2.OEEJMMKLOLE == 0 && item2.GCOIMLPPGIH == num2) || (item2.OEEJMMKLOLE != 0 && item2.OEEJMMKLOLE == num2)));
		}
		PCNPLKIFIDE.FNDPOPNPFMI = KOCONEGGKIJ;
		PCNPLKIFIDE.PLPAJEHLGFB = PMBCDGEKLHF;
		if (NCPICIMFLIE != null)
		{
			NCPICIMFLIE.MHEEICBDOEE();
		}
		NCPICIMFLIE = Singleton<NNHAJKKJGGJ>.Instance.MAAMHOHHNJH(MJHKNHAJFGI.gameObject, PMDCAELMDIE, BDKNOKGCHKB, null, MJFOEKIIKNI: true, JLBBLLIBELB.MHNNHNFHLOM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KENOAKPIGME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelect");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		FHMKJFDLDBP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTapList");
		PNEMAAGGBOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyOrnament");
		FOMMMAPCENC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpListOrnament");
		PCNPLKIFIDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpHandmadeList");
		MJHKNHAJFGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreenHandmade");
		MKKLPBALIKN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRotationOrnament");
		OGGINFIDPLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGotoOrnament");
		EIPNIIOPMDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Slider");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		LGABHCHHAKH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSave");
		AJEAPNKJAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEditWeapon");
		FCEJJLAMGAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEdit");
		HIDJDJLEMPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEditOrnament");
		GKAONMGKJKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyWeapon");
		OHLGHBMPEHA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpWeaponList");
		GEBMJJGPHGK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreenWeapon");
		PIJANGMBPPK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRotationWeapon");
		NDHLENDKJHD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGotoWeapon");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CEIPFGDAMAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDot");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		MKDGBIGOHFL = EBPOFLJGDIC.GMBACJEEACH<IdToIndexMapper>("mIdToIndexMapper_FurnitureList");
		IJPCIJAKODG = EBPOFLJGDIC.GMBACJEEACH<IdToIndexMapper>("mIdToIndexMapper_OrnamentList");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		DBJLKFBMCCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnBackName");
		ADKCDEJCBNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTap");
		CJLFLCEKHPO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTypeTapList");
	}

	public override void DCBHBOOGEOM()
	{
		if (BGLEBMBBFAL == OHAGNHFDOPF.Main)
		{
			OOMFHHOPPEB = null;
			IFPDICJGHCH = null;
			BLNADMDHGNK();
		}
		else if (BGLEBMBBFAL == OHAGNHFDOPF.Point)
		{
			PJPLIMHMDOI();
		}
		else
		{
			IGIADNIKEOO();
		}
	}

	private void FFDIMDPJCBC(GameObject PJIBLJBPEAO)
	{
		BGLEBMBBFAL = OHAGNHFDOPF.Rotate;
		BLNADMDHGNK();
	}

	private void HFIOCGNBCAJ()
	{
		if (OOMFHHOPPEB != null)
		{
			OOMFHHOPPEB.LLJMDMEOLKJ.transform.localEulerAngles = new Vector3(0f, FLJAEMNBJOJ, 0f);
		}
		else if (IFPDICJGHCH != null && JLBBLLIBELB.FNKJOCINKBI)
		{
			IFPDICJGHCH.LLJMDMEOLKJ.transform.localEulerAngles = new Vector3(0f, FLJAEMNBJOJ, 0f);
		}
	}

	public void LMPEFFGLBBG(LoopGridViewItem FJBGLHBOJJI)
	{
		HDCAPEDCBCO iMBDBDFDNLH = new HDCAPEDCBCO(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void HAJOBMCMALM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Vector2 vector = (Vector2)DKMPBDOFJNA.PGLIFEADPLM;
		if (BGLEBMBBFAL == OHAGNHFDOPF.Main && Physics.Raycast(Camera.main.ScreenPointToRay(vector), out var hitInfo, 100f, 8192))
		{
			OrnamentBinding component = hitInfo.collider.gameObject.GetComponent<OrnamentBinding>();
			if (component != null && ALGFFIOLNNN(component.PointId))
			{
				HBBOHIPDBCE = component.Order;
				PPPOBMAFCAD(EEOOHAGHGJN.get_Item((int)(HBBOHIPDBCE - 1)));
			}
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PMBCDGEKLHF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BNAIHFKJIPK bNAIHFKJIPK = OIAPNLFMIFI.DMLAAAJAFLL as BNAIHFKJIPK;
		EHHOIKPPCHM eHHOIKPPCHM = PMDCAELMDIE.get_Item(JFDBEBMJNEE);
		bNAIHFKJIPK.PKBKGFGNFBL(eHHOIKPPCHM, JFDBEBMJNEE, ACMHAIHLOAA);
		bNAIHFKJIPK.NKKEJDKGIKJ(GFDABLKFBKG: false);
		if (!eHHOIKPPCHM.EJPJFEAICKE)
		{
			IJPCIJAKODG.FKFAJOLPNKL(eHHOIKPPCHM.GCOIMLPPGIH, JFDBEBMJNEE, bNAIHFKJIPK.IIOABMACGMK.gameObject);
		}
		if (CIJLHHNOLOJ == JFDBEBMJNEE)
		{
			ACMHAIHLOAA(bNAIHFKJIPK);
		}
	}

	private void IGEDFGGMAEJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OAEEMACHMPN();
	}

	private void OCBLKEPOPIG(GameObject PJIBLJBPEAO)
	{
		BGLEBMBBFAL = OHAGNHFDOPF.Main;
		OOMFHHOPPEB = null;
		IFPDICJGHCH = null;
		BLNADMDHGNK();
	}

	private void OLCIGPNIAJM()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
		FLJAEMNBJOJ = ((JLBBLLIBELB != null) ? JLBBLLIBELB.CLALBDDEFAK : 0f);
		if (OOMFHHOPPEB != null)
		{
			JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(OOMFHHOPPEB.MAPBNAFHLBB);
			if (jNJGMKLLICE != null && jNJGMKLLICE.HFECNFHCGGM == OOMFHHOPPEB.OJCCFPONFAC.GCOIMLPPGIH)
			{
				FLJAEMNBJOJ = (float)jNJGMKLLICE.DCLAJKEOCMC * 3f - 180f;
			}
		}
		else if (IFPDICJGHCH != null && JLBBLLIBELB.FNKJOCINKBI)
		{
			KGKELGJCHDC kGKELGJCHDC = Singleton<ELCLECKEIGP>.Instance.OIOKMBJKLKD(IFPDICJGHCH.MAPBNAFHLBB);
			if (kGKELGJCHDC != null && kGKELGJCHDC.HOHEFNPLCLH == IFPDICJGHCH.MEOHIBDHJDK.HOHEFNPLCLH)
			{
				FLJAEMNBJOJ = (float)kGKELGJCHDC.DCLAJKEOCMC * 3f - 180f;
			}
		}
		FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		EIPNIIOPMDA.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnHideTopAndLeftUI, null, null);
		EFNGIBDCLCK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			HFIOCGNBCAJ();
			BGLEBMBBFAL = OHAGNHFDOPF.Point;
			FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: true);
			EIPNIIOPMDA.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnShowTopAndLeftUI, null, null);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
		});
		LGABHCHHAKH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (LAPGNPADBAH)
			{
				ACFHPFKDOAP(null);
			}
			else if (MELKELBPEEA)
			{
				NEANMDHEJLO(null);
			}
			BGLEBMBBFAL = OHAGNHFDOPF.Point;
			FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: true);
			EIPNIIOPMDA.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnShowTopAndLeftUI, null, null);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
		});
	}

	private void ACFHPFKDOAP(JKJKJPEBPNI OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			if (OIAPNLFMIFI.GOGLPAPGJHL != null)
			{
				JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(OIAPNLFMIFI.GOGLPAPGJHL.NDOJOCLFNJM);
				if (jNJGMKLLICE != null)
				{
					if (jNJGMKLLICE.IDCDOBMGOKG == HHEPPGBKIHC)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OADCPPEGPMP(jNJGMKLLICE.IDCDOBMGOKG, OIAPNLFMIFI.GOGLPAPGJHL.NDOJOCLFNJM);
					}
					JNJGMKLLICE jNJGMKLLICE2 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
					if (jNJGMKLLICE2 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE2);
					}
					FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
					if (fFOKLPLMDBJ != null)
					{
						Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ);
					}
					JNJGMKLLICE jNJGMKLLICE3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.ICJDNNAOHBD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
					if (jNJGMKLLICE3 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(jNJGMKLLICE3, jNJGMKLLICE.EJNJEKKMDMC);
					}
				}
			}
			else if (OIAPNLFMIFI.GFPGKNCAMCO != null)
			{
				FFOKLPLMDBJ fFOKLPLMDBJ2 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(OIAPNLFMIFI.GFPGKNCAMCO.NDOJOCLFNJM);
				if (fFOKLPLMDBJ2 != null)
				{
					if (fFOKLPLMDBJ2.IDCDOBMGOKG == HHEPPGBKIHC)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OADCPPEGPMP(fFOKLPLMDBJ2.IDCDOBMGOKG, OIAPNLFMIFI.GFPGKNCAMCO.NDOJOCLFNJM);
					}
					Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ2);
					JNJGMKLLICE jNJGMKLLICE4 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
					if (jNJGMKLLICE4 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE4);
					}
					FFOKLPLMDBJ fFOKLPLMDBJ3 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
					if (fFOKLPLMDBJ3 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ3);
					}
					FFOKLPLMDBJ fFOKLPLMDBJ4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IPBDOAJPGCC(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, OIAPNLFMIFI.GFPGKNCAMCO.OEEJMMKLOLE);
					if (fFOKLPLMDBJ4 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.GDFBNAMINCO(fFOKLPLMDBJ4);
					}
				}
			}
			else if (OIAPNLFMIFI.EINHBLHMABM != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ADJEOKOGJNC();
				JNJGMKLLICE jNJGMKLLICE5 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.ICJDNNAOHBD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
				if (jNJGMKLLICE5 != null)
				{
					Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(jNJGMKLLICE5, 0u, OIAPNLFMIFI.EINHBLHMABM.KGKGMBEKGAO);
				}
			}
			else
			{
				if (OIAPNLFMIFI.OONGCLNHDEF == null)
				{
					return;
				}
				ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH dENNMIOOFHH = new ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH();
				dENNMIOOFHH.IDCDOBMGOKG = OIAPNLFMIFI.OONGCLNHDEF.FGGOFDJBDKM;
				dENNMIOOFHH.EEKPIJAHOFK = OIAPNLFMIFI.OONGCLNHDEF.FGCKOBMEKBH;
				Singleton<JAFOLEPKFME>.Instance.BIBJADDAENJ(dENNMIOOFHH);
				JNJGMKLLICE jNJGMKLLICE6 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
				if (jNJGMKLLICE6 != null)
				{
					Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE6);
				}
				FFOKLPLMDBJ fFOKLPLMDBJ5 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
				if (fFOKLPLMDBJ5 != null)
				{
					Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ5);
				}
				JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
				if (jPHIEDAEGFF != null)
				{
					if (jPHIEDAEGFF.OJCCFPONFAC.OEEJMMKLOLE != 0)
					{
						FFOKLPLMDBJ oIAPNLFMIFI = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IPBDOAJPGCC(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, jPHIEDAEGFF.OJCCFPONFAC.OEEJMMKLOLE);
						Singleton<JAFOLEPKFME>.Instance.GDFBNAMINCO(oIAPNLFMIFI);
					}
					else
					{
						JNJGMKLLICE oIAPNLFMIFI2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.ICJDNNAOHBD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
						Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(oIAPNLFMIFI2);
					}
				}
			}
			return;
		}
		JNJGMKLLICE jNJGMKLLICE7 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
		if (jNJGMKLLICE7 != null)
		{
			Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE7);
		}
		FFOKLPLMDBJ fFOKLPLMDBJ6 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
		if (fFOKLPLMDBJ6 != null)
		{
			Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ6);
		}
		JPHIEDAEGFF jPHIEDAEGFF2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
		if (jPHIEDAEGFF2 != null)
		{
			if (jPHIEDAEGFF2.OJCCFPONFAC.OEEJMMKLOLE != 0)
			{
				FFOKLPLMDBJ oIAPNLFMIFI3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IPBDOAJPGCC(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, jPHIEDAEGFF2.OJCCFPONFAC.OEEJMMKLOLE);
				Singleton<JAFOLEPKFME>.Instance.GDFBNAMINCO(oIAPNLFMIFI3);
			}
			else
			{
				JNJGMKLLICE oIAPNLFMIFI4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.ICJDNNAOHBD(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
				Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(oIAPNLFMIFI4);
			}
		}
	}

	private void HJOMJBKODMC()
	{
		OMBLGEKENFA.HNHNMLLJGOI(OCBLKEPOPIG);
		OGGINFIDPLA.HNHNMLLJGOI(OKBDCBDGKPM);
		NDHJMEADGPD.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MHLBNNHMPOG(-1);
		});
		NMLPJKFKOEG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MHLBNNHMPOG(1);
		});
		MKKLPBALIKN.HNHNMLLJGOI(FFDIMDPJCBC);
		PIJANGMBPPK.HNHNMLLJGOI(FFDIMDPJCBC);
		CJLFLCEKHPO.FNDPOPNPFMI = IKHNNFMNDGA;
		CJLFLCEKHPO.PLPAJEHLGFB = JLOGMJMIDPL;
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		FHMKJFDLDBP.FNDPOPNPFMI = LMPEFFGLBBG;
		FHMKJFDLDBP.PLPAJEHLGFB = IJBNEMOOADI;
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLockCameraStartMove, IGEDFGGMAEJ);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLockCameraEndMove, EMDNMOJBKCG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadClick, HAJOBMCMALM);
	}

	[CompilerGenerated]
	private void FFNBFBEAGII(GameObject PJIBLJBPEAO)
	{
		if (LAPGNPADBAH)
		{
			ACFHPFKDOAP(null);
		}
		else if (MELKELBPEEA)
		{
			NEANMDHEJLO(null);
		}
		BGLEBMBBFAL = OHAGNHFDOPF.Point;
		FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		EIPNIIOPMDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnShowTopAndLeftUI, null, null);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
	}

	public override void IOAHPGBIFOF(uint FGGOFDJBDKM, KLPCHEMNJHA EMFLAKIJLKP = null, bool FGMHKHLKFEA = false)
	{
		base.IOAHPGBIFOF(FGGOFDJBDKM, EMFLAKIJLKP, FGMHKHLKFEA);
		LJCFPKFCIAC = true;
		HJOMJBKODMC();
		NDJMFEGLIBB();
		BLNADMDHGNK();
	}

	public void MBIGBHMMKGH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		LEADEDPDEGB lEADEDPDEGB = OIAPNLFMIFI.DMLAAAJAFLL as LEADEDPDEGB;
		LJPHMKHDDBJ jPEAMCBKFNF = GIGHLNKBDKJ.get_Item(JFDBEBMJNEE);
		lEADEDPDEGB.FCBJKFNLFFN(JFDBEBMJNEE, JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, jPEAMCBKFNF, GIHMMLNNCLB);
		if (CIJLHHNOLOJ == JFDBEBMJNEE)
		{
			GIHMMLNNCLB(lEADEDPDEGB);
		}
	}

	public void KOCONEGGKIJ(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ <= 842677817)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Not a type handle*/;
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		LPELGLHDAAG lPELGLHDAAG = OIAPNLFMIFI.DMLAAAJAFLL as LPELGLHDAAG;
		LEHLFIHMDPK lEHLFIHMDPK = OHCMMDAJEEL.get_Item(JFDBEBMJNEE);
		lPELGLHDAAG.PKBKGFGNFBL(lEHLFIHMDPK, JFDBEBMJNEE, ACMHAIHLOAA);
		FGMOLDOMLHI.Add(lPELGLHDAAG);
		MKDGBIGOHFL.FKFAJOLPNKL(lEHLFIHMDPK.ONFNKGIOIAH, JFDBEBMJNEE, lPELGLHDAAG.IIOABMACGMK.gameObject);
		if (GAPEOIAHLJF == JFDBEBMJNEE)
		{
			ACMHAIHLOAA(lPELGLHDAAG, PKMOINEKCNC: true);
		}
	}

	public void IKHNNFMNDGA(LoopGridViewItem FJBGLHBOJJI)
	{
		PCNPPKINBJC iMBDBDFDNLH = new PCNPPKINBJC(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OEAIAGAIPJI(PCNPPKINBJC OIAPNLFMIFI)
	{
		if (GINJOODGOBC != null)
		{
			GINJOODGOBC.GHFBIPNAGJM(LIGNLLAANKI: true);
			GINJOODGOBC.NNLFAGJOFEH(HHEPPGBKIHC);
		}
		GINJOODGOBC = OIAPNLFMIFI;
		GINJOODGOBC.GHFBIPNAGJM(LIGNLLAANKI: false);
		NBADJLKKHNO = OIAPNLFMIFI.COACHGFPJNP;
		KHBIMBMPNKA(OIAPNLFMIFI.HAMFILMCLHD);
		CMKMNMPAKDE.NDHGHLJMJKB = OHCMMDAJEEL.Count;
		CMKMNMPAKDE.PMJBFFBCHJI = (float)GAPEOIAHLJF / (float)OHCMMDAJEEL.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		LJCFPKFCIAC = false;
	}

	[CompilerGenerated]
	private void ADOGDABMFMJ(object BPHHALPPCME)
	{
		if (EJJDCMOEJKG.TryGetValue(PDCGCIOKPLG, out var value))
		{
			CCPKECNLHJD(value);
		}
	}

	private void GIHMMLNNCLB(LEADEDPDEGB OIAPNLFMIFI)
	{
		BJEDEFLIBEP CS_0024_003C_003E8__locals47 = new BJEDEFLIBEP();
		CS_0024_003C_003E8__locals47.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals47._003C_003E4__this = this;
		Action action = () =>
		{
			bool bFLCCLKBBIK = CS_0024_003C_003E8__locals47.item.JPAHKPKANOG.BFLCCLKBBIK;
			if (CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG != null)
			{
				if (CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG.COACHGFPJNP == CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ)
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG.NKKEJDKGIKJ(GFDABLKFBKG: false);
					CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG.DALBAEIBJGM(EMBMPACLNEE: false);
				}
				else if (CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ == -1 && CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH != null)
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH.MEOHIBDHJDK.BFLCCLKBBIK = false;
					CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH.MEOHIBDHJDK.IHAEACFHEEJ = false;
				}
				else
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.GIGHLNKBDKJ.get_Item(CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ).BFLCCLKBBIK = false;
					CS_0024_003C_003E8__locals47._003C_003E4__this.GIGHLNKBDKJ.get_Item(CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ).IHAEACFHEEJ = false;
				}
			}
			CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG = CS_0024_003C_003E8__locals47.item;
			CS_0024_003C_003E8__locals47._003C_003E4__this.CIJLHHNOLOJ = CS_0024_003C_003E8__locals47.item.COACHGFPJNP;
			CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG.NKKEJDKGIKJ(GFDABLKFBKG: true);
			CS_0024_003C_003E8__locals47._003C_003E4__this.OIPGNKMBIIG.DALBAEIBJGM(EMBMPACLNEE: true);
			if (CS_0024_003C_003E8__locals47.item.JPAHKPKANOG.EJPJFEAICKE)
			{
				if (CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LDKOOJIPNPH(CS_0024_003C_003E8__locals47._003C_003E4__this.HHEPPGBKIHC, CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH);
					CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH = null;
				}
				CS_0024_003C_003E8__locals47._003C_003E4__this.PIJANGMBPPK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				if (CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.KJEJBOBMFCC(CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH, CS_0024_003C_003E8__locals47.item.JPAHKPKANOG);
				}
				else
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.IFPDICJGHCH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LNCNHLGJKMC(CS_0024_003C_003E8__locals47._003C_003E4__this.HHEPPGBKIHC, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO, CS_0024_003C_003E8__locals47.item.JPAHKPKANOG, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.AIMCDNPIIOC, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.OPADFCOKLIM, CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.FNKJOCINKBI);
				}
				KGKELGJCHDC kGKELGJCHDC = Singleton<ELCLECKEIGP>.Instance.IDGBHMMFBCO(CS_0024_003C_003E8__locals47.item.JPAHKPKANOG.HOHEFNPLCLH);
				if (kGKELGJCHDC != null && kGKELGJCHDC.NDOJOCLFNJM != CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO && kGKELGJCHDC.IDCDOBMGOKG == CS_0024_003C_003E8__locals47._003C_003E4__this.HHEPPGBKIHC)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JHOIPFDPFKF(kGKELGJCHDC.IDCDOBMGOKG, kGKELGJCHDC.NDOJOCLFNJM);
				}
				CS_0024_003C_003E8__locals47._003C_003E4__this.PIJANGMBPPK.transform.parent.KJKHOEOBEPE(CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.FNKJOCINKBI && !CS_0024_003C_003E8__locals47._003C_003E4__this.JLBBLLIBELB.CHAOKAMHDMG);
			}
			if (!bFLCCLKBBIK)
			{
				CS_0024_003C_003E8__locals47._003C_003E4__this.NEANMDHEJLO(CS_0024_003C_003E8__locals47.item.JPAHKPKANOG);
			}
		};
		LJPHMKHDDBJ lJPHMKHDDBJ = GIGHLNKBDKJ.get_Item(CS_0024_003C_003E8__locals47.item.COACHGFPJNP);
		if (lJPHMKHDDBJ.IHAEACFHEEJ && !lJPHMKHDDBJ.BFLCCLKBBIK)
		{
			LobbyHelper.PEPIOKPKPDH(lJPHMKHDDBJ.HOHEFNPLCLH, action);
		}
		else
		{
			action();
		}
	}

	private bool ALGFFIOLNNN(uint MAPBNAFHLBB)
	{
		if (OOOAKGGMEBN == null || OOOAKGGMEBN.Count <= 0)
		{
			return false;
		}
		foreach (HDBDOJNLIMC item in OOOAKGGMEBN)
		{
			if (item.ALHBKKJKIEO == MAPBNAFHLBB)
			{
				return true;
			}
		}
		return false;
	}

	private void IGIADNIKEOO()
	{
		OAEEMACHMPN();
		float pBJNMIALFIJ = (MGFDFNKJKLH ? 0f : OHKJMEFJMOI);
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
		{
			ICINGNDDFEK dataById = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(KKMLBLMDDEK.MFFJBBCMHMP);
			if (dataById != null)
			{
				OOOAKGGMEBN.Clear();
				foreach (uint item in dataById.NDOJOCLFNJM)
				{
					HDBDOJNLIMC dataById2 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item);
					OOOAKGGMEBN.Add(dataById2);
				}
				for (int i = 0; i < OOOAKGGMEBN.Count; i++)
				{
					FHHBLLGNONB fHHBLLGNONB;
					if (i >= EEOOHAGHGJN.Count)
					{
						fHHBLLGNONB = new FHHBLLGNONB(CEIPFGDAMAD.GHHMGPGKEBD());
						EEOOHAGHGJN.Add(fHHBLLGNONB);
					}
					else
					{
						fHHBLLGNONB = EEOOHAGHGJN.get_Item(i);
					}
					KOALNCOOKKG eLMFNGIGAFA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(KKMLBLMDDEK.ONFNKGIOIAH);
					fHHBLLGNONB.OOBMAFNFHCM(OOOAKGGMEBN.get_Item(i), eLMFNGIGAFA, CEIPFGDAMAD.AJCPPGBMDJO(), PPPOBMAFCAD);
					fHHBLLGNONB.AGHHMENBCAK(IDJOLHPECMD: true);
				}
				if (MGFDFNKJKLH)
				{
					HBBOHIPDBCE = 1u;
					PPPOBMAFCAD(EEOOHAGHGJN.get_Item((int)(HBBOHIPDBCE - 1)));
					MGFDFNKJKLH = false;
				}
			}
		});
	}

	public void JLOGMJMIDPL(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		PCNPPKINBJC pCNPPKINBJC = OIAPNLFMIFI.DMLAAAJAFLL as PCNPPKINBJC;
		pCNPPKINBJC.BBMMADBLKDF(BNHKFJHDEPL.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, OEAIAGAIPJI);
		if (NBADJLKKHNO == JFDBEBMJNEE)
		{
			OEAIAGAIPJI(pCNPPKINBJC);
		}
	}

	private void ACMHAIHLOAA(LPELGLHDAAG OIAPNLFMIFI, bool PKMOINEKCNC)
	{
		if (!OIAPNLFMIFI.JBJEMMJENDC)
		{
			CEEHLFGIPHO.NLFDFAKEJGJ nLFDFAKEJGJ = new CEEHLFGIPHO.NLFDFAKEJGJ();
			nLFDFAKEJGJ.NMMILDIJDLE = HFGHFMJGDEH;
			nLFDFAKEJGJ.IEELGIJIDAL = OIAPNLFMIFI.IIOABMACGMK.AJCPPGBMDJO();
			nLFDFAKEJGJ.EMFLAKIJLKP = OIAPNLFMIFI.JPCDKDEOKMG;
			nLFDFAKEJGJ.MKEMAJFGGCH = 140f;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OpenLockHint, nLFDFAKEJGJ, null);
			return;
		}
		if (KPOLOLBHBGI != null)
		{
			KPOLOLBHBGI.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		KPOLOLBHBGI = OIAPNLFMIFI;
		KPOLOLBHBGI.NKKEJDKGIKJ(GFDABLKFBKG: true);
		KKMLBLMDDEK = KPOLOLBHBGI.JPCDKDEOKMG;
		GAPEOIAHLJF = (int)KPOLOLBHBGI.COACHGFPJNP;
		Singleton<ELCLECKEIGP>.Instance.MIOMKGDAFMA(KKMLBLMDDEK.ONFNKGIOIAH);
		KPOLOLBHBGI.HHDMAGFKILB();
		Transform gCHJIGEGKLP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(KKMLBLMDDEK.ONFNKGIOIAH)?.HPNNKKAJCHP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP, null, 45f, NLHFONJEAHK: true);
		IGIADNIKEOO();
	}

	private void EFBCGPIGKAB()
	{
		KENOAKPIGME.KJKHOEOBEPE(JLDANEKNAAH: true);
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCEJJLAMGAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		FHMKJFDLDBP.NDHGHLJMJKB = 0;
		PCNPLKIFIDE.NDHGHLJMJKB = 0;
		CJLFLCEKHPO.NDHGHLJMJKB = 0;
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
		FGMOLDOMLHI.Clear();
		CJLFLCEKHPO.NDHGHLJMJKB = BNHKFJHDEPL.Count;
		CJLFLCEKHPO.OOBMAFNFHCM();
		CanvasGroup component = ADKCDEJCBNM.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.blocksRaycasts = BNHKFJHDEPL.Count > 2;
			component.alpha = ((BNHKFJHDEPL.Count > 2) ? 1 : 0);
		}
	}

	private void EGBJFJGCLAB()
	{
		GIGHLNKBDKJ.Clear();
		GIGHLNKBDKJ = new List<LJPHMKHDDBJ>(Singleton<JAFOLEPKFME>.Instance.DMGCMOLOGHC());
		ulong num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.EPNIPEANFIM(JLBBLLIBELB.FPOFINPHCPF.NDOJOCLFNJM);
		foreach (LJPHMKHDDBJ item in GIGHLNKBDKJ)
		{
			item.BFLCCLKBBIK = (item.EJPJFEAICKE && num == 0L) || (!item.EJPJFEAICKE && item.HOHEFNPLCLH == num);
		}
		OHLGHBMPEHA.FNDPOPNPFMI = EPFHLBNFOCL;
		OHLGHBMPEHA.PLPAJEHLGFB = MBIGBHMMKGH;
		if (DLMBAHEONPA != null)
		{
			DLMBAHEONPA.MHEEICBDOEE();
		}
		DLMBAHEONPA = Singleton<NNHAJKKJGGJ>.Instance.NBECGDINMEP(GEBMJJGPHGK.gameObject, GIGHLNKBDKJ, BDKNOKGCHKB);
	}

	private void OGLFGHBFOLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Vector2 vector = (Vector2)DKMPBDOFJNA.PGLIFEADPLM;
		if (OOMFHHOPPEB != null)
		{
			OOMFHHOPPEB.LLJMDMEOLKJ.transform.Rotate(Vector3.up, vector.x * -0.1f);
		}
		else if (IFPDICJGHCH != null && JLBBLLIBELB.FNKJOCINKBI)
		{
			IFPDICJGHCH.LLJMDMEOLKJ.transform.Rotate(Vector3.up, vector.x * -0.1f);
		}
	}

	public void PPPOBMAFCAD(FHHBLLGNONB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.JPCDKDEOKMG.AFIBIPACKNA == 4)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(KKMLBLMDDEK.ONFNKGIOIAH).MALGHODLJGG();
			return;
		}
		BGLEBMBBFAL = OHAGNHFDOPF.Point;
		JLBBLLIBELB = new DFDNPMADLBC
		{
			PGLMLJODELL = KKMLBLMDDEK,
			FPOFINPHCPF = OIAPNLFMIFI.JPCDKDEOKMG,
			AHBANKAGNMO = OIAPNLFMIFI.JPCDKDEOKMG.CJNEODFGAGP,
			JCGDMDKOILB = OIAPNLFMIFI.JPCDKDEOKMG.CJNEODFGAGP,
			OPADFCOKLIM = OIAPNLFMIFI.JOOFAFHJIAH,
			CLALBDDEFAK = OIAPNLFMIFI.NIJDFMAMOHI,
			CHAOKAMHDMG = OIAPNLFMIFI.JPCDKDEOKMG.PCJHMGFPMNE
		};
		HBBOHIPDBCE = JLBBLLIBELB.AHBANKAGNMO;
		foreach (HDBDOJNLIMC item in OOOAKGGMEBN)
		{
			if (item.CJNEODFGAGP > JLBBLLIBELB.JCGDMDKOILB)
			{
				JLBBLLIBELB.JCGDMDKOILB = item.CJNEODFGAGP;
			}
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(JLBBLLIBELB.PGLMLJODELL.ONFNKGIOIAH);
		if (kOALNCOOKKG != null)
		{
			JLBBLLIBELB.AIMCDNPIIOC = kOALNCOOKKG.CBAOPPPPHLO(JLBBLLIBELB.AHBANKAGNMO);
			JLBBLLIBELB.MHNNHNFHLOM = kOALNCOOKKG.AIKMAGMNIGP(JLBBLLIBELB.AHBANKAGNMO, out var IEELGIJIDAL);
			JLBBLLIBELB.FNKJOCINKBI = JLBBLLIBELB.AIMCDNPIIOC.localEulerAngles == Vector3.zero;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(IEELGIJIDAL);
			JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JLBBLLIBELB.FPOFINPHCPF.ALHBKKJKIEO);
			if (jPHIEDAEGFF != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.DJDALMEOJHN(jPHIEDAEGFF.LLJMDMEOLKJ);
			}
		}
		PJPLIMHMDOI();
	}

	private void BLNADMDHGNK()
	{
		switch (BGLEBMBBFAL)
		{
		case OHAGNHFDOPF.Main:
			EFBCGPIGKAB();
			break;
		case OHAGNHFDOPF.Point:
			PKGODDACMFP();
			break;
		case OHAGNHFDOPF.Rotate:
			OLCIGPNIAJM();
			break;
		}
	}

	public override void Update()
	{
		if (BGLEBMBBFAL != OHAGNHFDOPF.Main)
		{
			return;
		}
		if (Physics.Raycast(Camera.main.ScreenPointToRay(GFInput.mousePosition), out var hitInfo, 100f, 8192))
		{
			GameObject gameObject = hitInfo.collider.gameObject;
			PDLNGOCJBMP = gameObject.GetComponent<OrnamentBinding>();
			if (PDLNGOCJBMP != null && ALGFFIOLNNN(PDLNGOCJBMP.PointId))
			{
				JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(PDLNGOCJBMP.PointId);
				if (jPHIEDAEGFF != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GEEKAHDOMJH(jPHIEDAEGFF.LLJMDMEOLKJ);
					return;
				}
				FDDINJKFHHA fDDINJKFHHA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FGEMCFANFAG(PDLNGOCJBMP.PointId);
				if (fDDINJKFHHA != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GEEKAHDOMJH(fDDINJKFHHA.LLJMDMEOLKJ);
					return;
				}
			}
		}
		PDLNGOCJBMP = null;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI();
	}

	private void OAEEMACHMPN()
	{
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
		foreach (FHHBLLGNONB item in EEOOHAGHGJN)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void PJPLIMHMDOI()
	{
		if (JLBBLLIBELB != null)
		{
			if (LAPGNPADBAH)
			{
				CBJFHHKBFEI();
			}
			else if (MELKELBPEEA)
			{
				EGBJFJGCLAB();
			}
			BLNADMDHGNK();
		}
	}

	[CompilerGenerated]
	private void MCIDEKNOBII(object BPHHALPPCME)
	{
		ICINGNDDFEK dataById = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(KKMLBLMDDEK.MFFJBBCMHMP);
		if (dataById == null)
		{
			return;
		}
		OOOAKGGMEBN.Clear();
		foreach (uint item in dataById.NDOJOCLFNJM)
		{
			HDBDOJNLIMC dataById2 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item);
			OOOAKGGMEBN.Add(dataById2);
		}
		for (int i = 0; i < OOOAKGGMEBN.Count; i++)
		{
			FHHBLLGNONB fHHBLLGNONB;
			if (i >= EEOOHAGHGJN.Count)
			{
				fHHBLLGNONB = new FHHBLLGNONB(CEIPFGDAMAD.GHHMGPGKEBD());
				EEOOHAGHGJN.Add(fHHBLLGNONB);
			}
			else
			{
				fHHBLLGNONB = EEOOHAGHGJN.get_Item(i);
			}
			KOALNCOOKKG eLMFNGIGAFA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(KKMLBLMDDEK.ONFNKGIOIAH);
			fHHBLLGNONB.OOBMAFNFHCM(OOOAKGGMEBN.get_Item(i), eLMFNGIGAFA, CEIPFGDAMAD.AJCPPGBMDJO(), PPPOBMAFCAD);
			fHHBLLGNONB.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (MGFDFNKJKLH)
		{
			HBBOHIPDBCE = 1u;
			PPPOBMAFCAD(EEOOHAGHGJN.get_Item((int)(HBBOHIPDBCE - 1)));
			MGFDFNKJKLH = false;
		}
	}
}
