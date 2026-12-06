using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using LogEngine;
using SuperScrollView;
using UI._3DModel.CollectionRoom;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJFPIPDILKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AODFJAEHMPC
	{
		public bool GJKJMMODDDK;

		public bool PGNKHAHKBGE;

		public LMINNHHJCFP ABMPPHLKAPF;

		public Action APOCDIBOIOH;

		public Action EMOJCKDNPPK;

		public AODFJAEHMPC()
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

	public class DEGBIGELCBN
	{
		public FADCCCMEAGF BLJJLEHIIFE;

		public OIJFLKHENML HLBEMDFFEFE;

		public bool OCPCPAPOHFG;

		public DEGBIGELCBN()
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
	private sealed class DKGFOLPALNJ
	{
		public KJFPIPDILKP _003C_003E4__this;

		public Action confirmAction;

		public Action _003C_003E9__2;

		internal void FJFFEIDJHGO(object o)
		{
			_003C_003E4__this.HLJDPGPAIGM();
			confirmAction?.Invoke();
		}

		public DKGFOLPALNJ()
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

		internal void HOINMJEHBOF(object o)
		{
			_003C_003E4__this.BENKMFNBOKJ(() =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630018));
				confirmAction?.Invoke();
			});
		}

		internal void DIKIMPMDPON()
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630018));
			confirmAction?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class NPMPLDPOIAP
	{
		public Dictionary<uint, AEALEEPCNCO> curCollectionRoomIds;

		public KJFPIPDILKP _003C_003E4__this;

		public Action callback;

		internal void OOONEIJDOKC()
		{
			List<uint> list = curCollectionRoomIds.Keys.ToList();
			_003C_003E4__this.KKDNCMHLFEF = list;
			Singleton<OCOKBDONLOK>.Instance.MGKFJKIMBJO(list);
			callback?.Invoke();
		}

		internal void OBNHONKPEKP()
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
		}

		public NPMPLDPOIAP()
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
	private sealed class MOKGEOOGGEN
	{
		public EHHOIKPPCHM setHandmadeItemData;

		public uint areaIndex;

		public uint posIndex;

		public KJFPIPDILKP _003C_003E4__this;

		internal void JMLNLKPAOCG(JKJKJPEBPNI item)
		{
			if (item != null)
			{
				if (item.GOGLPAPGJHL != null)
				{
					uint hCGPJEEKLPB = GPDKGJNAOKO.GMLPDEGJOFB(setHandmadeItemData.GCOIMLPPGIH, areaIndex, posIndex);
					Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(hCGPJEEKLPB, item.GOGLPAPGJHL.EJNJEKKMDMC);
					setHandmadeItemData.GMAKJAMBAMF();
					MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.BAIAOLBGAEM(HAGLNLAFGNA: true);
				}
				else
				{
					GPDKGJNAOKO eINHBLHMABM = item.EINHBLHMABM;
					if (eINHBLHMABM != null)
					{
						MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(eINHBLHMABM.KGKGMBEKGAO);
						uint hCGPJEEKLPB2 = GPDKGJNAOKO.GMLPDEGJOFB(setHandmadeItemData.GCOIMLPPGIH, areaIndex, posIndex);
						MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DPAFNDEMMFC(hCGPJEEKLPB2);
					}
				}
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DAICJNFOHJJ();
				_003C_003E4__this.IMGHLAAAHKD();
			}
			else
			{
				LoggerHelper.Error("替换藏品失败");
			}
		}

		public MOKGEOOGGEN()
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
	private sealed class DKOKOKBOOKG
	{
		public KJFPIPDILKP _003C_003E4__this;

		public DEGBIGELCBN wallPaperItemData;

		internal void AFEJMOONHOE(MJHJCPICCOD item)
		{
			_003C_003E4__this.PKKOLGEFLNH(item, wallPaperItemData);
		}

		public DKOKOKBOOKG()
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

	private NCIPOELKPIE OJAHKDHNNJM;

	private bool IGGCIEAEPMC;

	private LMINNHHJCFP BCEHJMCHMME;

	private List<EHHOIKPPCHM> DGALNCOEBDL;

	private FDALOFJGGKP CGEKCOOKELM;

	private uint EIPHODMKCOL;

	private List<uint> KKDNCMHLFEF;

	private bool NFKEFMKKHBF;

	private EHHOIKPPCHM AFJMDECADIA;

	private AEALEEPCNCO OBMHEJCGLKL;

	private Action JHGIJIEJKGJ;

	private Action INOMDPPDDKI;

	private bool KKBKDPLJJCG;

	private Transform CHHHGMNBCDL;

	private Animator CGOOENHOOGO;

	private MCCINGKALKF JHLPAPKEKJK;

	private bool ELMDOAJLKMH;

	private bool HJEMLJEODFO = true;

	private uint NDEKJDPPLNO;

	private AEALEEPCNCO KJHOEIDHHGC;

	private bool GIPIEKABMIK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private GFButton MJJFIFEMOPC;

	private RectTransform FNBNHGIOKLF;

	private Button MMNBFJOAKJH;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button ENGMMJLNABE;

	private Button LAIDBOCOMDI;

	private Button PIKAEGOEBAG;

	private Button CODAJENDFCE;

	private Button ECAEDALKLBM;

	private Button NMCEPHBAOHG;

	private Button ECBMEDOHPHF;

	private Button BMLMIFEDDJJ;

	private Button EIABKDCOBPP;

	private Button DLPBLDPDJGE;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform IPLLEIIMDDP;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform INENMPAJBOA;

	private RectTransform GEAPJKNGDHP;

	private Animator KNLOEPNJDIK;

	private RectTransform FPKBBHPOEKB;

	private ScrollListChild NHMKMOCOPEA;

	private RectTransform BELDFIMLLEP;

	private RectTransform ABDALNLHEPI;

	private RectTransform LCJBOPKNICI;

	private RectTransform IILAKDFPNLE;

	private RectTransform JGAMIGIBDHD;

	private RectTransform ICFLGONHGME;

	private Text ODBKPPCJABF;

	private COCGAIIMMPM AHCLHCCCGCO;

	private IDisposable HHHCPBFBAFD;

	private RectTransform JAJDCCIBJKI;

	private List<KCECPEBOANI> IIHKEDFFOMI = new List<KCECPEBOANI>();

	private KCECPEBOANI IINJEKGCPNF;

	private int AKIAOKHAPHL = -1;

	private List<DEGBIGELCBN> INHGJHFCECA = new List<DEGBIGELCBN>();

	private DEGBIGELCBN MDONDHJKLOC;

	private MJHJCPICCOD FIGHIIGAEJD;

	private uint EHMBAOGOPGH;

	private List<EHHOIKPPCHM> PHGIHMLDDHF
	{
		get
		{
			if (DGALNCOEBDL == null)
			{
				OBCHDOFBGGJ();
			}
			return DGALNCOEBDL;
		}
	}

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private Camera EACOILHKGIO
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private RectTransform EMNEACKPDJH
	{
		get
		{
			if (null == JAJDCCIBJKI)
			{
				JAJDCCIBJKI = NHMKMOCOPEA.GetComponent<RectTransform>();
			}
			return JAJDCCIBJKI;
		}
	}

	private void LJEODPELHNP(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		DKOKOKBOOKG CS_0024_003C_003E8__locals12 = new DKOKOKBOOKG();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		if (AKIAOKHAPHL != 1 || INHGJHFCECA.Count <= LMOJOLOLOCJ)
		{
			return;
		}
		FDALOFJGGKP fDALOFJGGKP = FJBGLHBOJJI.DMLAAAJAFLL as FDALOFJGGKP;
		CS_0024_003C_003E8__locals12.wallPaperItemData = INHGJHFCECA.get_Item(LMOJOLOLOCJ);
		if (fDALOFJGGKP != null)
		{
			fDALOFJGGKP.GEPCEIIKLAO(CS_0024_003C_003E8__locals12.wallPaperItemData.HLBEMDFFEFE);
			fDALOFJGGKP.DAFEIGDONAF(JMIBAFKJDJF: false);
			int num = PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + CS_0024_003C_003E8__locals12.wallPaperItemData.HLBEMDFFEFE.IHCHOJFOAAJ);
			fDALOFJGGKP.OLFBJKKJLAN(num > 0);
			fDALOFJGGKP.PPCLPDHBEPJ((MJHJCPICCOD item) =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.PKKOLGEFLNH(item, CS_0024_003C_003E8__locals12.wallPaperItemData);
			});
			fDALOFJGGKP.NKKEJDKGIKJ(JJBLGHEKMCD: false);
			fDALOFJGGKP.KAEKFEPMOGF(CS_0024_003C_003E8__locals12.wallPaperItemData.HLBEMDFFEFE.IHCHOJFOAAJ == EHMBAOGOPGH);
			if (CS_0024_003C_003E8__locals12.wallPaperItemData.HLBEMDFFEFE.IHCHOJFOAAJ == EHMBAOGOPGH)
			{
				FIGHIIGAEJD = fDALOFJGGKP;
				MDONDHJKLOC = CS_0024_003C_003E8__locals12.wallPaperItemData;
				JJGLGNBHICN(fDALOFJGGKP, CS_0024_003C_003E8__locals12.wallPaperItemData);
			}
			fDALOFJGGKP.NEKENOLFAJM(CS_0024_003C_003E8__locals12.wallPaperItemData.OCPCPAPOHFG);
			fDALOFJGGKP.MMGENNMKPJJ();
			bool jJBLGHEKMCD = CS_0024_003C_003E8__locals12.wallPaperItemData.HLBEMDFFEFE.IHCHOJFOAAJ == Singleton<OCOKBDONLOK>.Instance.KBDHOPPAJHG.OPLJIBBDCDE;
			fDALOFJGGKP.NKKEJDKGIKJ(jJBLGHEKMCD);
		}
	}

	private void MEKKNPHAJBP(bool DOPNDNCHIAB, Button ILBHDFODPJI = null)
	{
		if (DOPNDNCHIAB)
		{
			if (ILBHDFODPJI == null)
			{
				ILBHDFODPJI = NLHEFBAELJH;
			}
			HBOFFMCBFLO(KeyCode.Escape);
			CPABNECANMF(KeyCode.Escape, ILBHDFODPJI);
		}
		else
		{
			HBOFFMCBFLO(KeyCode.Escape);
		}
	}

	private void KJHPHBPJJDL()
	{
		if (MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.GGCKNHPMDEH.Count > 0)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(630017), (object BPHHALPPCME) =>
			{
				FDBDHDEJKLG();
			});
		}
		else
		{
			FDBDHDEJKLG();
		}
	}

	[CompilerGenerated]
	private void LIPBGKEMJJJ(object BPHHALPPCME)
	{
		HKEBHDBKJPB(KCDPCMEJDLF: false);
	}

	private void FNPHFBMHHAE(Vector3 GPAMMKPMLML, bool LFKBMKFDGGJ = false)
	{
		KCJJHLJBPEA(HAGLNLAFGNA: false);
		DGIBBFCONPM(MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.MGJMNLGJHDD(GPAMMKPMLML));
		if (OBMHEJCGLKL == null)
		{
			return;
		}
		int lKICMNAGGMI = -1;
		for (int i = 0; i < PHGIHMLDDHF.Count; i++)
		{
			EHHOIKPPCHM eHHOIKPPCHM = PHGIHMLDDHF.get_Item(i);
			if (eHHOIKPPCHM.GCOIMLPPGIH == OBMHEJCGLKL.MMABGJHKGAM)
			{
				AFJMDECADIA = eHHOIKPPCHM;
				lKICMNAGGMI = i;
				break;
			}
		}
		if (LFKBMKFDGGJ)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020106);
		}
		KLACMLABEDE(lKICMNAGGMI);
		ENPPKANINBB(HAGLNLAFGNA: true);
		IMGHLAAAHKD();
	}

	[CompilerGenerated]
	private void GKNEHDLANGA(GameObject PJIBLJBPEAO)
	{
		IOEGLIMLEIC(HAGLNLAFGNA: true);
	}

	public KJFPIPDILKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is AODFJAEHMPC aODFJAEHMPC)
		{
			IGGCIEAEPMC = aODFJAEHMPC.GJKJMMODDDK;
			BCEHJMCHMME = aODFJAEHMPC.ABMPPHLKAPF;
			if (BCEHJMCHMME != null)
			{
				EHMBAOGOPGH = BCEHJMCHMME.OPLJIBBDCDE;
			}
			JHGIJIEJKGJ = aODFJAEHMPC.APOCDIBOIOH;
			INOMDPPDDKI = aODFJAEHMPC.EMOJCKDNPPK;
			KKBKDPLJJCG = aODFJAEHMPC.PGNKHAHKBGE;
		}
	}

	public void IMGHLAAAHKD()
	{
		IILAKDFPNLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		JGAMIGIBDHD.KJKHOEOBEPE(AKIAOKHAPHL == 1);
		if (AKIAOKHAPHL == 0)
		{
			bool flag = PHGIHMLDDHF.Count > 0;
			BELDFIMLLEP.KJKHOEOBEPE(flag);
			ABDALNLHEPI.KJKHOEOBEPE(!flag);
			IILAKDFPNLE.KJKHOEOBEPE(CGEKCOOKELM != null);
			if (CGEKCOOKELM != null)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
				BMLMIFEDDJJ.interactable = CGEKCOOKELM.EHHOIKPPCHM.CBHNBBGNINH > 0;
				ECBMEDOHPHF.interactable = CGEKCOOKELM.EHHOIKPPCHM.CBHNBBGNINH < CGEKCOOKELM.EHHOIKPPCHM.MPHHMBBAMOB;
			}
			else
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
				ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(630015);
			}
		}
		else if (AKIAOKHAPHL == 1 && MDONDHJKLOC != null)
		{
			bool flag2 = EHMBAOGOPGH == Singleton<OCOKBDONLOK>.Instance.KBDHOPPAJHG.OPLJIBBDCDE;
			ICFLGONHGME.KJKHOEOBEPE(flag2);
			DLPBLDPDJGE.KJKHOEOBEPE(!flag2 && !MDONDHJKLOC.OCPCPAPOHFG);
			if (MDONDHJKLOC.OCPCPAPOHFG)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
				ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(630042);
			}
			else
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		bool flag3 = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.IOONADHKGLB();
		NMCEPHBAOHG.interactable = flag3;
		if (null != CGOOENHOOGO)
		{
			CGOOENHOOGO.SetBool("NewTooSave", flag3);
		}
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ELMDOAJLKMH)
		{
			JHLPAPKEKJK.HJLOFIINCIN(GPAMMKPMLML);
		}
	}

	private void EMKGKODAAAM()
	{
		FBCLGCEMDDG(BOGLNCMNGGG: false);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HLJDPGPAIGM();
	}

	private void JPJELANBFDG(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public void CCCBAKPOLPE(bool HAGLNLAFGNA)
	{
		AHCLHCCCGCO?.LLDCOAPMJCI(HAGLNLAFGNA);
	}

	[CompilerGenerated]
	private void HJEOJPKOCJG()
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630018));
		NAGPPPPAFDF();
	}

	[CompilerGenerated]
	private void LIMCPNLBNBL()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		MEKKNPHAJBP(DOPNDNCHIAB: true, NFKEFMKKHBF ? PIKAEGOEBAG : NLHEFBAELJH);
	}

	private void OBCHDOFBGGJ()
	{
		if (DGALNCOEBDL != null)
		{
			return;
		}
		DGALNCOEBDL = new List<EHHOIKPPCHM>();
		foreach (EHHOIKPPCHM item in Singleton<OCOKBDONLOK>.Instance.PHGIHMLDDHF)
		{
			if (item.JDCOBDCNKLP.PAPJDGEPNMB == 1)
			{
				DGALNCOEBDL.Add(new EHHOIKPPCHM(item));
			}
		}
		KHFOBCLNKBM();
	}

	[CompilerGenerated]
	private void PBFBBNICELD(GameObject PJIBLJBPEAO)
	{
		JIGAIBJHAGI();
	}

	private void BDKNOKGCHKB()
	{
		NAGPPPPAFDF();
	}

	public void JIJHNPELFGK()
	{
		foreach (KeyValuePair<uint, AEALEEPCNCO> item in MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.GGCKNHPMDEH)
		{
			item.Value?.KKEFJLAOCCH(HAGLNLAFGNA: false);
		}
	}

	private void AIHLGABBEPG(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		if (AKIAOKHAPHL != 0 || LMOJOLOLOCJ >= PHGIHMLDDHF.Count)
		{
			return;
		}
		FDALOFJGGKP fDALOFJGGKP = FJBGLHBOJJI.DMLAAAJAFLL as FDALOFJGGKP;
		EHHOIKPPCHM eHHOIKPPCHM = PHGIHMLDDHF.get_Item(LMOJOLOLOCJ);
		if (fDALOFJGGKP != null)
		{
			fDALOFJGGKP.GEPCEIIKLAO(eHHOIKPPCHM);
			fDALOFJGGKP.BIKFKNAMNIA(this);
			fDALOFJGGKP.ADJNHKNABFA(OJAHKDHNNJM);
			fDALOFJGGKP.PPCLPDHBEPJ(BPPNBAJFGOE);
			fDALOFJGGKP.CBIPHMHCHHI(eHHOIKPPCHM.GCOIMLPPGIH == EIPHODMKCOL);
			if (eHHOIKPPCHM.GCOIMLPPGIH == EIPHODMKCOL)
			{
				CGEKCOOKELM = fDALOFJGGKP;
			}
			fDALOFJGGKP.PIFEODEPDGD();
		}
	}

	private void MAIFJPCNBGP()
	{
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB(KOFCAHCNGBC: true) || Singleton<OCOKBDONLOK>.Instance.IKPHDKGCNAO());
		CHHHGMNBCDL.KJKHOEOBEPE(Singleton<OCOKBDONLOK>.Instance.CEACAKHIHKN);
	}

	private void MHFAEFGINLG(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		FNPHFBMHHAE(GPAMMKPMLML, LFKBMKFDGGJ: true);
	}

	private void OKFJEDEPODP()
	{
		OJAHKDHNNJM = new NCIPOELKPIE();
		ADJNHKNABFA(OJAHKDHNNJM);
	}

	private unsafe void KHFOBCLNKBM()
	{
		DGALNCOEBDL = ((IEnumerable<EHHOIKPPCHM>)DGALNCOEBDL).OrderBy((Func<EHHOIKPPCHM, int>)((EHHOIKPPCHM o) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ > (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Read out of bounds.*/;
		})).ThenByDescending((EHHOIKPPCHM o) => o.BHBBDDPPHKJ).ThenByDescending((EHHOIKPPCHM o) => o.MPHHMBBAMOB - o.CBHNBBGNINH)
			.ThenByDescending((Func<EHHOIKPPCHM, int>)((EHHOIKPPCHM o) =>
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0008: Stack underflow*/ > (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}))
			.ThenBy((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM o) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}))
			.ToList();
	}

	private void ONKDHFKLCCL(bool HAGLNLAFGNA)
	{
		if (OBMHEJCGLKL != null)
		{
			uint dIFPDBHBDAA = OBMHEJCGLKL.MMABGJHKGAM;
			KPJIPONJEOG(dIFPDBHBDAA, HAGLNLAFGNA);
		}
	}

	private void HALAHGLOLND(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public void EJKDGNDHAGB()
	{
		KCJJHLJBPEA(HAGLNLAFGNA: false);
		JIJHNPELFGK();
		CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		CGEKCOOKELM = null;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		_ = BFNMHCFDELN;
		_ = 4;
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, PKEOFDKMMBD);
		}
	}

	[CompilerGenerated]
	private void PMPBEENPIDI(long EPKAPFGDHLC)
	{
		if (OBMHEJCGLKL != null && !(null == OBMHEJCGLKL.LLFPEJHNBOJ))
		{
			HNPDKPBBNJF.IHNJBBGADJC(EACOILHKGIO, OBMHEJCGLKL.LLFPEJHNBOJ.transform.position, EMNEACKPDJH, AHCLHCCCGCO.MJNHLHOIFMD, KPADMDOFCMJ);
		}
	}

	[CompilerGenerated]
	private void MLELBLECKFM(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			NLDLCDMBALH();
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630026));
		}
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	[CompilerGenerated]
	private void NLDLCDMBALH()
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.EPBBKCBJPDK.ICJIEKJLDNF(EHMBAOGOPGH);
		CMKMNMPAKDE.FFBODONHIOJ();
		IMGHLAAAHKD();
	}

	private void BPPNBAJFGOE(MJHJCPICCOD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL is FDALOFJGGKP fDALOFJGGKP)
		{
			fDALOFJGGKP.EHHOIKPPCHM.FBFCHIFCLBO();
			IIHKEDFFOMI.get_Item(0).OHCIPMJEGKO(Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB(KOFCAHCNGBC: true));
			KEOAGFAFMPP(fDALOFJGGKP);
			ENPPKANINBB(HAGLNLAFGNA: false);
			IMGHLAAAHKD();
		}
	}

	private void HNAPCEAFIAN()
	{
		int count = INHGJHFCECA.Count;
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
		CMKMNMPAKDE.NDHGHLJMJKB = count;
		CMKMNMPAKDE.FFBODONHIOJ();
	}

	[CompilerGenerated]
	private void HBMGGILEPEA(GameObject PJIBLJBPEAO)
	{
		JLILKAELKPE(() =>
		{
			IOEGLIMLEIC(HAGLNLAFGNA: false);
			OBCHDOFBGGJ();
			KHFOBCLNKBM();
		});
	}

	private void DGIBBFCONPM(AEALEEPCNCO COAAMFNLIEF)
	{
		OBMHEJCGLKL = COAAMFNLIEF;
		HFNKGIHHGAO();
	}

	[CompilerGenerated]
	private void PECBGDPHAKJ(object BPHHALPPCME)
	{
		HKEBHDBKJPB(KCDPCMEJDLF: true);
	}

	private void JIGAIBJHAGI()
	{
		if (CGEKCOOKELM == null)
		{
			return;
		}
		EHHOIKPPCHM eHHOIKPPCHM = CGEKCOOKELM.EHHOIKPPCHM;
		if (eHHOIKPPCHM != null)
		{
			uint dIFPDBHBDAA = eHHOIKPPCHM.GCOIMLPPGIH;
			if (!MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HAMLJADMKOP(dIFPDBHBDAA, KFGPEHFOADM: false))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(630023));
				return;
			}
			if (eHHOIKPPCHM.CBHNBBGNINH < eHHOIKPPCHM.MPHHMBBAMOB)
			{
				IMNIGHBPCGA(eHHOIKPPCHM);
				return;
			}
			(uint, uint) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HAMLJADMKOP(dIFPDBHBDAA);
			LHGHBHJOCBC(eHHOIKPPCHM, tuple.Item1, tuple.Item2);
		}
	}

	private void CMPOEBMLAGD(bool HAGLNLAFGNA)
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.ResetTrigger("EditOn");
		KNLOEPNJDIK.ResetTrigger("EditOff");
		if (HAGLNLAFGNA)
		{
			KNLOEPNJDIK.SetTrigger("EditOn");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("EditOff");
		}
	}

	private void HIEEPMPIBJD(bool BGAKNJKIDFG = true)
	{
		CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		CGEKCOOKELM = null;
		AFJMDECADIA = null;
		DGIBBFCONPM(null);
		if (BGAKNJKIDFG)
		{
			AKIAOKHAPHL = -1;
			IINJEKGCPNF?.IGHBHNGFACP();
			IINJEKGCPNF = null;
		}
		FIGHIIGAEJD?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		FIGHIIGAEJD = null;
		EHMBAOGOPGH = Singleton<OCOKBDONLOK>.Instance.OPLJIBBDCDE;
	}

	private void CGAICNLHOAN()
	{
		OBCHDOFBGGJ();
		CMKMNMPAKDE.FNDPOPNPFMI = HALAHGLOLND;
		CMKMNMPAKDE.PLPAJEHLGFB = AIHLGABBEPG;
	}

	private void PKKOLGEFLNH(MJHJCPICCOD KACOAKLCHFH, DEGBIGELCBN OINNGLELEGF)
	{
		JJGLGNBHICN(KACOAKLCHFH, OINNGLELEGF);
		PGCDLFJOLEL.JLMFMPLFJFL("Handmade" + EHMBAOGOPGH, 0);
		IIHKEDFFOMI.get_Item(1).OHCIPMJEGKO(Singleton<OCOKBDONLOK>.Instance.IKPHDKGCNAO());
		ICJIEKJLDNF();
	}

	private void JJGLGNBHICN(MJHJCPICCOD KACOAKLCHFH, DEGBIGELCBN OINNGLELEGF)
	{
		MDONDHJKLOC = OINNGLELEGF;
		FIGHIIGAEJD?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		FIGHIIGAEJD = KACOAKLCHFH;
		FIGHIIGAEJD?.KAEKFEPMOGF(JMIBAFKJDJF: true);
		EHMBAOGOPGH = KACOAKLCHFH.JPCDKDEOKMG.IHCHOJFOAAJ;
		FIGHIIGAEJD?.OLFBJKKJLAN(KGLHBNLBMMA: false);
	}

	private void FDBDHDEJKLG()
	{
		if (PHGIHMLDDHF == null || PHGIHMLDDHF.Count == 0)
		{
			return;
		}
		int num = 0;
		while (num < PHGIHMLDDHF.Count)
		{
			EHHOIKPPCHM eHHOIKPPCHM = PHGIHMLDDHF.get_Item(num);
			if (eHHOIKPPCHM.CBHNBBGNINH >= eHHOIKPPCHM.MPHHMBBAMOB)
			{
				num++;
				continue;
			}
			uint dIFPDBHBDAA = eHHOIKPPCHM.GCOIMLPPGIH;
			if (MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HAMLJADMKOP(dIFPDBHBDAA, KFGPEHFOADM: true))
			{
				eHHOIKPPCHM.GCJGMEPNDLK();
			}
			else
			{
				num++;
			}
		}
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DAICJNFOHJJ();
		IMGHLAAAHKD();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MAIFJPCNBGP();
	}

	private void IMNIGHBPCGA(EHHOIKPPCHM BBCIAKKJAGH)
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HAMLJADMKOP(BBCIAKKJAGH.GCOIMLPPGIH, KFGPEHFOADM: true);
		BBCIAKKJAGH.GCJGMEPNDLK();
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DAICJNFOHJJ();
		IMGHLAAAHKD();
		if (BBCIAKKJAGH.CBHNBBGNINH < BBCIAKKJAGH.MPHHMBBAMOB)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < PHGIHMLDDHF.Count; i++)
		{
			EHHOIKPPCHM eHHOIKPPCHM = PHGIHMLDDHF.get_Item(i);
			if (eHHOIKPPCHM.GCOIMLPPGIH == BBCIAKKJAGH.GCOIMLPPGIH)
			{
				AFJMDECADIA = eHHOIKPPCHM;
				num = i;
				break;
			}
		}
		if (num >= 0 && num < PHGIHMLDDHF.Count - 1)
		{
			num++;
			uint dIFPDBHBDAA = PHGIHMLDDHF.get_Item(num).GCOIMLPPGIH;
			if (MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HAMLJADMKOP(dIFPDBHBDAA, KFGPEHFOADM: false))
			{
				KLACMLABEDE(num);
			}
		}
	}

	private void ENPPKANINBB(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			if (OBMHEJCGLKL == null)
			{
				return;
			}
			EADEJGFFEEP();
		}
		else
		{
			HHHCPBFBAFD?.Dispose();
			CCCBAKPOLPE(HAGLNLAFGNA: true);
		}
		AHCLHCCCGCO?.AGHHMENBCAK(HAGLNLAFGNA);
	}

	private void JLILKAELKPE(Action DMMDHLCMGFG)
	{
		DKGFOLPALNJ CS_0024_003C_003E8__locals7 = new DKGFOLPALNJ();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.confirmAction = DMMDHLCMGFG;
		if (!MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.IOONADHKGLB())
		{
			CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(630019), (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.BENKMFNBOKJ(() =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630018));
				CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
			});
		}, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.HLJDPGPAIGM();
			CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
		});
	}

	private void BCJKKFCJPLA(bool DOPNDNCHIAB)
	{
		FPKBBHPOEKB.gameObject.KJKHOEOBEPE(DOPNDNCHIAB);
	}

	private void EADEJGFFEEP()
	{
		if (OBMHEJCGLKL == null)
		{
			return;
		}
		if (AHCLHCCCGCO == null)
		{
			NNPHFCGKEJK();
		}
		Vector2Int aIGIHCNDCGL = OBMHEJCGLKL.DJKPAMKMLEG;
		AHCLHCCCGCO?.EADEJGFFEEP(aIGIHCNDCGL);
		HHHCPBFBAFD?.Dispose();
		HHHCPBFBAFD = Observable.EveryUpdate().Subscribe((long EPKAPFGDHLC) =>
		{
			if (OBMHEJCGLKL != null && !(null == OBMHEJCGLKL.LLFPEJHNBOJ))
			{
				HNPDKPBBNJF.IHNJBBGADJC(EACOILHKGIO, OBMHEJCGLKL.LLFPEJHNBOJ.transform.position, EMNEACKPDJH, AHCLHCCCGCO.MJNHLHOIFMD, KPADMDOFCMJ);
			}
		}).AddTo(EANLGNOHIBE);
	}

	private void NAGPPPPAFDF()
	{
		switch (AKIAOKHAPHL)
		{
		case 0:
			ADHNKPCILKL();
			DEGLEDMOMIE();
			break;
		case 1:
			HNAPCEAFIAN();
			break;
		}
		CMKMNMPAKDE.FFBODONHIOJ();
		CMKMNMPAKDE.PMJBFFBCHJI = 0f;
		IMGHLAAAHKD();
	}

	[CompilerGenerated]
	private void HKEBHDBKJPB(bool KCDPCMEJDLF)
	{
		uint num = CGEKCOOKELM.EHHOIKPPCHM.GCOIMLPPGIH;
		CGEKCOOKELM.EHHOIKPPCHM.KDHBOCEPDEK(KCDPCMEJDLF);
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HLLAFKMLFGL(num);
		if (KCDPCMEJDLF)
		{
			Singleton<JAFOLEPKFME>.Instance.FBBKKCLCABL(num);
		}
		IMGHLAAAHKD();
	}

	private void ADHNKPCILKL()
	{
		FIGHIIGAEJD?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		FIGHIIGAEJD = null;
		EHMBAOGOPGH = Singleton<OCOKBDONLOK>.Instance.OPLJIBBDCDE;
		ICJIEKJLDNF();
	}

	private void DEGLEDMOMIE()
	{
		int count = PHGIHMLDDHF.Count;
		CMKMNMPAKDE.NDHGHLJMJKB = count;
		CMKMNMPAKDE.FFBODONHIOJ();
	}

	[CompilerGenerated]
	private void ODCMBFDLFOA(object BPHHALPPCME)
	{
		FDBDHDEJKLG();
	}

	private void APGNPNOHENC()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(630016), (object BPHHALPPCME) =>
		{
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.FCNAJPOKDJF();
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.IEJCJIFLBMD();
			foreach (EHHOIKPPCHM item in PHGIHMLDDHF)
			{
				item.KDHBOCEPDEK();
			}
			HIEEPMPIBJD(BGAKNJKIDFG: false);
			NAGPPPPAFDF();
			HHHCPBFBAFD?.Dispose();
		});
	}

	public void KEOAGFAFMPP(FDALOFJGGKP DMLAAAJAFLL, bool LIIOADLEOJJ = true)
	{
		if (CGEKCOOKELM != null)
		{
			KPJIPONJEOG(CGEKCOOKELM.EHHOIKPPCHM.GCOIMLPPGIH, HAGLNLAFGNA: false);
		}
		CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		CGEKCOOKELM = DMLAAAJAFLL;
		EIPHODMKCOL = DMLAAAJAFLL.EHHOIKPPCHM.GCOIMLPPGIH;
		CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: true);
		if (CGEKCOOKELM != null)
		{
			KPJIPONJEOG(CGEKCOOKELM.EHHOIKPPCHM.GCOIMLPPGIH, HAGLNLAFGNA: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		HIEEPMPIBJD();
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.GCOIBHGFMOC();
		if (KKBKDPLJJCG)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.DAAMKNPDBNE();
		}
		DGALNCOEBDL?.Clear();
		DGALNCOEBDL = null;
		JHGIJIEJKGJ?.Invoke();
	}

	private void HLJDPGPAIGM()
	{
		Singleton<JAFOLEPKFME>.Instance.HOPLMAKLCFM();
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DAAMKNPDBNE();
		DGALNCOEBDL = null;
		OBCHDOFBGGJ();
	}

	[CompilerGenerated]
	private void MFAPMBJMHOB(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(20007))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeHandbookPanel, new NKINECPCMLK.OIBCJJHAMLC
			{
				FIJLEGBOPFE = EIPHODMKCOL,
				KBIJKOGOPAO = true
			});
		}
	}

	public void LHGHBHJOCBC(EHHOIKPPCHM BJJBKPKCALF, uint HBEALIHDADG, uint FDFDMHAIGAM)
	{
		MOKGEOOGGEN CS_0024_003C_003E8__locals13 = new MOKGEOOGGEN();
		CS_0024_003C_003E8__locals13.setHandmadeItemData = BJJBKPKCALF;
		CS_0024_003C_003E8__locals13.areaIndex = HBEALIHDADG;
		CS_0024_003C_003E8__locals13.posIndex = FDFDMHAIGAM;
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		KGHFDNJDFGA.NGNIEJMMAJH nGNIEJMMAJH = new KGHFDNJDFGA.NGNIEJMMAJH();
		nGNIEJMMAJH.HMMAMFGIOOA = CS_0024_003C_003E8__locals13.setHandmadeItemData;
		nGNIEJMMAJH.EKNGGLBKLLF = (JKJKJPEBPNI item) =>
		{
			if (item != null)
			{
				if (item.GOGLPAPGJHL != null)
				{
					uint hCGPJEEKLPB = GPDKGJNAOKO.GMLPDEGJOFB(CS_0024_003C_003E8__locals13.setHandmadeItemData.GCOIMLPPGIH, CS_0024_003C_003E8__locals13.areaIndex, CS_0024_003C_003E8__locals13.posIndex);
					Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(hCGPJEEKLPB, item.GOGLPAPGJHL.EJNJEKKMDMC);
					CS_0024_003C_003E8__locals13.setHandmadeItemData.GMAKJAMBAMF();
					MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.BAIAOLBGAEM(HAGLNLAFGNA: true);
				}
				else
				{
					GPDKGJNAOKO eINHBLHMABM = item.EINHBLHMABM;
					if (eINHBLHMABM != null)
					{
						MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(eINHBLHMABM.KGKGMBEKGAO);
						uint hCGPJEEKLPB2 = GPDKGJNAOKO.GMLPDEGJOFB(CS_0024_003C_003E8__locals13.setHandmadeItemData.GCOIMLPPGIH, CS_0024_003C_003E8__locals13.areaIndex, CS_0024_003C_003E8__locals13.posIndex);
						MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DPAFNDEMMFC(hCGPJEEKLPB2);
					}
				}
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DAICJNFOHJJ();
				CS_0024_003C_003E8__locals13._003C_003E4__this.IMGHLAAAHKD();
			}
			else
			{
				LoggerHelper.Error("替换藏品失败");
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyOrnamentChangeDialog, nGNIEJMMAJH);
	}

	private void CFOIENOHOEF(int OFIODIIEEBC, bool LFKBMKFDGGJ = false)
	{
		switch (OFIODIIEEBC)
		{
		case 0:
			CGAICNLHOAN();
			if (LFKBMKFDGGJ)
			{
				Singleton<OCOKBDONLOK>.Instance.HEJADEBFGOL();
			}
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.BAIAOLBGAEM(HAGLNLAFGNA: true);
			break;
		case 1:
			if (LFKBMKFDGGJ)
			{
				Singleton<OCOKBDONLOK>.Instance.KGCGDHJAJNM();
			}
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.BAIAOLBGAEM(HAGLNLAFGNA: false);
			BOLHHPBNBIO();
			break;
		}
		EJKDGNDHAGB();
		FPKBBHPOEKB.KJKHOEOBEPE(OFIODIIEEBC == 0);
		IINJEKGCPNF?.IGHBHNGFACP();
		IINJEKGCPNF = IIHKEDFFOMI.get_Item(OFIODIIEEBC);
		IINJEKGCPNF?.MLOGMAKDOEA();
		FIGHIIGAEJD?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		FIGHIIGAEJD = null;
		CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		CGEKCOOKELM = null;
		AKIAOKHAPHL = OFIODIIEEBC;
		NAGPPPPAFDF();
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (DMLAAAJAFLL.pointerId < -1 || ELMDOAJLKMH)
		{
			return;
		}
		ELMDOAJLKMH = false;
		KJHOEIDHHGC = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.MGJMNLGJHDD(GPAMMKPMLML);
		if (KJHOEIDHHGC == null)
		{
			return;
		}
		NDEKJDPPLNO = KJHOEIDHHGC.KGKGMBEKGAO;
		if (HJEMLJEODFO && NDEKJDPPLNO != 0)
		{
			ELMDOAJLKMH = JHLPAPKEKJK.LPKLMNDLCLL(GPAMMKPMLML, NDEKJDPPLNO, DPFDHKKBHEE: false);
			if (ELMDOAJLKMH)
			{
				EJKDGNDHAGB();
				KCJJHLJBPEA(HAGLNLAFGNA: false);
				CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: false);
				CGEKCOOKELM = null;
			}
		}
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(5000u, PKEOFDKMMBD);
		}
	}

	private void NNPHFCGKEJK()
	{
		if (AHCLHCCCGCO == null)
		{
			AHCLHCCCGCO = ((NHMKMOCOPEA.transform.childCount > 0) ? new COCGAIIMMPM(NHMKMOCOPEA.transform.GetChild(0)) : new COCGAIIMMPM(NHMKMOCOPEA.GHHMGPGKEBD()));
			AHCLHCCCGCO.AGHHMENBCAK(IDJOLHPECMD: false);
			AHCLHCCCGCO.GOFECCKNCBK(EMKGKODAAAM);
		}
	}

	private void PGCDAOHKLNO()
	{
		int childCount = IPLLEIIMDDP.childCount;
		for (int i = 0; i < 2; i++)
		{
			KCECPEBOANI item = ((i < childCount) ? new KCECPEBOANI(IPLLEIIMDDP.GetChild(i)) : new KCECPEBOANI(UnityEngine.Object.Instantiate(FNBNHGIOKLF.transform, IPLLEIIMDDP)));
			IIHKEDFFOMI.Add(item);
		}
		for (int j = 0; j < IIHKEDFFOMI.Count; j++)
		{
			IIHKEDFFOMI.get_Item(j).MPCNKJNKGOL(j, CFOIENOHOEF);
		}
		IIHKEDFFOMI.get_Item(0).MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(630009));
		IIHKEDFFOMI.get_Item(1).MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(630010));
		IIHKEDFFOMI.get_Item(0).OHCIPMJEGKO(Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB(KOFCAHCNGBC: true));
		IIHKEDFFOMI.get_Item(1).OHCIPMJEGKO(Singleton<OCOKBDONLOK>.Instance.IKPHDKGCNAO());
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		BKLNOBHICGJ();
		CABFAEFNFJI();
		PCPANOLKFGF();
		OKFJEDEPODP();
		PGCDAOHKLNO();
		Singleton<DMDCDBLCFBL>.Instance.MJGFGIMNBEI(1u, BMOEECKFJAJ.WorldBossCollectionRoom);
	}

	private void BENKMFNBOKJ(Action JJKNCOLEFOO)
	{
		NPMPLDPOIAP CS_0024_003C_003E8__locals8 = new NPMPLDPOIAP();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals8.curCollectionRoomIds = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.GGCKNHPMDEH;
		if (!MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.IOONADHKGLB())
		{
			CS_0024_003C_003E8__locals8.callback?.Invoke();
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<JAFOLEPKFME>.Instance.JIMDLBGOBOB(0u, KPOADNAGJPC: false, () =>
		{
			List<uint> list = CS_0024_003C_003E8__locals8.curCollectionRoomIds.Keys.ToList();
			CS_0024_003C_003E8__locals8._003C_003E4__this.KKDNCMHLFEF = list;
			Singleton<OCOKBDONLOK>.Instance.MGKFJKIMBJO(list);
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		}, () =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	[CompilerGenerated]
	private void MCKANJIADCJ(object BPHHALPPCME)
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.FCNAJPOKDJF();
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.IEJCJIFLBMD();
		foreach (EHHOIKPPCHM item in PHGIHMLDDHF)
		{
			item.KDHBOCEPDEK();
		}
		HIEEPMPIBJD(BGAKNJKIDFG: false);
		NAGPPPPAFDF();
		HHHCPBFBAFD?.Dispose();
	}

	[CompilerGenerated]
	private void HGNJJLMMCFN(GameObject PJIBLJBPEAO)
	{
		KJHPHBPJJDL();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KCJJHLJBPEA(bool HAGLNLAFGNA)
	{
		ENPPKANINBB(HAGLNLAFGNA);
		ONKDHFKLCCL(HAGLNLAFGNA);
	}

	public void KPJIPONJEOG(uint DIFPDBHBDAA, bool HAGLNLAFGNA)
	{
		foreach (AEALEEPCNCO item in MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.PCGPLLGBFMF(DIFPDBHBDAA))
		{
			item.KKEFJLAOCCH(HAGLNLAFGNA);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void ICJIEKJLDNF(bool AKEFPIDCNDD = false)
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		if (AKEFPIDCNDD)
		{
			Singleton<OCOKBDONLOK>.Instance.FPFBHJCPCKC(EHMBAOGOPGH, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					NLDLCDMBALH();
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630026));
				}
				DLODMMBEMDK(NGADOECMJMP: true);
			});
		}
		else
		{
			NLDLCDMBALH();
			DLODMMBEMDK(NGADOECMJMP: true);
		}
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (NDEKJDPPLNO == 0 || KJHOEIDHHGC == null)
		{
			return;
		}
		if (ELMDOAJLKMH)
		{
			if (JHLPAPKEKJK.EOGHFFGOFGL(GPAMMKPMLML, NDEKJDPPLNO, DPFDHKKBHEE: false) == ENMMMBOJPAL.Remove && PHGIHMLDDHF != null && PHGIHMLDDHF.Count > 0)
			{
				foreach (EHHOIKPPCHM item in PHGIHMLDDHF)
				{
					if (item.GCOIMLPPGIH == KJHOEIDHHGC.MMABGJHKGAM)
					{
						item.CHBKENLAHKJ();
						Singleton<JAFOLEPKFME>.Instance.COKECCCMNEA(NDEKJDPPLNO);
						break;
					}
				}
			}
			ELMDOAJLKMH = false;
		}
		NDEKJDPPLNO = 0u;
		KJHOEIDHHGC = null;
		IMGHLAAAHKD();
		CCCBAKPOLPE(HAGLNLAFGNA: true);
	}

	[CompilerGenerated]
	private void BOOJMCAOOKP(GameObject PJIBLJBPEAO)
	{
		APGNPNOHENC();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.KBPNLPGNDNK(IDJOLHPECMD: false);
		DNOKEFJFPGD();
		INOMDPPDDKI?.Invoke();
		if (!IGGCIEAEPMC)
		{
			NNPHFCGKEJK();
			HFNKGIHHGAO();
			IOEGLIMLEIC(HAGLNLAFGNA: false, POGNGHDMJAO: true);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IOEGLIMLEIC(NFKEFMKKHBF, POGNGHDMJAO: true);
		if (IIHKEDFFOMI != null && IIHKEDFFOMI.Count > 0)
		{
			IIHKEDFFOMI.get_Item(0).OHCIPMJEGKO(Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB(KOFCAHCNGBC: true));
			IIHKEDFFOMI.get_Item(1).OHCIPMJEGKO(Singleton<OCOKBDONLOK>.Instance.IKPHDKGCNAO());
		}
	}

	private void CJFFHFJDNJJ()
	{
		JHLPAPKEKJK.AIJNCAPLLCJ();
	}

	private void FBCLGCEMDDG(bool BOGLNCMNGGG)
	{
		if (!BOGLNCMNGGG)
		{
			if (OBMHEJCGLKL == null)
			{
				return;
			}
			CGEKCOOKELM.EHHOIKPPCHM.CHBKENLAHKJ();
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(OBMHEJCGLKL.KGKGMBEKGAO);
			DGIBBFCONPM(null);
		}
		else
		{
			if (CGEKCOOKELM == null)
			{
				return;
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(630044), (object BPHHALPPCME) =>
			{
				HKEBHDBKJPB(KCDPCMEJDLF: true);
			}, (object BPHHALPPCME) =>
			{
				HKEBHDBKJPB(KCDPCMEJDLF: false);
			});
		}
		AHCLHCCCGCO?.AGHHMENBCAK(IDJOLHPECMD: false);
		IMGHLAAAHKD();
	}

	[CompilerGenerated]
	private void EFLFJNFBJJM(GameObject PJIBLJBPEAO)
	{
		FBCLGCEMDDG(BOGLNCMNGGG: true);
	}

	public void HFNKGIHHGAO()
	{
		bool hAGLNLAFGNA = OBMHEJCGLKL != null;
		KCJJHLJBPEA(hAGLNLAFGNA);
	}

	[CompilerGenerated]
	private void PKLCAOOHMMI(GameObject PJIBLJBPEAO)
	{
		ICJIEKJLDNF(AKEFPIDCNDD: true);
	}

	private void BOLHHPBNBIO()
	{
		LKPKEOCIFAI.KLEDGHPGDFA.ForcePreLoadAll();
		List<FADCCCMEAGF> list = LKPKEOCIFAI.KLEDGHPGDFA.GetList();
		EHMBAOGOPGH = Singleton<OCOKBDONLOK>.Instance.OPLJIBBDCDE;
		INHGJHFCECA = new List<DEGBIGELCBN>();
		uint num = LKPKEOCIFAI.PIBEGEOMEJF.KNEAHGFHHEF;
		for (int i = 0; i < list.Count; i++)
		{
			DEGBIGELCBN dEGBIGELCBN = new DEGBIGELCBN();
			dEGBIGELCBN.BLJJLEHIIFE = list.get_Item(i);
			uint num2 = list.get_Item(i).IHCHOJFOAAJ;
			dEGBIGELCBN.HLBEMDFFEFE = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
			if (num2 == num)
			{
				dEGBIGELCBN.OCPCPAPOHFG = false;
			}
			else
			{
				dEGBIGELCBN.OCPCPAPOHFG = !Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(133u, num2);
			}
			INHGJHFCECA.Add(dEGBIGELCBN);
		}
		BELDFIMLLEP.KJKHOEOBEPE(JLDANEKNAAH: true);
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		CMKMNMPAKDE.FNDPOPNPFMI = JPJELANBFDG;
		CMKMNMPAKDE.PLPAJEHLGFB = LJEODPELHNP;
	}

	[CompilerGenerated]
	private void AADGDLIGKPD(GameObject PJIBLJBPEAO)
	{
		APHPBDLDLBC();
	}

	private void KLACMLABEDE(int LKICMNAGGMI)
	{
		if (AFJMDECADIA == null)
		{
			return;
		}
		CGEKCOOKELM?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		if (CGEKCOOKELM != null)
		{
			KPJIPONJEOG(CGEKCOOKELM.EHHOIKPPCHM.GCOIMLPPGIH, HAGLNLAFGNA: false);
		}
		CGEKCOOKELM = null;
		if (LKICMNAGGMI >= 0)
		{
			LoopGridViewItem loopGridViewItem = CMKMNMPAKDE.LKJODPPBHEN(LKICMNAGGMI);
			if (null == loopGridViewItem)
			{
				CMKMNMPAKDE.CHMBEHKCGJE(LKICMNAGGMI);
			}
			else
			{
				CMKMNMPAKDE.HDEDIAFPEKN(LKICMNAGGMI);
			}
			CMKMNMPAKDE.FFBODONHIOJ();
			loopGridViewItem = CMKMNMPAKDE.LKJODPPBHEN(LKICMNAGGMI);
			if (!(null == loopGridViewItem))
			{
				FDALOFJGGKP dMLAAAJAFLL = loopGridViewItem.DMLAAAJAFLL as FDALOFJGGKP;
				BPPNBAJFGOE(dMLAAAJAFLL);
			}
		}
	}

	private void APHPBDLDLBC()
	{
		BENKMFNBOKJ(() =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(630018));
			NAGPPPPAFDF();
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Edit");
		FNBNHGIOKLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tab1");
		MMNBFJOAKJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRepository");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		ENGMMJLNABE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpHandbook");
		LAIDBOCOMDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpScore");
		PIKAEGOEBAG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack_1");
		CODAJENDFCE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClear");
		ECAEDALKLBM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpPut");
		NMCEPHBAOHG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpSave");
		ECBMEDOHPHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSet");
		BMLMIFEDDJJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClear");
		EIABKDCOBPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSee");
		DLPBLDPDJGE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSet_1");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		IPLLEIIMDDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomBar");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		INENMPAJBOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightBtn");
		GEAPJKNGDHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Edit");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		NHMKMOCOPEA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SculptureEdititemRoot");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		IILAKDFPNLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sculpture");
		JGAMIGIBDHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Wallpaper");
		ICFLGONHGME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Setted");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIHandmadeShowPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(PIKAEGOEBAG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JLILKAELKPE(() =>
			{
				IOEGLIMLEIC(HAGLNLAFGNA: false);
				OBCHDOFBGGJ();
				KHFOBCLNKBM();
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(ECAEDALKLBM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KJHPHBPJJDL();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MJJFIFEMOPC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IOEGLIMLEIC(HAGLNLAFGNA: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NMCEPHBAOHG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			APHPBDLDLBC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(ENGMMJLNABE.gameObject).onClick = (GameObject go) =>
		{
			if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(20007))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeHandbookPanel, new NKINECPCMLK.OIBCJJHAMLC
				{
					KBIJKOGOPAO = true
				});
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(LAIDBOCOMDI.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeScoreRewardDialog);
		};
		ButtonEventTriggerListener.GMBACJEEACH(EIABKDCOBPP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(20007))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeHandbookPanel, new NKINECPCMLK.OIBCJJHAMLC
				{
					FIJLEGBOPFE = EIPHODMKCOL,
					KBIJKOGOPAO = true
				});
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(MMNBFJOAKJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryPanelV3, MGGCPEDCKBF.CJOJHEIJOHG.Handmade);
		};
		ButtonEventTriggerListener.GMBACJEEACH(DLPBLDPDJGE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ICJIEKJLDNF(AKEFPIDCNDD: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(ECBMEDOHPHF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JIGAIBJHAGI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(BMLMIFEDDJJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FBCLGCEMDDG(BOGLNCMNGGG: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(CODAJENDFCE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			APGNPNOHENC();
		};
		CHHHGMNBCDL = LAIDBOCOMDI.transform.Find("Trans_RedPoint");
		CGOOENHOOGO = NMCEPHBAOHG.GetComponent<Animator>();
	}

	private void IOEGLIMLEIC(bool HAGLNLAFGNA, bool POGNGHDMJAO = false)
	{
		HIEEPMPIBJD();
		BCJKKFCJPLA(HAGLNLAFGNA);
		if (NFKEFMKKHBF.Equals(HAGLNLAFGNA) && !POGNGHDMJAO)
		{
			return;
		}
		NFKEFMKKHBF = HAGLNLAFGNA;
		MAIFJPCNBGP();
		CMPOEBMLAGD(NFKEFMKKHBF);
		if (NFKEFMKKHBF)
		{
			CFOIENOHOEF(0);
		}
		else
		{
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.BAIAOLBGAEM(HAGLNLAFGNA: false);
			ADHNKPCILKL();
			JIJHNPELFGK();
		}
		float pHLIBECGKMO = -0.3f;
		if (null != MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomCameraManager.PKMCADKMLAF((!NFKEFMKKHBF) ? CollectionRoomCameraManager.DIBHNAIIHHF.Preview : CollectionRoomCameraManager.DIBHNAIIHHF.Edit, () =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
				MEKKNPHAJBP(DOPNDNCHIAB: true, NFKEFMKKHBF ? PIKAEGOEBAG : NLHEFBAELJH);
			}, pHLIBECGKMO);
		}
	}

	[CompilerGenerated]
	private void MMPAGBPLIIL()
	{
		IOEGLIMLEIC(HAGLNLAFGNA: false);
		OBCHDOFBGGJ();
		KHFOBCLNKBM();
	}

	private void DNOKEFJFPGD()
	{
		MJJFIFEMOPC.KJKHOEOBEPE(!IGGCIEAEPMC);
		ENGMMJLNABE.KJKHOEOBEPE(!IGGCIEAEPMC);
		LAIDBOCOMDI.KJKHOEOBEPE(!IGGCIEAEPMC);
		MMNBFJOAKJH.KJKHOEOBEPE(!IGGCIEAEPMC);
		if (IGGCIEAEPMC)
		{
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.GKHNNHJIBCN(BCEHJMCHMME);
			return;
		}
		HLJDPGPAIGM();
		OBCHDOFBGGJ();
		NAGPPPPAFDF();
	}

	private void PKEOFDKMMBD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!Singleton<OCOKBDONLOK>.Instance.JJMDJGJNBFB() || IHIJNGMLPPK == null || IHIJNGMLPPK.PGLIFEADPLM == null)
		{
			return;
		}
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		if (HOMJKCMHFCE.OMFPOKKFHHO(num).PAPJDGEPNMB != 132)
		{
			return;
		}
		bool flag = false;
		foreach (EHHOIKPPCHM item in DGALNCOEBDL)
		{
			if (item.HLBEMDFFEFE.IHCHOJFOAAJ == num)
			{
				item.MPHHMBBAMOB = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num, MDNIILLFDAD: false, 0L);
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (EHHOIKPPCHM item2 in Singleton<OCOKBDONLOK>.Instance.PHGIHMLDDHF)
		{
			if (item2.HLBEMDFFEFE.IHCHOJFOAAJ == num && item2.JDCOBDCNKLP.PAPJDGEPNMB == 1)
			{
				EHHOIKPPCHM eHHOIKPPCHM = new EHHOIKPPCHM(item2);
				eHHOIKPPCHM.FODBJDFHHJC = true;
				DGALNCOEBDL.Add(eHHOIKPPCHM);
				KHFOBCLNKBM();
				break;
			}
		}
	}

	public void ADJNHKNABFA(MCCINGKALKF OCJGCICHDJA)
	{
		JHLPAPKEKJK = OCJGCICHDJA;
		CollectionUIDragHelper collectionUIDragHelper = CollectionUIDragHelper.GMBACJEEACH(FPKBBHPOEKB.gameObject);
		collectionUIDragHelper.FreeDrag = false;
		collectionUIDragHelper.onBeginDrag = BONEDDNPILJ;
		collectionUIDragHelper.onDrag = OnDrag;
		collectionUIDragHelper.onEndDrag = DIHJNMIPNJM;
		collectionUIDragHelper.onMouseClick = MHFAEFGINLG;
		collectionUIDragHelper.onCancelDrag = CJFFHFJDNJJ;
	}
}
