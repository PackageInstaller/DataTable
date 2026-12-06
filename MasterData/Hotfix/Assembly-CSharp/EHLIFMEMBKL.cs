using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EHLIFMEMBKL
{
	public enum GLCNKGFBKEO
	{
		Bag,
		Repo,
		AttachmentRepo
	}

	public class GMMFBFPOGEN
	{
		[CompilerGenerated]
		private sealed class PKONALFBOKD
		{
			public Action<GLCNKGFBKEO, bool> onClick;

			public GLCNKGFBKEO idx;

			internal void IONALCKIEOG(GameObject o)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020027);
				onClick?.Invoke(idx, arg2: false);
			}

			public PKONALFBOKD()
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

		private Transform IIOABMACGMK;

		private GFButton LGIJLGKEHGO;

		private Text HEKKHOILICA;

		public void MHEEICBDOEE()
		{
			if (!(IIOABMACGMK == null))
			{
				UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
			}
		}

		public void OCJHPGDFPFE(bool FMDHHEJLPML)
		{
			if (!(LGIJLGKEHGO == null))
			{
				LGIJLGKEHGO.interactable = !FMDHHEJLPML;
			}
		}

		public GMMFBFPOGEN(Transform IIHMKDNGOAA)
		{
			IIOABMACGMK = IIHMKDNGOAA;
			LGIJLGKEHGO = IIHMKDNGOAA.GetComponent<GFButton>();
			HEKKHOILICA = IIHMKDNGOAA.Find("Text_Name").GetComponent<Text>();
		}

		public void PKBKGFGNFBL(GLCNKGFBKEO OGDJMLEPNMA, Action<GLCNKGFBKEO, bool> FAPMMFAGJFE)
		{
			PKONALFBOKD CS_0024_003C_003E8__locals6 = new PKONALFBOKD();
			CS_0024_003C_003E8__locals6.onClick = FAPMMFAGJFE;
			CS_0024_003C_003E8__locals6.idx = OGDJMLEPNMA;
			if (!(HEKKHOILICA == null) && !(LGIJLGKEHGO == null))
			{
				if (CS_0024_003C_003E8__locals6.idx == GLCNKGFBKEO.Bag)
				{
					HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(2001020);
				}
				else if (CS_0024_003C_003E8__locals6.idx == GLCNKGFBKEO.AttachmentRepo)
				{
					HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(2021015);
				}
				else
				{
					HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(2002022);
				}
				MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject o) =>
				{
					CGBMGEDJEOK.GIHGGCIHBLK(1020027);
					CS_0024_003C_003E8__locals6.onClick?.Invoke(CS_0024_003C_003E8__locals6.idx, arg2: false);
				};
			}
		}
	}

	public struct AHOOONNNION
	{
		public MHJIIPMGNOD.LMHMGKHOFLP LIIAEDJDEMG;

		public int CCFNJIAIHMB;
	}

	[CompilerGenerated]
	private sealed class IPOJGNKPFHI
	{
		public EHLIFMEMBKL _003C_003E4__this;

		public int index;

		public CKCFMAAMCKC data;

		internal void NCGODKDKDCA(CKCFMAAMCKC o)
		{
			_003C_003E4__this.CFLNDJAFLFL(index, data, 1, OFKKMIJHCNA: true);
		}

		public IPOJGNKPFHI()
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

		internal void ABFEGJCACLH(CKCFMAAMCKC o)
		{
			if (_003C_003E4__this.KCKNJPGCGPO.get_Item(index).FEIOFEHJEAA)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010023));
				return;
			}
			if (_003C_003E4__this.AONHJCJCOAP != index)
			{
				_003C_003E4__this.BOEPOFCFIDH = 1u;
			}
			_003C_003E4__this.AONHJCJCOAP = index;
			_003C_003E4__this.LENDFEDFEMI?.NHLDJLPAAAP(HKFCBABODJJ: false);
			_003C_003E4__this.LENDFEDFEMI = data;
			_003C_003E4__this.LENDFEDFEMI?.NHLDJLPAAAP(HKFCBABODJJ: true);
			_003C_003E4__this.LKKJDEKEKMJ(_003C_003E4__this.AONHJCJCOAP);
			_003C_003E4__this.JLLMAJENLAN();
		}

		internal void PBMMCJMFEKF(int step)
		{
			_003C_003E4__this.CFLNDJAFLFL(index, data, step, OFKKMIJHCNA: false);
		}
	}

	[CompilerGenerated]
	private sealed class HCKKDFEFDHP
	{
		public SuperGridScrollerController scroller;

		public EHLIFMEMBKL _003C_003E4__this;

		public int index;

		public HCKKDFEFDHP()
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

		internal void DLMCDJLIHJJ(object o)
		{
			if (!(scroller == null) && _003C_003E4__this.AONHJCJCOAP == index)
			{
				Canvas.ForceUpdateCanvases();
				scroller.CHCCOMGOCDF();
				LoopGridView loopGridView = scroller.CMDGJDNFBFF();
				if (loopGridView != null)
				{
					loopGridView.KHOMLCFHFDI(index, 0f, 80f);
				}
				else
				{
					scroller.CHMBEHKCGJE(index, IBNEEGGFFAD: false);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class DJKNAHJJCIA
	{
		public MHJIIPMGNOD.LMHMGKHOFLP sellSlot;

		public uint totalPrice;

		public EHLIFMEMBKL _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__5;

		internal void KBLJONHMGCO(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				_003C_003E4__this.NHDGKJOJLMC();
				Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)totalPrice);
			}
		}

		public DJKNAHJJCIA()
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

		internal void CFMDFJBMDEP()
		{
			List<MHJIIPMGNOD.EDHILMPLMFF> bLBAOLKJKLI = new List<MHJIIPMGNOD.EDHILMPLMFF>
			{
				new MHJIIPMGNOD.EDHILMPLMFF
				{
					PAPJDGEPNMB = sellSlot.PAPJDGEPNMB,
					EBPECFDFKJL = sellSlot.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
					DJAICNKPIGO = sellSlot.DJAICNKPIGO,
					CCFNJIAIHMB = _003C_003E4__this.BOEPOFCFIDH
				}
			};
			_003C_003E4__this.AFIJLFEJIAP.FPDNDOMGIBL(bLBAOLKJKLI, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
					_003C_003E4__this.NHDGKJOJLMC();
					Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)totalPrice);
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class PNIACCMFGML
	{
		public EHLIFMEMBKL _003C_003E4__this;

		public List<MHJIIPMGNOD.EDHILMPLMFF> param;

		public uint totalPrice;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void OJMIFLNMGBD(object o)
		{
			_003C_003E4__this.AFIJLFEJIAP.FPDNDOMGIBL(param, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
					_003C_003E4__this.GGGAHHEKEAG();
					Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)totalPrice);
				}
			});
		}

		internal void FIGJOBDEMAA(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				_003C_003E4__this.GGGAHHEKEAG();
				Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)totalPrice);
			}
		}

		public PNIACCMFGML()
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

	private ScrollListChild DFODLJMGCHH;

	private Dictionary<uint, GILJBOABHEI> OKNFAMEKGGH = new Dictionary<uint, GILJBOABHEI>();

	private IIHJOOOFPJD KAAGAHCGANB;

	private List<GMMFBFPOGEN> EFIECHMBJED = new List<GMMFBFPOGEN>();

	private RectTransform DIAAICBBCJB;

	private RectTransform KGNMKEDOBIM;

	private ALBNDPJILAF AFIJLFEJIAP;

	private EEDOPBBPJBL.KKLOEGKCENM BHIAMPLEJMH;

	private Action<Transform> IPCDPBOCCBJ;

	private ulong FCLFPJHFNFN;

	private int BEEGGOFLLEI = -1;

	private HJIDLMLOJGF IAPFAGFHOGC = HJIDLMLOJGF.Bag;

	private bool OLKKAKHCCLL = true;

	private AJKNCHEJGEA JJOLIIBCOOO;

	private AJKNCHEJGEA CDHMGMBOEHD;

	private GILJBOABHEI COHFACDIPJB;

	private int AONHJCJCOAP = -1;

	private uint BOEPOFCFIDH;

	private GLCNKGFBKEO CMGMHNNINOB;

	private List<MHJIIPMGNOD.LMHMGKHOFLP> KCKNJPGCGPO = new List<MHJIIPMGNOD.LMHMGKHOFLP>();

	private CKCFMAAMCKC LENDFEDFEMI;

	private const string EMDKLBLFEON = "ESOutsideStoreBatchSellMode";

	private bool FHPDJDOEHLG;

	private List<AHOOONNNION> CJBBINCAKED = new List<AHOOONNNION>();

	private const float JBJBJIPHNKM = 80f;

	private string KPOALDCHGMI = "ESStoreSwitch";

	private string FCCKECFHKCF = "ESStoreSell";

	private string NNGGLHJPPPL = "ESStoreSellBatch";

	private uint FFBIJCBNAII;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController DGCPPIEOFKP;

	private ScrollListChild KOCBNKNKOKE;

	private ScrollListChild ACFMFOBCFFI;

	private RectTransform IKLNEBFAKOJ;

	private RectTransform GNFLDJCOPLC;

	private RectTransform IOCLOPGHKIP;

	private Button DIPLBHKBAPA;

	private Button EABOBFCEOPF;

	private Text MAEJBIBCOKK;

	private RectTransform HNOFGIKGIME;

	private RectTransform KPKHBGIPBDJ;

	private SuperGridScrollerController LANJDBILDOJ;

	private GFButton GEDOLBLJBOF;

	private Animator PDDCEFKNFFE;

	private RectTransform BIADDINIJDP;

	private RectTransform GNFHEGJOLAO;

	private RectTransform OHKMBHIGNEL;

	private GFButton KHFNHKIBFEF;

	private GFButton GENAJNCHOMB;

	private RectTransform OODBJIBMKCL;

	private RectTransform KIHOHOALMLJ;

	private Text POLLHGLNHMB;

	private Image HLFPKEDGPNN;

	private RectTransform EPMPLPGCNAN;

	private RectTransform NBDJEHCKODH;

	private RectTransform IOEGJBHDJDP;

	private RectTransform PLJBPGHCCPJ;

	private RectTransform AIGKFECIEFP;

	public void HAFKPIKMHGI()
	{
		if (DFODLJMGCHH == null)
		{
			return;
		}
		foreach (Transform item in DFODLJMGCHH.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		OKNFAMEKGGH.Clear();
		GILJBOABHEI gILJBOABHEI = new GILJBOABHEI(DFODLJMGCHH.GHHMGPGKEBD());
		gILJBOABHEI.PKBKGFGNFBL(GILJBOABHEI.JBCLMJENGKK.Sell, 0u, OICBBCENBPF);
		OKNFAMEKGGH.Add(0u, gILJBOABHEI);
		LKPKEOCIFAI.KBEKDFCICLP.ForcePreLoadAll();
		foreach (GOHMINAOAOF item2 in LKPKEOCIFAI.KBEKDFCICLP.GetList())
		{
			GILJBOABHEI gILJBOABHEI2 = new GILJBOABHEI(DFODLJMGCHH.GHHMGPGKEBD());
			gILJBOABHEI2.PKBKGFGNFBL(GILJBOABHEI.JBCLMJENGKK.Sell, item2.IHCHOJFOAAJ, OICBBCENBPF);
			gILJBOABHEI2.OCJHPGDFPFE(AEGBDPPNNHC: false);
			OKNFAMEKGGH.Add(item2.IHCHOJFOAAJ, gILJBOABHEI2);
		}
		COHFACDIPJB = null;
		OICBBCENBPF(0u);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		KOCBNKNKOKE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDetails");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		IKLNEBFAKOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSellList");
		GNFLDJCOPLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDetails");
		IOCLOPGHKIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomButton");
		DIPLBHKBAPA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuyDisabled");
		EABOBFCEOPF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuyNormal");
		MAEJBIBCOKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum");
		HNOFGIKGIME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBatchNone");
		KPKHBGIPBDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BatchContent");
		LANJDBILDOJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_BatchItemList");
		GEDOLBLJBOF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Batch");
		PDDCEFKNFFE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Batch");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		KHFNHKIBFEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icon");
		GENAJNCHOMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SmartSell");
		OODBJIBMKCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SmartSellNormal");
		KIHOHOALMLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SmartSellLock");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		HLFPKEDGPNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MoneyIcon");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
		PLJBPGHCCPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemList");
		AIGKFECIEFP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBatchSell");
	}

	public void OCCNNAJJMNA()
	{
		HNOFGIKGIME.EJIOKCJNFOL(CJBBINCAKED.Count == 0);
		KPKHBGIPBDJ.EJIOKCJNFOL(CJBBINCAKED.Count != 0);
		LANJDBILDOJ.NDHGHLJMJKB = CJBBINCAKED.Count;
		LANJDBILDOJ.OOBMAFNFHCM();
	}

	private static bool DHADICIPFFA(List<MHJIIPMGNOD.LMHMGKHOFLP> NFKHNKCGMMP)
	{
		if (NFKHNKCGMMP == null)
		{
			return false;
		}
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = NFKHNKCGMMP.get_Item(i).LIIAEDJDEMG?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.PLOJGEPEHHL > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static HJIDLMLOJGF BGDHEPHDNLE(GLCNKGFBKEO OGDJMLEPNMA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (2 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void HFGHOEOFEME(uint FILEGIMMGKF)
	{
		if (!(POLLHGLNHMB == null))
		{
			if (FILEGIMMGKF == 0)
			{
				POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(2016004);
				return;
			}
			GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(FILEGIMMGKF, ignoreEmpty: true);
			POLLHGLNHMB.text = ((dataById != null && dataById.MOLMKCBPIAH != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		}
	}

	[CompilerGenerated]
	private void KBBDMOKAIOO()
	{
		List<MHJIIPMGNOD.EDHILMPLMFF> list = new List<MHJIIPMGNOD.EDHILMPLMFF>();
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				list.Add(new MHJIIPMGNOD.EDHILMPLMFF
				{
					PAPJDGEPNMB = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.PAPJDGEPNMB,
					EBPECFDFKJL = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
					DJAICNKPIGO = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.DJAICNKPIGO,
					CCFNJIAIHMB = (uint)CJBBINCAKED.get_Item(i).CCFNJIAIHMB
				});
			}
		}
		AFIJLFEJIAP.FPDNDOMGIBL(list, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				GGGAHHEKEAG();
				Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)FFBIJCBNAII);
			}
		});
	}

	private void MIOCMCIKPLL(GameObject PJIBLJBPEAO)
	{
		PNIACCMFGML CS_0024_003C_003E8__locals10 = new PNIACCMFGML();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		List<MHJIIPMGNOD.LMHMGKHOFLP> list = PDNPHIOLJNC();
		if (list.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010051));
			return;
		}
		CS_0024_003C_003E8__locals10.totalPrice = 0u;
		CS_0024_003C_003E8__locals10.param = new List<MHJIIPMGNOD.EDHILMPLMFF>();
		for (int i = 0; i < list.Count; i++)
		{
			MHJIIPMGNOD.LMHMGKHOFLP lMHMGKHOFLP = list.get_Item(i);
			NJEDNGHNLKB nJEDNGHNLKB = lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN;
			uint num = AFIJLFEJIAP.COBDJMDLOJK(nJEDNGHNLKB);
			uint num2 = (uint)nJEDNGHNLKB.PLOJGEPEHHL;
			CS_0024_003C_003E8__locals10.totalPrice += num * num2;
			CS_0024_003C_003E8__locals10.param.Add(new MHJIIPMGNOD.EDHILMPLMFF
			{
				PAPJDGEPNMB = lMHMGKHOFLP.PAPJDGEPNMB,
				EBPECFDFKJL = nJEDNGHNLKB.MEGFONCMLPG,
				DJAICNKPIGO = lMHMGKHOFLP.DJAICNKPIGO,
				CCFNJIAIHMB = num2
			});
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2010052, CS_0024_003C_003E8__locals10.totalPrice), null, (object o) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.AFIJLFEJIAP.FPDNDOMGIBL(CS_0024_003C_003E8__locals10.param, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
					CS_0024_003C_003E8__locals10._003C_003E4__this.GGGAHHEKEAG();
					Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)CS_0024_003C_003E8__locals10.totalPrice);
				}
			});
		}, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
	}

	private bool MFEJKJOHJME()
	{
		if (AFIJLFEJIAP != null)
		{
			return AFIJLFEJIAP.NAJEJFKNOED();
		}
		return false;
	}

	[CompilerGenerated]
	private void BDBABDLBAPH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			GGGAHHEKEAG();
			Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)FFBIJCBNAII);
		}
	}

	private void OEDMOMPGHHL(HJIDLMLOJGF PAPJDGEPNMB, List<MHJIIPMGNOD.LMHMGKHOFLP> PLDNADKNAIA)
	{
		if (AFIJLFEJIAP == null || PLDNADKNAIA == null)
		{
			return;
		}
		List<MHJIIPMGNOD.LMHMGKHOFLP> list = AFIJLFEJIAP.AKKJDHMIBKJ(PAPJDGEPNMB, 0u);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			MHJIIPMGNOD.LMHMGKHOFLP item = list.get_Item(i);
			NJEDNGHNLKB nJEDNGHNLKB = item.LIIAEDJDEMG?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.PLOJGEPEHHL > 0 && !item.LIIAEDJDEMG.AEKKIFDNCHB && !item.FEIOFEHJEAA)
			{
				CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
				if (dataById != null && dataById.PDNENBEEDAC)
				{
					PLDNADKNAIA.Add(item);
				}
			}
		}
	}

	[CompilerGenerated]
	private void LJPJFNPAJPI(GameObject BPHHALPPCME)
	{
		if (FHPDJDOEHLG && CJBBINCAKED.Count > 0)
		{
			MessageBox.IDEHOODMEJI(KPOALDCHGMI, HOMJKCMHFCE.OEFJKLGKDEC(2010037), () =>
			{
				HBNGMIKICFC();
			}, null, GAMGJNIMBJF: true);
		}
		else
		{
			HBNGMIKICFC();
		}
	}

	private void KKLCKKKIDOB(ulong EBPECFDFKJL)
	{
		if (CJBBINCAKED.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG == EBPECFDFKJL)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			CJBBINCAKED.RemoveAt(num);
		}
		NHDGKJOJLMC();
	}

	private void AELOGJELKDB()
	{
		if (!(KHFNHKIBFEF == null))
		{
			MHCKECCEIAH.DCCGIKDBLPO(KHFNHKIBFEF).onClick = (GameObject BPHHALPPCME) =>
			{
				IPCDPBOCCBJ?.Invoke(KHFNHKIBFEF.transform);
			};
		}
	}

	private void OICBBCENBPF(uint FILEGIMMGKF)
	{
		if (!OKNFAMEKGGH.ContainsKey(FILEGIMMGKF))
		{
			return;
		}
		GILJBOABHEI gILJBOABHEI = OKNFAMEKGGH.get_Item(FILEGIMMGKF);
		if (gILJBOABHEI == null)
		{
			return;
		}
		COHFACDIPJB?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		gILJBOABHEI.OCJHPGDFPFE(AEGBDPPNNHC: true);
		COHFACDIPJB = gILJBOABHEI;
		HFGHOEOFEME(FILEGIMMGKF);
		if (EFIECHMBJED.Count == 0)
		{
			GLCNKGFBKEO[] array = BHIAMPLEJMH.HIADAANKPDK();
			GLCNKGFBKEO[] array2 = array;
			foreach (GLCNKGFBKEO oGDJMLEPNMA in array2)
			{
				GMMFBFPOGEN gMMFBFPOGEN = new GMMFBFPOGEN(ACFMFOBCFFI.GHHMGPGKEBD());
				gMMFBFPOGEN.PKBKGFGNFBL(oGDJMLEPNMA, HHCIDDBCMDP);
				gMMFBFPOGEN.OCJHPGDFPFE(FMDHHEJLPML: false);
				EFIECHMBJED.Add(gMMFBFPOGEN);
			}
			ACFMFOBCFFI.KJKHOEOBEPE(array.Length > 1);
		}
		if (OLKKAKHCCLL && (FCLFPJHFNFN != 0L || BEEGGOFLLEI >= 0))
		{
			OLKKAKHCCLL = false;
			GLCNKGFBKEO oGDJMLEPNMA2 = BAAFMNMMOJN(IAPFAGFHOGC);
			HHCIDDBCMDP(oGDJMLEPNMA2, LAPECPONGPF: true);
		}
		else
		{
			HHCIDDBCMDP(CMGMHNNINOB, LAPECPONGPF: false);
		}
	}

	public void BEIHPEOKFFE(int CCFNJIAIHMB)
	{
		if (!IIOABMACGMK.gameObject.activeSelf || FHPDJDOEHLG)
		{
			return;
		}
		if (CCFNJIAIHMB == 0)
		{
			LoggerHelper.Error("sell count can not be zero");
		}
		else if (AONHJCJCOAP >= 0 && AONHJCJCOAP < KCKNJPGCGPO.Count)
		{
			MHJIIPMGNOD.LMHMGKHOFLP lMHMGKHOFLP = KCKNJPGCGPO.get_Item(AONHJCJCOAP);
			if (lMHMGKHOFLP.LIIAEDJDEMG == null || lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN == null || lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
			{
				LoggerHelper.Error($"sell idx {AONHJCJCOAP} can not be null");
				return;
			}
			_ = lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA;
			BOEPOFCFIDH = (uint)CCFNJIAIHMB;
			IOCLOPGHKIP.EJIOKCJNFOL(JMIBAFKJDJF: true);
			EABOBFCEOPF.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
			JLLMAJENLAN();
		}
	}

	private static GLCNKGFBKEO BAAFMNMMOJN(HJIDLMLOJGF PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			HJIDLMLOJGF.Repo => GLCNKGFBKEO.Repo, 
			HJIDLMLOJGF.AttachmentRepo => GLCNKGFBKEO.AttachmentRepo, 
			_ => GLCNKGFBKEO.Bag, 
		};
	}

	private void GOKCIOFKOPM(bool BKEAAPFAMKI)
	{
		if (!BKEAAPFAMKI)
		{
			IOEGJBHDJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
			PLJBPGHCCPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			AIGKFECIEFP.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (DGCPPIEOFKP != null)
			{
				DGCPPIEOFKP.NDHGHLJMJKB = 0;
			}
			return;
		}
		bool flag = PLJBPGHCCPJ != null && !PLJBPGHCCPJ.gameObject.activeSelf;
		if (flag && DGCPPIEOFKP != null)
		{
			DGCPPIEOFKP.NDHGHLJMJKB = 0;
		}
		if (DGCPPIEOFKP != null)
		{
			DGCPPIEOFKP.NDHGHLJMJKB = KCKNJPGCGPO.Count;
		}
		IOEGJBHDJDP.KJKHOEOBEPE(JLDANEKNAAH: true);
		PLJBPGHCCPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		AIGKFECIEFP.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!(DGCPPIEOFKP == null) && !flag)
		{
			DGCPPIEOFKP.OOBMAFNFHCM();
		}
	}

	private void IKIIDPJBGHG(ulong EBPECFDFKJL)
	{
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == EBPECFDFKJL)
			{
				(LANJDBILDOJ.LKJODPPBHEN(i)?.DMLAAAJAFLL as IBHHPMKJOPI)?.PKBKGFGNFBL(CJBBINCAKED.get_Item(i), KKLCKKKIDOB);
				break;
			}
		}
	}

	public void GEEDLCDHOOH(uint CCFNJIAIHMB, ulong EBPECFDFKJL)
	{
		int num = -1;
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG == EBPECFDFKJL)
			{
				num = i;
				AHOOONNNION value = CJBBINCAKED.get_Item(i);
				value.CCFNJIAIHMB = (int)CCFNJIAIHMB;
				CJBBINCAKED.set_Item(i, value);
				break;
			}
		}
		if (CCFNJIAIHMB == 0 && num >= 0)
		{
			CJBBINCAKED.RemoveAt(num);
			BCJDPNAHBJK(EBPECFDFKJL, 0u);
			OCCNNAJJMNA();
		}
		else
		{
			IKIIDPJBGHG(EBPECFDFKJL);
		}
		JLLMAJENLAN();
	}

	public void HBNGMIKICFC()
	{
		FHPDJDOEHLG = !FHPDJDOEHLG;
		PGCDLFJOLEL.JLMFMPLFJFL("ESOutsideStoreBatchSellMode", FHPDJDOEHLG ? 1 : 0);
		CKNBFFGIBBH();
		GGGAHHEKEAG();
	}

	private void FJIKJLHJPHK()
	{
		bool flag = MFEJKJOHJME();
		DIAAICBBCJB.KJKHOEOBEPE(flag);
		KGNMKEDOBIM.KJKHOEOBEPE(flag);
		BIADDINIJDP.KJKHOEOBEPE(!flag);
		IOCLOPGHKIP.KJKHOEOBEPE(flag);
		GNFHEGJOLAO.KJKHOEOBEPE(flag);
		OHKMBHIGNEL.KJKHOEOBEPE(flag);
	}

	[CompilerGenerated]
	private void BDKPENGACBC(object BPHHALPPCME)
	{
		if (!(IIOABMACGMK == null) && IIOABMACGMK.gameObject.activeInHierarchy && MFEJKJOHJME())
		{
			GGGAHHEKEAG();
		}
	}

	public void JLLMAJENLAN()
	{
		HLFPKEDGPNN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(MHJIIPMGNOD.EFLHGEEMCOH()));
		if (FHPDJDOEHLG)
		{
			if (CJBBINCAKED.Count == 0)
			{
				IOCLOPGHKIP.EJIOKCJNFOL(JMIBAFKJDJF: false);
				return;
			}
			IOCLOPGHKIP.EJIOKCJNFOL(JMIBAFKJDJF: true);
			uint num = 0u;
			for (int i = 0; i < CJBBINCAKED.Count; i++)
			{
				if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
				{
					uint num2 = AFIJLFEJIAP.COBDJMDLOJK(CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN);
					num += (uint)((int)num2 * CJBBINCAKED.get_Item(i).CCFNJIAIHMB);
				}
			}
			MAEJBIBCOKK.text = num.ToString();
			FFBIJCBNAII = num;
		}
		else if (AONHJCJCOAP < 0 || AONHJCJCOAP >= KCKNJPGCGPO.Count || KCKNJPGCGPO.get_Item(AONHJCJCOAP).LIIAEDJDEMG == null || KCKNJPGCGPO.get_Item(AONHJCJCOAP).LIIAEDJDEMG.BBIPLPPPFFN == null || KCKNJPGCGPO.get_Item(AONHJCJCOAP).LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			IOCLOPGHKIP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		else
		{
			MHJIIPMGNOD.LMHMGKHOFLP lMHMGKHOFLP = KCKNJPGCGPO.get_Item(AONHJCJCOAP);
			IOCLOPGHKIP.EJIOKCJNFOL(JMIBAFKJDJF: true);
			uint num3 = AFIJLFEJIAP.COBDJMDLOJK(lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN) * BOEPOFCFIDH;
			MAEJBIBCOKK.text = num3.ToString();
		}
	}

	public bool LGHEHHLICOH(MHJIIPMGNOD.LMHMGKHOFLP LIIAEDJDEMG, out uint NADOJKECFLI)
	{
		NADOJKECFLI = 0u;
		if (LIIAEDJDEMG.LIIAEDJDEMG == null || LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN == null || LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			return false;
		}
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0 && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG == LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG)
			{
				NADOJKECFLI = (uint)CJBBINCAKED.get_Item(i).CCFNJIAIHMB;
				return true;
			}
		}
		return false;
	}

	public void FGIGFEIJEMG()
	{
		if (IIOABMACGMK == null || !IIOABMACGMK.gameObject.activeInHierarchy || !MFEJKJOHJME())
		{
			return;
		}
		CDHMGMBOEHD?.OFCHJEBIIKP();
		CDHMGMBOEHD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			if (!(IIOABMACGMK == null) && IIOABMACGMK.gameObject.activeInHierarchy && MFEJKJOHJME())
			{
				GGGAHHEKEAG();
			}
		});
	}

	private void JGIBHEDCFBP(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CJBBINCAKED.Count)
		{
			(OIAPNLFMIFI.DMLAAAJAFLL as IBHHPMKJOPI).PKBKGFGNFBL(CJBBINCAKED.get_Item(JFDBEBMJNEE), KKLCKKKIDOB);
		}
	}

	private void ADBMGFNJBDA()
	{
		if (PDDCEFKNFFE != null)
		{
			PDDCEFKNFFE.SetBool("Bool", FHPDJDOEHLG);
		}
	}

	private void HHJGKNBGJFF()
	{
		bool flag = PDNPHIOLJNC().Count > 0;
		OODBJIBMKCL.KJKHOEOBEPE(flag);
		KIHOHOALMLJ.KJKHOEOBEPE(!flag);
	}

	[CompilerGenerated]
	private void FLAEBGMIHMB(GameObject BPHHALPPCME)
	{
		IPCDPBOCCBJ?.Invoke(KHFNHKIBFEF.transform);
	}

	private void NNEIBPHJNIO(GLCNKGFBKEO OGDJMLEPNMA)
	{
		for (int i = 0; i < EFIECHMBJED.Count; i++)
		{
			EFIECHMBJED.get_Item(i)?.OCJHPGDFPFE(i == (int)OGDJMLEPNMA);
		}
		CMGMHNNINOB = OGDJMLEPNMA;
	}

	private void GHEPKDHMNOI(LoopGridViewItem OIAPNLFMIFI)
	{
		IBHHPMKJOPI iMBDBDFDNLH = new IBHHPMKJOPI(OIAPNLFMIFI.HEBBAPGFALO, AFIJLFEJIAP);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public EHLIFMEMBKL(Transform IIHMKDNGOAA, ScrollListChild IOKOFOKLOAG, RectTransform DIAAICBBCJB, RectTransform KGNMKEDOBIM, ALBNDPJILAF AFIJLFEJIAP, Action<Transform> IPCDPBOCCBJ = null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.AFIJLFEJIAP = AFIJLFEJIAP;
		this.IPCDPBOCCBJ = IPCDPBOCCBJ;
		DFODLJMGCHH = IOKOFOKLOAG;
		this.DIAAICBBCJB = DIAAICBBCJB;
		this.KGNMKEDOBIM = KGNMKEDOBIM;
		AELOGJELKDB();
		FJIKJLHJPHK();
		if (MFEJKJOHJME())
		{
			SuperGridScrollerController dGCPPIEOFKP = DGCPPIEOFKP;
			dGCPPIEOFKP.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(dGCPPIEOFKP.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
			SuperGridScrollerController dGCPPIEOFKP2 = DGCPPIEOFKP;
			dGCPPIEOFKP2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(dGCPPIEOFKP2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
			SuperGridScrollerController lANJDBILDOJ = LANJDBILDOJ;
			lANJDBILDOJ.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(lANJDBILDOJ.FNDPOPNPFMI, new Action<LoopGridViewItem>(GHEPKDHMNOI));
			SuperGridScrollerController lANJDBILDOJ2 = LANJDBILDOJ;
			lANJDBILDOJ2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(lANJDBILDOJ2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(JGIBHEDCFBP));
		}
	}

	private void PIIBIEFNLLK()
	{
		if (BHIAMPLEJMH != null)
		{
			BHIAMPLEJMH.EHOIEKDFFOL = 0uL;
			BHIAMPLEJMH.OIKBFMLJKEL = -1;
			FCLFPJHFNFN = 0uL;
			BEEGGOFLLEI = -1;
		}
	}

	private void CKNBFFGIBBH()
	{
		ADBMGFNJBDA();
		GNFLDJCOPLC.EJIOKCJNFOL(!FHPDJDOEHLG);
		IKLNEBFAKOJ.EJIOKCJNFOL(FHPDJDOEHLG);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!IDJOLHPECMD)
		{
			DIAAICBBCJB.KJKHOEOBEPE(JLDANEKNAAH: true);
			KGNMKEDOBIM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void ALADPMBFPGD()
	{
		HCKKDFEFDHP CS_0024_003C_003E8__locals13 = new HCKKDFEFDHP();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.index = AONHJCJCOAP;
		CS_0024_003C_003E8__locals13.scroller = DGCPPIEOFKP;
		if (CS_0024_003C_003E8__locals13.scroller == null || CS_0024_003C_003E8__locals13.index < 0)
		{
			return;
		}
		JJOLIIBCOOO?.OFCHJEBIIKP();
		JJOLIIBCOOO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object o) =>
		{
			if (!(CS_0024_003C_003E8__locals13.scroller == null) && CS_0024_003C_003E8__locals13._003C_003E4__this.AONHJCJCOAP == CS_0024_003C_003E8__locals13.index)
			{
				Canvas.ForceUpdateCanvases();
				CS_0024_003C_003E8__locals13.scroller.CHCCOMGOCDF();
				LoopGridView loopGridView = CS_0024_003C_003E8__locals13.scroller.CMDGJDNFBFF();
				if (loopGridView != null)
				{
					loopGridView.KHOMLCFHFDI(CS_0024_003C_003E8__locals13.index, 0f, 80f);
				}
				else
				{
					CS_0024_003C_003E8__locals13.scroller.CHMBEHKCGJE(CS_0024_003C_003E8__locals13.index, IBNEEGGFFAD: false);
				}
			}
		});
	}

	private List<MHJIIPMGNOD.LMHMGKHOFLP> OHFADAILEEE(HJIDLMLOJGF PAPJDGEPNMB, uint AOOKDDNLFPK)
	{
		List<MHJIIPMGNOD.LMHMGKHOFLP> list = AFIJLFEJIAP.AKKJDHMIBKJ(PAPJDGEPNMB, AOOKDDNLFPK);
		if (AOOKDDNLFPK != 0 || list == null)
		{
			return list;
		}
		List<MHJIIPMGNOD.LMHMGKHOFLP> list2 = new List<MHJIIPMGNOD.LMHMGKHOFLP>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = list.get_Item(i).LIIAEDJDEMG?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.PLOJGEPEHHL > 0)
			{
				list2.Add(list.get_Item(i));
			}
		}
		return list2;
	}

	[CompilerGenerated]
	private void PAFPABLLPIB()
	{
		HBNGMIKICFC();
	}

	public void OOBMAFNFHCM(EEDOPBBPJBL.KKLOEGKCENM BHIAMPLEJMH)
	{
		this.BHIAMPLEJMH = BHIAMPLEJMH;
		ulong num = BHIAMPLEJMH?.EHOIEKDFFOL ?? 0;
		int num2 = BHIAMPLEJMH?.OIKBFMLJKEL ?? (-1);
		HJIDLMLOJGF iAPFAGFHOGC = BHIAMPLEJMH?.DCCECIJFEDD ?? HJIDLMLOJGF.Bag;
		FJIKJLHJPHK();
		if (MFEJKJOHJME())
		{
			if (KAAGAHCGANB == null)
			{
				KAAGAHCGANB = new IIHJOOOFPJD(KOCBNKNKOKE.GHHMGPGKEBD(), new MMPKIAHMKAK(AFIJLFEJIAP));
			}
			FHPDJDOEHLG = PGCDLFJOLEL.OOCOIBFDPPE("ESOutsideStoreBatchSellMode") == 1;
			CKNBFFGIBBH();
			DIPLBHKBAPA.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			EABOBFCEOPF.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
			FCLFPJHFNFN = num;
			BEEGGOFLLEI = num2;
			IAPFAGFHOGC = iAPFAGFHOGC;
			OLKKAKHCCLL = num != 0L || num2 >= 0;
			HAFKPIKMHGI();
			PMMMEDGMMIC();
			PIIBIEFNLLK();
		}
	}

	private int DBCNAGALOJM()
	{
		if (FCLFPJHFNFN != 0L)
		{
			for (int i = 0; i < KCKNJPGCGPO.Count; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB = KCKNJPGCGPO.get_Item(i).LIIAEDJDEMG?.BBIPLPPPFFN;
				if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == FCLFPJHFNFN)
				{
					return i;
				}
			}
		}
		if (BEEGGOFLLEI >= 0)
		{
			for (int j = 0; j < KCKNJPGCGPO.Count; j++)
			{
				if (KCKNJPGCGPO.get_Item(j).DJAICNKPIGO == BEEGGOFLLEI)
				{
					NJEDNGHNLKB nJEDNGHNLKB2 = KCKNJPGCGPO.get_Item(j).LIIAEDJDEMG?.BBIPLPPPFFN;
					if (nJEDNGHNLKB2 != null && nJEDNGHNLKB2.LPPNHNIELOA != 0)
					{
						return j;
					}
				}
			}
		}
		return -1;
	}

	public void GGGAHHEKEAG()
	{
		if (FHPDJDOEHLG)
		{
			CJBBINCAKED.Clear();
			NHDGKJOJLMC();
		}
		else
		{
			AONHJCJCOAP = -1;
			LENDFEDFEMI = null;
			NHDGKJOJLMC();
		}
	}

	public void MHEEICBDOEE()
	{
		KAAGAHCGANB?.MHEEICBDOEE();
		JJOLIIBCOOO?.OFCHJEBIIKP();
		JJOLIIBCOOO = null;
		CDHMGMBOEHD?.OFCHJEBIIKP();
		CDHMGMBOEHD = null;
	}

	public void LKKJDEKEKMJ(int OGDJMLEPNMA)
	{
		if (KAAGAHCGANB == null)
		{
			KAAGAHCGANB = new IIHJOOOFPJD(KOCBNKNKOKE.GHHMGPGKEBD(), new MMPKIAHMKAK(AFIJLFEJIAP));
		}
		if (OGDJMLEPNMA < 0 || OGDJMLEPNMA >= KCKNJPGCGPO.Count)
		{
			KAAGAHCGANB.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopSell);
			return;
		}
		JIBNNNKHFIB lIIAEDJDEMG = KCKNJPGCGPO.get_Item(OGDJMLEPNMA).LIIAEDJDEMG;
		if (lIIAEDJDEMG == null || lIIAEDJDEMG.BBIPLPPPFFN == null || lIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0 || lIIAEDJDEMG.BBIPLPPPFFN.PLOJGEPEHHL == 0)
		{
			KAAGAHCGANB.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopSell);
		}
		else
		{
			KAAGAHCGANB.PKBKGFGNFBL(lIIAEDJDEMG.BBIPLPPPFFN, IIHJOOOFPJD.FDODPNKJOIB.ShopSell, null);
		}
	}

	public void NHDGKJOJLMC()
	{
		bool bKEAAPFAMKI = HFBKBGCNFLJ();
		if (FHPDJDOEHLG)
		{
			OCCNNAJJMNA();
			JLLMAJENLAN();
			KCKNJPGCGPO = OHFADAILEEE(BGDHEPHDNLE(CMGMHNNINOB), (COHFACDIPJB != null) ? COHFACDIPJB.FILEGIMMGKF : 0u);
		}
		else
		{
			int count = KCKNJPGCGPO.Count;
			KCKNJPGCGPO = OHFADAILEEE(BGDHEPHDNLE(CMGMHNNINOB), (COHFACDIPJB != null) ? COHFACDIPJB.FILEGIMMGKF : 0u);
			if (count > KCKNJPGCGPO.Count || AONHJCJCOAP < 0 || AONHJCJCOAP >= KCKNJPGCGPO.Count)
			{
				AONHJCJCOAP = -1;
				LENDFEDFEMI = null;
			}
			else
			{
				MHJIIPMGNOD.LMHMGKHOFLP lMHMGKHOFLP = KCKNJPGCGPO.get_Item(AONHJCJCOAP);
				if (lMHMGKHOFLP.LIIAEDJDEMG == null || lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN == null || lMHMGKHOFLP.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
				{
					AONHJCJCOAP = -1;
					LENDFEDFEMI = null;
				}
			}
			LKKJDEKEKMJ(AONHJCJCOAP);
			JLLMAJENLAN();
		}
		GOKCIOFKOPM(bKEAAPFAMKI);
		HHJGKNBGJFF();
	}

	private void AGMMGIDOKCD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < KCKNJPGCGPO.Count)
		{
			MHJIIPMGNOD.LMHMGKHOFLP lIIAEDJDEMG = KCKNJPGCGPO.get_Item(JFDBEBMJNEE);
			NJEDNGHNLKB nJEDNGHNLKB = lIIAEDJDEMG.LIIAEDJDEMG?.BBIPLPPPFFN;
			if (!lIIAEDJDEMG.FEIOFEHJEAA && nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && !LGHEHHLICOH(lIIAEDJDEMG, out var _))
			{
				CJBBINCAKED.Add(new AHOOONNNION
				{
					LIIAEDJDEMG = lIIAEDJDEMG,
					CCFNJIAIHMB = nJEDNGHNLKB.PLOJGEPEHHL
				});
			}
		}
		OCCNNAJJMNA();
	}

	public void PMMMEDGMMIC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EABOBFCEOPF).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL(2f);
				if (FHPDJDOEHLG)
				{
					if (CJBBINCAKED.Count != 0)
					{
						uint num = MHJIIPMGNOD.EFLHGEEMCOH();
						OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
						if (dataById != null)
						{
							MessageBox.IDEHOODMEJI(NNGGLHJPPPL, HOMJKCMHFCE.OEFJKLGKDEC(2010030, FFBIJCBNAII + dataById.MOLMKCBPIAH.EFBNCCHMFCE), () =>
							{
								List<MHJIIPMGNOD.EDHILMPLMFF> list = new List<MHJIIPMGNOD.EDHILMPLMFF>();
								for (int i = 0; i < CJBBINCAKED.Count; i++)
								{
									if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
									{
										list.Add(new MHJIIPMGNOD.EDHILMPLMFF
										{
											PAPJDGEPNMB = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.PAPJDGEPNMB,
											EBPECFDFKJL = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
											DJAICNKPIGO = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.DJAICNKPIGO,
											CCFNJIAIHMB = (uint)CJBBINCAKED.get_Item(i).CCFNJIAIHMB
										});
									}
								}
								AFIJLFEJIAP.FPDNDOMGIBL(list, (int FBALCCPOKGO) =>
								{
									if (FBALCCPOKGO == -1000001)
									{
										Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
										GGGAHHEKEAG();
										Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)FFBIJCBNAII);
									}
								});
							}, null, GAMGJNIMBJF: true);
						}
					}
				}
				else
				{
					DJKNAHJJCIA CS_0024_003C_003E8__locals15 = new DJKNAHJJCIA();
					CS_0024_003C_003E8__locals15._003C_003E4__this = this;
					if (AONHJCJCOAP >= 0 && AONHJCJCOAP < KCKNJPGCGPO.Count && BOEPOFCFIDH != 0)
					{
						uint num2 = MHJIIPMGNOD.EFLHGEEMCOH();
						OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
						if (dataById2 != null)
						{
							CS_0024_003C_003E8__locals15.sellSlot = KCKNJPGCGPO.get_Item(AONHJCJCOAP);
							if (CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG == null || CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN == null || CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
							{
								LoggerHelper.Error($"sell idx {AONHJCJCOAP} can not be null");
							}
							else
							{
								uint num3 = AFIJLFEJIAP.COBDJMDLOJK(CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN);
								CS_0024_003C_003E8__locals15.totalPrice = num3 * BOEPOFCFIDH;
								MessageBox.IDEHOODMEJI(FCCKECFHKCF, HOMJKCMHFCE.OEFJKLGKDEC(2010030, CS_0024_003C_003E8__locals15.totalPrice + dataById2.MOLMKCBPIAH.EFBNCCHMFCE), () =>
								{
									List<MHJIIPMGNOD.EDHILMPLMFF> bLBAOLKJKLI = new List<MHJIIPMGNOD.EDHILMPLMFF>
									{
										new MHJIIPMGNOD.EDHILMPLMFF
										{
											PAPJDGEPNMB = CS_0024_003C_003E8__locals15.sellSlot.PAPJDGEPNMB,
											EBPECFDFKJL = CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
											DJAICNKPIGO = CS_0024_003C_003E8__locals15.sellSlot.DJAICNKPIGO,
											CCFNJIAIHMB = CS_0024_003C_003E8__locals15._003C_003E4__this.BOEPOFCFIDH
										}
									};
									CS_0024_003C_003E8__locals15._003C_003E4__this.AFIJLFEJIAP.FPDNDOMGIBL(bLBAOLKJKLI, (int ret) =>
									{
										if (ret == -1000001)
										{
											Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
											CS_0024_003C_003E8__locals15._003C_003E4__this.NHDGKJOJLMC();
											Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)CS_0024_003C_003E8__locals15.totalPrice);
										}
									});
								}, null, GAMGJNIMBJF: true);
							}
						}
					}
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(GEDOLBLJBOF).onClick = (GameObject BPHHALPPCME) =>
		{
			if (FHPDJDOEHLG && CJBBINCAKED.Count > 0)
			{
				MessageBox.IDEHOODMEJI(KPOALDCHGMI, HOMJKCMHFCE.OEFJKLGKDEC(2010037), () =>
				{
					HBNGMIKICFC();
				}, null, GAMGJNIMBJF: true);
			}
			else
			{
				HBNGMIKICFC();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(GENAJNCHOMB).onClick = MIOCMCIKPLL;
		HHJGKNBGJFF();
	}

	private void CFLNDJAFLFL(int JFDBEBMJNEE, CKCFMAAMCKC DMLAAAJAFLL, int LNMBPJHDCHD, bool OFKKMIJHCNA)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= KCKNJPGCGPO.Count || DMLAAAJAFLL == null || LNMBPJHDCHD <= 0)
		{
			return;
		}
		if (KCKNJPGCGPO.get_Item(JFDBEBMJNEE).FEIOFEHJEAA)
		{
			if (OFKKMIJHCNA)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010023));
			}
		}
		else
		{
			if (KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG == null || KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG.BBIPLPPPFFN == null || KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
			{
				return;
			}
			DMLAAAJAFLL.NHLDJLPAAAP(HKFCBABODJJ: true);
			if (LGHEHHLICOH(KCKNJPGCGPO.get_Item(JFDBEBMJNEE), out var NADOJKECFLI))
			{
				NJEDNGHNLKB nJEDNGHNLKB = KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG.BBIPLPPPFFN;
				uint num = (uint)nJEDNGHNLKB.PLOJGEPEHHL;
				if (NADOJKECFLI < num)
				{
					uint num2 = NADOJKECFLI + (uint)LNMBPJHDCHD;
					if (num2 > num)
					{
						num2 = num;
					}
					GEEDLCDHOOH(num2, nJEDNGHNLKB.MEGFONCMLPG);
					BCJDPNAHBJK(nJEDNGHNLKB.MEGFONCMLPG, num2);
				}
			}
			else
			{
				DMLAAAJAFLL.CIHGHJPKPKC(KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG, (uint)KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG.BBIPLPPPFFN.PLOJGEPEHHL);
				CJBBINCAKED.Add(new AHOOONNNION
				{
					LIIAEDJDEMG = KCKNJPGCGPO.get_Item(JFDBEBMJNEE),
					CCFNJIAIHMB = KCKNJPGCGPO.get_Item(JFDBEBMJNEE).LIIAEDJDEMG.BBIPLPPPFFN.PLOJGEPEHHL
				});
				OCCNNAJJMNA();
				JLLMAJENLAN();
				LANJDBILDOJ.CHMBEHKCGJE(CJBBINCAKED.Count - 1);
			}
		}
	}

	public void HHCIDDBCMDP(GLCNKGFBKEO OGDJMLEPNMA, bool LAPECPONGPF)
	{
		if (COHFACDIPJB == null || OGDJMLEPNMA < GLCNKGFBKEO.Bag || (int)OGDJMLEPNMA >= EFIECHMBJED.Count)
		{
			return;
		}
		NNEIBPHJNIO(OGDJMLEPNMA);
		bool bKEAAPFAMKI = HFBKBGCNFLJ();
		uint fILEGIMMGKF = COHFACDIPJB.FILEGIMMGKF;
		KCKNJPGCGPO = OHFADAILEEE(BGDHEPHDNLE(OGDJMLEPNMA), fILEGIMMGKF);
		if (LAPECPONGPF && (FCLFPJHFNFN != 0L || BEEGGOFLLEI >= 0))
		{
			AONHJCJCOAP = DBCNAGALOJM();
			LENDFEDFEMI = null;
			if (FHPDJDOEHLG)
			{
				AGMMGIDOKCD(AONHJCJCOAP);
			}
			else if (AONHJCJCOAP >= 0)
			{
				LKKJDEKEKMJ(AONHJCJCOAP);
			}
			else
			{
				KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopSell);
			}
			JLLMAJENLAN();
		}
		else
		{
			AONHJCJCOAP = -1;
			LENDFEDFEMI = null;
			KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.ShopBuy);
			JLLMAJENLAN();
		}
		GOKCIOFKOPM(bKEAAPFAMKI);
		ADBMGFNJBDA();
		if (LAPECPONGPF && AONHJCJCOAP >= 0)
		{
			ALADPMBFPGD();
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		IPOJGNKPFHI CS_0024_003C_003E8__locals42 = new IPOJGNKPFHI();
		CS_0024_003C_003E8__locals42._003C_003E4__this = this;
		CS_0024_003C_003E8__locals42.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals42.index < 0 || CS_0024_003C_003E8__locals42.index >= KCKNJPGCGPO.Count)
		{
			return;
		}
		CS_0024_003C_003E8__locals42.data = OIAPNLFMIFI.DMLAAAJAFLL as CKCFMAAMCKC;
		if (CS_0024_003C_003E8__locals42.data == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals42.data.BBKIHALEINE(KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals42.index));
		if (FHPDJDOEHLG)
		{
			uint NADOJKECFLI = 0u;
			bool flag = LGHEHHLICOH(KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals42.index), out NADOJKECFLI);
			CS_0024_003C_003E8__locals42.data.NHLDJLPAAAP(flag);
			if (flag && KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals42.index).LIIAEDJDEMG != null && KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals42.index).LIIAEDJDEMG.BBIPLPPPFFN != null)
			{
				CS_0024_003C_003E8__locals42.data.CIHGHJPKPKC(KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals42.index).LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG, NADOJKECFLI);
			}
			ScrollRect dGDEAALIDFK = DGCPPIEOFKP.CMDGJDNFBFF()?.JCDPLPCPPDA;
			CS_0024_003C_003E8__locals42.data.BLIEONLPDPM((CKCFMAAMCKC o) =>
			{
				CS_0024_003C_003E8__locals42._003C_003E4__this.CFLNDJAFLFL(CS_0024_003C_003E8__locals42.index, CS_0024_003C_003E8__locals42.data, 1, OFKKMIJHCNA: true);
			});
			CS_0024_003C_003E8__locals42.data.OEONKKKHGHF((int step) =>
			{
				CS_0024_003C_003E8__locals42._003C_003E4__this.CFLNDJAFLFL(CS_0024_003C_003E8__locals42.index, CS_0024_003C_003E8__locals42.data, step, OFKKMIJHCNA: false);
			}, dGDEAALIDFK);
			return;
		}
		CS_0024_003C_003E8__locals42.data.OEONKKKHGHF(null, null);
		CS_0024_003C_003E8__locals42.data.NHLDJLPAAAP(CS_0024_003C_003E8__locals42.index == AONHJCJCOAP);
		if (CS_0024_003C_003E8__locals42.index == AONHJCJCOAP)
		{
			LENDFEDFEMI = CS_0024_003C_003E8__locals42.data;
		}
		CS_0024_003C_003E8__locals42.data.BLIEONLPDPM((CKCFMAAMCKC o) =>
		{
			if (CS_0024_003C_003E8__locals42._003C_003E4__this.KCKNJPGCGPO.get_Item(CS_0024_003C_003E8__locals42.index).FEIOFEHJEAA)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2010023));
			}
			else
			{
				if (CS_0024_003C_003E8__locals42._003C_003E4__this.AONHJCJCOAP != CS_0024_003C_003E8__locals42.index)
				{
					CS_0024_003C_003E8__locals42._003C_003E4__this.BOEPOFCFIDH = 1u;
				}
				CS_0024_003C_003E8__locals42._003C_003E4__this.AONHJCJCOAP = CS_0024_003C_003E8__locals42.index;
				CS_0024_003C_003E8__locals42._003C_003E4__this.LENDFEDFEMI?.NHLDJLPAAAP(HKFCBABODJJ: false);
				CS_0024_003C_003E8__locals42._003C_003E4__this.LENDFEDFEMI = CS_0024_003C_003E8__locals42.data;
				CS_0024_003C_003E8__locals42._003C_003E4__this.LENDFEDFEMI?.NHLDJLPAAAP(HKFCBABODJJ: true);
				CS_0024_003C_003E8__locals42._003C_003E4__this.LKKJDEKEKMJ(CS_0024_003C_003E8__locals42._003C_003E4__this.AONHJCJCOAP);
				CS_0024_003C_003E8__locals42._003C_003E4__this.JLLMAJENLAN();
			}
		});
	}

	[CompilerGenerated]
	private void PHJKODADEFL(GameObject BPHHALPPCME)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		if (FHPDJDOEHLG)
		{
			if (CJBBINCAKED.Count == 0)
			{
				return;
			}
			uint num = MHJIIPMGNOD.EFLHGEEMCOH();
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById == null)
			{
				return;
			}
			MessageBox.IDEHOODMEJI(NNGGLHJPPPL, HOMJKCMHFCE.OEFJKLGKDEC(2010030, FFBIJCBNAII + dataById.MOLMKCBPIAH.EFBNCCHMFCE), () =>
			{
				List<MHJIIPMGNOD.EDHILMPLMFF> list = new List<MHJIIPMGNOD.EDHILMPLMFF>();
				for (int i = 0; i < CJBBINCAKED.Count; i++)
				{
					if (CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
					{
						list.Add(new MHJIIPMGNOD.EDHILMPLMFF
						{
							PAPJDGEPNMB = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.PAPJDGEPNMB,
							EBPECFDFKJL = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
							DJAICNKPIGO = CJBBINCAKED.get_Item(i).LIIAEDJDEMG.DJAICNKPIGO,
							CCFNJIAIHMB = (uint)CJBBINCAKED.get_Item(i).CCFNJIAIHMB
						});
					}
				}
				AFIJLFEJIAP.FPDNDOMGIBL(list, (int FBALCCPOKGO) =>
				{
					if (FBALCCPOKGO == -1000001)
					{
						Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
						GGGAHHEKEAG();
						Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)FFBIJCBNAII);
					}
				});
			}, null, GAMGJNIMBJF: true);
			return;
		}
		DJKNAHJJCIA CS_0024_003C_003E8__locals15 = new DJKNAHJJCIA();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (AONHJCJCOAP < 0 || AONHJCJCOAP >= KCKNJPGCGPO.Count || BOEPOFCFIDH == 0)
		{
			return;
		}
		uint num2 = MHJIIPMGNOD.EFLHGEEMCOH();
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
		if (dataById2 == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals15.sellSlot = KCKNJPGCGPO.get_Item(AONHJCJCOAP);
		if (CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG == null || CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN == null || CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			LoggerHelper.Error($"sell idx {AONHJCJCOAP} can not be null");
			return;
		}
		uint num3 = AFIJLFEJIAP.COBDJMDLOJK(CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN);
		CS_0024_003C_003E8__locals15.totalPrice = num3 * BOEPOFCFIDH;
		MessageBox.IDEHOODMEJI(FCCKECFHKCF, HOMJKCMHFCE.OEFJKLGKDEC(2010030, CS_0024_003C_003E8__locals15.totalPrice + dataById2.MOLMKCBPIAH.EFBNCCHMFCE), () =>
		{
			List<MHJIIPMGNOD.EDHILMPLMFF> bLBAOLKJKLI = new List<MHJIIPMGNOD.EDHILMPLMFF>
			{
				new MHJIIPMGNOD.EDHILMPLMFF
				{
					PAPJDGEPNMB = CS_0024_003C_003E8__locals15.sellSlot.PAPJDGEPNMB,
					EBPECFDFKJL = CS_0024_003C_003E8__locals15.sellSlot.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG,
					DJAICNKPIGO = CS_0024_003C_003E8__locals15.sellSlot.DJAICNKPIGO,
					CCFNJIAIHMB = CS_0024_003C_003E8__locals15._003C_003E4__this.BOEPOFCFIDH
				}
			};
			CS_0024_003C_003E8__locals15._003C_003E4__this.AFIJLFEJIAP.FPDNDOMGIBL(bLBAOLKJKLI, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
					CS_0024_003C_003E8__locals15._003C_003E4__this.NHDGKJOJLMC();
					Singleton<MessageSystemEx>.Instance.SendMessage(43010u, (int)CS_0024_003C_003E8__locals15.totalPrice);
				}
			});
		}, null, GAMGJNIMBJF: true);
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (int)/*Error near IL_0009: Stack underflow*/;
		if ((int)/*Error near IL_000c: Stack underflow*/ < (int)(uint)/*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ <= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private bool HFBKBGCNFLJ()
	{
		if (AFIJLFEJIAP == null || !MFEJKJOHJME())
		{
			return false;
		}
		HJIDLMLOJGF pAPJDGEPNMB = BGDHEPHDNLE(CMGMHNNINOB);
		bool flag = DHADICIPFFA(AFIJLFEJIAP.AKKJDHMIBKJ(pAPJDGEPNMB, 0u));
		KGNMKEDOBIM.KJKHOEOBEPE(flag);
		EPMPLPGCNAN.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			return false;
		}
		bool flag2 = COHFACDIPJB == null || COHFACDIPJB.FILEGIMMGKF == 0;
		foreach (KeyValuePair<uint, GILJBOABHEI> item in OKNFAMEKGGH)
		{
			GILJBOABHEI value = item.Value;
			if (value == null)
			{
				continue;
			}
			if (item.Key == 0)
			{
				value.AGHHMENBCAK(IDJOLHPECMD: true);
				continue;
			}
			List<MHJIIPMGNOD.LMHMGKHOFLP> list = AFIJLFEJIAP.AKKJDHMIBKJ(pAPJDGEPNMB, item.Key);
			bool flag3 = list != null && list.Count > 0;
			value.AGHHMENBCAK(flag3);
			if (flag3 && COHFACDIPJB != null && COHFACDIPJB.FILEGIMMGKF == item.Key)
			{
				flag2 = true;
			}
		}
		if (!flag2 && OKNFAMEKGGH.TryGetValue(0u, out var value2) && value2 != null)
		{
			COHFACDIPJB?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			value2.OCJHPGDFPFE(AEGBDPPNNHC: true);
			COHFACDIPJB = value2;
			HFGHOEOFEME(0u);
		}
		return true;
	}

	private List<MHJIIPMGNOD.LMHMGKHOFLP> PDNPHIOLJNC()
	{
		List<MHJIIPMGNOD.LMHMGKHOFLP> list = new List<MHJIIPMGNOD.LMHMGKHOFLP>();
		OEDMOMPGHHL(HJIDLMLOJGF.Bag, list);
		OEDMOMPGHHL(HJIDLMLOJGF.Repo, list);
		OEDMOMPGHHL(HJIDLMLOJGF.AttachmentRepo, list);
		return list;
	}

	private void BCJDPNAHBJK(ulong EBPECFDFKJL, uint CCFNJIAIHMB)
	{
		int num = -1;
		for (int i = 0; i < KCKNJPGCGPO.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = KCKNJPGCGPO.get_Item(i).LIIAEDJDEMG?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == EBPECFDFKJL)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && DGCPPIEOFKP.LKJODPPBHEN(num)?.DMLAAAJAFLL is CKCFMAAMCKC cKCFMAAMCKC)
		{
			cKCFMAAMCKC.NHLDJLPAAAP(CCFNJIAIHMB != 0);
			cKCFMAAMCKC.CIHGHJPKPKC(EBPECFDFKJL, CCFNJIAIHMB);
		}
	}
}
