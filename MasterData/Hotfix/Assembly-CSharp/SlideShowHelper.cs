using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
[DisallowMultipleComponent]
public class SlideShowHelper : UIBehaviour, IDragHandler, IEventSystemHandler, IEndDragHandler
{
	public class NCHPBCKGLFJ : UnityEvent<int>
	{
		public NCHPBCKGLFJ()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(byte)checked((ulong)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public class LIHBLBOGFLP : UnityEvent
	{
	}

	public class HKFLMBBMJLB : UnityEvent<int>
	{
		public HKFLMBBMJLB()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(byte)checked((ulong)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class KINBPKFGBBB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SlideShowHelper _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/* unchecked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/* unchecked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		[DebuggerHidden]
		public KINBPKFGBBB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private unsafe bool MoveNext()
		{
			int num = _003C_003E1__state;
			SlideShowHelper CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 2;
				return true;
			case 2:
			{
				_003C_003E1__state = -1;
				LayoutElement componentInChildren = CS_0024_003C_003E8__locals22.FCMKJABEDAA.GetComponentInChildren<LayoutElement>();
				if (componentInChildren == null)
				{
					return false;
				}
				CS_0024_003C_003E8__locals22.cellSize = componentInChildren.GetComponent<RectTransform>().sizeDelta;
				CS_0024_003C_003E8__locals22.FCMKJABEDAA.anchoredPosition = new Vector2((0f - CS_0024_003C_003E8__locals22.cellSize.x) * (float)CS_0024_003C_003E8__locals22.ENDKNKGGBEG, CS_0024_003C_003E8__locals22.FCMKJABEDAA.anchoredPosition.y);
				int num2 = CS_0024_003C_003E8__locals22.HCGGDGICFPO();
				CS_0024_003C_003E8__locals22.HCDOEMAJJKD(num2);
				if (CS_0024_003C_003E8__locals22.startingIndex < num2 && CS_0024_003C_003E8__locals22.DOMNMGEPFNG != 2)
				{
					CS_0024_003C_003E8__locals22.JJANHAHEGGC(CS_0024_003C_003E8__locals22.startingIndex);
					CS_0024_003C_003E8__locals22.OGLDHJMNJIP.EPGNKGIPHBO(CS_0024_003C_003E8__locals22.MINCOOPPMND);
				}
				else if (CS_0024_003C_003E8__locals22.startingIndex < num2 && CS_0024_003C_003E8__locals22.DOMNMGEPFNG == 2)
				{
					CS_0024_003C_003E8__locals22.OGLDHJMNJIP.EPGNKGIPHBO(CS_0024_003C_003E8__locals22.MINCOOPPMND);
				}
				CS_0024_003C_003E8__locals22.IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals22.JLPFFMAMNNA.get_Item(CS_0024_003C_003E8__locals22.ENDKNKGGBEG), (object BPHHALPPCME) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				});
				CS_0024_003C_003E8__locals22.LDBDNHNOCFN = true;
				return false;
			}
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

	public GameObject indicatorParent;

	[SerializeField]
	public int startingIndex;

	[SerializeField]
	private bool wrapAround;

	private float CNPKGNPKOAL = 600f;

	private float AMILEGOILNB = 5f;

	[Range(0f, 10f)]
	private float HKAAOHEEECA = 1f;

	[SerializeField]
	private Vector2 cellSize;

	public NCHPBCKGLFJ onIndexChangedComplete;

	public LIHBLBOGFLP onLerpComplete;

	public HKFLMBBMJLB onRelease;

	private int EIDPJLOPJMM;

	private int ENDKNKGGBEG;

	private ScrollRect DGDEAALIDFK;

	private RectTransform FCMKJABEDAA;

	private bool LILFBHAPMHF;

	private bool FBJADMJKLEI;

	private float GAEEKAIJEJO;

	private Vector2 HNODLNHHPIJ;

	private Vector2 AIKBEILBMJH;

	private bool LDBDNHNOCFN;

	private IndicatorHelper OGLDHJMNJIP;

	private int DOMNMGEPFNG;

	private List<float> JLPFFMAMNNA = new List<float>();

	private AJKNCHEJGEA IGGJIGCDGHA;

	public int MINCOOPPMND
	{
		get
		{
			if (DOMNMGEPFNG == 2)
			{
				int i;
				for (i = EIDPJLOPJMM; i >= DOMNMGEPFNG; i -= DOMNMGEPFNG)
				{
				}
				for (; i < 0; i += DOMNMGEPFNG)
				{
				}
				return i;
			}
			if (DOMNMGEPFNG > 2)
			{
				int j;
				for (j = EIDPJLOPJMM - startingIndex; j >= DOMNMGEPFNG; j -= DOMNMGEPFNG)
				{
				}
				for (; j < 0; j += DOMNMGEPFNG)
				{
				}
				return j;
			}
			return 0;
		}
	}

	private bool NGIEIGKCNCG(PointerEventData DMLAAAJAFLL)
	{
		if (LILFBHAPMHF)
		{
			LILFBHAPMHF = false;
			return true;
		}
		return Mathf.Abs((DGDEAALIDFK.content.anchoredPosition.x + (float)ENDKNKGGBEG * cellSize.x) / cellSize.x) * 100f > AMILEGOILNB;
	}

	public int HCGGDGICFPO()
	{
		return FCMKJABEDAA.GetComponentsInChildren<LayoutElement>(includeInactive: true).Count((LayoutElement ILCDDLDDHCM) => ILCDDLDDHCM.transform.parent == FCMKJABEDAA);
	}

	protected override void OnDisable()
	{
		PCFANCANBJF();
	}

	private unsafe void LateUpdate()
	{
		if (!LDBDNHNOCFN || !FBJADMJKLEI || DOMNMGEPFNG <= 1)
		{
			return;
		}
		FPFNIBKGBFA();
		if (!LIEMPMJOKDD())
		{
			return;
		}
		FBJADMJKLEI = false;
		onLerpComplete.Invoke();
		onLerpComplete.RemoveListener(LNHFPGHLLLO);
		onIndexChangedComplete.Invoke(MINCOOPPMND);
		DGDEAALIDFK.StopMovement();
		PCFANCANBJF();
		if (ENDKNKGGBEG <= -1 || JLPFFMAMNNA.Count <= ENDKNKGGBEG)
		{
			return;
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(JLPFFMAMNNA.get_Item(OKJNAKINDKE(EIDPJLOPJMM)), (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		});
	}

	public void JJANHAHEGGC(int LBMMLHJJODO)
	{
		int num = NEKFKEPJOCM();
		if (LBMMLHJJODO >= 0 && LBMMLHJJODO <= num)
		{
			EIDPJLOPJMM += LBMMLHJJODO - ENDKNKGGBEG;
			ENDKNKGGBEG = LBMMLHJJODO;
		}
		onRelease.Invoke(ENDKNKGGBEG);
		FCMKJABEDAA.anchoredPosition = PPMDNDDAFGL(ENDKNKGGBEG);
	}

	private Vector2 PPMDNDDAFGL(int JFDBEBMJNEE)
	{
		return new Vector2((0f - cellSize.x) * (float)JFDBEBMJNEE, FCMKJABEDAA.anchoredPosition.y);
	}

	public void PKBKGFGNFBL(int DOMNMGEPFNG)
	{
		this.DOMNMGEPFNG = DOMNMGEPFNG;
		EIDPJLOPJMM = startingIndex;
		if (DOMNMGEPFNG == 2)
		{
			ENDKNKGGBEG = 1;
		}
		else
		{
			ENDKNKGGBEG = startingIndex;
		}
		transform.GetComponent<ScrollRect>().enabled = false;
		if (gameObject.activeInHierarchy)
		{
			StartCoroutine(BCFNJIJFODF());
		}
	}

	private void FPFNIBKGBFA()
	{
		float t = (Time.time - GAEEKAIJEJO) * 1000f / CNPKGNPKOAL;
		float x = Mathf.Lerp(HNODLNHHPIJ.x, AIKBEILBMJH.x, t);
		FCMKJABEDAA.anchoredPosition = new Vector2(x, FCMKJABEDAA.anchoredPosition.y);
	}

	public void OnDrag(PointerEventData DMLAAAJAFLL)
	{
		if (!FBJADMJKLEI)
		{
			float x = DMLAAAJAFLL.delta.x;
			float num = Time.deltaTime * 1000f;
			float num2 = Mathf.Abs(x / num);
			PCFANCANBJF();
			if (num2 > HKAAOHEEECA && !float.IsPositiveInfinity(num2))
			{
				LILFBHAPMHF = true;
			}
		}
	}

	[CompilerGenerated]
	private unsafe void CHJECMLKMGG(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void GNDDOINMPMB()
	{
		JLPFFMAMNNA.Clear();
	}

	public void PCFANCANBJF()
	{
		IGGJIGCDGHA?.OFCHJEBIIKP();
		IGGJIGCDGHA = null;
	}

	[CompilerGenerated]
	private unsafe void IDIBEMAPOAE(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void HCDOEMAJJKD(int ANNOIFFALMO)
	{
		FCMKJABEDAA.sizeDelta = new Vector2(cellSize.x * (float)ANNOIFFALMO, FCMKJABEDAA.rect.height);
	}

	private bool LIEMPMJOKDD()
	{
		return Mathf.Abs(FCMKJABEDAA.anchoredPosition.x - AIKBEILBMJH.x) < 0.001f;
	}

	public void HMIOCFLAIGE()
	{
		LayoutElement[] componentsInChildren = FCMKJABEDAA.GetComponentsInChildren<LayoutElement>();
		if (componentsInChildren.Length > EIDPJLOPJMM)
		{
			GFButton gFButton = componentsInChildren[EIDPJLOPJMM]?.GetComponent<GFButton>();
			if (gFButton != null)
			{
				gFButton.onClick?.Invoke();
			}
		}
	}

	public void LJEDOPIGOIA()
	{
		LayoutElement[] componentsInChildren = FCMKJABEDAA.GetComponentsInChildren<LayoutElement>();
		if (componentsInChildren.Length != 0)
		{
			componentsInChildren[componentsInChildren.Length - 1].transform.SetParent(null, worldPositionStays: false);
			UnityEngine.Object.Destroy(componentsInChildren[componentsInChildren.Length - 1].gameObject);
			HCDOEMAJJKD(HCGGDGICFPO() - 1);
			if (ENDKNKGGBEG == NEKFKEPJOCM())
			{
				ENDKNKGGBEG--;
			}
		}
	}

	private int OKJNAKINDKE(int LPKILINIPOB)
	{
		if (LPKILINIPOB < 0)
		{
			return OKJNAKINDKE(LPKILINIPOB + (-LPKILINIPOB / JLPFFMAMNNA.Count + 1) * JLPFFMAMNNA.Count);
		}
		if (DOMNMGEPFNG != 2)
		{
			return LPKILINIPOB % JLPFFMAMNNA.Count;
		}
		return (LPKILINIPOB + 1) % JLPFFMAMNNA.Count;
	}

	protected override void Awake()
	{
		base.Awake();
		onLerpComplete = new LIHBLBOGFLP();
		onRelease = new HKFLMBBMJLB();
		onIndexChangedComplete = new NCHPBCKGLFJ();
		DGDEAALIDFK = GetComponent<ScrollRect>();
		DGDEAALIDFK.movementType = ScrollRect.MovementType.Clamped;
		FCMKJABEDAA = DGDEAALIDFK.content;
		OGLDHJMNJIP = indicatorParent.GetComponent<IndicatorHelper>();
		if (OGLDHJMNJIP != null)
		{
			onIndexChangedComplete.AddListener(OGLDHJMNJIP.EPGNKGIPHBO);
		}
	}

	public void JKIJBDPKCMC()
	{
		EOGDFKPKDMN(ENDKNKGGBEG + 1);
	}

	private int NEKFKEPJOCM()
	{
		int num = Mathf.FloorToInt(DGDEAALIDFK.GetComponent<RectTransform>().rect.size.x / cellSize.x);
		return HCGGDGICFPO() - num;
	}

	public int KDMHAJFCNIN(PointerEventData DMLAAAJAFLL)
	{
		float num = Mathf.Abs((DGDEAALIDFK.content.anchoredPosition.x + (float)ENDKNKGGBEG * cellSize.x) / cellSize.x);
		int num2 = (int)Mathf.Floor(num);
		if (num2 == 0)
		{
			return 1;
		}
		if ((num - (float)num2) * 100f > AMILEGOILNB)
		{
			return num2 + 1;
		}
		return num2;
	}

	public void DBINPJMPLEI(GameObject FEEFMPNHIOM, float LDFDKFBCNIF)
	{
		JLPFFMAMNNA.Add(LDFDKFBCNIF);
		FEEFMPNHIOM.transform.SetParent(FCMKJABEDAA.transform, worldPositionStays: false);
		HCDOEMAJJKD(HCGGDGICFPO());
	}

	public void OKILAPAAADA()
	{
		FBJADMJKLEI = false;
		onLerpComplete.RemoveListener(LNHFPGHLLLO);
		DGDEAALIDFK.StopMovement();
		PCFANCANBJF();
	}

	public void EOGDFKPKDMN(int LBMMLHJJODO)
	{
		int num = NEKFKEPJOCM();
		if (wrapAround && num > 0)
		{
			EIDPJLOPJMM += LBMMLHJJODO - ENDKNKGGBEG;
			ENDKNKGGBEG = LBMMLHJJODO;
			onLerpComplete.AddListener(LNHFPGHLLLO);
		}
		else
		{
			LBMMLHJJODO = Mathf.Clamp(LBMMLHJJODO, 0, num);
			EIDPJLOPJMM += LBMMLHJJODO - ENDKNKGGBEG;
			ENDKNKGGBEG = LBMMLHJJODO;
		}
		onRelease.Invoke(ENDKNKGGBEG);
		HOEHGOBNFBD();
	}

	private void LNHFPGHLLLO()
	{
		if (ENDKNKGGBEG <= 0)
		{
			LayoutElement[] componentsInChildren = FCMKJABEDAA.GetComponentsInChildren<LayoutElement>();
			componentsInChildren[componentsInChildren.Length - 1].transform.SetAsFirstSibling();
			ENDKNKGGBEG++;
			FCMKJABEDAA.anchoredPosition = new Vector2(FCMKJABEDAA.anchoredPosition.x - cellSize.x, FCMKJABEDAA.anchoredPosition.y);
		}
		else if (ENDKNKGGBEG >= NEKFKEPJOCM() - 1)
		{
			LayoutElement componentInChildren = FCMKJABEDAA.GetComponentInChildren<LayoutElement>();
			if (null == componentInChildren)
			{
				LoggerHelper.Error("WrapElementAround element is null");
				return;
			}
			componentInChildren.transform.SetAsLastSibling();
			ENDKNKGGBEG--;
			FCMKJABEDAA.anchoredPosition = new Vector2(FCMKJABEDAA.anchoredPosition.x + cellSize.x, FCMKJABEDAA.anchoredPosition.y);
		}
	}

	public void OnEndDrag(PointerEventData DMLAAAJAFLL)
	{
		if (!FBJADMJKLEI)
		{
			if (NGIEIGKCNCG(DMLAAAJAFLL))
			{
				int num = ((DMLAAAJAFLL.pressPosition.x - DMLAAAJAFLL.position.x > 0f) ? 1 : (-1));
				EOGDFKPKDMN(ENDKNKGGBEG + num * KDMHAJFCNIN(DMLAAAJAFLL));
			}
			else
			{
				HOEHGOBNFBD();
			}
		}
	}

	public void DICKAPJAFDP()
	{
		EOGDFKPKDMN(ENDKNKGGBEG - 1);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		PCFANCANBJF();
	}

	[CompilerGenerated]
	private bool NBHPPENJBIN(LayoutElement ILCDDLDDHCM)
	{
		return ILCDDLDDHCM.transform.parent == FCMKJABEDAA;
	}

	[IteratorStateMachine(typeof(KINBPKFGBBB))]
	private IEnumerator BCFNJIJFODF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KINBPKFGBBB(0)
		{
			_003C_003E4__this = this
		};
	}

	private void HOEHGOBNFBD()
	{
		HNODLNHHPIJ = FCMKJABEDAA.anchoredPosition;
		AIKBEILBMJH = PPMDNDDAFGL(ENDKNKGGBEG);
		GAEEKAIJEJO = Time.time;
		FBJADMJKLEI = true;
	}
}
