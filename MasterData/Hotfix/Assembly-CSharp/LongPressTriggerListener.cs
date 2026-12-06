using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LongPressTriggerListener : EventTrigger
{
	[CompilerGenerated]
	private sealed class GAMJIDMBDMA
	{
		public LongPressTriggerListener _003C_003E4__this;

		public PointerEventData eventData;

		internal IDisposable DNOANKCAOII(float argInterval, float argDelay)
		{
			_003C_003E4__this.OHBHKELOHJF?.Dispose();
			Action<long> onNext = (long l) =>
			{
				Vector3 mousePosition = GFInput.mousePosition;
				Vector2 vector = new Vector2(Screen.width, Screen.height);
				if (!(mousePosition.x >= 0f) || !(mousePosition.y >= 0f) || !(mousePosition.x <= vector.x) || !(mousePosition.y <= vector.y))
				{
					_003C_003E4__this.OHBHKELOHJF?.Dispose();
					_003C_003E4__this.OnPointerExit(eventData);
				}
				_003C_003E4__this.PEDLIFGEAAC++;
				bool flag = _003C_003E4__this.PEDLIFGEAAC > _003C_003E4__this.HKMNPEMKFPF;
				if (flag)
				{
					if (_003C_003E4__this.DOIBHECOMEA > 0)
					{
						_003C_003E4__this.LLPBCJOKHPL = Math.Min(_003C_003E4__this.LLPBCJOKHPL + _003C_003E4__this.LNDEAOAEBCE, _003C_003E4__this.DOIBHECOMEA);
					}
					else
					{
						_003C_003E4__this.LLPBCJOKHPL += _003C_003E4__this.LNDEAOAEBCE;
					}
					_003C_003E4__this.PEDLIFGEAAC = 0;
					_003C_003E4__this.accelerationCallback?.Invoke();
				}
				_003C_003E4__this.LongPressIntervalEvent?.Invoke(_003C_003E4__this.gameObject, eventData, _003C_003E4__this.LLPBCJOKHPL);
				if (flag && (_003C_003E4__this.IOBDJBJNNPG < -0.001f || _003C_003E4__this.IOBDJBJNNPG > 0.001f) && !(_003C_003E4__this.IOBDJBJNNPG >= 0f) && !(_003C_003E4__this.interval <= _003C_003E4__this.FOGFJJBPACL))
				{
					_003C_003E4__this.interval = Math.Max(_003C_003E4__this.FOGFJJBPACL, _003C_003E4__this.interval + _003C_003E4__this.IOBDJBJNNPG);
					_003C_003E4__this.OHBHKELOHJF = DNOANKCAOII(_003C_003E4__this.interval, 0f);
				}
			};
			TimeSpan period = TimeSpan.FromSeconds(argInterval);
			return Observable.Delay(dueTime: TimeSpan.FromSeconds(argDelay), source: Observable.Interval(period)).Subscribe(onNext);
		}

		internal void LBFKFKIPHFE(long l)
		{
			Vector3 mousePosition = GFInput.mousePosition;
			Vector2 vector = new Vector2(Screen.width, Screen.height);
			if (!(mousePosition.x >= 0f) || !(mousePosition.y >= 0f) || !(mousePosition.x <= vector.x) || !(mousePosition.y <= vector.y))
			{
				_003C_003E4__this.OHBHKELOHJF?.Dispose();
				_003C_003E4__this.OnPointerExit(eventData);
			}
			_003C_003E4__this.PEDLIFGEAAC++;
			bool flag = _003C_003E4__this.PEDLIFGEAAC > _003C_003E4__this.HKMNPEMKFPF;
			if (flag)
			{
				if (_003C_003E4__this.DOIBHECOMEA > 0)
				{
					_003C_003E4__this.LLPBCJOKHPL = Math.Min(_003C_003E4__this.LLPBCJOKHPL + _003C_003E4__this.LNDEAOAEBCE, _003C_003E4__this.DOIBHECOMEA);
				}
				else
				{
					_003C_003E4__this.LLPBCJOKHPL += _003C_003E4__this.LNDEAOAEBCE;
				}
				_003C_003E4__this.PEDLIFGEAAC = 0;
				_003C_003E4__this.accelerationCallback?.Invoke();
			}
			_003C_003E4__this.LongPressIntervalEvent?.Invoke(_003C_003E4__this.gameObject, eventData, _003C_003E4__this.LLPBCJOKHPL);
			if (flag && (_003C_003E4__this.IOBDJBJNNPG < -0.001f || _003C_003E4__this.IOBDJBJNNPG > 0.001f) && !(_003C_003E4__this.IOBDJBJNNPG >= 0f) && !(_003C_003E4__this.interval <= _003C_003E4__this.FOGFJJBPACL))
			{
				_003C_003E4__this.interval = Math.Max(_003C_003E4__this.FOGFJJBPACL, _003C_003E4__this.interval + _003C_003E4__this.IOBDJBJNNPG);
				_003C_003E4__this.OHBHKELOHJF = DNOANKCAOII(_003C_003E4__this.interval, 0f);
			}
		}

		public GAMJIDMBDMA()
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

	public float durationThreshold = 0.5f;

	public float interval = 0.3f;

	public OOHGLABPFIJ longPressStart;

	public NMJDHLCPNBL longPressEnd;

	public JJANNPBHAFC LongPressIntervalEvent;

	private IDisposable OHBHKELOHJF;

	private bool NICJMNEAJMK;

	private bool MPFBMGHNMAO;

	private float FFOHFGHJEBI;

	private PointerEventData NEEBPPIPBBP;

	public TouchPad mCurTouchPad;

	public int paramIndex;

	public object param;

	public object paramData;

	private ScrollRect FBOPGJMJECH;

	private int PEDLIFGEAAC;

	private int HKMNPEMKFPF = 3;

	private int LNDEAOAEBCE = 1;

	private int LLPBCJOKHPL = 1;

	private int DOIBHECOMEA;

	private float IOBDJBJNNPG;

	private float FOGFJJBPACL;

	public Action accelerationCallback;

	private bool OGMMGPBKOGG;

	public int OGHIFKLCPOA => PEDLIFGEAAC;

	public int IAOMJNNFMAC => HKMNPEMKFPF;

	public int HKBNHODHPNN => LNDEAOAEBCE;

	public int AAMCHBJECEF => LLPBCJOKHPL;

	public int BNDLOPMCIMD => DOIBHECOMEA;

	public float DHEABGJPDIO => IOBDJBJNNPG;

	public float KBBDNGEHJJK => FOGFJJBPACL;

	public void IGLNLOMBIAG(int ADMFKLMEHJJ)
	{
		DOIBHECOMEA = ADMFKLMEHJJ;
		if (DOIBHECOMEA > 0)
		{
			LLPBCJOKHPL = Math.Min(DOIBHECOMEA, LLPBCJOKHPL);
		}
	}

	public void PDGKNKGNPGI(float IMBDBDFDNLH)
	{
		IOBDJBJNNPG = IMBDBDFDNLH;
	}

	public void FODNHJGGLHD(int OMBHGLCCMJH)
	{
		LNDEAOAEBCE = OMBHGLCCMJH;
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		base.OnDrag(IKDKPBFGCLO);
		NICJMNEAJMK = false;
		OGMMGPBKOGG = true;
		if (mCurTouchPad != null)
		{
			mCurTouchPad.OnDrag(IKDKPBFGCLO);
		}
		if (FBOPGJMJECH != null)
		{
			FBOPGJMJECH.OnDrag(IKDKPBFGCLO);
		}
	}

	public override void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		GAMJIDMBDMA gAMJIDMBDMA = new GAMJIDMBDMA();
		gAMJIDMBDMA._003C_003E4__this = this;
		gAMJIDMBDMA.eventData = IKDKPBFGCLO;
		FFOHFGHJEBI = Time.time;
		NICJMNEAJMK = true;
		MPFBMGHNMAO = false;
		NEEBPPIPBBP = gAMJIDMBDMA.eventData;
		if (mCurTouchPad != null)
		{
			mCurTouchPad.OnPointerDown(gAMJIDMBDMA.eventData);
		}
		PEDLIFGEAAC = 0;
		OHBHKELOHJF = gAMJIDMBDMA.DNOANKCAOII(interval, durationThreshold);
	}

	public void GIEADHDPGBM(JJANNPBHAFC OMBBNLHBEFF)
	{
		LongPressIntervalEvent = OMBBNLHBEFF;
	}

	public static LongPressTriggerListener FEFCMDCNIAL(GameObject PJIBLJBPEAO, float MKLGCENPBKL = 0.5f, bool JMFAECPCKND = false, ScrollRect ODKMBEEDKME = null)
	{
		LongPressTriggerListener longPressTriggerListener = PJIBLJBPEAO.GetComponent<LongPressTriggerListener>();
		if (longPressTriggerListener == null)
		{
			longPressTriggerListener = PJIBLJBPEAO.AddComponent<LongPressTriggerListener>();
		}
		longPressTriggerListener.durationThreshold = MKLGCENPBKL;
		longPressTriggerListener.FBOPGJMJECH = ODKMBEEDKME;
		if (!JMFAECPCKND)
		{
			longPressTriggerListener.mCurTouchPad = Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
		}
		return longPressTriggerListener;
	}

	public void FNPHJKMHNCC(int DDGLDNMIKDO)
	{
		if (DOIBHECOMEA > 0)
		{
			LLPBCJOKHPL = Math.Min(DOIBHECOMEA, DDGLDNMIKDO);
		}
		else
		{
			LLPBCJOKHPL = DDGLDNMIKDO;
		}
	}

	public void HMJCHDLIHIG(Action EKKHGACDHMG)
	{
		accelerationCallback = EKKHGACDHMG;
	}

	public void JOCEPBANPAD(float IMBDBDFDNLH)
	{
		interval = IMBDBDFDNLH;
	}

	private void OnDisable()
	{
		OHBHKELOHJF?.Dispose();
	}

	public void KILIFFFKLCM(float IMBDBDFDNLH)
	{
		FOGFJJBPACL = Math.Max(IMBDBDFDNLH, 1f / (float)Application.targetFrameRate);
	}

	public override void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (MPFBMGHNMAO && longPressEnd != null)
		{
			longPressEnd(gameObject, IKDKPBFGCLO);
		}
		NICJMNEAJMK = false;
		MPFBMGHNMAO = false;
		if (mCurTouchPad != null)
		{
			mCurTouchPad.OnPointerUp(IKDKPBFGCLO);
		}
		OHBHKELOHJF?.Dispose();
	}

	public void ECLJHLHHIEH(int KABAHCEHDIF)
	{
		HKMNPEMKFPF = KABAHCEHDIF;
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		base.OnBeginDrag(IKDKPBFGCLO);
		if (FBOPGJMJECH != null)
		{
			OGMMGPBKOGG = true;
			MPFBMGHNMAO = false;
			FBOPGJMJECH.OnBeginDrag(IKDKPBFGCLO);
		}
		OHBHKELOHJF?.Dispose();
	}

	public bool EHNNPOAKJCA()
	{
		return OGMMGPBKOGG;
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		base.OnEndDrag(IKDKPBFGCLO);
		if (FBOPGJMJECH != null)
		{
			FBOPGJMJECH.OnEndDrag(IKDKPBFGCLO);
		}
		OGMMGPBKOGG = false;
		MPFBMGHNMAO = true;
	}

	public override void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		if (MPFBMGHNMAO && longPressEnd != null)
		{
			longPressEnd(gameObject, IKDKPBFGCLO);
		}
		NICJMNEAJMK = false;
		MPFBMGHNMAO = false;
		OHBHKELOHJF?.Dispose();
	}

	private void Update()
	{
		if (NICJMNEAJMK && !MPFBMGHNMAO && Time.time - FFOHFGHJEBI > durationThreshold && !OGMMGPBKOGG)
		{
			MPFBMGHNMAO = true;
			longPressStart?.Invoke(gameObject, NEEBPPIPBBP);
		}
	}
}
