using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJPHANBFPEK : CGPCAGADJHC
{
	[CompilerGenerated]
	private sealed class DPPFPNCBDOM : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AJPHANBFPEK _003C_003E4__this;

		private int _003Ci_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(sbyte*)(nint)/*Error near IL_0004: Stack underflow*/ = (sbyte)checked((nint)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(sbyte*)(nint)/*Error near IL_0004: Stack underflow*/ = (sbyte)checked((nint)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public DPPFPNCBDOM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AJPHANBFPEK aJPHANBFPEK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < aJPHANBFPEK.LJGOMOAMGFN)
			{
				if (aJPHANBFPEK.EADIJFAOEAK.Count <= _003Ci_003E5__2)
				{
					aJPHANBFPEK.KMIBOLFPNBO(_003Ci_003E5__2 + 1);
				}
				if (aJPHANBFPEK.EADIJFAOEAK.Count <= _003Ci_003E5__2)
				{
					return false;
				}
				aJPHANBFPEK.LBOBODHMPDG(_003Ci_003E5__2, aJPHANBFPEK.EADIJFAOEAK.get_Item(_003Ci_003E5__2));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			DPPFPNCBDOM result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new DPPFPNCBDOM(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class HPKGCBMMOJG
	{
		public AJPHANBFPEK _003C_003E4__this;

		public BOIMMELAFPE itemView;

		internal string HHBAHAFOLCM()
		{
			return _003C_003E4__this.OMJJOPJMJBH?.Invoke(itemView.JPCDKDEOKMG);
		}

		public HPKGCBMMOJG()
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

		internal void DLBMOBMMKNA()
		{
			_003C_003E4__this.CBMEFBPMEDK?.Invoke(itemView);
		}
	}

	[CompilerGenerated]
	private sealed class MJHFBKDLMIF
	{
		public Func<EKOFJMJNECE, bool> canEquip;

		public MJHFBKDLMIF()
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

		internal void FJIOHKMBBNH(int _, BOIMMELAFPE itemView)
		{
			itemView?.CIAALIDINMA(canEquip);
		}
	}

	[CompilerGenerated]
	private sealed class KBFDPFAHMIL
	{
		public bool showWeight;

		internal void OOFKDHKLOBH(int _, BOIMMELAFPE itemView)
		{
			itemView?.FDCFJGFDDIL(showWeight);
		}

		public KBFDPFAHMIL()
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

	private int CCCMPPGADDC;

	private bool PGOPMGCLNAK;

	private bool IOMNFLBHFDN;

	private AIHEBCABBPC EFPGPLGONFH;

	private long OFJODKDDJEM;

	private const float EMDOAOPLEPD = 30f;

	private const float CGMFMACNMOP = 0.5f;

	private const float ODPFPJGPPMA = 10f;

	[CompilerGenerated]
	private static bool HGDNKENPPHI__BackingField;

	private List<BOIMMELAFPE> EADIJFAOEAK = new List<BOIMMELAFPE>();

	private readonly BOLHHALBACH GDPDFIOMCHD = new BOLHHALBACH();

	private BOIMMELAFPE KIFKOBBEPBO;

	private RectTransform BBNLIFKGNCP;

	private RectTransform FANPGDOKMBP;

	private readonly Vector3[] OEPJCNDNCLO = new Vector3[4];

	private List<HIHIFAFGBPG> GCJFPPHFNBE;

	private BIKKOGPIPOI NPAMJOGLKHK = BIKKOGPIPOI.KCACOICILOO;

	private int LJGOMOAMGFN;

	private Action<BOIMMELAFPE> CBMEFBPMEDK;

	private Func<HIHIFAFGBPG, string> OMJJOPJMJBH;

	private JJDOKEJBKHO BPKIHJBDBLK;

	private OLGDMJNMKHL PBMDEOCFNFF;

	private OLGDMJNMKHL FKMIPEJIFKK;

	private bool FDIIEIFKBLE;

	private readonly OIKIAMOFEGO DMCAIGNLJEH = new OIKIAMOFEGO();

	private int BEKOANBFPMD = -1;

	[CompilerGenerated]
	private int ILBOBEIGNHC__BackingField;

	[CompilerGenerated]
	private bool BPLICOLAHBG__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public SuperGridScrollerController NAFEBKAKMKC;

	public ScrollListChild DIKBGLPNPOJ;

	private Text IHIJHAILENE;

	private Transform MPMLHDGDDHH;

	private Transform HMDJNFNEDLA;

	private Button HLKMGIMCGGN;

	private Button NLCDFNONHMD;

	private RectTransform LHDCEGABNAC;

	private RectTransform NOOFEIBKGKK;

	public static bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	internal bool EOFDEJDGBAG => DMCAIGNLJEH?.PLAMJBKKFGJ ?? false;

	internal int GLKKPPJKAHL
	{
		[CompilerGenerated]
		get
		{
			return ILBOBEIGNHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILBOBEIGNHC__BackingField = value;
		}
	}

	internal bool PPCFHFNIPDO
	{
		[CompilerGenerated]
		get
		{
			return BPLICOLAHBG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BPLICOLAHBG__BackingField = value;
		}
	}

	public RectTransform PBBOFCFIFIO
	{
		get
		{
			bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
			if (HLKMGIMCGGN == null || !flag)
			{
				return null;
			}
			AIPNHPPKPPJ();
			return HLKMGIMCGGN.transform.parent.AJCPPGBMDJO();
		}
	}

	public event Action FJJBLMMBLJE;

	public RectTransform PEALDPNOJNN()
	{
		ScrollRect scrollRect = PJDIBFNAAMB();
		if (!(scrollRect != null))
		{
			return null;
		}
		if (!(scrollRect.viewport != null))
		{
			return scrollRect.transform as RectTransform;
		}
		return scrollRect.viewport;
	}

	private void BCNCNNOOAHE(ScrollRect DGDEAALIDFK)
	{
		DGDEAALIDFK.vertical = true;
		DGDEAALIDFK.movementType = ScrollRect.MovementType.Clamped;
	}

	private void JINGAOCKDKJ(int JFDBEBMJNEE, BOIMMELAFPE MPAEEPBKAFK)
	{
		GLKKPPJKAHL++;
		GDPDFIOMCHD.PKJFLHLNIEO(MPAEEPBKAFK);
		if (KIFKOBBEPBO == MPAEEPBKAFK)
		{
			KIFKOBBEPBO = null;
		}
	}

	internal void CBIOADGNEKI()
	{
		BIIALIKPIPK();
		OFJODKDDJEM = 0L;
		GLKKPPJKAHL++;
		DMCAIGNLJEH.FLKHFKCODLD();
		BEKOANBFPMD = -1;
		ScrollListChild scrollListChild = FKMIPEJIFKK.MBMOOOAHNJG ?? DIKBGLPNPOJ;
		KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: false);
		KIFKOBBEPBO = null;
		GDPDFIOMCHD.NIJCKENBIHJ();
		for (int i = 0; i < EADIJFAOEAK.Count; i++)
		{
			BOIMMELAFPE bOIMMELAFPE = EADIJFAOEAK.get_Item(i);
			bOIMMELAFPE?.MHEEICBDOEE();
			if (bOIMMELAFPE?.IIOABMACGMK != null && scrollListChild != null)
			{
				scrollListChild.BPKMAGBMFEB(bOIMMELAFPE.IIOABMACGMK);
			}
		}
		EADIJFAOEAK.Clear();
	}

	internal void NAFPBLLLBAE()
	{
		NLCDFNONHMD?.onClick.RemoveListener(CFJODIKJPDF);
		NLCDFNONHMD?.onClick.AddListener(CFJODIKJPDF);
		CIODBFHACPH();
		Canvas.willRenderCanvases -= AIPNHPPKPPJ;
		Canvas.willRenderCanvases += AIPNHPPKPPJ;
	}

	public void LMKAJGHKKKN(bool KGLHBNLBMMA, bool NGADOECMJMP)
	{
		if (NLCDFNONHMD == null)
		{
			return;
		}
		Transform transform = NLCDFNONHMD.transform;
		Transform transform2 = transform;
		while (transform2 != null)
		{
			if (transform2.GetComponent<UIContainer>() != null)
			{
				transform = transform2;
				break;
			}
			transform2 = transform2.parent;
		}
		transform.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
		NLCDFNONHMD.interactable = NGADOECMJMP;
	}

	public void DIAINGKHHFN()
	{
		OFJODKDDJEM = 0L;
		KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: false);
		KIFKOBBEPBO = null;
	}

	public RectTransform FFJHBFLDLOD()
	{
		CIODBFHACPH();
		return FANPGDOKMBP;
	}

	public void HPJCOFDKGJA(BIKKOGPIPOI MJCKAFAFJCH, Action<BOIMMELAFPE> NPAAKADGJPE, Func<HIHIFAFGBPG, string> NOJAHLPAGPH)
	{
		NPAMJOGLKHK = MJCKAFAFJCH ?? BIKKOGPIPOI.KCACOICILOO;
		GCJFPPHFNBE = new List<HIHIFAFGBPG>(NPAMJOGLKHK.FLJNHFNNBJA);
		for (int i = 0; i < NPAMJOGLKHK.CGEIPFNNNGC.Count; i++)
		{
			GCJFPPHFNBE.Add(NPAMJOGLKHK.CGEIPFNNNGC.get_Item(i).HLBEMDFFEFE);
		}
		LJGOMOAMGFN = Mathf.Max(0, NPAMJOGLKHK.FLJNHFNNBJA);
		CBMEFBPMEDK = NPAAKADGJPE;
		OMJJOPJMJBH = NOJAHLPAGPH;
	}

	private void AAMPBOCFHAP(ScrollRect DGDEAALIDFK)
	{
		DGDEAALIDFK.StopMovement();
		DGDEAALIDFK.vertical = false;
		if (DGDEAALIDFK.content != null)
		{
			Vector2 anchoredPosition = DGDEAALIDFK.content.anchoredPosition;
			anchoredPosition.y = 0f;
			DGDEAALIDFK.content.anchoredPosition = anchoredPosition;
		}
		LHDCEGABNAC.KJKHOEOBEPE(JLDANEKNAAH: false);
		NOOFEIBKGKK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void FPMCLHNIHDN()
	{
		AIPNHPPKPPJ();
		ScrollRect scrollRect = PJDIBFNAAMB();
		RectTransform rectTransform = ((DIKBGLPNPOJ != null) ? (DIKBGLPNPOJ.transform as RectTransform) : null);
		if (!(scrollRect == null) && !(rectTransform == null))
		{
			float num = ((scrollRect.viewport != null) ? scrollRect.viewport.rect.height : ((scrollRect.transform as RectTransform)?.rect.height ?? 0f));
			float num2 = ((EFPGPLGONFH != null) ? scrollRect.content.rect.height : rectTransform.rect.height);
			if (((EFPGPLGONFH != null) ? (LJGOMOAMGFN > 0) : (EADIJFAOEAK.Count > 0)) && num > 0f && num2 > num + 0.5f)
			{
				BCNCNNOOAHE(scrollRect);
			}
			else
			{
				AAMPBOCFHAP(scrollRect);
			}
		}
	}

	private void LBOBODHMPDG(int JFDBEBMJNEE, BOIMMELAFPE IIAFALNHEHI)
	{
		HPKGCBMMOJG CS_0024_003C_003E8__locals21 = new HPKGCBMMOJG();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.itemView = IIAFALNHEHI;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= LJGOMOAMGFN || CS_0024_003C_003E8__locals21.itemView == null)
		{
			return;
		}
		RectTransform rectTransform = CS_0024_003C_003E8__locals21.itemView.IIOABMACGMK as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals21.itemView.IIOABMACGMK.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (JFDBEBMJNEE < NPAMJOGLKHK.CGEIPFNNNGC.Count)
		{
			JFONFHECFLH jFONFHECFLH = NPAMJOGLKHK.CGEIPFNNNGC.get_Item(JFDBEBMJNEE);
			int num = jFONFHECFLH.AEGLKLJCJJP;
			HIHIFAFGBPG hIHIFAFGBPG = jFONFHECFLH.HLBEMDFFEFE;
			hIHIFAFGBPG.JFDBEBMJNEE = num;
			if (!hIHIFAFGBPG.AFFJPPPMDLD || hIHIFAFGBPG.DCNCKLOKFJM == JCGNEDCDKPI.Empty)
			{
				GDPDFIOMCHD.HFBNIMPJOGJ(num, rectTransform, NPECBLOCCCB: false, CS_0024_003C_003E8__locals21.itemView);
				CS_0024_003C_003E8__locals21.itemView.FKMGFPCGHDA();
				HEBLKPDMGBE(CS_0024_003C_003E8__locals21.itemView, num);
				if (KIFKOBBEPBO == CS_0024_003C_003E8__locals21.itemView)
				{
					KIFKOBBEPBO = null;
				}
				return;
			}
			GDPDFIOMCHD.HFBNIMPJOGJ(num, rectTransform, NPECBLOCCCB: true, CS_0024_003C_003E8__locals21.itemView);
			CS_0024_003C_003E8__locals21.itemView.FKMGFPCGHDA(hIHIFAFGBPG, () =>
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.CBMEFBPMEDK?.Invoke(CS_0024_003C_003E8__locals21.itemView);
			}, AEMMAGNNCEO.TempBag, OMJJOPJMJBH?.Invoke(hIHIFAFGBPG), num, MEIPFEEBMBE.None, -1, () => CS_0024_003C_003E8__locals21._003C_003E4__this.OMJJOPJMJBH?.Invoke(CS_0024_003C_003E8__locals21.itemView.JPCDKDEOKMG));
			CS_0024_003C_003E8__locals21.itemView.FDCFJGFDDIL(FDIIEIFKBLE);
			if (PPCFHFNIPDO)
			{
				CS_0024_003C_003E8__locals21.itemView.MLPMPGNHFFC(PAMLOCKKBED: false);
			}
		}
		else
		{
			GDPDFIOMCHD.HFBNIMPJOGJ(JFDBEBMJNEE, rectTransform, NPECBLOCCCB: false, CS_0024_003C_003E8__locals21.itemView);
			CS_0024_003C_003E8__locals21.itemView.FKMGFPCGHDA();
			HEBLKPDMGBE(CS_0024_003C_003E8__locals21.itemView, JFDBEBMJNEE);
			if (KIFKOBBEPBO == CS_0024_003C_003E8__locals21.itemView)
			{
				KIFKOBBEPBO = null;
			}
		}
	}

	private void PGLHNKLGICP()
	{
		BAEPBJLJAIJ();
		if (CCCMPPGADDC <= 0)
		{
			int bEKOANBFPMD = BEKOANBFPMD;
			BEKOANBFPMD = -1;
			if (bEKOANBFPMD >= 0)
			{
				MEHIAHBDJNJ(bEKOANBFPMD);
			}
		}
	}

	private void OFCLNIHKFLK(BIKKOGPIPOI AEPJJGGOCLM, int BPLEGJKIFAI)
	{
		bool flag = false;
		for (int i = 0; i < EADIJFAOEAK.Count && i < NPAMJOGLKHK.CGEIPFNNNGC.Count; i++)
		{
			if (EADIJFAOEAK.get_Item(i).IIOABMACGMK.gameObject.activeSelf && (NPAMJOGLKHK.CGEIPFNNNGC.get_Item(i).AEGLKLJCJJP == BPLEGJKIFAI || !BIKKOGPIPOI.PKDFNDMHMPB(AEPJJGGOCLM.CGEIPFNNNGC.get_Item(i).HLBEMDFFEFE, NPAMJOGLKHK.CGEIPFNNNGC.get_Item(i).HLBEMDFFEFE)))
			{
				LBOBODHMPDG(i, EADIJFAOEAK.get_Item(i));
				flag = true;
			}
		}
		if (flag && !DMCAIGNLJEH.PLAMJBKKFGJ)
		{
			BAEPBJLJAIJ();
		}
	}

	public RectTransform DLFEICJBLEO()
	{
		CIODBFHACPH();
		return BBNLIFKGNCP;
	}

	private void CFJODIKJPDF()
	{
		FJJBLMMBLJE?.Invoke();
	}

	public bool ILOBBLFCHLC(float MAFGBGEHLBJ, float ILCNIJGKBGA)
	{
		ScrollRect scrollRect = PJDIBFNAAMB();
		if (scrollRect == null || !scrollRect.vertical)
		{
			DIDPOCALJDD();
			return false;
		}
		float num = NCEEKHKAMOD.BNKKMLIHEDO(scrollRect, ILCNIJGKBGA);
		float num2 = Mathf.Clamp01(scrollRect.verticalNormalizedPosition + MAFGBGEHLBJ * num);
		if (Mathf.Approximately(num2, scrollRect.verticalNormalizedPosition))
		{
			DIDPOCALJDD();
			return false;
		}
		bool jLDANEKNAAH = MAFGBGEHLBJ > 0f && num2 < 1f;
		bool jLDANEKNAAH2 = MAFGBGEHLBJ < 0f && num2 > 0f;
		if (LHDCEGABNAC != null)
		{
			LHDCEGABNAC.parent.KJKHOEOBEPE(jLDANEKNAAH);
			LHDCEGABNAC.KJKHOEOBEPE(jLDANEKNAAH);
		}
		if (NOOFEIBKGKK != null)
		{
			NOOFEIBKGKK.parent.KJKHOEOBEPE(jLDANEKNAAH2);
			NOOFEIBKGKK.KJKHOEOBEPE(jLDANEKNAAH2);
		}
		scrollRect.StopMovement();
		scrollRect.verticalNormalizedPosition = num2;
		return true;
	}

	private void HKHMJAMDJMF()
	{
		ScrollRect scrollRect = PJDIBFNAAMB();
		if (!(scrollRect == null) && !(scrollRect.content == null))
		{
			scrollRect.StopMovement();
			scrollRect.verticalNormalizedPosition = 1f;
		}
	}

	private bool NDBKBJBFHPE()
	{
		if (!FKMIPEJIFKK.LOFOGNMBFPP || FKMIPEJIFKK.MBMOOOAHNJG != PBMDEOCFNFF.MBMOOOAHNJG)
		{
			return false;
		}
		if (EFPGPLGONFH != null && EFPGPLGONFH.CGEIPFNNNGC != DIKBGLPNPOJ)
		{
			BIIALIKPIPK();
		}
		if (EFPGPLGONFH == null)
		{
			EFPGPLGONFH = AIHEBCABBPC.CPHAJOBJLKL(DIKBGLPNPOJ, BPKIHJBDBLK, LKEONGBPBMG, JINGAOCKDKJ, FPMCLHNIHDN);
		}
		if (EFPGPLGONFH == null)
		{
			return false;
		}
		DMCAIGNLJEH.FLKHFKCODLD();
		EFPGPLGONFH.OOBMAFNFHCM(LJGOMOAMGFN, CCCMPPGADDC == 0);
		if (CCCMPPGADDC > 0)
		{
			PGOPMGCLNAK = true;
		}
		return true;
	}

	private bool PJMDDNGHKFH(RectTransform PELLKEJMBKO)
	{
		ScrollRect scrollRect = PJDIBFNAAMB();
		if (scrollRect == null || PELLKEJMBKO == null || !PELLKEJMBKO.gameObject.activeInHierarchy)
		{
			return false;
		}
		return NCGOPKDBLGJ.LDBLIHCLJFN(scrollRect, PELLKEJMBKO);
	}

	internal void DHDLEDOGAEG()
	{
		NLCDFNONHMD?.onClick.RemoveListener(CFJODIKJPDF);
		Canvas.willRenderCanvases -= AIPNHPPKPPJ;
		AGHHMENBCAK(IDJOLHPECMD: false);
		IBHCOAFOJMJ();
		GCJFPPHFNBE = null;
		NPAMJOGLKHK = BIKKOGPIPOI.KCACOICILOO;
		LJGOMOAMGFN = 0;
		CBMEFBPMEDK = null;
		OMJJOPJMJBH = null;
		CCCMPPGADDC = 0;
		PGOPMGCLNAK = false;
		PPCFHFNIPDO = false;
	}

	internal void HAPMBOGHLGF()
	{
		CBIOADGNEKI();
		if (FKMIPEJIFKK.MEEDMDMIPFM != null)
		{
			FKMIPEJIFKK.MEEDMDMIPFM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		FKMIPEJIFKK = default;
		DIKBGLPNPOJ = null;
	}

	public void DCIALPAMCIM(Func<EKOFJMJNECE, bool> IFNENENLBFL)
	{
		MJHFBKDLMIF CS_0024_003C_003E8__locals2 = new MJHFBKDLMIF();
		CS_0024_003C_003E8__locals2.canEquip = IFNENENLBFL;
		GDPDFIOMCHD.GJNEAMHFIAD((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.CIAALIDINMA(CS_0024_003C_003E8__locals2.canEquip);
		});
	}

	public RectTransform OHBBMBOEFFF()
	{
		if (!(FKMIPEJIFKK.DJIFACDBNNE != null))
		{
			return EDICDGJFIHB();
		}
		return FKMIPEJIFKK.DJIFACDBNNE;
	}

	internal void LPPCEGJDNNF()
	{
		NFPCBJLKFBL = false;
		IOMNFLBHFDN = false;
		DMCAIGNLJEH?.FLKHFKCODLD();
		BEKOANBFPMD = -1;
	}

	internal void OHAKLFNBKDL()
	{
		CCCMPPGADDC++;
	}

	internal void GOBJDFJKKBH(BIKKOGPIPOI MJCKAFAFJCH, int BPLEGJKIFAI, Action<BOIMMELAFPE> NPAAKADGJPE, Func<HIHIFAFGBPG, string> NOJAHLPAGPH)
	{
		MJCKAFAFJCH = MJCKAFAFJCH ?? BIKKOGPIPOI.KCACOICILOO;
		if (!(DIKBGLPNPOJ == null))
		{
			if (EFPGPLGONFH != null)
			{
				HPJCOFDKGJA(MJCKAFAFJCH, NPAAKADGJPE, NOJAHLPAGPH);
				NDBKBJBFHPE();
			}
			else if (!MJCKAFAFJCH.KCHAFIOJBHI(NPAMJOGLKHK) || (!DMCAIGNLJEH.PLAMJBKKFGJ && EADIJFAOEAK.Count != MJCKAFAFJCH.FLJNHFNNBJA))
			{
				NPPMGBDIKHJ(MJCKAFAFJCH, NPAAKADGJPE, NOJAHLPAGPH);
			}
			else
			{
				BIKKOGPIPOI nPAMJOGLKHK = NPAMJOGLKHK;
				HPJCOFDKGJA(MJCKAFAFJCH, NPAAKADGJPE, NOJAHLPAGPH);
				OFCLNIHKFLK(nPAMJOGLKHK, BPLEGJKIFAI);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NAFEBKAKMKC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mBoxItemListChild");
		IHIJHAILENE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BagSearchState");
		MPMLHDGDDHH = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_BagSearch");
		HMDJNFNEDLA = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_BagSearching");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		NLCDFNONHMD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AllTransfer");
		LHDCEGABNAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBoxItemListChild_ScrollBar_Top");
		NOOFEIBKGKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBoxItemListChild_ScrollBar_Bottom");
		DIKBGLPNPOJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mBoxItemScrollListChild");
	}

	public RectTransform EDICDGJFIHB()
	{
		return FKMIPEJIFKK.MEEDMDMIPFM as RectTransform;
	}

	public void MEHIAHBDJNJ(int MFKPKHGPOCK)
	{
		if (EFPGPLGONFH != null && OAKMMFBFEID(MFKPKHGPOCK, out var MKBEJPGNALH))
		{
			EFPGPLGONFH.HBCPCMCHKAA(MKBEJPGNALH);
		}
		else if (!(DIKBGLPNPOJ == null) && MFKPKHGPOCK >= 0)
		{
			if (DMCAIGNLJEH.PLAMJBKKFGJ)
			{
				BEKOANBFPMD = MFKPKHGPOCK;
				return;
			}
			Canvas.ForceUpdateCanvases();
			PJMDDNGHKFH(GDPDFIOMCHD.BPJLIJJHJHP(MFKPKHGPOCK));
		}
	}

	private ScrollRect PJDIBFNAAMB()
	{
		if (!FKMIPEJIFKK.LOFOGNMBFPP || !(DIKBGLPNPOJ != null))
		{
			return null;
		}
		return NCGOPKDBLGJ.DGOCNHCLOMA(DIKBGLPNPOJ.transform);
	}

	public void DIDPOCALJDD()
	{
		PJDIBFNAAMB()?.StopMovement();
		LHDCEGABNAC.KJKHOEOBEPE(JLDANEKNAAH: false);
		NOOFEIBKGKK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void HEBLKPDMGBE(BOIMMELAFPE IIAFALNHEHI, int MFKPKHGPOCK)
	{
		Action<EKOFJMJNECE> fAPMMFAGJFE = ((BPKIHJBDBLK != null) ? new Action<EKOFJMJNECE>(BPKIHJBDBLK.CPMFFJBHONB) : null);
		Func<EKOFJMJNECE, bool> iFNENENLBFL = ((BPKIHJBDBLK != null) ? new Func<EKOFJMJNECE, bool>(BPKIHJBDBLK.GFBEEHOFBJP) : null);
		Func<EKOFJMJNECE, bool> cBKHODCDPLM = ((BPKIHJBDBLK != null) ? new Func<EKOFJMJNECE, bool>(BPKIHJBDBLK.MGPJGHFCIDJ) : null);
		IIAFALNHEHI?.MIPJAAHFLBB(new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.TempBag,
			DMPHBCMIKDG = MFKPKHGPOCK
		}, fAPMMFAGJFE, iFNENENLBFL, cBKHODCDPLM);
	}

	private void ADHAPMMMAOA(int JFDBEBMJNEE, JCGNEDCDKPI DCNCKLOKFJM)
	{
		if (OAKMMFBFEID(JFDBEBMJNEE, out var MKBEJPGNALH) && MKBEJPGNALH >= 0 && MKBEJPGNALH < GCJFPPHFNBE.Count)
		{
			HIHIFAFGBPG hIHIFAFGBPG = GCJFPPHFNBE.get_Item(MKBEJPGNALH);
			if (hIHIFAFGBPG.AFFJPPPMDLD)
			{
				hIHIFAFGBPG.DCNCKLOKFJM = DCNCKLOKFJM;
				GCJFPPHFNBE.set_Item(MKBEJPGNALH, hIHIFAFGBPG);
				List<JFONFHECFLH> list = new List<JFONFHECFLH>(NPAMJOGLKHK.CGEIPFNNNGC);
				list.set_Item(MKBEJPGNALH, new JFONFHECFLH(MKBEJPGNALH, JFDBEBMJNEE, hIHIFAFGBPG));
				NPAMJOGLKHK = new BIKKOGPIPOI(list, NPAMJOGLKHK.FLJNHFNNBJA, NPAMJOGLKHK.CDLMLDNEGIM);
			}
		}
	}

	internal OLGDMJNMKHL CDOHBBEHOKC()
	{
		return FKMIPEJIFKK;
	}

	private RectTransform GAPLKCIACAJ(string IDCDGIOHPGO, RectTransform JPLJOEOEMIP, bool CEHPAIFMFEJ)
	{
		GameObject gameObject = new GameObject(IDCDGIOHPGO, typeof(RectTransform), typeof(CanvasGroup));
		gameObject.transform.SetParent(JPLJOEOEMIP, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = (CEHPAIFMFEJ ? new Vector2(0f, 1f) : new Vector2(0f, 0f));
		component.anchorMax = (CEHPAIFMFEJ ? new Vector2(1f, 1f) : new Vector2(1f, 0f));
		component.pivot = (CEHPAIFMFEJ ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0f));
		component.sizeDelta = new Vector2(0f, 30f);
		component.anchoredPosition = Vector2.zero;
		CanvasGroup component2 = gameObject.GetComponent<CanvasGroup>();
		component2.blocksRaycasts = false;
		component2.interactable = false;
		return component;
	}

	private void KMIBOLFPNBO(int HGBFLAPDKOG)
	{
		while (EADIJFAOEAK.Count > HGBFLAPDKOG)
		{
			int index = EADIJFAOEAK.Count - 1;
			BOIMMELAFPE bOIMMELAFPE = EADIJFAOEAK.get_Item(index);
			EADIJFAOEAK.RemoveAt(index);
			if (KIFKOBBEPBO == bOIMMELAFPE)
			{
				KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: false);
				KIFKOBBEPBO = null;
			}
			bOIMMELAFPE?.MHEEICBDOEE();
			if (bOIMMELAFPE?.IIOABMACGMK != null)
			{
				DIKBGLPNPOJ.BPKMAGBMFEB(bOIMMELAFPE.IIOABMACGMK);
			}
		}
		while (EADIJFAOEAK.Count < HGBFLAPDKOG)
		{
			Transform transform = DIKBGLPNPOJ.DADLGCOOECC();
			if (!(transform == null))
			{
				EADIJFAOEAK.Add(new BOIMMELAFPE(transform, BPKIHJBDBLK));
				continue;
			}
			break;
		}
	}

	internal void JDDLCCBHGPB()
	{
		if (IOMNFLBHFDN && !EOFDEJDGBAG && !(FKMIPEJIFKK.MEEDMDMIPFM == null) && FKMIPEJIFKK.MEEDMDMIPFM.gameObject.activeInHierarchy)
		{
			Vector3 lossyScale = FKMIPEJIFKK.MEEDMDMIPFM.lossyScale;
			if (lossyScale.x != 0f && lossyScale.y != 0f)
			{
				Canvas.ForceUpdateCanvases();
				IOMNFLBHFDN = false;
				HKHMJAMDJMF();
				EFPGPLGONFH?.DKJIFDOOJIO();
			}
		}
	}

	[CompilerGenerated]
	private bool JADOCBOEHDM()
	{
		if (NFPCBJLKFBL)
		{
			return DIKBGLPNPOJ != null;
		}
		return false;
	}

	public void CAALHPKIAFF(bool OFMHEEJAPAK, string LGDPPIJIBCL = null)
	{
		Text iHIJHAILENE = IHIJHAILENE;
		string fCMKJABEDAA;
		if (OFMHEEJAPAK)
		{
			fCMKJABEDAA = EBKIANCIKLJ.GMBACJEEACH(2002035);
		}
		else
		{
			fCMKJABEDAA = (string.IsNullOrEmpty(LGDPPIJIBCL) ? EBKIANCIKLJ.GMBACJEEACH(2002036) : LGDPPIJIBCL);
		}
		iHIJHAILENE.IADCEMBKBHK(fCMKJABEDAA);
		MPMLHDGDDHH.KJKHOEOBEPE(!OFMHEEJAPAK);
		HMDJNFNEDLA.KJKHOEOBEPE(OFMHEEJAPAK);
	}

	public void NPPMGBDIKHJ(BIKKOGPIPOI MJCKAFAFJCH, Action<BOIMMELAFPE> NPAAKADGJPE, Func<HIHIFAFGBPG, string> NOJAHLPAGPH)
	{
		if (DIKBGLPNPOJ == null)
		{
			return;
		}
		MJCKAFAFJCH = MJCKAFAFJCH ?? BIKKOGPIPOI.KCACOICILOO;
		BIKKOGPIPOI nPAMJOGLKHK = NPAMJOGLKHK;
		bool flag = MJCKAFAFJCH.KCHAFIOJBHI(nPAMJOGLKHK);
		HPJCOFDKGJA(MJCKAFAFJCH, NPAAKADGJPE, NOJAHLPAGPH);
		if (!NDBKBJBFHPE())
		{
			if (DMCAIGNLJEH.PLAMJBKKFGJ & flag)
			{
				OFCLNIHKFLK(nPAMJOGLKHK, -1);
				return;
			}
			if (!flag || DMCAIGNLJEH.PLAMJBKKFGJ || EADIJFAOEAK.Count < LJGOMOAMGFN)
			{
				JGFOKDBEJKB();
				return;
			}
			KMIBOLFPNBO(LJGOMOAMGFN);
			BCAFMNOHBEN();
			BAEPBJLJAIJ();
		}
	}

	public bool EHFALDOPJKI(BOIMMELAFPE IIAFALNHEHI, out int JFDBEBMJNEE)
	{
		return GDPDFIOMCHD.AOECGBMBAEF(IIAFALNHEHI, out JFDBEBMJNEE);
	}

	private void LKEONGBPBMG(int JFDBEBMJNEE, BOIMMELAFPE MPAEEPBKAFK)
	{
		GLKKPPJKAHL++;
		LBOBODHMPDG(JFDBEBMJNEE, MPAEEPBKAFK);
		if (KIFKOBBEPBO == MPAEEPBKAFK)
		{
			KIFKOBBEPBO = null;
		}
		MPAEEPBKAFK.KAEKFEPMOGF(ECACABAAFDJ: false);
		if (MPAEEPBKAFK.JPCDKDEOKMG.AFFJPPPMDLD && MPAEEPBKAFK.JPCDKDEOKMG.FJLPDJOIEAI == OFJODKDDJEM)
		{
			KIFKOBBEPBO = MPAEEPBKAFK;
			MPAEEPBKAFK.KAEKFEPMOGF(ECACABAAFDJ: true);
		}
	}

	public void JELIDEMHDFD(BOIMMELAFPE IIAFALNHEHI)
	{
		OFJODKDDJEM = ((IIAFALNHEHI != null && IIAFALNHEHI.JPCDKDEOKMG.AFFJPPPMDLD) ? IIAFALNHEHI.JPCDKDEOKMG.FJLPDJOIEAI : 0);
		if (KIFKOBBEPBO == IIAFALNHEHI)
		{
			KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: true);
			return;
		}
		KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: false);
		KIFKOBBEPBO = IIAFALNHEHI;
		KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: true);
	}

	[IteratorStateMachine(typeof(DPPFPNCBDOM))]
	private IEnumerable<object> NKNJGMPFNKC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DPPFPNCBDOM(-2)
		{
			_003C_003E4__this = this
		};
	}

	internal void NPDJBGDADBE()
	{
		BEKOANBFPMD = -1;
		IOMNFLBHFDN = true;
	}

	private void CIODBFHACPH()
	{
		AIPNHPPKPPJ();
		if (!(BBNLIFKGNCP != null) || !(FANPGDOKMBP != null))
		{
			RectTransform rectTransform = OBIGHCDCNDF();
			if (!(rectTransform == null))
			{
				BBNLIFKGNCP = GAPLKCIACAJ("TempBagAutoScrollTop", rectTransform, CEHPAIFMFEJ: true);
				FANPGDOKMBP = GAPLKCIACAJ("TempBagAutoScrollBottom", rectTransform, CEHPAIFMFEJ: false);
			}
		}
	}

	private void BCAFMNOHBEN()
	{
		GDPDFIOMCHD.NIJCKENBIHJ();
		for (int i = 0; i < EADIJFAOEAK.Count; i++)
		{
			LBOBODHMPDG(i, EADIJFAOEAK.get_Item(i));
		}
	}

	public bool DHENCANJBNO(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		MFKPKHGPOCK = -1;
		if (OPDINALDEFI(HOCCILHDMBC, PKONBMECNDM))
		{
			return GDPDFIOMCHD.DHENCANJBNO(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK);
		}
		return false;
	}

	internal void NGDEFCEECAA()
	{
		if (CCCMPPGADDC != 0)
		{
			CCCMPPGADDC--;
			if (CCCMPPGADDC == 0 && PGOPMGCLNAK)
			{
				PGOPMGCLNAK = false;
				PGLHNKLGICP();
			}
		}
	}

	public AJPHANBFPEK(Transform IIHMKDNGOAA, JJDOKEJBKHO NENGOOHEDMN = null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LMKAJGHKKKN(KGLHBNLBMMA: false, NGADOECMJMP: true);
		BPKIHJBDBLK = NENGOOHEDMN;
		ScrollRect scrollRect = ((DIKBGLPNPOJ != null) ? NCGOPKDBLGJ.DGOCNHCLOMA(DIKBGLPNPOJ.transform) : null);
		RectTransform nNCFKKMDFFN = ((!(scrollRect != null)) ? (IIHMKDNGOAA as RectTransform) : ((scrollRect.content != null) ? scrollRect.content : (scrollRect.transform as RectTransform)));
		PBMDEOCFNFF = new OLGDMJNMKHL(IIHMKDNGOAA, DIKBGLPNPOJ, nNCFKKMDFFN, PBHPHDAAODH: true);
		FKMIPEJIFKK = PBMDEOCFNFF;
		NAFPBLLLBAE();
	}

	public void FDCFJGFDDIL(bool AKCGDMPJNAA)
	{
		KBFDPFAHMIL CS_0024_003C_003E8__locals3 = new KBFDPFAHMIL();
		CS_0024_003C_003E8__locals3.showWeight = AKCGDMPJNAA;
		FDIIEIFKBLE = CS_0024_003C_003E8__locals3.showWeight;
		GDPDFIOMCHD.GJNEAMHFIAD((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.FDCFJGFDDIL(CS_0024_003C_003E8__locals3.showWeight);
		});
	}

	private RectTransform OBIGHCDCNDF()
	{
		return PEALDPNOJNN() ?? EDICDGJFIHB();
	}

	public bool OPMCNIIFIHO(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		MFKPKHGPOCK = -1;
		IIAFALNHEHI = null;
		if (OPDINALDEFI(HOCCILHDMBC, PKONBMECNDM))
		{
			return GDPDFIOMCHD.OPMCNIIFIHO(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK, out IIAFALNHEHI);
		}
		return false;
	}

	public void PLPMKHCEFHH(int JFDBEBMJNEE)
	{
		if (!(DIKBGLPNPOJ == null) && OAKMMFBFEID(JFDBEBMJNEE, out var MKBEJPGNALH))
		{
			if (EFPGPLGONFH != null)
			{
				EFPGPLGONFH.GKHIABNLNHG(MKBEJPGNALH);
			}
			else if (MKBEJPGNALH < EADIJFAOEAK.Count && EADIJFAOEAK.get_Item(MKBEJPGNALH).IIOABMACGMK.gameObject.activeSelf)
			{
				LBOBODHMPDG(MKBEJPGNALH, EADIJFAOEAK.get_Item(MKBEJPGNALH));
				BAEPBJLJAIJ();
			}
		}
	}

	public void APHONHMEMJG(int JFDBEBMJNEE, JCGNEDCDKPI DCNCKLOKFJM)
	{
		ADHAPMMMAOA(JFDBEBMJNEE, DCNCKLOKFJM);
		if (OAKMMFBFEID(JFDBEBMJNEE, out var _))
		{
			PLPMKHCEFHH(JFDBEBMJNEE);
		}
	}

	public void MFCJPDELFJN(int JFDBEBMJNEE)
	{
		GDPDFIOMCHD.MFCJPDELFJN(JFDBEBMJNEE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		NFPCBJLKFBL = IDJOLHPECMD;
		if (!IDJOLHPECMD)
		{
			IOMNFLBHFDN = false;
			DMCAIGNLJEH.FLKHFKCODLD();
			BEKOANBFPMD = -1;
		}
		if (FKMIPEJIFKK.MEEDMDMIPFM != null)
		{
			FKMIPEJIFKK.MEEDMDMIPFM.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	public void IBHCOAFOJMJ()
	{
		CBIOADGNEKI();
	}

	private void BAEPBJLJAIJ()
	{
		if (CCCMPPGADDC > 0)
		{
			PGOPMGCLNAK = true;
			return;
		}
		if (EFPGPLGONFH != null)
		{
			EFPGPLGONFH.DKJIFDOOJIO();
			JDDLCCBHGPB();
			return;
		}
		RectTransform rectTransform = ((DIKBGLPNPOJ != null) ? (DIKBGLPNPOJ.transform as RectTransform) : null);
		if (rectTransform != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			Canvas.ForceUpdateCanvases();
		}
		FPMCLHNIHDN();
		JDDLCCBHGPB();
	}

	public RectTransform BPJLIJJHJHP(int MFKPKHGPOCK)
	{
		return GDPDFIOMCHD.BPJLIJJHJHP(MFKPKHGPOCK);
	}

	public bool OPDINALDEFI(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!FKMIPEJIFKK.LOFOGNMBFPP)
		{
			return true;
		}
		RectTransform rectTransform = PEALDPNOJNN();
		if (rectTransform != null && rectTransform.gameObject.activeInHierarchy)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, HOCCILHDMBC, PKONBMECNDM);
		}
		return false;
	}

	private void AIPNHPPKPPJ()
	{
		RectTransform rectTransform = ((DIKBGLPNPOJ != null) ? (DIKBGLPNPOJ.transform as RectTransform) : null);
		RectTransform rectTransform2 = ((HLKMGIMCGGN != null) ? (HLKMGIMCGGN.transform.parent as RectTransform) : null);
		if (!(rectTransform == null) && !(rectTransform2 == null) && !(rectTransform2 == rectTransform))
		{
			rectTransform.GetWorldCorners(OEPJCNDNCLO);
			Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
			Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
			for (int i = 0; i < OEPJCNDNCLO.Length; i++)
			{
				Vector2 rhs = rectTransform2.InverseTransformPoint(OEPJCNDNCLO[i]);
				vector = Vector2.Min(vector, rhs);
				vector2 = Vector2.Max(vector2, rhs);
			}
			Vector2 a = vector2 - vector;
			Vector3 position = rectTransform2.TransformPoint(vector + Vector2.Scale(a, rectTransform2.pivot));
			rectTransform2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, a.x);
			rectTransform2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, a.y);
			rectTransform2.position = position;
			RectTransform rectTransform3 = HLKMGIMCGGN.transform as RectTransform;
			if (rectTransform3 != null)
			{
				rectTransform3.localRotation = Quaternion.identity;
				rectTransform3.localScale = Vector3.one;
				rectTransform3.anchorMin = Vector2.zero;
				rectTransform3.anchorMax = Vector2.one;
				Vector2 vector3 = new Vector2(10f, 10f);
				rectTransform3.offsetMin = -vector3;
				rectTransform3.offsetMax = vector3;
				Vector3 localPosition = rectTransform3.localPosition;
				localPosition.z = 0f;
				rectTransform3.localPosition = localPosition;
			}
		}
	}

	public void KMKFIOILMNF(BIKKOGPIPOI MJCKAFAFJCH, Action<BOIMMELAFPE> NPAAKADGJPE, Func<HIHIFAFGBPG, string> NOJAHLPAGPH)
	{
		if (!(DIKBGLPNPOJ == null))
		{
			HPJCOFDKGJA(MJCKAFAFJCH, NPAAKADGJPE, NOJAHLPAGPH);
			GDPDFIOMCHD.NIJCKENBIHJ();
			OFJODKDDJEM = 0L;
			KIFKOBBEPBO?.KAEKFEPMOGF(ECACABAAFDJ: false);
			KIFKOBBEPBO = null;
			JGFOKDBEJKB();
		}
	}

	public POEKHHPIFHJ JEPFPJPICDK(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK < 0 || !GDPDFIOMCHD.FEMDAIGDPKA(MFKPKHGPOCK, out var IIAFALNHEHI))
		{
			return POEKHHPIFHJ.AFJFBDFDAPO(PBBOFCFIFIO);
		}
		return POEKHHPIFHJ.CKJLBPBMKCJ(IIAFALNHEHI);
	}

	internal bool OCPANABIHAP(OLGDMJNMKHL EIPIMJNNHOG)
	{
		if (!EIPIMJNNHOG.AFFJPPPMDLD)
		{
			return false;
		}
		if ((object)FKMIPEJIFKK.MEEDMDMIPFM == EIPIMJNNHOG.MEEDMDMIPFM && (object)FKMIPEJIFKK.MBMOOOAHNJG == EIPIMJNNHOG.MBMOOOAHNJG)
		{
			FKMIPEJIFKK = EIPIMJNNHOG;
			DIKBGLPNPOJ = EIPIMJNNHOG.MBMOOOAHNJG;
			FKMIPEJIFKK.MEEDMDMIPFM.gameObject.JMHGAPHAOEO(NFPCBJLKFBL);
			return true;
		}
		CBIOADGNEKI();
		if (FKMIPEJIFKK.MEEDMDMIPFM != null)
		{
			FKMIPEJIFKK.MEEDMDMIPFM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		FKMIPEJIFKK = EIPIMJNNHOG;
		DIKBGLPNPOJ = EIPIMJNNHOG.MBMOOOAHNJG;
		FKMIPEJIFKK.MEEDMDMIPFM.gameObject.JMHGAPHAOEO(NFPCBJLKFBL);
		return true;
	}

	public void MHEEICBDOEE()
	{
		DHDLEDOGAEG();
		FJJBLMMBLJE = null;
		if (BBNLIFKGNCP != null)
		{
			BBNLIFKGNCP.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(BBNLIFKGNCP.gameObject);
			BBNLIFKGNCP = null;
		}
		if (FANPGDOKMBP != null)
		{
			FANPGDOKMBP.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(FANPGDOKMBP.gameObject);
			FANPGDOKMBP = null;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	internal OLGDMJNMKHL PKHEDBJMNGA()
	{
		return PBMDEOCFNFF;
	}

	private bool OAKMMFBFEID(int LMCBDJOGDPA, out int MKBEJPGNALH)
	{
		for (int i = 0; i < NPAMJOGLKHK.CGEIPFNNNGC.Count; i++)
		{
			if (NPAMJOGLKHK.CGEIPFNNNGC.get_Item(i).AEGLKLJCJJP == LMCBDJOGDPA)
			{
				MKBEJPGNALH = i;
				return true;
			}
		}
		MKBEJPGNALH = -1;
		return false;
	}

	private void JGFOKDBEJKB()
	{
		GLKKPPJKAHL++;
		if (NDBKBJBFHPE())
		{
			return;
		}
		DMCAIGNLJEH.FLKHFKCODLD();
		KMIBOLFPNBO(Math.Min(EADIJFAOEAK.Count, LJGOMOAMGFN));
		GDPDFIOMCHD.NIJCKENBIHJ();
		foreach (BOIMMELAFPE item in EADIJFAOEAK)
		{
			item.IIOABMACGMK.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		DMCAIGNLJEH.GHOLMHKJBOP(NKNJGMPFNKC().GetEnumerator(), () => NFPCBJLKFBL && DIKBGLPNPOJ != null, 8, PGLHNKLGICP);
	}

	private void BIIALIKPIPK()
	{
		EFPGPLGONFH?.Dispose();
		EFPGPLGONFH = null;
	}
}
