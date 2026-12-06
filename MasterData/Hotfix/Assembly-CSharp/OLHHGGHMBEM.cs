using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarKov.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLHHGGHMBEM : LBCIOAKBDAJ
{
	private sealed class AKKMBBLBHGB
	{
		private readonly UIInputKeyRow_PC EJOIIHKHKDB;

		private int HGLJGJPPHAF;

		public void AGHHMENBCAK(bool IDJOLHPECMD)
		{
			EJOIIHKHKDB.transform.KJKHOEOBEPE(IDJOLHPECMD);
		}

		public void IJOOLGGMGEA(bool AKJFLNJEBCF)
		{
			int num = (AKJFLNJEBCF ? 2002033 : 2002033);
			if (HGLJGJPPHAF != num)
			{
				HGLJGJPPHAF = num;
				EJOIIHKHKDB.LOBOGPEJPIN(new List<InputKeyToken>
				{
					new InputKeyToken
					{
						type = EDBCJCMPAHC.Key,
						text = "L"
					},
					new InputKeyToken
					{
						type = EDBCJCMPAHC.I18n,
						hintId = num
					}
				});
			}
		}

		public static AKKMBBLBHGB CPHAJOBJLKL(UIInputKeyRow_PC MBGNAOPMGKG)
		{
			if (!(MBGNAOPMGKG != null))
			{
				return null;
			}
			return new AKKMBBLBHGB(MBGNAOPMGKG);
		}

		private AKKMBBLBHGB(UIInputKeyRow_PC MBGNAOPMGKG)
		{
			EJOIIHKHKDB = MBGNAOPMGKG;
		}
	}

	[CompilerGenerated]
	private sealed class MKNICCACEPO
	{
		public KBJEBDBCNOF useItem;

		public OLHHGGHMBEM _003C_003E4__this;

		public MKNICCACEPO()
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
	private sealed class HHCOIHOAFOA
	{
		public HIHIFAFGBPG quickSlotItemData;

		public MKNICCACEPO CS_0024_003C_003E8__locals1;

		public HHCOIHOAFOA()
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

		internal void CFNGEHHDDEP()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.AFMAMOKHDAP(quickSlotItemData, CS_0024_003C_003E8__locals1.useItem);
		}
	}

	[CompilerGenerated]
	private sealed class GHLLKINPBLG
	{
		public int quickSlotIndex;

		public MKNICCACEPO CS_0024_003C_003E8__locals2;

		internal void DLAJEIEKPPE()
		{
			CS_0024_003C_003E8__locals2._003C_003E4__this.BPKIHJBDBLK?.CPMFFJBHONB(new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
				DMPHBCMIKDG = quickSlotIndex
			});
		}

		public GHLLKINPBLG()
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
	private sealed class OLOFNNDGCCD
	{
		public OLHHGGHMBEM _003C_003E4__this;

		public RectTransform sourceRect;

		public HIHIFAFGBPG itemData;

		internal void GIENPMHFNBA()
		{
			_003C_003E4__this.BPKIHJBDBLK.NGFBHKFCGMM(sourceRect);
			_003C_003E4__this.BPKIHJBDBLK.JFCKMCMPJAO(itemData, AEMMAGNNCEO.QuickBar, sourceRect, OOJHJOOEOGN.HLJCNGGINLH(itemData), itemData.JFDBEBMJNEE);
		}

		public OLOFNNDGCCD()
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

		internal void GAOFDHHCHCO()
		{
			_003C_003E4__this.BPKIHJBDBLK.NHIALCOCIDK(AEMMAGNNCEO.QuickBar, itemData.JFDBEBMJNEE);
		}
	}

	private Transform OKEBONGAANA;

	private Transform HFIEIBHIFIA;

	private RectTransform BOCGJOPIOLC;

	private Transform OAAHEEPDHDN;

	private bool JKBDKFGNPAB;

	private readonly List<RectTransform> LDIJHELNKGL = new List<RectTransform>(3);

	private readonly List<KBJEBDBCNOF> FBNKCBOKPJB = new List<KBJEBDBCNOF>(3);

	private bool FDIIEIFKBLE;

	private readonly List<AMGPMBCLBIO> JOOKDAMBOOM = new List<AMGPMBCLBIO>(3);

	private readonly global::EFNCAHNIPPE<int> HJJIIMDCFLE;

	private readonly JJDOKEJBKHO BPKIHJBDBLK;

	private AKKMBBLBHGB LIGGOMCCBPN;

	private AKKMBBLBHGB AGDNLMLDJIL;

	private AKKMBBLBHGB OMKIAJHJMKP;

	private AKKMBBLBHGB GILJAFJJHFD;

	private AKKMBBLBHGB PIPCONPGJCK;

	private AKKMBBLBHGB HBPOPHHDOAO;

	private AKKMBBLBHGB LFDAEICMNFM;

	private AKKMBBLBHGB GGFJEAOMHNE;

	private JOOEKACNCKL FCIDMENBBBO;

	private Transform OKNNABKBPHL;

	private DBOPJKKBMED ILPIBHPBICD;

	private GFMPHBLPNAD FFDDLDLNHIK;

	private CanvasGroup PAHFDDAFEGE;

	private AJKNCHEJGEA OPGPMHBJFHM;

	private string AEKKCLLDCPI = "Assets/_UI/UIRes/Sprites/ES/PlayerDetails/Img_ESPlayerDetailsPanel_IItem.png";

	private string CJJKGMOGBDM = "Assets/_UI/UIRes/Sprites/ES/PlayerDetails/Img_ESPlayerDetailsPanel_Logo1.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public ScrollListChild BIJEGFPKCGO;

	public ScrollListChild JGFHKAIIBFH;

	public LuaBindingNew HJGHAKKNEHB;

	private Text JABNHGDEKLC;

	private SmoothMask ANOKBIIACAP;

	private ScrollListChild DGLEEOPAADL;

	public Animator DOIPIKAMMPP;

	private Animator DLJADIMLBEO;

	public ScrollListChild AIADMCNOJME;

	public ScrollListChild CGCGKPOLJKK;

	private Text MEIKFJFOLIB;

	private Image NBGOJACFHHD;

	private ScrollListChild IJDOPLIOHKM;

	public ScrollListChild NALMFCKAJIG;

	private UIInputKeyRow_PC NBLAFDHJLKH;

	private UIInputKeyRow_PC GKJHDNCFHBE;

	private UIInputKeyRow_PC AKLACKBMIHL;

	private UIInputKeyRow_PC PCENLEDGFDK;

	private UIInputKeyRow_PC OPAMCJEHEGM;

	private UIInputKeyRow_PC GLCFBCMBNBC;

	private UIInputKeyRow_PC AKPPOPPLMPI;

	private UIInputKeyRow_PC LIHALOKALOF;

	private ScrollListChild CINDIBKIAML;

	private ScrollListChild JCADIJLPACL;

	private ScrollListChild LJGIDLKCEED;

	private ScrollListChild BBDKPPPGAMO;

	private ScrollListChild HPEDNBEINEG;

	private GFButton HNKCBFJHELO;

	[CompilerGenerated]
	private void PNIJONGNMFD(object NAPOICNDPCB)
	{
		OPGPMHBJFHM = null;
		if (DLJADIMLBEO != null)
		{
			DLJADIMLBEO.SetTrigger("Disabled");
		}
	}

	public bool DDODOEDNJNH(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int JHEDMNCMIJJ)
	{
		if (DGLEEOPAADL == null)
		{
			JHEDMNCMIJJ = -1;
			return false;
		}
		for (int i = 0; i < LDIJHELNKGL.Count; i++)
		{
			RectTransform rectTransform = LDIJHELNKGL.get_Item(i);
			if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, HOCCILHDMBC, PKONBMECNDM))
			{
				JHEDMNCMIJJ = i;
				return true;
			}
		}
		JHEDMNCMIJJ = -1;
		return false;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!IDJOLHPECMD)
		{
			NEEDCEGDPKF();
			FOOOLPIBEPI();
			EMIMBNMAOFP();
		}
	}

	public OLHHGGHMBEM(Transform IIHMKDNGOAA, JJDOKEJBKHO NENGOOHEDMN = null)
	{
		BPKIHJBDBLK = NENGOOHEDMN;
		HJJIIMDCFLE = new global::EFNCAHNIPPE<int>(() => FNKNLBNHOAO.HGOOFJBILMJ.DoubleClickInterval);
		CABFAEFNFJI(IIHMKDNGOAA);
		BHFJEOOGDDK.BFBIGBECFIO.BKLNOBHICGJ(GEOAJOMMMJO);
		BHFJEOOGDDK.GAANNDBMILB.BKLNOBHICGJ(ALKBFEFPAMP);
		BHFJEOOGDDK.PEMFMLEEJDL.BKLNOBHICGJ(MKDJFBHKKOP);
		AIHNNGAAMKE();
		JIEDMGMECBB();
		NGPMEFHKKFF();
		PAHFDDAFEGE = ((IIOABMACGMK != null) ? IIOABMACGMK.GetComponent<CanvasGroup>() : null);
		FOOOLPIBEPI();
		JFPGHDIFFNE();
	}

	public ScrollListChild OMJGJEDOJBC()
	{
		return JCADIJLPACL;
	}

	public DBOPJKKBMED BGDIOPMHLHO()
	{
		if (ILPIBHPBICD != null)
		{
			ScrollListChild bBDKPPPGAMO = BBDKPPPGAMO;
			if ((object)bBDKPPPGAMO != null)
			{
				bBDKPPPGAMO.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			return ILPIBHPBICD;
		}
		if (BBDKPPPGAMO == null)
		{
			return null;
		}
		BBDKPPPGAMO.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		BBDKPPPGAMO.PNIJEOPHBEE();
		Transform transform = BBDKPPPGAMO.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		if (transform.GetComponent<LuaBindingNew>() == null)
		{
			BBDKPPPGAMO.HPHCNHJIOMP(transform);
			return null;
		}
		ILPIBHPBICD = new DBOPJKKBMED(transform);
		ILPIBHPBICD.AGHHMENBCAK(IDJOLHPECMD: false);
		return ILPIBHPBICD;
	}

	private void MEMBNNDCMKF(KBJEBDBCNOF HFICFLBNNFB)
	{
		BPKIHJBDBLK?.NGFBHKFCGMM(FGHCONBLPKH(HFICFLBNNFB));
	}

	public void NEEDCEGDPKF()
	{
		MONIIICMEDE(KGLHBNLBMMA: false);
		if (BOCGJOPIOLC != null)
		{
			if (OAAHEEPDHDN != null && BOCGJOPIOLC.parent != OAAHEEPDHDN)
			{
				BOCGJOPIOLC.SetParent(OAAHEEPDHDN, worldPositionStays: false);
			}
			BOCGJOPIOLC.anchoredPosition = Vector2.zero;
			BOCGJOPIOLC.localScale = Vector3.one;
			BOCGJOPIOLC.localRotation = Quaternion.identity;
		}
	}

	private void JIEDMGMECBB()
	{
		LIGGOMCCBPN = AKKMBBLBHGB.CPHAJOBJLKL(NBLAFDHJLKH);
		GGFJEAOMHNE = AKKMBBLBHGB.CPHAJOBJLKL(LIHALOKALOF);
		AGDNLMLDJIL = AKKMBBLBHGB.CPHAJOBJLKL(GKJHDNCFHBE);
		OMKIAJHJMKP = AKKMBBLBHGB.CPHAJOBJLKL(AKLACKBMIHL);
		GILJAFJJHFD = AKKMBBLBHGB.CPHAJOBJLKL(PCENLEDGFDK);
		PIPCONPGJCK = AKKMBBLBHGB.CPHAJOBJLKL(OPAMCJEHEGM);
		HBPOPHHDOAO = AKKMBBLBHGB.CPHAJOBJLKL(GLCFBCMBNBC);
		LFDAEICMNFM = AKKMBBLBHGB.CPHAJOBJLKL(AKPPOPPLMPI);
	}

	public ScrollListChild BLKNJKKFIKC()
	{
		return LJGIDLKCEED;
	}

	public void HOKKDJGNIJM()
	{
		if (!(OKNNABKBPHL == null) && OKNNABKBPHL.gameObject.activeInHierarchy)
		{
			MPKDADAKMED();
		}
	}

	private void ALKBFEFPAMP(IFMPPNOEGIK CHKEMPKIOCP, int NAPOICNDPCB, MEIPFEEBMBE FIAHIOAONHF)
	{
		if (CHKEMPKIOCP == IFMPPNOEGIK.Backpack)
		{
			MKDJFBHKKOP();
		}
	}

	public void MHEEICBDOEE()
	{
		OPGPMHBJFHM?.OFCHJEBIIKP();
		OPGPMHBJFHM = null;
		GOHPOKIEFHP();
		NEEDCEGDPKF();
		FOOOLPIBEPI();
		EMIMBNMAOFP();
		FCIDMENBBBO?.MHEEICBDOEE();
		FCIDMENBBBO = null;
		OKNNABKBPHL = null;
		KLLALMPGBGK();
		LDIJHELNKGL.Clear();
		BHFJEOOGDDK.BFBIGBECFIO.MODICEEOPPK(GEOAJOMMMJO);
		BHFJEOOGDDK.GAANNDBMILB.MODICEEOPPK(ALKBFEFPAMP);
		BHFJEOOGDDK.PEMFMLEEJDL.MODICEEOPPK(MKDJFBHKKOP);
	}

	public void FOOOLPIBEPI()
	{
		NIEFPLENLKP(ALHKKCKKECL.KCACOICILOO);
	}

	public RectTransform NFMAEKGOEBD(int JHEDMNCMIJJ)
	{
		if (DGLEEOPAADL == null)
		{
			return null;
		}
		if (JHEDMNCMIJJ < 0 || JHEDMNCMIJJ >= LDIJHELNKGL.Count)
		{
			return null;
		}
		return LDIJHELNKGL.get_Item(JHEDMNCMIJJ);
	}

	public void PFEANEFDDHM(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK < FBNKCBOKPJB.Count)
		{
			FBNKCBOKPJB.get_Item(MFKPKHGPOCK).FKFJOBOHJKF();
		}
	}

	public void OCIOPBIHBHH(bool DOPNDNCHIAB)
	{
		if (PAHFDDAFEGE != null)
		{
			PAHFDDAFEGE.interactable = DOPNDNCHIAB;
		}
	}

	private static RectTransform FGHCONBLPKH(KBJEBDBCNOF HFICFLBNNFB)
	{
		return HFICFLBNNFB?.ELBHMEOONGG() as RectTransform;
	}

	private void GEOAJOMMMJO()
	{
		if (DGLEEOPAADL == null)
		{
			return;
		}
		KLLALMPGBGK();
		List<HIHIFAFGBPG> list = JCFBEKBMEJI.AFHDFIAFOOI.BFGKPJFFPDE();
		if (list == null || list.Count == 0)
		{
			DGLEEOPAADL.PNIJEOPHBEE();
			LDIJHELNKGL.Clear();
			return;
		}
		DGLEEOPAADL.PNIJEOPHBEE();
		LDIJHELNKGL.Clear();
		List<AMGPMBCLBIO> list2 = new List<AMGPMBCLBIO>();
		list2.Add(AMGPMBCLBIO.QuickBar1);
		list2.Add(AMGPMBCLBIO.QuickBar2);
		list2.Add(AMGPMBCLBIO.QuickBar3);
		list2.Add(AMGPMBCLBIO.QuickBar4);
		list2.Add(AMGPMBCLBIO.QuickBar5);
		list2.Add(AMGPMBCLBIO.QuickBar6);
		for (int i = 0; i < list.Count; i++)
		{
			MKNICCACEPO mKNICCACEPO = new MKNICCACEPO();
			mKNICCACEPO._003C_003E4__this = this;
			HIHIFAFGBPG quickSlotItemData = list.get_Item(i);
			Transform transform = DGLEEOPAADL.JBJILGPFMHJ();
			LDIJHELNKGL.Add(transform as RectTransform);
			mKNICCACEPO.useItem = new KBJEBDBCNOF(transform);
			FBNKCBOKPJB.Add(mKNICCACEPO.useItem);
			if (quickSlotItemData.AFFJPPPMDLD && quickSlotItemData.KOKKEMABOMA != 0)
			{
				HHCOIHOAFOA CS_0024_003C_003E8__locals20 = new HHCOIHOAFOA();
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = mKNICCACEPO;
				CS_0024_003C_003E8__locals20.quickSlotItemData = quickSlotItemData;
				CS_0024_003C_003E8__locals20.quickSlotItemData.JFDBEBMJNEE = i;
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.useItem.MBKJMCHIMMD(CS_0024_003C_003E8__locals20.quickSlotItemData.KOKKEMABOMA, JCFBEKBMEJI.AFHDFIAFOOI.PJKJMPEHPGH(CS_0024_003C_003E8__locals20.quickSlotItemData.KOKKEMABOMA));
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.useItem.HBACGGGLJHI(() =>
				{
					CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.AFMAMOKHDAP(CS_0024_003C_003E8__locals20.quickSlotItemData, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.useItem);
				});
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.useItem.HEOPIBHGAOA();
				BPKIHJBDBLK?.JENPDMDOILB(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.useItem, CS_0024_003C_003E8__locals20.quickSlotItemData, AEMMAGNNCEO.QuickBar, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.useItem.HPEFPJAPHLK, i);
			}
			else
			{
				GHLLKINPBLG CS_0024_003C_003E8__locals22 = new GHLLKINPBLG();
				CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2 = mKNICCACEPO;
				CS_0024_003C_003E8__locals22.quickSlotIndex = i;
				CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2.useItem.MBKJMCHIMMD(0u);
				CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2.useItem.HBACGGGLJHI(() =>
				{
					CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2._003C_003E4__this.BPKIHJBDBLK?.CPMFFJBHONB(new EKOFJMJNECE
					{
						ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
						DMPHBCMIKDG = CS_0024_003C_003E8__locals22.quickSlotIndex
					});
				});
				CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2.useItem.HEOPIBHGAOA();
			}
			mKNICCACEPO.useItem.OIFCJHBNCPH(!FDIIEIFKBLE);
			if (i < 0 || i >= list2.Count)
			{
				mKNICCACEPO.useItem.NONDEAEKNPH(string.Empty);
				continue;
			}
			DMAIBPDOCDD.LCCKJLDEKND.MFLKIGNCGGK(list2.get_Item(i), mKNICCACEPO.useItem.OHDMAJGCOJG);
			JOOKDAMBOOM.Add(list2.get_Item(i));
		}
	}

	public void MONIIICMEDE(bool KGLHBNLBMMA)
	{
		JKBDKFGNPAB = KGLHBNLBMMA && BOCGJOPIOLC != null;
		if (BOCGJOPIOLC != null)
		{
			BOCGJOPIOLC.gameObject.SetActive(JKBDKFGNPAB);
		}
	}

	private void NGPMEFHKKFF()
	{
		if (!(CINDIBKIAML == null))
		{
			CINDIBKIAML.PNIJEOPHBEE();
			Transform transform = CINDIBKIAML.JBJILGPFMHJ();
			if (!(transform == null))
			{
				OKNNABKBPHL = transform;
				FCIDMENBBBO = new JOOEKACNCKL(transform);
				EMIMBNMAOFP();
			}
		}
	}

	public void JFPGHDIFFNE()
	{
		ILPIBHPBICD?.FJEBIHJCAPD();
		ILPIBHPBICD?.AGHHMENBCAK(IDJOLHPECMD: false);
		FFDDLDLNHIK?.JJFNHJMLEFM(CKDOBLMCFHD: true);
		FFDDLDLNHIK?.AGHHMENBCAK(IDJOLHPECMD: false);
		ScrollListChild bBDKPPPGAMO = BBDKPPPGAMO;
		if ((object)bBDKPPPGAMO != null)
		{
			bBDKPPPGAMO.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		ScrollListChild hPEDNBEINEG = HPEDNBEINEG;
		if ((object)hPEDNBEINEG != null)
		{
			hPEDNBEINEG.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		OCIOPBIHBHH(DOPNDNCHIAB: true);
	}

	public void BGAKLKFDACP()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII?.MFIOGNJJLCB == null)
		{
			return;
		}
		float num = nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.Hp);
		float num2 = nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.MaxHp);
		JABNHGDEKLC.text = num + "/" + num2;
		DLJADIMLBEO.Rebind();
		DLJADIMLBEO.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		DLJADIMLBEO.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		OPGPMHBJFHM?.OFCHJEBIIKP();
		OPGPMHBJFHM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object NAPOICNDPCB) =>
		{
			OPGPMHBJFHM = null;
			if (DLJADIMLBEO != null)
			{
				DLJADIMLBEO.SetTrigger("Disabled");
			}
		});
	}

	public int BKNHLMNJNBH()
	{
		return LDIJHELNKGL.Count;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		JGFHKAIIBFH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Mobile");
		HJGHAKKNEHB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mRightTempBox");
		JABNHGDEKLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hp");
		ANOKBIIACAP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSmoothMask_Hp");
		DGLEEOPAADL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChildQuickSlot");
		DOIPIKAMMPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("Animator_PackageItem");
		DLJADIMLBEO = EBPOFLJGDIC.GMBACJEEACH<Animator>("Animator_Icon");
		AIADMCNOJME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_WeaponItemDetail");
		CGCGKPOLJKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_NormalItemDetail");
		MEIKFJFOLIB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TempBagTitle");
		NBGOJACFHHD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TempBagTitleIcon");
		IJDOPLIOHKM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Discard");
		NALMFCKAJIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Bref");
		NBLAFDHJLKH = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_Transfer");
		GKJHDNCFHBE = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_Split");
		AKLACKBMIHL = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_Discard");
		PCENLEDGFDK = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_LockAll");
		OPAMCJEHEGM = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_Lock");
		LIHALOKALOF = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_ClickTransfer");
		GLCFBCMBNBC = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_TransferAll");
		AKPPOPPLMPI = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mPCKey_CloseItemDetail");
		CINDIBKIAML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PCHoverTip");
		JCADIJLPACL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TransLock");
		LJGIDLKCEED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RightOnlyItem");
		BBDKPPPGAMO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PuzzleWeightTempBox");
		HPEDNBEINEG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PuzzleItemTempBox");
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sort");
	}

	public void AFFJALEKGPP()
	{
		GEOAJOMMMJO();
	}

	public void EMIMBNMAOFP()
	{
		FCIDMENBBBO?.AGHHMENBCAK(IDJOLHPECMD: false);
		Transform oKNNABKBPHL = OKNNABKBPHL;
		if ((object)oKNNABKBPHL != null)
		{
			oKNNABKBPHL.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void PMDMFAIMKBK(HIHIFAFGBPG OEDJAIAEONJ, RectTransform GOPJEDPDFCE)
	{
		if (FCIDMENBBBO == null || GOPJEDPDFCE == null || !OEDJAIAEONJ.AFFJPPPMDLD)
		{
			EMIMBNMAOFP();
			return;
		}
		CINDIBKIAML?.transform.SetAsLastSibling();
		FCIDMENBBBO.AGBIEHDPONB(OEDJAIAEONJ);
		MPKDADAKMED();
		FCIDMENBBBO.AGHHMENBCAK(IDJOLHPECMD: true);
	}

	private void KLLALMPGBGK()
	{
		HJJIIMDCFLE.GEGFIMKCJML();
		for (int i = 0; i < FBNKCBOKPJB.Count; i++)
		{
			if (i < JOOKDAMBOOM.Count)
			{
				DMAIBPDOCDD.LCCKJLDEKND?.PDINEENNJFO(JOOKDAMBOOM.get_Item(i), FBNKCBOKPJB.get_Item(i).OHDMAJGCOJG);
			}
			FBNKCBOKPJB.get_Item(i)?.MHEEICBDOEE();
		}
		FBNKCBOKPJB.Clear();
		JOOKDAMBOOM.Clear();
	}

	private void MPKDADAKMED()
	{
		RectTransform rectTransform = OKNNABKBPHL as RectTransform;
		RectTransform rectTransform2 = IIOABMACGMK as RectTransform;
		if (!(rectTransform == null) && !(rectTransform2 == null) && RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform2, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var worldPoint))
		{
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.position = worldPoint;
			rectTransform.localPosition += ((rectTransform.localPosition.x < 0f) ? new Vector3(210f, 0f, 0f) : new Vector3(-160f, 0f, 0f));
			rectTransform.localPosition += ((rectTransform.localPosition.y < 0f) ? new Vector3(0f, 60f, 0f) : new Vector3(0f, -40f, 0f));
		}
	}

	private void AFMAMOKHDAP(HIHIFAFGBPG OEDJAIAEONJ, KBJEBDBCNOF HFICFLBNNFB)
	{
		OLOFNNDGCCD CS_0024_003C_003E8__locals15 = new OLOFNNDGCCD();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.itemData = OEDJAIAEONJ;
		if (!CS_0024_003C_003E8__locals15.itemData.AFFJPPPMDLD || BPKIHJBDBLK == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals15.sourceRect = FGHCONBLPKH(HFICFLBNNFB);
		if (!(CS_0024_003C_003E8__locals15.sourceRect == null))
		{
			HJJIIMDCFLE.CPPGAKEPPLI(CS_0024_003C_003E8__locals15.itemData.JFDBEBMJNEE, null, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.BPKIHJBDBLK.NGFBHKFCGMM(CS_0024_003C_003E8__locals15.sourceRect);
				CS_0024_003C_003E8__locals15._003C_003E4__this.BPKIHJBDBLK.JFCKMCMPJAO(CS_0024_003C_003E8__locals15.itemData, AEMMAGNNCEO.QuickBar, CS_0024_003C_003E8__locals15.sourceRect, OOJHJOOEOGN.HLJCNGGINLH(CS_0024_003C_003E8__locals15.itemData), CS_0024_003C_003E8__locals15.itemData.JFDBEBMJNEE);
			}, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.BPKIHJBDBLK.NHIALCOCIDK(AEMMAGNNCEO.QuickBar, CS_0024_003C_003E8__locals15.itemData.JFDBEBMJNEE);
			});
		}
	}

	public GFMPHBLPNAD CDOACKDAGPM()
	{
		if (FFDDLDLNHIK != null)
		{
			ScrollListChild hPEDNBEINEG = HPEDNBEINEG;
			if ((object)hPEDNBEINEG != null)
			{
				hPEDNBEINEG.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			return FFDDLDLNHIK;
		}
		if (HPEDNBEINEG == null)
		{
			return null;
		}
		HPEDNBEINEG.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		HPEDNBEINEG.PNIJEOPHBEE();
		Transform transform = HPEDNBEINEG.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		if (transform.GetComponent<LuaBindingNew>() == null)
		{
			HPEDNBEINEG.HPHCNHJIOMP(transform);
			return null;
		}
		FFDDLDLNHIK = new GFMPHBLPNAD(transform);
		FFDDLDLNHIK.AGHHMENBCAK(IDJOLHPECMD: false);
		return FFDDLDLNHIK;
	}

	public RectTransform PDEOJDGHFJG()
	{
		if (!(DGLEEOPAADL != null))
		{
			return null;
		}
		return DGLEEOPAADL.transform as RectTransform;
	}

	private void AIHNNGAAMKE()
	{
		if (IJDOPLIOHKM == null)
		{
			return;
		}
		IJDOPLIOHKM.PNIJEOPHBEE();
		HFIEIBHIFIA = IJDOPLIOHKM.JBJILGPFMHJ();
		if (HFIEIBHIFIA == null)
		{
			return;
		}
		for (int i = 0; i < HFIEIBHIFIA.childCount; i++)
		{
			Transform child = HFIEIBHIFIA.GetChild(i);
			if (child.name == "GrpL" || child.name == "GrpR")
			{
				child.gameObject.SetActive(value: false);
			}
		}
		BOCGJOPIOLC = HFIEIBHIFIA as RectTransform;
		OAAHEEPDHDN = ((BOCGJOPIOLC != null) ? BOCGJOPIOLC.parent : null);
		if (BOCGJOPIOLC != null)
		{
			BOCGJOPIOLC.anchorMin = new Vector2(0.5f, 0.5f);
			BOCGJOPIOLC.anchorMax = new Vector2(0.5f, 0.5f);
			BOCGJOPIOLC.pivot = new Vector2(0.5f, 0f);
			Graphic[] componentsInChildren = BOCGJOPIOLC.GetComponentsInChildren<Graphic>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].raycastTarget = false;
			}
		}
		NEEDCEGDPKF();
	}

	private void MKDJFBHKKOP()
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		List<HIHIFAFGBPG> list = eFCOCGGDIFI?.BFGKPJFFPDE();
		if (list != null)
		{
			for (int i = 0; i < FBNKCBOKPJB.Count && i < list.Count; i++)
			{
				FBNKCBOKPJB.get_Item(i)?.CBHNBBGNINH(eFCOCGGDIFI.PJKJMPEHPGH(list.get_Item(i).KOKKEMABOMA));
			}
		}
	}

	public void JCLJMHAELGM(bool AKCGDMPJNAA)
	{
		FDIIEIFKBLE = AKCGDMPJNAA;
		for (int i = 0; i < FBNKCBOKPJB.Count; i++)
		{
			FBNKCBOKPJB.get_Item(i)?.OIFCJHBNCPH(!FDIIEIFKBLE);
		}
	}

	public void NIEFPLENLKP(ALHKKCKKECL CPPNEEJEDKF)
	{
		if (CPPNEEJEDKF.MLHFPCCOMFM)
		{
			PIPCONPGJCK?.IJOOLGGMGEA(CPPNEEJEDKF.LHDGKEHFAFB);
		}
		GADHACHEOBF(LIGGOMCCBPN, CPPNEEJEDKF.AFGHBBMPKNC);
		GADHACHEOBF(GGFJEAOMHNE, KGLHBNLBMMA: false);
		GADHACHEOBF(OMKIAJHJMKP, CPPNEEJEDKF.HCNCFDLFEDP);
		GADHACHEOBF(PIPCONPGJCK, CPPNEEJEDKF.MLHFPCCOMFM);
		GADHACHEOBF(HBPOPHHDOAO, CPPNEEJEDKF.BGOFPJJCCLG);
		GADHACHEOBF(LFDAEICMNFM, CPPNEEJEDKF.IEALOENLAGI);
		GADHACHEOBF(AGDNLMLDJIL, CPPNEEJEDKF.IKENKALMFDG);
		GADHACHEOBF(GILJAFJJHFD, CPPNEEJEDKF.PPIGHIOLIGA);
	}

	private void GLIOMMANHFA(HIHIFAFGBPG NAPOICNDPCB, KBJEBDBCNOF FIAHIOAONHF)
	{
		BPKIHJBDBLK?.NGFBHKFCGMM(null);
	}

	public void CDFDPLMBOKD()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII?.MFIOGNJJLCB != null)
		{
			int num = nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(1001);
			int num2 = nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(3001);
			float fillAmount = ((num2 > 0) ? ((float)num / (float)num2) : 0f);
			ANOKBIIACAP.FillAmount = fillAmount;
		}
	}

	private void GOHPOKIEFHP()
	{
		OCIOPBIHBHH(DOPNDNCHIAB: true);
		ILPIBHPBICD?.MHEEICBDOEE();
		ILPIBHPBICD = null;
		FFDDLDLNHIK?.MHEEICBDOEE();
		FFDDLDLNHIK = null;
		BBDKPPPGAMO?.PNIJEOPHBEE();
		HPEDNBEINEG?.PNIJEOPHBEE();
	}

	private void GADHACHEOBF(AKKMBBLBHGB POCHGIOFHNB, bool KGLHBNLBMMA)
	{
		POCHGIOFHNB?.AGHHMENBCAK(KGLHBNLBMMA);
	}

	public GFButton FMBBAMHDODP()
	{
		return HNKCBFJHELO;
	}

	internal void IPCKPAHGACE()
	{
		HJJIIMDCFLE?.GEGFIMKCJML();
	}

	public void NLEABILDHJK(RectTransform HGKOKCAGHKB, Camera NAPOICNDPCB)
	{
		if (!(BOCGJOPIOLC == null) && !(HGKOKCAGHKB == null))
		{
			if (BOCGJOPIOLC.parent != HGKOKCAGHKB)
			{
				BOCGJOPIOLC.SetParent(HGKOKCAGHKB, worldPositionStays: false);
			}
			BOCGJOPIOLC.anchorMin = new Vector2(0.5f, 1f);
			BOCGJOPIOLC.anchorMax = new Vector2(0.5f, 1f);
			BOCGJOPIOLC.pivot = new Vector2(0.5f, 0f);
			BOCGJOPIOLC.anchoredPosition = new Vector2(0f, 0f);
			BOCGJOPIOLC.localScale = Vector3.one;
			BOCGJOPIOLC.localRotation = Quaternion.identity;
			BOCGJOPIOLC.SetAsLastSibling();
		}
	}
}
