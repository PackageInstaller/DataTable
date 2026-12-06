using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualListExNew : ScrollRect, GPMMKEIEHNJ, BDKIMGAMFOB
{
	[CompilerGenerated]
	private sealed class COCIJHCOKHC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualListExNew _003C_003E4__this;

		public int index;

		public bool needAni;

		public TweenCallback callback;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				long num = checked((long)/*Error near IL_0003: Stack underflow*/);
				if ((long)/*Error near IL_0006: Stack underflow*/ >= num)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				long num = checked((long)/*Error near IL_0003: Stack underflow*/);
				if ((long)/*Error near IL_0006: Stack underflow*/ >= num)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public COCIJHCOKHC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			VirtualListExNew virtualListExNew = _003C_003E4__this;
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
				_003C_003E1__state = -1;
				foreach (OONLPLPJHMF item in virtualListExNew.BGPPGOBCEHC.OLDCFFCHHMK)
				{
					if (item != null)
					{
						float x = item.DNGMPHCIJAM.transform.localPosition.x;
						if (!Mathf.Approximately(x - item.AJCPPGBMDJO.anchoredPosition.x, virtualListExNew.JCJJLNCJPBK))
						{
							virtualListExNew.JCJJLNCJPBK = x - item.AJCPPGBMDJO.anchoredPosition.x - (float)virtualListExNew.LIAJHOKAFPH.left;
						}
						float x2 = item.DNGMPHCIJAM.transform.localPosition.x;
						if (!Mathf.Approximately(x2 - item.AJCPPGBMDJO.anchoredPosition.y, virtualListExNew.ENDGMCLBCBG))
						{
							virtualListExNew.ENDGMCLBCBG = x2 - item.AJCPPGBMDJO.anchoredPosition.y - (float)virtualListExNew.LIAJHOKAFPH.left;
						}
						break;
					}
				}
				virtualListExNew.ELDCBBOMDHP(index, needAni, callback);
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
	private sealed class NOMMDOPHMAD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualListExNew _003C_003E4__this;

		public int index;

		public bool needAni;

		public TweenCallback callback;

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
		public NOMMDOPHMAD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			VirtualListExNew virtualListExNew = _003C_003E4__this;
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
				virtualListExNew.GBLMPMMILEK(index, needAni, callback);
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
	private sealed class PPDGKCMPNGF
	{
		public VirtualListExNew _003C_003E4__this;

		public Action endCallback;

		internal void ACEDFMJMEAB()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA7*/;
		}

		internal void LLPHLIFJLNI(float value)
		{
			_003C_003E4__this.horizontalNormalizedPosition = value;
		}

		internal void MNCNJGDOABA(float value)
		{
			_003C_003E4__this.verticalNormalizedPosition = value;
		}

		internal void PPALHAPNNOH()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA7*/;
		}

		public PPDGKCMPNGF()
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

		internal float NMBCIDFAPGA()
		{
			return _003C_003E4__this.horizontalNormalizedPosition;
		}

		internal float OPCBOFNJCGA()
		{
			return _003C_003E4__this.verticalNormalizedPosition;
		}
	}

	private GBJHEPKPMEP BGPPGOBCEHC;

	private int PINKCEPEMJI = 1;

	private int JDHLHIKLIPN = 1;

	[CompilerGenerated]
	private Vector2 IIPAGPBEHGN__BackingField;

	[CompilerGenerated]
	private RectOffset EILEEFJLCGA__BackingField;

	[CompilerGenerated]
	private Vector2 KLEKLODLHNI__BackingField;

	[CompilerGenerated]
	private AHDMOIJOMLJ CAEFEOKAEDP__BackingField;

	[CompilerGenerated]
	private NMIPLHPADGB ICEFJFCEGJG__BackingField;

	[SerializeField]
	protected float m_PaddingWidth;

	[SerializeField]
	protected float m_PaddingHeight;

	public bool DragEnabled = true;

	public bool OnRectTransformDimensionsChangeEnabled = true;

	[HideInInspector]
	public bool AllowChangeName;

	private GridLayoutGroup KGDMAOPHMFG;

	private VerticalLayoutGroup MBGFEOBLNGD;

	private HorizontalLayoutGroup PNKENIGIBMI;

	private float JCJJLNCJPBK;

	private float ENDGMCLBCBG;

	private int MGPNMGKAOEO;

	private Tweener EHKIOBOKOFN;

	public float moveDuation = -1f;

	[CompilerGenerated]
	private IList<uint> FFDPPMHHEPH__BackingField;

	public Vector2 GNPBLFGJKDM
	{
		[CompilerGenerated]
		get
		{
			return IIPAGPBEHGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IIPAGPBEHGN__BackingField = value;
		}
	}

	public RectOffset LIAJHOKAFPH
	{
		[CompilerGenerated]
		get
		{
			return EILEEFJLCGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EILEEFJLCGA__BackingField = value;
		}
	}

	public Vector2 BIOCKGJNEOP
	{
		[CompilerGenerated]
		get
		{
			return KLEKLODLHNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLEKLODLHNI__BackingField = value;
		}
	}

	public AHDMOIJOMLJ PLPAJEHLGFB
	{
		[CompilerGenerated]
		get
		{
			return CAEFEOKAEDP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CAEFEOKAEDP__BackingField = value;
		}
	}

	public NMIPLHPADGB ABEOKLHACPO
	{
		[CompilerGenerated]
		get
		{
			return ICEFJFCEGJG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ICEFJFCEGJG__BackingField = value;
		}
	}

	public bool JMPMDLNJKKJ
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and F8
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ < (int)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	public float CBHFAMFACPF
	{
		get
		{
			return m_PaddingWidth;
		}
		set
		{
			if (value != m_PaddingWidth)
			{
				m_PaddingWidth = value;
				BGPPGOBCEHC.EOGOLICEBPL();
			}
		}
	}

	public float EGAIIGKDDDK
	{
		get
		{
			return m_PaddingHeight;
		}
		set
		{
			if (value != m_PaddingHeight)
			{
				m_PaddingHeight = value;
				BGPPGOBCEHC.EOGOLICEBPL();
			}
		}
	}

	public int NDHGHLJMJKB
	{
		get
		{
			return BGPPGOBCEHC.NDHGHLJMJKB;
		}
		set
		{
			BGPPGOBCEHC.NDHGHLJMJKB = value;
			BHLFAFJOPOJ(value);
		}
	}

	public bool FGFMFMBIPKO => AllowChangeName;

	public int PLOJGEPEHHL => KPHJNNCMBMI?.Count ?? 0;

	public IList<uint> KPHJNNCMBMI
	{
		[CompilerGenerated]
		get
		{
			return FFDPPMHHEPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFDPPMHHEPH__BackingField = value;
		}
	}

	public event Action BKCPODLAPDI;

	public event Action MJBAMECAPLM;

	public event Action<GameObject[]> PJLNOJGLAJF;

	public event Action<GameObject, int> DADDPJKJCBI;

	public event Action<bool> FECMGNGFLIP;

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (DragEnabled)
		{
			base.OnBeginDrag(IKDKPBFGCLO);
		}
	}

	public void OCJKLPDEBDF(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		StopMovement();
		GameRoot.Instance.StartCoroutine(IOMIGENKEGH(JFDBEBMJNEE, CGHPPHEPHGK, JJKNCOLEFOO));
	}

	[SpecialName]
	private bool DAJPBMCAFDG()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	bool GPMMKEIEHNJ.get_horizontal()
	{
		//ILSpy generated this explicit interface implementation from .override directive in DAJPBMCAFDG
		return this.DAJPBMCAFDG();
	}

	public void GDHKJHHKLAN(int JFDBEBMJNEE)
	{
		BGPPGOBCEHC.GDHKJHHKLAN(JFDBEBMJNEE);
	}

	public void JCEBBJPEHAI()
	{
		BKCPODLAPDI?.Invoke();
	}

	public void OBMNFHECBON(GameObject BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		DADDPJKJCBI?.Invoke(BPNAMLNEDMJ, JFDBEBMJNEE);
	}

	private void BDKNOKGCHKB(Vector2 LNMBPJHDCHD)
	{
	}

	public override void LayoutComplete()
	{
		base.LayoutComplete();
		if (Application.isPlaying && KGDMAOPHMFG != null && KGDMAOPHMFG.cellSize != GNPBLFGJKDM)
		{
			GNPBLFGJKDM = KGDMAOPHMFG.cellSize;
			BGPPGOBCEHC.OOBMAFNFHCM();
		}
	}

	public int FOFDJMEODGG(uint KOKKEMABOMA)
	{
		if (KPHJNNCMBMI == null)
		{
			LoggerHelper.Error("ItemIdList is null");
			return -1;
		}
		int result = -1;
		for (int i = 0; i < KPHJNNCMBMI.Count; i++)
		{
			if (KPHJNNCMBMI.get_Item(i) == KOKKEMABOMA)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	protected override void SetNormalizedPosition(float IMBDBDFDNLH, int AINAKKLMPEA)
	{
		base.SetNormalizedPosition(IMBDBDFDNLH, AINAKKLMPEA);
		if (Application.isPlaying)
		{
			BGPPGOBCEHC.HHOIKPGOIGF();
		}
	}

	public void MCGPKGOGJGJ()
	{
		MJBAMECAPLM?.Invoke();
	}

	[SpecialName]
	private unsafe RectTransform NIGCJFGFEIP()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ > (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	RectTransform GPMMKEIEHNJ.get_viewport()
	{
		//ILSpy generated this explicit interface implementation from .override directive in NIGCJFGFEIP
		return this.NIGCJFGFEIP();
	}

	public void ELDCBBOMDHP(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		if (JFDBEBMJNEE <= 0 || JFDBEBMJNEE > BGPPGOBCEHC.NDHGHLJMJKB)
		{
			return;
		}
		if (horizontal)
		{
			float num = m_PaddingWidth + BIOCKGJNEOP.x;
			float num2 = viewport.rect.size.x / 2f;
			float num3 = 0f - (num * (float)(JFDBEBMJNEE - 1) + (float)LIAJHOKAFPH.left + num2);
			if (Math.Abs(num3) > content.rect.size.x - num2)
			{
				num3 = 0f - (content.rect.size.x - num2);
			}
			if (Math.Abs(num3) < num2)
			{
				num3 = 0f - num2;
			}
			num3 -= JCJJLNCJPBK;
			if (CGHPPHEPHGK)
			{
				content.DOAnchorPosX(num3, 0.5f).OnComplete(JJKNCOLEFOO);
			}
			else
			{
				content.anchoredPosition = new Vector2(num3, content.anchoredPosition.y);
			}
		}
		else
		{
			float num4 = m_PaddingHeight + BIOCKGJNEOP.y;
			float num5 = viewport.rect.size.y / 2f;
			float num6 = num4 * (float)(JFDBEBMJNEE - 1) + num5;
			if (Math.Abs(num6) > content.rect.size.y - num5)
			{
				num6 = content.rect.size.y - num5;
			}
			if (Math.Abs(num6) < num5)
			{
				num6 = num5;
			}
			num6 -= ENDGMCLBCBG;
			if (CGHPPHEPHGK)
			{
				content.DOAnchorPosY(num6, 0.5f).OnComplete(JJKNCOLEFOO);
			}
			else
			{
				content.anchoredPosition = new Vector2(content.anchoredPosition.x, num6);
			}
		}
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE, bool IBNEEGGFFAD = true, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		FANAPACGBEE(JFDBEBMJNEE, IBNEEGGFFAD, ECEEOMFCHKE, LCBOIIFIONF);
	}

	private void MPCNKJNKGOL()
	{
		KGDMAOPHMFG = content.GetComponent<GridLayoutGroup>();
		MBGFEOBLNGD = content.GetComponent<VerticalLayoutGroup>();
		PNKENIGIBMI = content.GetComponent<HorizontalLayoutGroup>();
		if (KGDMAOPHMFG != null)
		{
			BIOCKGJNEOP = KGDMAOPHMFG.spacing;
			LIAJHOKAFPH = KGDMAOPHMFG.padding;
			GNPBLFGJKDM = KGDMAOPHMFG.cellSize;
		}
		else if (MBGFEOBLNGD != null)
		{
			BIOCKGJNEOP = new Vector2(0f, MBGFEOBLNGD.spacing);
			LIAJHOKAFPH = MBGFEOBLNGD.padding;
		}
		else if (PNKENIGIBMI != null)
		{
			BIOCKGJNEOP = new Vector2(PNKENIGIBMI.spacing, 0f);
			LIAJHOKAFPH = PNKENIGIBMI.padding;
		}
		JCJJLNCJPBK = content.anchoredPosition.x;
		ENDGMCLBCBG = content.anchoredPosition.y;
	}

	protected override void SetContentAnchoredPosition(Vector2 OPADFCOKLIM)
	{
		base.SetContentAnchoredPosition(OPADFCOKLIM);
		if (Application.isPlaying)
		{
			BGPPGOBCEHC.HHOIKPGOIGF();
		}
	}

	public void PINMEOCFEKF(float IMBDBDFDNLH)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > -87)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	private bool FOGAMEPLFDC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	bool GPMMKEIEHNJ.get_vertical()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FOGAMEPLFDC
		return this.FOGAMEPLFDC();
	}

	public void OOBMAFNFHCM()
	{
		BGPPGOBCEHC.OOBMAFNFHCM();
		BKCPODLAPDI?.Invoke();
	}

	public void EOGOLICEBPL()
	{
		BGPPGOBCEHC.EOGOLICEBPL();
	}

	public void FANAPACGBEE(int JFDBEBMJNEE, bool IBNEEGGFFAD = false, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start, bool DILALBOPFJC = false)
	{
		PPDGKCMPNGF CS_0024_003C_003E8__locals8 = new PPDGKCMPNGF();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.endCallback = ECEEOMFCHKE;
		if (JFDBEBMJNEE < 0 || BGPPGOBCEHC.NDHGHLJMJKB <= JFDBEBMJNEE)
		{
			return;
		}
		GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
		if (component == null)
		{
			return;
		}
		StopMovement();
		FPAHAPCPCBB();
		if (horizontal)
		{
			float num = 0f;
			num = ((component.constraint != GridLayoutGroup.Constraint.Flexible) ? ((float)component.constraintCount) : ((float)(int)((content.rect.size.y - (float)component.padding.top - (float)component.padding.bottom) / (component.cellSize.y + component.spacing.y))));
			int num2 = component.padding.left;
			if (DILALBOPFJC)
			{
				num2 = 0;
			}
			float num3 = component.spacing.x + component.cellSize.x;
			float num4 = (float)num2 + (float)(int)Math.Ceiling((float)JFDBEBMJNEE / num) * num3;
			float num5 = 0f;
			num5 = Mathf.Clamp01(LCBOIIFIONF switch
			{
				KKGKDMCGNMO.Start => num4 / content.sizeDelta.x, 
				KKGKDMCGNMO.Center => (num4 - num3 / 2f) / content.sizeDelta.x, 
				KKGKDMCGNMO.End => (num4 - num3) / content.sizeDelta.x, 
				_ => throw new ArgumentOutOfRangeException("scrollAlign", LCBOIIFIONF, null), 
			});
			if (IBNEEGGFFAD)
			{
				float num6 = Math.Abs(num5 - horizontalNormalizedPosition) * content.sizeDelta.x;
				float num7 = 0f;
				EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(MKLGCENPBKL: (!(moveDuation < 0f)) ? ((float)((double)moveDuation - 0.3) * Math.Abs(num5 - horizontalNormalizedPosition) + 0.3f) : (num6 / (3f * (component.spacing.x + component.cellSize.x))), KAHJNDHCJBE: () => CS_0024_003C_003E8__locals8._003C_003E4__this.horizontalNormalizedPosition, KFHACLCDBLN: (float value) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.horizontalNormalizedPosition = value;
				}, GMOBBPEAJFL: num5).OnComplete(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xA7*/;
				});
			}
			else
			{
				horizontalNormalizedPosition = num5;
				CS_0024_003C_003E8__locals8.endCallback?.Invoke();
			}
			return;
		}
		float num8 = 0f;
		num8 = ((component.constraint != GridLayoutGroup.Constraint.Flexible) ? ((float)component.constraintCount) : ((float)(int)((content.rect.size.x - (float)component.padding.left - (float)component.padding.right) / (component.cellSize.x + component.spacing.x))));
		int num9 = component.padding.top;
		if (DILALBOPFJC)
		{
			num9 = 0;
		}
		float num10 = component.spacing.y + component.cellSize.y;
		float num11 = (float)num9 + (float)(int)Math.Ceiling((float)JFDBEBMJNEE / num8) * num10;
		float num12 = 0f;
		num12 = Mathf.Clamp01(LCBOIIFIONF switch
		{
			KKGKDMCGNMO.Start => 1f - num11 / Math.Abs(content.sizeDelta.y), 
			KKGKDMCGNMO.Center => 1f - (num11 - num10 / 2f) / Math.Abs(content.sizeDelta.y), 
			KKGKDMCGNMO.End => 1f - (num11 - num10) / Math.Abs(content.sizeDelta.y), 
			_ => throw new ArgumentOutOfRangeException("scrollAlign", LCBOIIFIONF, null), 
		});
		if (IBNEEGGFFAD)
		{
			float num13 = Math.Abs(num12 - verticalNormalizedPosition) * content.sizeDelta.y;
			float num14 = 0f;
			EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(MKLGCENPBKL: (!(moveDuation < 0f)) ? ((float)((double)moveDuation - 0.3) * Math.Abs(num12 - verticalNormalizedPosition) + 0.3f) : (num13 / (3f * (component.spacing.y + component.cellSize.y))), KAHJNDHCJBE: () => CS_0024_003C_003E8__locals8._003C_003E4__this.verticalNormalizedPosition, KFHACLCDBLN: (float value) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.verticalNormalizedPosition = value;
			}, GMOBBPEAJFL: num12).OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA7*/;
			});
		}
		else
		{
			verticalNormalizedPosition = num12;
			CS_0024_003C_003E8__locals8.endCallback?.Invoke();
		}
	}

	public void EIIEDBELKHI(IList<uint> IMMMFJKCAHE)
	{
		KPHJNNCMBMI = IMMMFJKCAHE;
	}

	public void CHMBEHKCGJE(GameObject PJIBLJBPEAO, bool IBNEEGGFFAD = false, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		int jFDBEBMJNEE = -1;
		RectTransform component = PJIBLJBPEAO.GetComponent<RectTransform>();
		for (int i = 0; i < BGPPGOBCEHC.OLDCFFCHHMK.Count; i++)
		{
			if (BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).AJCPPGBMDJO == component)
			{
				jFDBEBMJNEE = i;
				break;
			}
		}
		CHMBEHKCGJE(jFDBEBMJNEE, IBNEEGGFFAD, ECEEOMFCHKE, LCBOIIFIONF);
	}

	public void GBLMPMMILEK(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		if (JFDBEBMJNEE <= 0 || JFDBEBMJNEE > BGPPGOBCEHC.NDHGHLJMJKB)
		{
			return;
		}
		if (horizontal)
		{
			float num = m_PaddingWidth + BIOCKGJNEOP.x;
			float num2 = viewport.rect.size.x / 2f;
			float num3 = 0f - (num * (float)GFMath.CeilToInt(JFDBEBMJNEE / MGPNMGKAOEO) + (float)LIAJHOKAFPH.left + num2);
			if (Math.Abs(num3) > content.rect.size.x - num2)
			{
				num3 = 0f - (content.rect.size.x - num2);
			}
			if (Math.Abs(num3) < num2)
			{
				num3 = 0f - num2;
			}
			if (CGHPPHEPHGK)
			{
				content.DOAnchorPosX(num3, 0.5f).OnComplete(JJKNCOLEFOO);
			}
			else
			{
				content.anchoredPosition = new Vector2(num3, content.anchoredPosition.y);
			}
		}
		else
		{
			float num4 = m_PaddingHeight + BIOCKGJNEOP.y;
			_ = viewport.rect.size.y / 2f;
			int num5 = 1;
			if (content.GetComponent<GridLayoutGroup>() != null)
			{
				num4 = GNPBLFGJKDM.y + BIOCKGJNEOP.y;
				num5 = (int)((BIOCKGJNEOP.x + content.rect.size.x) / (BIOCKGJNEOP.x + GNPBLFGJKDM.x));
			}
			int num6 = GFMath.CeilToInt(JFDBEBMJNEE / num5);
			float num7 = num4 * (float)num6;
			if (CGHPPHEPHGK)
			{
				content.DOAnchorPosY(num7, 0.5f).OnComplete(JJKNCOLEFOO);
			}
			else
			{
				content.anchoredPosition = new Vector2(content.anchoredPosition.x, num7);
			}
		}
	}

	public VirtualListExNew()
	{
		BGPPGOBCEHC = new GBJHEPKPMEP(this);
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		if (Application.isPlaying && OnRectTransformDimensionsChangeEnabled)
		{
			if (LIAJHOKAFPH == null)
			{
				MPCNKJNKGOL();
			}
			BGPPGOBCEHC.OOBMAFNFHCM();
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		BGPPGOBCEHC.KBIEPEIGKDF();
	}

	private void FPAHAPCPCBB()
	{
		if (EHKIOBOKOFN != null)
		{
			FLDPHCBCHLC.ANGLPNEHDMB(EHKIOBOKOFN);
			EHKIOBOKOFN = null;
		}
	}

	public void FAIHKKEGFJB(bool IGPEHFOJPBB)
	{
		FECMGNGFLIP?.Invoke(IGPEHFOJPBB);
	}

	public bool EAKLJEEKHFE()
	{
		return PJLNOJGLAJF != null;
	}

	[SpecialName]
	private RectTransform JCJMDKDCAIA()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > 2)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	RectTransform GPMMKEIEHNJ.get_content()
	{
		//ILSpy generated this explicit interface implementation from .override directive in JCJMDKDCAIA
		return this.JCJMDKDCAIA();
	}

	[IteratorStateMachine(typeof(COCIJHCOKHC))]
	private IEnumerator IHKJNGCBAEN(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new COCIJHCOKHC(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			needAni = CGHPPHEPHGK,
			callback = JJKNCOLEFOO
		};
	}

	public void BHLFAFJOPOJ(int CCFNJIAIHMB)
	{
		MGPNMGKAOEO = CCFNJIAIHMB;
	}

	protected override void Awake()
	{
		onValueChanged.AddListener(BDKNOKGCHKB);
		MPCNKJNKGOL();
		AllowChangeName = false;
	}

	public object POIMOKBFMDL(int JFDBEBMJNEE)
	{
		if (BGPPGOBCEHC.OLDCFFCHHMK.Count == 0)
		{
			LoggerHelper.Error("[Tutorial] " + gameObject.name + " 当前帧虚拟列表内容为空");
			return null;
		}
		for (int i = 0; i < BGPPGOBCEHC.OLDCFFCHHMK.Count; i++)
		{
			if (i == JFDBEBMJNEE)
			{
				if (BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).DMLAAAJAFLL != null)
				{
					return BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).DMLAAAJAFLL;
				}
				LoggerHelper.Error("[Tutorial] " + gameObject.name + " 虚拟列表还未初始化renderData, 请在初始化后再调用获取!");
			}
		}
		return null;
	}

	public GameObject NBLENEFDOAL(int JFDBEBMJNEE)
	{
		if (BGPPGOBCEHC.OLDCFFCHHMK.Count == 0)
		{
			LoggerHelper.Error($"[Tutorial] {gameObject.name} 当前帧虚拟列表内容为空  Frame:{Time.frameCount}");
			return null;
		}
		for (int i = 0; i < BGPPGOBCEHC.OLDCFFCHHMK.Count; i++)
		{
			if (i == JFDBEBMJNEE)
			{
				if (!(BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).DNGMPHCIJAM == null))
				{
					return BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).DNGMPHCIJAM;
				}
				LoggerHelper.Error("[Tutorial] " + gameObject.name + " 虚拟列表还未初始化renderData, 请在初始化后再调用获取!");
			}
		}
		return null;
	}

	[IteratorStateMachine(typeof(NOMMDOPHMAD))]
	private IEnumerator IOMIGENKEGH(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NOMMDOPHMAD(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			needAni = CGHPPHEPHGK,
			callback = JJKNCOLEFOO
		};
	}

	public void NMAMFNCMCIL(GameObject[] FJCKKPPFOEF)
	{
		PJLNOJGLAJF?.Invoke(FJCKKPPFOEF);
	}

	public void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		BGPPGOBCEHC.GKHIABNLNHG(JFDBEBMJNEE);
	}

	public bool NFPCBJLKFBL(int JFDBEBMJNEE)
	{
		return BGPPGOBCEHC.NFPCBJLKFBL(JFDBEBMJNEE);
	}

	public void PKHNBICPEKB(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		content.anchoredPosition = Vector2.zero;
		StopMovement();
		StartCoroutine(IHKJNGCBAEN(JFDBEBMJNEE, CGHPPHEPHGK, JJKNCOLEFOO));
	}
}
