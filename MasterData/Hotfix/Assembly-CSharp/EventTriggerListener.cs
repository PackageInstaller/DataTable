using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class EventTriggerListener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, ISelectHandler, IUpdateSelectedHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, ICancelHandler
{
	public delegate void ADAEIOBCAMB(GameObject PJIBLJBPEAO);

	public sealed class MKKABAFOKPK
	{
		[CompilerGenerated]
		private bool GDPIIGCMPKK__BackingField;

		[CompilerGenerated]
		private int ELIMMFPJGBO__BackingField;

		[CompilerGenerated]
		private Vector2 IHCDADGIBAJ__BackingField;

		[CompilerGenerated]
		private Vector2 EKEELAFAIHB__BackingField;

		public bool EOAGPJHAOKC
		{
			[CompilerGenerated]
			get
			{
				return GDPIIGCMPKK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GDPIIGCMPKK__BackingField = value;
			}
		}

		public int HNKLMHEPAIK
		{
			[CompilerGenerated]
			get
			{
				return ELIMMFPJGBO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ELIMMFPJGBO__BackingField = value;
			}
		}

		public Vector2 KBKCFMLFFFG
		{
			[CompilerGenerated]
			get
			{
				return IHCDADGIBAJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IHCDADGIBAJ__BackingField = value;
			}
		}

		public Vector2 BMPKMJAHGJB
		{
			[CompilerGenerated]
			get
			{
				return EKEELAFAIHB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EKEELAFAIHB__BackingField = value;
			}
		}

		public bool DDIJJIGFKNO(PointerEventData IKDKPBFGCLO)
		{
			if (EOAGPJHAOKC || IKDKPBFGCLO == null || IKDKPBFGCLO.pointerId < -1)
			{
				return false;
			}
			EOAGPJHAOKC = true;
			HNKLMHEPAIK = IKDKPBFGCLO.pointerId;
			Vector2 iMBDBDFDNLH = (BMPKMJAHGJB = IKDKPBFGCLO.position);
			KBKCFMLFFFG = iMBDBDFDNLH;
			return true;
		}

		public void GGMBBFPLMHH()
		{
			EOAGPJHAOKC = false;
			HNKLMHEPAIK = 0;
			Vector2 iMBDBDFDNLH = (BMPKMJAHGJB = Vector2.zero);
			KBKCFMLFFFG = iMBDBDFDNLH;
		}

		public MKKABAFOKPK()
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

		public bool DFNBBNLPCJJ(PointerEventData IKDKPBFGCLO)
		{
			if (!EOAGPJHAOKC || IKDKPBFGCLO == null || HNKLMHEPAIK != IKDKPBFGCLO.pointerId)
			{
				return false;
			}
			BMPKMJAHGJB = IKDKPBFGCLO.position;
			return true;
		}

		public bool KBDLKCCAOKG()
		{
			if (!EOAGPJHAOKC || HNKLMHEPAIK < 0)
			{
				return false;
			}
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.fingerId == HNKLMHEPAIK)
				{
					return touch.phase == TouchPhase.Canceled;
				}
			}
			return false;
		}
	}

	public ADAEIOBCAMB onClick;

	public ADAEIOBCAMB onDown;

	public ADAEIOBCAMB onEnter;

	public ADAEIOBCAMB onExit;

	public ADAEIOBCAMB onUp;

	public ADAEIOBCAMB onSelect;

	public ADAEIOBCAMB onUpdateSelect;

	public MFKKHHCPBEP onBeginDrag;

	public MFKKHHCPBEP onEndDrag;

	public MFKKHHCPBEP onDrag;

	public ADAEIOBCAMB onPress;

	public ADAEIOBCAMB onPressEnd;

	public ADAEIOBCAMB onPressCancel;

	public MKKABAFOKPK pressPointer;

	private int? IMNADKLBAAC;

	private int? PLPPIBPHNKH;

	private bool IJAKILHJNHJ;

	private bool BJJLDKHEGBH;

	private float BDJLHAKDLMF;

	public int paramIndex;

	public object param;

	public object paramData;

	private float KEHNHNCDDKP = 0.5f;

	public bool GDEAAECALBA
	{
		get
		{
			return IJAKILHJNHJ;
		}
		set
		{
			IJAKILHJNHJ = value;
		}
	}

	public void JEHGONCPPOB(float LMPKNNDBFFF)
	{
		KEHNHNCDDKP = LMPKNNDBFFF;
	}

	public void OnCancel(BaseEventData IKDKPBFGCLO)
	{
		MGCGONJLHON();
	}

	public void IABMEGMKBPA(object LLJMDMEOLKJ)
	{
		if ((pressPointer == null || (IJAKILHJNHJ && pressPointer.EOAGPJHAOKC)) && onPress != null)
		{
			onPress(LLJMDMEOLKJ as GameObject);
		}
	}

	public static EventTriggerListener LKBIGFIIAOP(GameObject PJIBLJBPEAO, object OCFPBMHKNFO)
	{
		EventTriggerListener eventTriggerListener = PJIBLJBPEAO.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = PJIBLJBPEAO.AddComponent<EventTriggerListener>();
		}
		eventTriggerListener.param = OCFPBMHKNFO;
		return eventTriggerListener;
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		if (!FACMABGMPMI)
		{
			MGCGONJLHON();
		}
	}

	public void OnUpdateSelected(BaseEventData IKDKPBFGCLO)
	{
		if (onUpdateSelect != null)
		{
			onUpdateSelect(gameObject);
		}
	}

	public static EventTriggerListener GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		EventTriggerListener eventTriggerListener = PJIBLJBPEAO.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = PJIBLJBPEAO.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (pressPointer != null)
		{
			if (IKDKPBFGCLO == null || PLPPIBPHNKH != IKDKPBFGCLO.pointerId)
			{
				return;
			}
			PLPPIBPHNKH = null;
		}
		if (onEndDrag != null)
		{
			onEndDrag(param, gameObject, IKDKPBFGCLO);
		}
	}

	private void Start()
	{
		ButtonSoundController component = gameObject.GetComponent<ButtonSoundController>();
		if (component != null)
		{
			component.APAIEBDFIDK(this);
		}
	}

	public void OnSelect(BaseEventData IKDKPBFGCLO)
	{
		if (onSelect != null)
		{
			onSelect(gameObject);
		}
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		if (onExit != null)
		{
			onExit(gameObject);
		}
	}

	public void FMBIDEALODJ()
	{
		pressPointer?.GGMBBFPLMHH();
		IMNADKLBAAC = null;
		PLPPIBPHNKH = null;
		GDEAAECALBA = false;
		BJJLDKHEGBH = false;
		BDJLHAKDLMF = 0f;
	}

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		if (onEnter != null)
		{
			onEnter(gameObject);
		}
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		MKKABAFOKPK mKKABAFOKPK = pressPointer;
		if (mKKABAFOKPK != null)
		{
			if (!IJAKILHJNHJ || !mKKABAFOKPK.DFNBBNLPCJJ(IKDKPBFGCLO))
			{
				return;
			}
			if (mKKABAFOKPK.KBDLKCCAOKG())
			{
				MGCGONJLHON();
				return;
			}
			IMNADKLBAAC = (BJJLDKHEGBH ? ((int?)null) : new int?(IKDKPBFGCLO.pointerId));
			PLPPIBPHNKH = IKDKPBFGCLO.pointerId;
		}
		GDEAAECALBA = false;
		try
		{
			if (BJJLDKHEGBH)
			{
				onPressEnd?.Invoke(gameObject);
			}
			onUp?.Invoke(gameObject);
		}
		finally
		{
			mKKABAFOKPK?.GGMBBFPLMHH();
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (pressPointer == null || pressPointer.DDIJJIGFKNO(IKDKPBFGCLO))
		{
			IMNADKLBAAC = null;
			PLPPIBPHNKH = null;
			GDEAAECALBA = true;
			BDJLHAKDLMF = Time.time;
			BJJLDKHEGBH = false;
			if (onDown != null)
			{
				onDown(gameObject);
			}
		}
	}

	private void OnDisable()
	{
		MGCGONJLHON(LNPODOBBHNJ: true);
	}

	private void Update()
	{
		if (pressPointer != null && IJAKILHJNHJ && !pressPointer.EOAGPJHAOKC)
		{
			FMBIDEALODJ();
		}
		if (IJAKILHJNHJ && !BJJLDKHEGBH && Time.time - BDJLHAKDLMF > KEHNHNCDDKP)
		{
			BDJLHAKDLMF = Time.time;
			BJJLDKHEGBH = true;
			onPress?.Invoke(gameObject);
		}
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if ((pressPointer == null || (IJAKILHJNHJ && pressPointer.DFNBBNLPCJJ(IKDKPBFGCLO))) && onBeginDrag != null)
		{
			onBeginDrag(param, gameObject, IKDKPBFGCLO);
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if ((pressPointer == null || (IJAKILHJNHJ && pressPointer.DFNBBNLPCJJ(IKDKPBFGCLO))) && onDrag != null)
		{
			onDrag(param, gameObject, IKDKPBFGCLO);
		}
	}

	private void MGCGONJLHON(bool LNPODOBBHNJ = false)
	{
		if (!IJAKILHJNHJ)
		{
			FMBIDEALODJ();
			return;
		}
		bool bJJLDKHEGBH = BJJLDKHEGBH;
		FMBIDEALODJ();
		if (bJJLDKHEGBH || pressPointer != null)
		{
			if (onPressCancel != null)
			{
				onPressCancel(gameObject);
			}
			else if (bJJLDKHEGBH & LNPODOBBHNJ)
			{
				onPressEnd?.Invoke(gameObject);
			}
		}
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		if (KCILNKKMMAA)
		{
			MGCGONJLHON();
		}
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (pressPointer != null)
		{
			if (IKDKPBFGCLO == null || IMNADKLBAAC != IKDKPBFGCLO.pointerId)
			{
				return;
			}
			IMNADKLBAAC = null;
		}
		if (!BJJLDKHEGBH && onClick != null)
		{
			onClick(gameObject);
		}
	}
}
