using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using CommonFrameWork;
using DG.Tweening;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WXB;

public class MHCKECCEIAH
{
	[CompilerGenerated]
	private sealed class DFMFFOFEFCO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Canvas c;

		public int order;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBF*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBF*/;
			}
		}

		[DebuggerHidden]
		public DFMFFOFEFCO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				c.overrideSorting = true;
				c.sortingOrder = order;
				return false;
			}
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
	}

	[CompilerGenerated]
	private sealed class DAKAIDELKIJ
	{
		public ScrollRect mScrollRect;

		internal Vector2 KPFMLJLBFHF()
		{
			return mScrollRect.normalizedPosition;
		}

		public DAKAIDELKIJ()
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

		internal void MOHDPHPBLPO(Vector2 p)
		{
			mScrollRect.normalizedPosition = p;
		}
	}

	[CompilerGenerated]
	private sealed class PIHJLDOPEDG
	{
		public Action<object> callback;

		public PIHJLDOPEDG()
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

		internal void MPIIBCAJAHM(IIHFENCJAGM node)
		{
			if (callback != null && node is CPHJAFAIBON)
			{
				CPHJAFAIBON cPHJAFAIBON = (CPHJAFAIBON)node;
				callback(cPHJAFAIBON.IBFKGAPNGGN);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GLECAACDJGD
	{
		public Action callback;

		public GLECAACDJGD()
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

		internal void PNGMBDCMAAO(int _)
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class PFHLJJONDNL
	{
		public DKNLBJLDEBP core;

		public uint gunId;

		public PFHLJJONDNL()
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

		internal void HHILEHBBCNA()
		{
			if (core == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398052));
				return;
			}
			PDALJIJKOCI.DPJAJKGAKNJ lCHDHKPOFMB = new PDALJIJKOCI.DPJAJKGAKNJ
			{
				OMPKIALFHKL = gunId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.RemouldCoreMainPanel, lCHDHKPOFMB);
		}
	}

	public static void GPAHFGCPCKK(Image HOLIGFLIEDK, string FIKLEEAPNAC)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0003: Unknown opcode: 0xCC*/;
	}

	public static RectTransform LBDMPBPAJNK(GameObject IIHMKDNGOAA)
	{
		//IL_0003: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0005: Stack underflow*/ != IIHMKDNGOAA)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: ldloca 26 (out-of-bounds)*/;
		/*Error: End of method reached without returning.*/;
	}

	public static GameObject NAKKHKJGNLP(Vector3 HIBJHKBGELE, Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject();
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		if (NMMILDIJDLE != null)
		{
			rectTransform.SetParent(NMMILDIJDLE);
		}
		rectTransform.anchoredPosition = HIBJHKBGELE;
		rectTransform.localScale = Vector3.one;
		return gameObject;
	}

	public static Text GHANPBPAOJN(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Text>();
	}

	public static ScrollRect PJDIBFNAAMB(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<ScrollRect>();
	}

	public static void GDJCPNOHDBL(GameObject PJIBLJBPEAO)
	{
		UITextGroupUp component = PJIBLJBPEAO.GetComponent<UITextGroupUp>();
		if (component != null)
		{
			component.IJBBBNBGFFC();
		}
	}

	public static float JOLEOHDADKG(Material DJJEAPHOLIM, string LOFOELMBDBM)
	{
		return DJJEAPHOLIM.GetFloat(LOFOELMBDBM);
	}

	public static GridLayoutGroup DCJBMFKOAKE(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<GridLayoutGroup>();
	}

	public static EventTriggerListener KKIHAGBLDDF(GameObject FCPHELHEKAD)
	{
		return EventTriggerListener.GMBACJEEACH(FCPHELHEKAD);
	}

	public static Image JOCIONIAONN(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Image>();
	}

	public MHCKECCEIAH()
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

	public static void GPAHFGCPCKK(Text MKFDCACOKJK, Color OCENJLDGBOM)
	{
		if (MKFDCACOKJK != null)
		{
			MKFDCACOKJK.color = OCENJLDGBOM;
		}
	}

	public static void LDKIHMJKFLP(GameObject BPNAMLNEDMJ, Action<object> JJKNCOLEFOO = null)
	{
		PIHJLDOPEDG CS_0024_003C_003E8__locals3 = new PIHJLDOPEDG();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		if (!(BPNAMLNEDMJ != null))
		{
			return;
		}
		SymbolTextEvent component = null;
		if (!BPNAMLNEDMJ.TryGetComponent<SymbolTextEvent>(out component))
		{
			return;
		}
		component.OnClick.AddListener((IIHFENCJAGM node) =>
		{
			if (CS_0024_003C_003E8__locals3.callback != null && node is CPHJAFAIBON)
			{
				CPHJAFAIBON cPHJAFAIBON = (CPHJAFAIBON)node;
				CS_0024_003C_003E8__locals3.callback(cPHJAFAIBON.IBFKGAPNGGN);
			}
		});
	}

	public static void AEADHDGMMFL(GameObject OIAPNLFMIFI, Transform JPFCMHEDDEJ)
	{
		OIAPNLFMIFI.transform.SetParent(JPFCMHEDDEJ);
		OIAPNLFMIFI.transform.localScale = Vector3.one;
		OIAPNLFMIFI.transform.localPosition = Vector3.zero;
		OIAPNLFMIFI.transform.localEulerAngles = Vector3.zero;
	}

	private static Vector3 FDDDFCPBLPP(RectTransform IEELGIJIDAL)
	{
		Vector3 vector = new Vector3((0.5f - IEELGIJIDAL.pivot.x) * IEELGIJIDAL.rect.size.x, (0.5f - IEELGIJIDAL.pivot.y) * IEELGIJIDAL.rect.size.y, 0f);
		Vector3 position = IEELGIJIDAL.localPosition + vector;
		return IEELGIJIDAL.parent.TransformPoint(position);
	}

	public static void MEHAAEBGLAJ(int KFHKDLHKMLC)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		if (string.IsNullOrEmpty(text))
		{
			text = "";
		}
		PDOCNHDPILG.DBMKKEFBMDF(text);
	}

	public static void OKCNHECNLBJ(GameObject PJIBLJBPEAO)
	{
		UITypeWriteComponent component = PJIBLJBPEAO.GetComponent<UITypeWriteComponent>();
		if (component != null)
		{
			component.GMCLLBHDDGA();
		}
	}

	public static void FELOEMALJIO(GameObject PJIBLJBPEAO, float DLHPFKFFJNH, float ONFIHEPMCAI, float EBBGLGDHHEC, TweenCallback JJKNCOLEFOO = null)
	{
		LayoutElement component = PJIBLJBPEAO.GetComponent<LayoutElement>();
		if (component != null)
		{
			component.minHeight = DLHPFKFFJNH;
			component.DOMinSize(new Vector2(component.preferredWidth, ONFIHEPMCAI), EBBGLGDHHEC).SetAutoKill(autoKillOnCompletion: true).OnComplete(JJKNCOLEFOO)
				.SetEase(Ease.Linear);
		}
	}

	public static Sprite DNBKKMFEALF(ulong GNJBJFIDANB)
	{
		return MJHJCPICCOD.DNBKKMFEALF(GNJBJFIDANB);
	}

	public static string HIGIFJNJEGD(MLKDHFOFLBM IMANAFKHDDF)
	{
		if (IMANAFKHDDF == null)
		{
			return string.Empty;
		}
		string text = ((IMANAFKHDDF.KAABCJHOAGA == 1) ? HOMJKCMHFCE.MLEHGIHHCMN((PIMBOIHDNAI)IMANAFKHDDF.IHCHOJFOAAJ) : JAKCDKEDCOA(IMANAFKHDDF.FJPEDDJOIPP.ToList(), IMANAFKHDDF.KAABCJHOAGA));
		long num = IMANAFKHDDF.KCBLOEFADDH;
		if (text.Length == 0)
		{
			text = ((DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num) ? HOMJKCMHFCE.OEFJKLGKDEC(103050) : HOMJKCMHFCE.OEFJKLGKDEC(903001));
		}
		return text;
	}

	public static string HIGIFJNJEGD(uint ACLCIKLAFPD)
	{
		MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(ACLCIKLAFPD);
		if (dataById == null)
		{
			return string.Empty;
		}
		return HIGIFJNJEGD(dataById);
	}

	public static PointerClickHelper AJMHBDHNBLJ(GameObject PJIBLJBPEAO, Action JJKNCOLEFOO = null, GameObject IPPINOBEGBE = null)
	{
		return PointerClickHelper.GMBACJEEACH(PJIBLJBPEAO, JJKNCOLEFOO, IPPINOBEGBE);
	}

	public static string CMPBJMKGIOO(float GBCDHGCNHLD)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0003: Unknown opcode: 0x24*/;
	}

	public static void LMNJKPJOPIG(int KFHKDLHKMLC)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		if (string.IsNullOrEmpty(text))
		{
			text = "";
		}
		PDOCNHDPILG.DLPJCGHFIBL(text);
	}

	public static RectTransform LBDMPBPAJNK(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<RectTransform>();
	}

	public static PageScroll PJAGDIJLONP(Transform OFMMBJAKPIN)
	{
		return OFMMBJAKPIN.GetComponent<PageScroll>();
	}

	public static int PADMCDOEAHF(GameObject BPNAMLNEDMJ)
	{
		Canvas component = BPNAMLNEDMJ.GetComponent<Canvas>();
		if (component != null)
		{
			return component.sortingOrder;
		}
		return 0;
	}

	public static string PMCCOBJEEKE(uint CCFNJIAIHMB)
	{
		string text = "";
		if (CCFNJIAIHMB > 999999)
		{
			return "999K";
		}
		if (CCFNJIAIHMB >= 10000)
		{
			return CCFNJIAIHMB / 1000 + "K";
		}
		if (CCFNJIAIHMB >= 1100)
		{
			return Mathf.Floor(CCFNJIAIHMB * 10 / 1000) / 10f + "K";
		}
		if (CCFNJIAIHMB >= 1000)
		{
			return CCFNJIAIHMB / 1000 + "K";
		}
		return CCFNJIAIHMB.ToString();
	}

	public static Text HMMIFPNCNPO(Transform IIHMKDNGOAA)
	{
		if (!IANDFAJHPMP(IIHMKDNGOAA, LBLILAMHANB: true, out var AAKDAINNPBB))
		{
			return null;
		}
		return AAKDAINNPBB.LPGHBBNLIFA();
	}

	public static GameObject KKMIBJHIEFN(Transform IIHMKDNGOAA)
	{
		if (!IANDFAJHPMP(IIHMKDNGOAA, LBLILAMHANB: false, out var AAKDAINNPBB))
		{
			return null;
		}
		return AAKDAINNPBB.GPJCOMGOKNB();
	}

	public static ButtonEventTriggerListener DCCGIKDBLPO(Component AAKDAINNPBB)
	{
		if (AAKDAINNPBB == null || AAKDAINNPBB.gameObject == null)
		{
			return null;
		}
		return ButtonEventTriggerListener.GMBACJEEACH(AAKDAINNPBB.gameObject);
	}

	public static bool EHBGPDFJLHD(PointerEventData IKDKPBFGCLO)
	{
		return DGFCIHCNDKP<RaycastTargetTag, IPointerEnterHandler>(IKDKPBFGCLO, ExecuteEvents.pointerEnterHandler);
	}

	public static void JEBIBGGFCJH(GameObject BPNAMLNEDMJ, int CJNEODFGAGP, bool LBFHNIPAJJH)
	{
		Canvas component = BPNAMLNEDMJ.GetComponent<Canvas>();
		if (component != null)
		{
			GameRoot.Instance.StartCoroutine(EGLMHDDDBEJ(component, CJNEODFGAGP));
			return;
		}
		component = BPNAMLNEDMJ.AddComponent<Canvas>();
		BPNAMLNEDMJ.AddComponent<GraphicRaycaster>();
		GameRoot.Instance.StartCoroutine(EGLMHDDDBEJ(component, CJNEODFGAGP));
	}

	public static void JPONKFKBDAO(Text EFAOABPGIJN, float NCAKKBGLALN)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Unknown opcode: 0xCD*/;
	}

	public static void JOFDNLKLDNM(Transform OFMMBJAKPIN)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public static ScrollRectWrap ILPHFDAFGGM(Transform PPJGFEAOAKE)
	{
		return PPJGFEAOAKE.GetComponent<ScrollRectWrap>();
	}

	public static double DJENGOLCBHF(double LGBKMADJNPD)
	{
		return Math.Floor(LGBKMADJNPD * 10.0) / 10.0;
	}

	public static void FCPKHGCPFAI(GameObject AEGBDPPNNHC, ScrollRect DGDEAALIDFK, Transform FCMKJABEDAA)
	{
		Canvas.ForceUpdateCanvases();
		FCMKJABEDAA.GetComponent<RectTransform>().anchoredPosition = new Vector2(FCMKJABEDAA.GetComponent<RectTransform>().anchoredPosition.x, DGDEAALIDFK.transform.InverseTransformPoint(FCMKJABEDAA.position).y - DGDEAALIDFK.transform.InverseTransformPoint(AEGBDPPNNHC.transform.position).y);
	}

	public static void AEADHDGMMFL(Transform OIAPNLFMIFI, Transform JPFCMHEDDEJ)
	{
		OIAPNLFMIFI.SetParent(JPFCMHEDDEJ);
		OIAPNLFMIFI.localScale = Vector3.one;
		OIAPNLFMIFI.localPosition = Vector3.zero;
		OIAPNLFMIFI.localEulerAngles = Vector3.zero;
	}

	public static string JAKCDKEDCOA(List<uint> OGDBLIAKPCP, uint KAABCJHOAGA = 0u)
	{
		List<string> list = new List<string>();
		string result = string.Empty;
		if (OGDBLIAKPCP != null)
		{
			int count = OGDBLIAKPCP.Count;
			for (int i = 0; i < count; i++)
			{
				uint num = OGDBLIAKPCP.get_Item(i);
				if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(num))
				{
					continue;
				}
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num, ignoreEmpty: true);
				if (dataById != null && KAABCJHOAGA == 0)
				{
					string item = "_";
					if (dataById.BFMLOLHOLPC.EFBNCCHMFCE.Length > 0)
					{
						item = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
					}
					list.Add(item);
				}
				else
				{
					IOCMAIHBBPM dataById2 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(num, ignoreEmpty: true);
					if (dataById2 != null)
					{
						list.Add(dataById2.BFMLOLHOLPC.EFBNCCHMFCE);
					}
				}
			}
		}
		int count2 = list.Count;
		if (count2 > 0)
		{
			result = ((count2 <= 1) ? list.get_Item(0) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240121), list.get_Item(0), list.get_Item(1)));
		}
		return result;
	}

	public static void ACCIFHIBJLL(GameObject PJIBLJBPEAO, int DCMNFNCAPJN, int ONFIHEPMCAI)
	{
		UITextGroupUp component = PJIBLJBPEAO.GetComponent<UITextGroupUp>();
		if (component != null)
		{
			component.LLCFHNLCHIG(DCMNFNCAPJN, ONFIHEPMCAI);
		}
	}

	public static void NMHPOPBODFP(GameObject BPNAMLNEDMJ)
	{
		if ((object)BPNAMLNEDMJ != null)
		{
			LHNGKALMHLN.PEFIOHEKKED<ButtonEventTriggerListener>(BPNAMLNEDMJ);
		}
	}

	public static void KPCFNCOPNGL(Transform OFMMBJAKPIN, Color EPCMFJADIGC)
	{
		foreach (Transform item in OFMMBJAKPIN)
		{
			ParticleSystem component = item.GetComponent<ParticleSystem>();
			if (component != null)
			{
				ParticleSystem.MainModule main = component.main;
				main.startColor = EPCMFJADIGC;
			}
		}
	}

	public static DragHelper PNLMMAKDLIO(GameObject FCPHELHEKAD)
	{
		return DragHelper.GMBACJEEACH(FCPHELHEKAD);
	}

	public static List<Animator> CBKGBBIMOHO(Transform OFMMBJAKPIN)
	{
		return (from s in OFMMBJAKPIN.GetComponentsInChildren<AniTime>(includeInactive: true)
			select s.transform.GetComponent<Animator>()).Where((Animator s) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ != -63)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
	}

	private static Vector3 DPFAIKBLHEC(RectTransform IEELGIJIDAL, Vector3 HLGOMBEFJGN)
	{
		return IEELGIJIDAL.InverseTransformPoint(HLGOMBEFJGN);
	}

	public static HorizontalLayoutGroup JMFAMCIILDF(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<HorizontalLayoutGroup>();
	}

	public static void EJKPNMLCMDN(GameObject PJIBLJBPEAO, long LMPKNNDBFFF, string CHBEHMCJIID)
	{
		UITimerCountDown component = PJIBLJBPEAO.GetComponent<UITimerCountDown>();
		if (component != null)
		{
			component.IFGLBFMEHCL(LMPKNNDBFFF, CHBEHMCJIID);
		}
	}

	public static Slider JHBHCKMGGJP(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Slider>();
	}

	public static DragHelper PNLMMAKDLIO(Transform HKBCEEOPING)
	{
		return DragHelper.GMBACJEEACH(HKBCEEOPING.gameObject);
	}

	public static ChildCenterScrollRect BIJJBNHAHOK(Transform PPJGFEAOAKE)
	{
		return PPJGFEAOAKE.GetComponent<ChildCenterScrollRect>();
	}

	public static Dropdown EHMEHLPHAKG(Transform OFMMBJAKPIN)
	{
		return OFMMBJAKPIN.GetComponent<Dropdown>();
	}

	public static string GEFJENOHGNG(string JLKAINFLEEA)
	{
		JLKAINFLEEA = Regex.Replace(JLKAINFLEEA, "(<color=(.*?)>|</color>)", "");
		return JLKAINFLEEA;
	}

	public static void GPAHFGCPCKK(Image HOLIGFLIEDK, Color OCENJLDGBOM)
	{
		if (HOLIGFLIEDK != null)
		{
			HOLIGFLIEDK.color = OCENJLDGBOM;
		}
	}

	public static void NHDIFCICGFB(Transform OFMMBJAKPIN, bool DIFGLDKONEM)
	{
		Button component = OFMMBJAKPIN.GetComponent<Button>();
		if (component != null)
		{
			component.interactable = DIFGLDKONEM;
		}
	}

	public static void DGGKOILCEBJ(Image HOLIGFLIEDK, float NCAKKBGLALN)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Unknown opcode: 0xCD*/;
	}

	public static ContentSizeFitter GLNAMNPCPDO(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<ContentSizeFitter>();
	}

	public static void EPPEPHDHKIB(GameObject PJIBLJBPEAO, string FCMKJABEDAA, string PINNJGNHNND)
	{
		UITypeWriteComponent component = PJIBLJBPEAO.GetComponent<UITypeWriteComponent>();
		if (component != null)
		{
			component.OPNAHNGODOD(FCMKJABEDAA, PINNJGNHNND);
		}
	}

	public static bool DEBIJHGDIEM(object BLBAOLKJKLI)
	{
		return BLBAOLKJKLI is LKNENPADGJP.GOEMMPHCNEN;
	}

	public static string BJCPODKDEGO(int IMBDBDFDNLH, int DFPCHKLPDKP = 1)
	{
		double value = (double)IMBDBDFDNLH / 10.0;
		return Math.Round(value, DFPCHKLPDKP).ToString($"F{DFPCHKLPDKP}") + "%";
	}

	public static GraphicRaycaster ENDAFNPJBLP(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<GraphicRaycaster>();
	}

	public static EventTriggerListener KKIHAGBLDDF(Transform PPJGFEAOAKE)
	{
		if (PPJGFEAOAKE != null)
		{
			return EventTriggerListener.GMBACJEEACH(PPJGFEAOAKE.gameObject);
		}
		return null;
	}

	public static void CCMCPMDPPFB(RectTransform OFMMBJAKPIN)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(OFMMBJAKPIN);
	}

	public static Vector2 ABOEGFPAOEA(RectTransform NMMILDIJDLE, Camera HHCDDBEAPGL, Vector3 MJKKFAGFKPA)
	{
		Vector2 localPoint = Vector2.zero;
		Vector3 vector = HHCDDBEAPGL.WorldToScreenPoint(MJKKFAGFKPA);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(NMMILDIJDLE, new Vector2(vector.x, vector.y), null, out localPoint);
		return localPoint;
	}

	public static string JIGDCDPACLM(string DKMPBDOFJNA, Text EFAOABPGIJN, float AJKFCPJPDHH = 0f)
	{
		if (string.IsNullOrEmpty(DKMPBDOFJNA))
		{
			return "";
		}
		if (AJKFCPJPDHH == 0f)
		{
			AJKFCPJPDHH = (EFAOABPGIJN.transform as RectTransform).rect.width;
			if (AJKFCPJPDHH <= 0f)
			{
				return "";
			}
		}
		int num = 0;
		Font font = EFAOABPGIJN.font;
		font.RequestCharactersInTexture(DKMPBDOFJNA, EFAOABPGIJN.fontSize, EFAOABPGIJN.fontStyle);
		CharacterInfo info = default;
		char[] array = DKMPBDOFJNA.ToArray();
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			char ch = array[i];
			font.GetCharacterInfo(ch, out info, EFAOABPGIJN.fontSize);
			num += info.advance;
			if ((float)num >= AJKFCPJPDHH && text.Length > 1)
			{
				text = text.Remove(i - 1, 1);
				text += "...";
				break;
			}
			text += ch;
		}
		return text;
	}

	[IteratorStateMachine(typeof(DFMFFOFEFCO))]
	private static IEnumerator EGLMHDDDBEJ(Canvas EPCMFJADIGC, int CJNEODFGAGP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DFMFFOFEFCO(0)
		{
			c = EPCMFJADIGC,
			order = CJNEODFGAGP
		};
	}

	public static bool OLLBBFPMHNF(PointerEventData IKDKPBFGCLO)
	{
		return DGFCIHCNDKP<RaycastTargetTag, IPointerClickHandler>(IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
	}

	public static ButtonTipsHelper IHBCJECPGDJ(GameObject LIAEABPMINF)
	{
		return LIAEABPMINF.GetComponent<ButtonTipsHelper>();
	}

	public static string GFMLNLHILGP(uint AJFGJAAAIDO, uint JFGFCAEPGNK)
	{
		string arg = PMCCOBJEEKE(AJFGJAAAIDO);
		string arg2 = PMCCOBJEEKE(JFGFCAEPGNK);
		return $"{arg}/{arg2}";
	}

	public static Scrollbar KGDPOOHLDOF(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Scrollbar>();
	}

	public static string NJPENNEPPKD(string AMPCMMGGMCM, string JKPHPOHJJMO, string FFLBCKLJGBM)
	{
		return AMPCMMGGMCM.Replace(JKPHPOHJJMO, FFLBCKLJGBM);
	}

	public static Sprite HHKDMGKOIIA(string IJIFPNKFDHP)
	{
		return Singleton<JIHMNDGPNMF>.Instance.OOIALDOLBOF("Icon/GunType", IJIFPNKFDHP);
	}

	public static void GPAHFGCPCKK(Text MKFDCACOKJK, string FIKLEEAPNAC)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0003: Unknown opcode: 0xCC*/;
	}

	public static VirtualList NNMEMCAMOPJ(Transform OFMMBJAKPIN)
	{
		return OFMMBJAKPIN.GetComponent<VirtualList>();
	}

	public static void KDGELADDEMN(RectTransform IEELGIJIDAL, ScrollRect CAIECOMPLCA, RectTransform NLKLHGOOPHG, bool KOIOGLNOFPH = false, float MKLGCENPBKL = -1f)
	{
		DAKAIDELKIJ CS_0024_003C_003E8__locals9 = new DAKAIDELKIJ();
		CS_0024_003C_003E8__locals9.mScrollRect = CAIECOMPLCA;
		Canvas.ForceUpdateCanvases();
		RectTransform rectTransform = CS_0024_003C_003E8__locals9.mScrollRect.AJCPPGBMDJO();
		Vector3 vector = DPFAIKBLHEC(rectTransform, FDDDFCPBLPP(IEELGIJIDAL));
		Vector3 vector2 = DPFAIKBLHEC(rectTransform, FDDDFCPBLPP(rectTransform)) - vector;
		vector2.z = 0f;
		if (!CS_0024_003C_003E8__locals9.mScrollRect.horizontal && !KOIOGLNOFPH)
		{
			vector2.x = 0f;
		}
		if (!CS_0024_003C_003E8__locals9.mScrollRect.vertical && !KOIOGLNOFPH)
		{
			vector2.y = 0f;
		}
		float num = 0f;
		num = ((NLKLHGOOPHG.rect.size.x - rectTransform.rect.size.x != 0f && vector2.x != 0f) ? (vector2.x / (NLKLHGOOPHG.rect.size.x - rectTransform.rect.size.x)) : 0f);
		float num2 = 0f;
		num2 = ((NLKLHGOOPHG.rect.size.y - rectTransform.rect.size.y != 0f && vector2.y != 0f) ? (vector2.y / (NLKLHGOOPHG.rect.size.y - rectTransform.rect.size.y)) : 0f);
		Vector2 vector3 = new Vector2(num, num2);
		Vector2 vector4 = CS_0024_003C_003E8__locals9.mScrollRect.normalizedPosition - vector3;
		if (CS_0024_003C_003E8__locals9.mScrollRect.movementType != ScrollRect.MovementType.Unrestricted)
		{
			vector4.x = Mathf.Clamp01(vector4.x);
			vector4.y = Mathf.Clamp01(vector4.y);
		}
		if (MKLGCENPBKL > 0f)
		{
			DOTween.To(() => CS_0024_003C_003E8__locals9.mScrollRect.normalizedPosition, (Vector2 p) =>
			{
				CS_0024_003C_003E8__locals9.mScrollRect.normalizedPosition = p;
			}, vector4, MKLGCENPBKL);
		}
		else
		{
			CS_0024_003C_003E8__locals9.mScrollRect.normalizedPosition = vector4;
		}
	}

	public static void DHCJJPFFODI(Transform OFMMBJAKPIN, float NLEPJEHDPIN, bool GDHJOCHEIDM)
	{
		foreach (Transform item in OFMMBJAKPIN)
		{
			Vector3 localScale = item.localScale;
			item.localScale = new Vector3(localScale.x * NLEPJEHDPIN, localScale.y * NLEPJEHDPIN, localScale.z * NLEPJEHDPIN);
		}
		if (GDHJOCHEIDM)
		{
			Vector3 localScale2 = OFMMBJAKPIN.localScale;
			OFMMBJAKPIN.localScale = new Vector3(localScale2.x * NLEPJEHDPIN, localScale2.y * NLEPJEHDPIN, localScale2.z * NLEPJEHDPIN);
		}
	}

	public static ScrollRectDragHelper DEFFPLNELEN(Transform HKBCEEOPING)
	{
		return ScrollRectDragHelper.GMBACJEEACH(HKBCEEOPING.gameObject);
	}

	public static void NDHOCIGLBBE()
	{
		Canvas.ForceUpdateCanvases();
	}

	public static ButtonTipsHelper IHBCJECPGDJ(Transform PPJGFEAOAKE)
	{
		return PPJGFEAOAKE.GetComponent<ButtonTipsHelper>();
	}

	public static VirtualListEx LODBBNONFNJ(Transform OFMMBJAKPIN)
	{
		return OFMMBJAKPIN.GetComponent<VirtualListEx>();
	}

	public static void AEADHDGMMFL(Transform OIAPNLFMIFI, Transform JPFCMHEDDEJ, bool LFLOHMENOJN)
	{
		OIAPNLFMIFI.SetParent(JPFCMHEDDEJ, LFLOHMENOJN);
		OIAPNLFMIFI.localScale = Vector3.one;
		OIAPNLFMIFI.localPosition = Vector3.zero;
		OIAPNLFMIFI.localEulerAngles = Vector3.zero;
	}

	public static List<FBNCONGEAON.CBCOKFEFNJB> PEENEOLGNFG(Transform KGBHHPOOMNB, RectTransform PJDKHNFAIBG)
	{
		List<FBNCONGEAON.CBCOKFEFNJB> list = new List<FBNCONGEAON.CBCOKFEFNJB>();
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		FBNCONGEAON.CBCOKFEFNJB cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		int iMBDBDFDNLH = 1;
		switch (DOIAAKIFOEE.HGIFCJABNKJ)
		{
		case JEDDCELOEPH.JEEDBIGHHOM.Performance:
			iMBDBDFDNLH = 0;
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Strategy:
			iMBDBDFDNLH = 1;
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Standard:
			iMBDBDFDNLH = 2;
			break;
		}
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80029).NHIJNFCHPLL), iMBDBDFDNLH, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80033).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80034).NHIJNFCHPLL), null, (int value1) =>
		{
			switch (value1)
			{
			case 0:
				DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Performance;
				break;
			case 1:
				DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Strategy;
				break;
			case 2:
				DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Standard;
				break;
			}
		});
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80398).NHIJNFCHPLL), (!DOIAAKIFOEE.DMBKNJJLPEJ) ? 1 : 0, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80106).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80107).NHIJNFCHPLL), null, (int value1) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}
			if (/*Error near IL_0032: Stack underflow*/ >= /*Error near IL_0032: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0034: Read out of bounds.*/;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80361).NHIJNFCHPLL), DOIAAKIFOEE.PNAIJIOMCBO, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80364).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80363).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80362).NHIJNFCHPLL), (int value1) =>
		{
			DOIAAKIFOEE.PNAIJIOMCBO = value1;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80406).NHIJNFCHPLL), DOIAAKIFOEE.EILABNCCLCN, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80364).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80363).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80362).NHIJNFCHPLL), (int value1) =>
		{
			DOIAAKIFOEE.EILABNCCLCN = value1;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80415).NHIJNFCHPLL), DOIAAKIFOEE.FNPFFHAGKMJ, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80364).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80363).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80362).NHIJNFCHPLL), (int value1) =>
		{
			DOIAAKIFOEE.FNPFFHAGKMJ = value1;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		int iMBDBDFDNLH2 = ((!Mathf.Approximately(DOIAAKIFOEE.JJCKEGMLLEG, DOIAAKIFOEE.HLGMCCPMDPJ)) ? (Mathf.Approximately(DOIAAKIFOEE.JJCKEGMLLEG, DOIAAKIFOEE.APPKFCMCALF) ? 1 : 2) : 0);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80037).NHIJNFCHPLL), iMBDBDFDNLH2, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80038).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80039).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80040).NHIJNFCHPLL), (int value1) =>
		{
			//IL_003f: Invalid comparison between I4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				if (7 <= (int)/*Error near IL_003d: ldloc 52 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0041: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error near IL_0006: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0041: Stack underflow*/ <= /*Error near IL_0041: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0041: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
		list.Add(cBCOKFEFNJB);
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
			gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
			cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
			cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80050).NHIJNFCHPLL), (!DOIAAKIFOEE.MEFGNCFIJIH) ? 1 : 0, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80035).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80036).NHIJNFCHPLL), null, (int value1) =>
			{
				DOIAAKIFOEE.MEFGNCFIJIH = value1 == 0;
			}, GJMBJCAGMFL: false);
			list.Add(cBCOKFEFNJB);
			gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
			gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
			cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
			cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80105).NHIJNFCHPLL), DOIAAKIFOEE.FPGMLHJBCMP, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80106).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80107).NHIJNFCHPLL), null, (int value1) =>
			{
				DOIAAKIFOEE.FPGMLHJBCMP = value1;
			}, GJMBJCAGMFL: false);
			list.Add(cBCOKFEFNJB);
		}
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80341).NHIJNFCHPLL), (!DOIAAKIFOEE.HGLFLOIKNKO) ? 1 : 0, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80343).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80342).NHIJNFCHPLL), null, (int value1) =>
		{
			DOIAAKIFOEE.HGLFLOIKNKO = value1 == 0;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80345).NHIJNFCHPLL), DOIAAKIFOEE.BMMABFOLLPO, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80346).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80347).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80348).NHIJNFCHPLL), (int value1) =>
		{
			DOIAAKIFOEE.BMMABFOLLPO = value1;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80370).NHIJNFCHPLL), (!DOIAAKIFOEE.GBHNNEPCAEG) ? 1 : 0, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80371).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80372).NHIJNFCHPLL), null, (int value) =>
		{
			DOIAAKIFOEE.GBHNNEPCAEG = value == 0;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab");
		gameObject.transform.SetParent(KGBHHPOOMNB, worldPositionStays: false);
		cBCOKFEFNJB = new FBNCONGEAON.CBCOKFEFNJB(PJDKHNFAIBG, gameObject.transform, PJDKHNFAIBG);
		cBCOKFEFNJB.LFIPAPHDPCE(HOMJKCMHFCE.OEFJKLGKDEC(399001), (!DOIAAKIFOEE.MLFKOCCGEKG) ? 1 : 0, HOMJKCMHFCE.OEFJKLGKDEC(399002), HOMJKCMHFCE.OEFJKLGKDEC(399003), null, (int value) =>
		{
			DOIAAKIFOEE.MLFKOCCGEKG = value == 0;
		}, GJMBJCAGMFL: false);
		list.Add(cBCOKFEFNJB);
		return list;
	}

	public static string ELMDPFFCAJH(float GBCDHGCNHLD)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(GBCDHGCNHLD);
		return $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
	}

	private static bool IANDFAJHPMP(Transform IIHMKDNGOAA, bool LBLILAMHANB, out PCKeyComponent AAKDAINNPBB)
	{
		AAKDAINNPBB = null;
		if (IIHMKDNGOAA == null)
		{
			LoggerHelper.Error("TryGetPCKeyComponent root is null");
			return false;
		}
		if (LBLILAMHANB)
		{
			AAKDAINNPBB = IIHMKDNGOAA.GetComponentInChildren<PCKeyComponent>();
		}
		else
		{
			AAKDAINNPBB = IIHMKDNGOAA.GetComponent<PCKeyComponent>();
		}
		if (AAKDAINNPBB == null)
		{
			LoggerHelper.Error("TryGetPCKeyComponent component is null, root is " + IIHMKDNGOAA.name);
			return false;
		}
		return true;
	}

	public static string DGFGJMINGKG(long CCFNJIAIHMB)
	{
		StringBuilder stringBuilder = new StringBuilder(5);
		double num = CCFNJIAIHMB;
		if (num >= 1000000000.0)
		{
			stringBuilder = stringBuilder.Append("G");
			num /= 1000000000.0;
			if (num >= 999.0)
			{
				num = 999.0;
			}
		}
		else if (num >= 1000000.0)
		{
			stringBuilder = stringBuilder.Append("M");
			num /= 1000000.0;
		}
		else if (num >= 1000.0)
		{
			stringBuilder = stringBuilder.Append("K");
			num /= 1000.0;
		}
		stringBuilder = ((stringBuilder.Length <= 0 || !(num >= 1.1) || !(num <= 9.9)) ? stringBuilder.Insert(0, (int)num) : stringBuilder.Insert(0, DJENGOLCBHF(num).ToString("F1")));
		return stringBuilder.ToString();
	}

	public static bool DGFCIHCNDKP<TTarget, TEventHandle>(PointerEventData IKDKPBFGCLO, ExecuteEvents.EventFunction<TEventHandle> MHKIACKALAG) where TTarget : RaycastTargetTag where TEventHandle : IEventSystemHandler
	{
		List<RaycastResult> list = global::HEBADPJFAAP<RaycastResult>.GMBACJEEACH();
		EventSystem.current.RaycastAll(IKDKPBFGCLO, list);
		foreach (RaycastResult item in list)
		{
			TTarget component = item.gameObject.GetComponent<TTarget>();
			if ((bool)component)
			{
				return ExecuteEvents.Execute(component.gameObject, IKDKPBFGCLO, MHKIACKALAG);
			}
		}
		list.Clear();
		global::HEBADPJFAAP<RaycastResult>.GCOIBHGFMOC(list);
		return false;
	}

	public static void GGGHPHBOBPP(string IHIJNGMLPPK)
	{
	}

	public static GFToggle CKMNMFJHPND(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<GFToggle>();
	}

	public static ScrollRectDragHelper DEFFPLNELEN(GameObject FCPHELHEKAD)
	{
		return ScrollRectDragHelper.GMBACJEEACH(FCPHELHEKAD);
	}

	public static ScrollRect PJDIBFNAAMB(GameObject IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<ScrollRect>();
	}

	public static ScrollCircle OHNFCHMIFJI(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<ScrollCircle>();
	}

	public static AnimationState BNANEMGGHPB(Animation MAMBHNAGHMB, string LOFOELMBDBM)
	{
		return MAMBHNAGHMB.get_Item(LOFOELMBDBM);
	}

	public static ButtonEventTriggerListener DCCGIKDBLPO(Transform HKBCEEOPING)
	{
		return ButtonEventTriggerListener.GMBACJEEACH(HKBCEEOPING.gameObject);
	}

	public static UIContainer KLMMJOECDIE(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<UIContainer>();
	}

	public static Vector3 BEMIOAOCOKA(RectTransform DDOKCNCKNOG, RectTransform ACMMFAMBNNB)
	{
		if (ACMMFAMBNNB == null || ACMMFAMBNNB == null)
		{
			return Vector3.zero;
		}
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(DDOKCNCKNOG, ACMMFAMBNNB);
		return new Vector3(bounds.center.x, bounds.center.y, bounds.center.z);
	}

	public static Toggle GCKGGFDPEBE(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Toggle>();
	}

	public static CanvasGroup ELHLLPHJKBF(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<CanvasGroup>();
	}

	public static AnimationKeyFrameEvent EOBDAIBAHGB(Transform HKBCEEOPING)
	{
		return HKBCEEOPING.GetComponent<AnimationKeyFrameEvent>();
	}

	public static bool FCAEJFNPHPF(string NJLELAOLJLP)
	{
		if (NJLELAOLJLP.Length > 7)
		{
			return false;
		}
		return Regex.IsMatch(NJLELAOLJLP, "^[\\u4E00-\\u9FA5A-Za-z0-9_]+$");
	}

	public static AnimationKeyFrameEvent EOBDAIBAHGB(GameObject FCPHELHEKAD)
	{
		return FCPHELHEKAD.GetComponent<AnimationKeyFrameEvent>();
	}

	public static ButtonEventTriggerListener OONELAGKPLO(Component HKBCEEOPING, uint FIKGBNBAOAI)
	{
		if (HKBCEEOPING == null || HKBCEEOPING.gameObject == null)
		{
			return null;
		}
		return ButtonEventTriggerListener.GMBACJEEACH(HKBCEEOPING.gameObject, FIKGBNBAOAI);
	}

	public static InputField FBKAGLMHCLJ(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<InputField>();
	}

	public static void AEADHDGMMFL(Transform OIAPNLFMIFI, GameObject JPFCMHEDDEJ)
	{
		OIAPNLFMIFI.SetParent(JPFCMHEDDEJ.transform);
		OIAPNLFMIFI.localScale = Vector3.one;
		OIAPNLFMIFI.localPosition = Vector3.zero;
		OIAPNLFMIFI.localEulerAngles = Vector3.zero;
	}

	public static Button JMMBMPEOOIA(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Button>();
	}

	public static ButtonEventTriggerListener OONELAGKPLO(GameObject FCPHELHEKAD, uint FIKGBNBAOAI)
	{
		return ButtonEventTriggerListener.GMBACJEEACH(FCPHELHEKAD, FIKGBNBAOAI);
	}

	public static float PMBFCHIOMDO(Transform BBMNEBPFMPL)
	{
		float num = BBMNEBPFMPL.position.z;
		Transform[] componentsInChildren = BBMNEBPFMPL.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			num = Mathf.Min(num, transform.position.z);
		}
		return num;
	}

	public static string DCGHMCOFJIE(int LGBKMADJNPD, int MJMCBLHHGFO = 7)
	{
		int num = (int)Math.Pow(10.0, MJMCBLHHGFO) - 1;
		if (LGBKMADJNPD <= num)
		{
			return LGBKMADJNPD.ToString();
		}
		return $"{num}";
	}

	public static Animator HLAGFBCMFPI(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Animator>();
	}

	public static string CBFNDBOIDOD(string EFBNCCHMFCE)
	{
		return Regex.Unescape(EFBNCCHMFCE);
	}

	public static ButtonEventTriggerListener DCCGIKDBLPO(GameObject FCPHELHEKAD)
	{
		return ButtonEventTriggerListener.GMBACJEEACH(FCPHELHEKAD);
	}

	public static int CAMOGAFPABE(string DKMPBDOFJNA, Text EFAOABPGIJN)
	{
		int num = 0;
		Font font = EFAOABPGIJN.font;
		font.RequestCharactersInTexture(DKMPBDOFJNA, EFAOABPGIJN.fontSize, EFAOABPGIJN.fontStyle);
		char[] array = DKMPBDOFJNA.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			font.GetCharacterInfo(array[i], out var info, EFAOABPGIJN.fontSize);
			num += info.advance;
		}
		return num;
	}

	public static Text HHLHDJKKDAG(Transform IIHMKDNGOAA)
	{
		if (!IANDFAJHPMP(IIHMKDNGOAA, LBLILAMHANB: false, out var AAKDAINNPBB))
		{
			return null;
		}
		return AAKDAINNPBB.LPGHBBNLIFA();
	}

	public static string PKONEOBPEJM(int LGBKMADJNPD, int MJMCBLHHGFO = 5)
	{
		int num = (int)Math.Pow(10.0, MJMCBLHHGFO) - 1;
		if (LGBKMADJNPD <= num)
		{
			return LGBKMADJNPD.ToString();
		}
		return $"{num}+";
	}

	public static bool PBLNODPCKBP(MKMCNLGKGJO OBEPKIONOOC, int FNFHIGBEAJG)
	{
		if (OBEPKIONOOC == null)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = OBEPKIONOOC.JJJJFNFNCAI;
		if (repeatedField == null)
		{
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > OBEPKIONOOC.ONICPOLHFEP)
		{
			return false;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (FNFHIGBEAJG == repeatedField[i])
			{
				return true;
			}
		}
		return false;
	}

	public static int DMPNODNJOJC(uint NJIBNLIEJJH, Action JJKNCOLEFOO)
	{
		GLECAACDJGD CS_0024_003C_003E8__locals2 = new GLECAACDJGD();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(NJIBNLIEJJH);
		if (dataById == null)
		{
			return -2;
		}
		uint num = dataById.DPDJOFEMJFE;
		uint num2 = LKPKEOCIFAI.FMAENDIFGLI.GetDataById(num)?.MIGCHIKPBIL ?? 0;
		uint num3 = dataById.IDFIBFNELBG;
		string[] array = dataById.JJJJFNFNCAI.Split(':');
		if (num2 != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num2))
		{
			return (int)num2;
		}
		if (num3 != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num3))
		{
			return (int)num3;
		}
		if (num == 1000 && (array.Length <= 1 || int.Parse(array[1]) != 2))
		{
			if (array.Length > 1)
			{
				int hLFBECJGMPA = int.Parse(array[1]);
				if (!Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD((uint)hLFBECJGMPA))
				{
					return -2;
				}
				return 0;
			}
			return 0;
		}
		switch (num)
		{
		case 1001u:
		case 1002u:
		{
			if (array.Length > 2 && int.TryParse(array[2], out var result2) && result2 > 0)
			{
				CNIHEGJDDHA dataById3 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(result2);
				if (dataById3 == null)
				{
					return -2;
				}
				uint hLFBECJGMPA2 = dataById3.DDEBGGPJONC;
				if (Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(hLFBECJGMPA2))
				{
					if (!Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH((uint)result2))
					{
						return -2;
					}
					return 0;
				}
				return -2;
			}
			if (array.Length > 1 && int.TryParse(array[1], out var result3) && result3 > 0)
			{
				if (!Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD((uint)result3))
				{
					return -2;
				}
				return 0;
			}
			return 0;
		}
		case 1014u:
		{
			if (array.Length == 0 || !int.TryParse(array[0], out var result4))
			{
				break;
			}
			AMHABFANAKA dataById4 = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(result4);
			if (dataById4 == null)
			{
				break;
			}
			for (int num8 = 0; num8 < dataById4.AKJFLNJEBCF.Count; num8++)
			{
				if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById4.AKJFLNJEBCF[num8]))
				{
					return -2;
				}
			}
			break;
		}
		case 2804u:
		{
			if (array.Length < 6)
			{
				LoggerHelper.Error($"{dataById.JJJJFNFNCAI} 这个跳转需要6个参数 {NJIBNLIEJJH}");
				return -2;
			}
			int kDABBICNPDJ = int.Parse(array[2]);
			int oILOCBFJNAI = int.Parse(array[4]);
			if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP((uint)kDABBICNPDJ, (uint)oILOCBFJNAI, out var _, out var _))
			{
				return -1;
			}
			break;
		}
		default:
		{
			if (dataById.GIEEPMMPKCF != 0)
			{
				uint num4 = dataById.LPCOBPKLNCO;
				uint num5 = dataById.JIJENJDOGMM;
				bool flag = true;
				if (num5 != 0 && num4 != 0)
				{
					MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ((EAOCDGOHLLM)num5);
					if (mKMCNLGKGJO == null)
					{
						Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(num5, (int _) =>
						{
							CS_0024_003C_003E8__locals2.callback?.Invoke();
						});
						return -1;
					}
					flag = PBLNODPCKBP(mKMCNLGKGJO, (int)num4);
				}
				if (!flag)
				{
					return -1;
				}
			}
			int result = 0;
			uint num6 = 0u;
			uint num7 = 0u;
			if (array.Length != 0)
			{
				int.TryParse(array[0], out result);
			}
			if (num == 1003 && array.Length > 1)
			{
				int.TryParse(array[1], out result);
			}
			if (result == 0)
			{
				return 0;
			}
			OBNDPEFMLBD dataById2 = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(result, ignoreEmpty: true);
			if (dataById2 != null)
			{
				num6 = dataById2.BNALPFJKOHN;
				num7 = dataById2.DOOMPPCCIDO;
				bool flag2 = Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= num7;
				if (num6 == 0)
				{
					return 0;
				}
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num6, NOFFPLPFIDD: false);
				if ((oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0) & flag2)
				{
					return 0;
				}
				return -2;
			}
			return 0;
		}
		}
		return 0;
	}

	public static Camera INFLLHBPEHE(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<Camera>();
	}

	public static Button LAHMENLJLNI(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<UIContainer>().BAELAHFIHKD();
	}

	public static void GBNHDGKNDJM(GameObject BPNAMLNEDMJ, int HDLBLNMJEIF)
	{
		MeshRenderer[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<MeshRenderer>(BPNAMLNEDMJ);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			MeshRenderer[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].sortingOrder = HDLBLNMJEIF;
			}
		}
	}

	public static bool MAMAPAFIDKF(PointerEventData IKDKPBFGCLO)
	{
		return DGFCIHCNDKP<RaycastTargetTag, IPointerExitHandler>(IKDKPBFGCLO, ExecuteEvents.pointerExitHandler);
	}

	public static void DMMCNJEOGFM(Transform PPJGFEAOAKE, uint GLMHFKJLMDP)
	{
		PFHLJJONDNL CS_0024_003C_003E8__locals7 = new PFHLJJONDNL();
		CS_0024_003C_003E8__locals7.gunId = GLMHFKJLMDP;
		ScrollListChild component = PPJGFEAOAKE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		CDPJHFLJLIL cDPJHFLJLIL = new CDPJHFLJLIL(component.JBJILGPFMHJ());
		CS_0024_003C_003E8__locals7.core = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(CS_0024_003C_003E8__locals7.gunId);
		cDPJHFLJLIL.MBKJMCHIMMD(CS_0024_003C_003E8__locals7.gunId, CS_0024_003C_003E8__locals7.core, () =>
		{
			if (CS_0024_003C_003E8__locals7.core == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398052));
			}
			else
			{
				PDALJIJKOCI.DPJAJKGAKNJ lCHDHKPOFMB = new PDALJIJKOCI.DPJAJKGAKNJ
				{
					OMPKIALFHKL = CS_0024_003C_003E8__locals7.gunId
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.RemouldCoreMainPanel, lCHDHKPOFMB);
			}
		});
	}

	public static ButtonEventTriggerListenerDrag BOCIIACNIHB(Component AAKDAINNPBB)
	{
		if (AAKDAINNPBB == null || AAKDAINNPBB.gameObject == null)
		{
			return null;
		}
		return ButtonEventTriggerListenerDrag.GMBACJEEACH(AAKDAINNPBB.gameObject);
	}

	public static RawImage HPKDNJDEFNK(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<RawImage>();
	}

	public static void ODFJEOHPHDD(GameObject BPNAMLNEDMJ, float NCAKKBGLALN)
	{
		if (BPNAMLNEDMJ != null)
		{
			CanvasGroup component = null;
			if (!BPNAMLNEDMJ.TryGetComponent<CanvasGroup>(out component))
			{
				component = BPNAMLNEDMJ.AddComponent<CanvasGroup>();
			}
			component.alpha = NCAKKBGLALN;
		}
	}

	public static void BHFILGOOKKA(GameObject BPNAMLNEDMJ, int CJNEODFGAGP)
	{
		Canvas component = null;
		if (!BPNAMLNEDMJ.TryGetComponent<Canvas>(out component))
		{
			component = BPNAMLNEDMJ.AddComponent<Canvas>();
		}
		if (BPNAMLNEDMJ.GetComponent<GraphicRaycaster>() == null)
		{
			BPNAMLNEDMJ.AddComponent<GraphicRaycaster>();
		}
		component.overrideSorting = true;
		component.sortingOrder = CJNEODFGAGP;
		NDHOCIGLBBE();
	}

	public static string ILEOLDFEJHF(string BLBAOLKJKLI, params object[] DMLAAAJAFLL)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -9)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void AEADHDGMMFL(GameObject OIAPNLFMIFI, GameObject JPFCMHEDDEJ)
	{
		OIAPNLFMIFI.transform.SetParent(JPFCMHEDDEJ.transform);
		OIAPNLFMIFI.transform.localScale = Vector3.one;
		OIAPNLFMIFI.transform.localPosition = Vector3.zero;
		OIAPNLFMIFI.transform.localEulerAngles = Vector3.zero;
	}

	public static LoopScrollRect HEJBDEPGBKA(Transform OFMMBJAKPIN)
	{
		return OFMMBJAKPIN.GetComponent<LoopScrollRect>();
	}

	public static UIBlockHepler KHEEFADOJEE(RectTransform NMMILDIJDLE, RectTransform IIFNEBFEMAN, Action OJNEGCDKBIP = null, RectTransform LFJHAJBADLF = null)
	{
		if ((NMMILDIJDLE != null || LFJHAJBADLF != null) && IIFNEBFEMAN != null)
		{
			UIBlockHepler component = null;
			if (!IIFNEBFEMAN.TryGetComponent<UIBlockHepler>(out component))
			{
				component = IIFNEBFEMAN.gameObject.AddComponent<UIBlockHepler>();
				component.MGPCJJANMAI(NMMILDIJDLE, LFJHAJBADLF, OJNEGCDKBIP);
			}
			else
			{
				component.MGPCJJANMAI(NMMILDIJDLE, LFJHAJBADLF, OJNEGCDKBIP);
			}
			return component;
		}
		return null;
	}

	public static void DFGBAODNHHI(GameObject BPNAMLNEDMJ, float NPCFOODEEHO = 0f)
	{
		BubbleCellAni componentInChildren = BPNAMLNEDMJ.GetComponentInChildren<BubbleCellAni>();
		if (componentInChildren != null)
		{
			componentInChildren.FJEIAKPMJMK(NPCFOODEEHO);
		}
	}

	public static void CDGBJPIFIIN(GameObject OIAPNLFMIFI, GameObject JPFCMHEDDEJ, bool DCDONGBBFKP = false)
	{
		if (OIAPNLFMIFI == null || JPFCMHEDDEJ == null)
		{
			return;
		}
		OIAPNLFMIFI.transform.SetParent(JPFCMHEDDEJ.transform, worldPositionStays: false);
		OIAPNLFMIFI.transform.localPosition = Vector3.zero;
		OIAPNLFMIFI.transform.localRotation = Quaternion.identity;
		OIAPNLFMIFI.transform.localScale = Vector3.one;
		if (DCDONGBBFKP)
		{
			RectTransform rectTransform = OIAPNLFMIFI.transform as RectTransform;
			if (rectTransform == null)
			{
				rectTransform = OIAPNLFMIFI.AddComponent<RectTransform>();
			}
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
		}
	}

	public static void KLCMADJICNE(GameObject OIAPNLFMIFI, GameObject JPFCMHEDDEJ, bool DEOFNMNBAKN = false)
	{
		if (!(OIAPNLFMIFI == null) && !(JPFCMHEDDEJ == null))
		{
			OIAPNLFMIFI.transform.SetParent(JPFCMHEDDEJ.transform, DEOFNMNBAKN);
		}
	}

	public static string DDJAFONMJDC(RepeatedField<uint> OGDBLIAKPCP)
	{
		return JAKCDKEDCOA(OGDBLIAKPCP.ToList());
	}

	public static VerticalLayoutGroup KIFLDOINIAC(Transform IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponent<VerticalLayoutGroup>();
	}

	public static void LCAEGEEMKII(GameObject LLJMDMEOLKJ, int CJNEODFGAGP)
	{
		if (LLJMDMEOLKJ != null)
		{
			ParticleSystem[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].GetComponent<Renderer>().sortingOrder = CJNEODFGAGP;
			}
		}
	}
}
