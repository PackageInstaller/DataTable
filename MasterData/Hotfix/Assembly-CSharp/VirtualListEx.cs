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

public class VirtualListEx : ScrollRect, GPMMKEIEHNJ, BDKIMGAMFOB
{
	[CompilerGenerated]
	private sealed class OGNHKKNPLLG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualListEx _003C_003E4__this;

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
				_ = 3.9127517E-23f;
				/*Error: End of method reached without returning.*/;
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
				_ = 3.9127517E-23f;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OGNHKKNPLLG(int _003C_003E1__state)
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
			VirtualListEx virtualListEx = _003C_003E4__this;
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
				foreach (NADIHEJGMBF.JMJMNDPGHMF item in virtualListEx.BGPPGOBCEHC.OLDCFFCHHMK)
				{
					if (item.FDMMKGKDJHI != null)
					{
						float x = item.FDMMKGKDJHI.DNGMPHCIJAM.transform.localPosition.x;
						if (!Mathf.Approximately(x - item.FGCJGJGMKDD.x, virtualListEx.JCJJLNCJPBK))
						{
							virtualListEx.JCJJLNCJPBK = x - item.FGCJGJGMKDD.x - (float)virtualListEx.LIAJHOKAFPH.left;
						}
						float x2 = item.FDMMKGKDJHI.DNGMPHCIJAM.transform.localPosition.x;
						if (!Mathf.Approximately(x2 - item.FGCJGJGMKDD.y, virtualListEx.ENDGMCLBCBG))
						{
							virtualListEx.ENDGMCLBCBG = x2 - item.FGCJGJGMKDD.y - (float)virtualListEx.LIAJHOKAFPH.left;
						}
						break;
					}
				}
				virtualListEx.ELDCBBOMDHP(index, needAni, callback);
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
	private sealed class HCGOMCJKMIN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualListEx _003C_003E4__this;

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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
		}

		[DebuggerHidden]
		public HCGOMCJKMIN(int _003C_003E1__state)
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
			VirtualListEx virtualListEx = _003C_003E4__this;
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
				virtualListEx.GBLMPMMILEK(index, needAni, callback);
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
	private sealed class GNIGHCKKIIB
	{
		public VirtualListEx _003C_003E4__this;

		public Action endCallback;

		public int index;

		internal void DNMGOHIIINK()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_0009: ldloca 29 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000d: Not a type handle*/;
		}

		public GNIGHCKKIIB()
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

		internal float GHOIFCGFIOD()
		{
			return _003C_003E4__this.horizontalNormalizedPosition;
		}

		internal void CENEELGBJDJ(float value)
		{
			_003C_003E4__this.verticalNormalizedPosition = value;
		}

		internal void PFAIMHPCAJF()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_0009: ldloca 29 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000d: Not a type handle*/;
		}

		internal float CLLLIFIJKMI()
		{
			return _003C_003E4__this.verticalNormalizedPosition;
		}

		internal void BODIGOAJANI(float value)
		{
			_003C_003E4__this.horizontalNormalizedPosition = value;
		}
	}

	private NADIHEJGMBF BGPPGOBCEHC;

	[CompilerGenerated]
	private AHDMOIJOMLJ CAEFEOKAEDP__BackingField;

	[CompilerGenerated]
	private NMIPLHPADGB ICEFJFCEGJG__BackingField;

	[CompilerGenerated]
	private Vector2 IIPAGPBEHGN__BackingField;

	[CompilerGenerated]
	private Vector2 KLEKLODLHNI__BackingField;

	[CompilerGenerated]
	private RectOffset EILEEFJLCGA__BackingField;

	[SerializeField]
	protected float m_PaddingWidth;

	[SerializeField]
	protected float m_PaddingHeight;

	[SerializeField]
	protected float m_ScrollToSpeed = 3f;

	public bool DragEnabled = true;

	[HideInInspector]
	public bool AllowChangeName;

	private float JAGCIHDCGOC;

	private float JCJJLNCJPBK;

	private float ENDGMCLBCBG;

	private int MGPNMGKAOEO;

	private Tweener EHKIOBOKOFN;

	[CompilerGenerated]
	private IList<uint> FFDPPMHHEPH__BackingField;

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
		}
	}

	public bool FGFMFMBIPKO => AllowChangeName;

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

	public int PLOJGEPEHHL => KPHJNNCMBMI?.Count ?? 0;

	public event Action<int> GMPGLIMNNPH;

	public event Action BKCPODLAPDI;

	public event Action MJBAMECAPLM;

	public event Action<GameObject[]> PJLNOJGLAJF;

	public event Action<GameObject, int> DADDPJKJCBI;

	public event Action<bool> FECMGNGFLIP;

	public event Action<PointerEventData> HNHGEIBBBEJ;

	public bool EAKLJEEKHFE()
	{
		return PJLNOJGLAJF != null;
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE, bool IBNEEGGFFAD = false, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		GNIGHCKKIIB CS_0024_003C_003E8__locals15 = new GNIGHCKKIIB();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.endCallback = ECEEOMFCHKE;
		CS_0024_003C_003E8__locals15.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals15.index < 0 || BGPPGOBCEHC.NDHGHLJMJKB <= CS_0024_003C_003E8__locals15.index)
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
			float num2 = component.spacing.x + component.cellSize.x;
			float num3 = (float)(int)Math.Ceiling((float)CS_0024_003C_003E8__locals15.index / num) * num2;
			float num4 = 0f;
			num4 = Mathf.Clamp01(LCBOIIFIONF switch
			{
				KKGKDMCGNMO.Start => num3 / content.sizeDelta.x, 
				KKGKDMCGNMO.Center => (num3 + component.cellSize.x / 2f) / content.sizeDelta.x, 
				KKGKDMCGNMO.End => (num3 + component.cellSize.x) / content.sizeDelta.x, 
				_ => throw new ArgumentOutOfRangeException("scrollAlign", LCBOIIFIONF, null), 
			});
			if (IBNEEGGFFAD)
			{
				float mKLGCENPBKL = Math.Abs(num4 - horizontalNormalizedPosition) * content.sizeDelta.x / (3f * (component.spacing.x + component.cellSize.x));
				EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(() => CS_0024_003C_003E8__locals15._003C_003E4__this.horizontalNormalizedPosition, (float value) =>
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.horizontalNormalizedPosition = value;
				}, num4, mKLGCENPBKL).OnComplete(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_0009: ldloca 29 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_000d: Not a type handle*/;
				});
			}
			else
			{
				horizontalNormalizedPosition = num4;
				CS_0024_003C_003E8__locals15.endCallback?.Invoke();
				GMPGLIMNNPH?.Invoke(CS_0024_003C_003E8__locals15.index);
			}
			return;
		}
		float num5 = 0f;
		num5 = ((component.constraint != GridLayoutGroup.Constraint.Flexible) ? ((float)component.constraintCount) : ((float)(int)((content.rect.size.x - (float)component.padding.left - (float)component.padding.right) / (component.cellSize.x + component.spacing.x))));
		float num6 = component.spacing.y + component.cellSize.y;
		float num7 = (float)(int)Math.Ceiling((float)CS_0024_003C_003E8__locals15.index / num5) * num6;
		float num8 = 0f;
		num8 = Mathf.Clamp01(LCBOIIFIONF switch
		{
			KKGKDMCGNMO.Start => num7 / Math.Abs(content.sizeDelta.y), 
			KKGKDMCGNMO.Center => (num7 + component.cellSize.y / 2f) / Math.Abs(content.sizeDelta.y), 
			KKGKDMCGNMO.End => (num7 + component.cellSize.y) / Math.Abs(content.sizeDelta.y), 
			_ => throw new ArgumentOutOfRangeException("scrollAlign", LCBOIIFIONF, null), 
		});
		if (IBNEEGGFFAD)
		{
			float mKLGCENPBKL2 = Math.Abs(num8 - verticalNormalizedPosition) * content.sizeDelta.y / (3f * (component.spacing.y + component.cellSize.y));
			EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(() => CS_0024_003C_003E8__locals15._003C_003E4__this.verticalNormalizedPosition, (float value) =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.verticalNormalizedPosition = value;
			}, num8, mKLGCENPBKL2).OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_0009: ldloca 29 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000d: Not a type handle*/;
			});
		}
		else
		{
			verticalNormalizedPosition = num8;
			CS_0024_003C_003E8__locals15.endCallback?.Invoke();
			GMPGLIMNNPH?.Invoke(CS_0024_003C_003E8__locals15.index);
		}
	}

	public void FNNNLCDHABH(Action<PointerEventData> EKKHGACDHMG)
	{
		HNHGEIBBBEJ -= EKKHGACDHMG;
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

	public void JCEBBJPEHAI()
	{
		BKCPODLAPDI?.Invoke();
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

	public int FOFDJMEODGG(uint KOKKEMABOMA)
	{
		if (KPHJNNCMBMI == null)
		{
			LoggerHelper.Error($"[Tutorial] 这里的虚拟列表寻找itemId: {KOKKEMABOMA}, 程序还为做适配!");
			return -1;
		}
		return KPHJNNCMBMI.IndexOf(KOKKEMABOMA);
	}

	public VirtualListEx()
	{
		BGPPGOBCEHC = new NADIHEJGMBF(this);
	}

	public bool GMIFFEBCJFO(int JFDBEBMJNEE, out GameObject OIAPNLFMIFI)
	{
		OIAPNLFMIFI = null;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BGPPGOBCEHC.OLDCFFCHHMK.Count)
		{
			return false;
		}
		NADIHEJGMBF.JMJMNDPGHMF jMJMNDPGHMF = BGPPGOBCEHC.OLDCFFCHHMK.get_Item(JFDBEBMJNEE);
		if (!jMJMNDPGHMF.KGLHBNLBMMA || jMJMNDPGHMF.FDMMKGKDJHI == null)
		{
			return false;
		}
		OIAPNLFMIFI = jMJMNDPGHMF.FDMMKGKDJHI.DNGMPHCIJAM;
		if (OIAPNLFMIFI != null)
		{
			return OIAPNLFMIFI.activeInHierarchy;
		}
		return false;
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

	public bool NFPCBJLKFBL(int JFDBEBMJNEE)
	{
		for (int i = 0; i < BGPPGOBCEHC.OLDCFFCHHMK.Count; i++)
		{
			NADIHEJGMBF.JMJMNDPGHMF jMJMNDPGHMF = BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i);
			if (i == JFDBEBMJNEE)
			{
				return jMJMNDPGHMF.KGLHBNLBMMA;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(OGNHKKNPLLG))]
	private IEnumerator IHKJNGCBAEN(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OGNHKKNPLLG(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			needAni = CGHPPHEPHGK,
			callback = JJKNCOLEFOO
		};
	}

	public void ILPGGJNCOKO(Action<GameObject[]> EKKHGACDHMG)
	{
		PJLNOJGLAJF -= EKKHGACDHMG;
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (DragEnabled)
		{
			base.OnEndDrag(IKDKPBFGCLO);
			HNHGEIBBBEJ?.Invoke(IKDKPBFGCLO);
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

	private void BDKNOKGCHKB(Vector2 LNMBPJHDCHD)
	{
		if (horizontal)
		{
			if (Mathf.Abs(LNMBPJHDCHD.x - JAGCIHDCGOC) < 0.001f)
			{
				return;
			}
			JAGCIHDCGOC = LNMBPJHDCHD.x;
		}
		else
		{
			if (Mathf.Abs(LNMBPJHDCHD.y - JAGCIHDCGOC) < 0.001f)
			{
				return;
			}
			JAGCIHDCGOC = LNMBPJHDCHD.y;
		}
		BGPPGOBCEHC.EOGOLICEBPL();
	}

	public void MCGPKGOGJGJ()
	{
		MJBAMECAPLM?.Invoke();
	}

	public void JGHIKIBDKHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	[IteratorStateMachine(typeof(HCGOMCJKMIN))]
	private IEnumerator IOMIGENKEGH(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HCGOMCJKMIN(0)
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

	protected override void Awake()
	{
		onValueChanged.AddListener(BDKNOKGCHKB);
		MPCNKJNKGOL();
		AllowChangeName = false;
	}

	public void OCJKLPDEBDF(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		StopMovement();
		StartCoroutine(IOMIGENKEGH(JFDBEBMJNEE, CGHPPHEPHGK, JJKNCOLEFOO));
	}

	public void FAIHKKEGFJB(bool IGPEHFOJPBB)
	{
		FECMGNGFLIP?.Invoke(IGPEHFOJPBB);
	}

	public void OMPOFONKAJJ(Action<PointerEventData> EKKHGACDHMG)
	{
		HNHGEIBBBEJ += EKKHGACDHMG;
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
			float num5 = viewport.rect.size.y / 2f;
			float num6 = num4 * (float)GFMath.CeilToInt(JFDBEBMJNEE / MGPNMGKAOEO) + num5;
			if (Math.Abs(num6) > content.rect.size.y - num5)
			{
				num6 = content.rect.size.y - num5;
			}
			if (Math.Abs(num6) < num5)
			{
				num6 = num5;
			}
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

	public void PFOPFDCGGID(Action<GameObject[]> EKKHGACDHMG)
	{
		PJLNOJGLAJF += EKKHGACDHMG;
	}

	public void OOBMAFNFHCM()
	{
		BGPPGOBCEHC.OOBMAFNFHCM();
		BKCPODLAPDI?.Invoke();
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (DragEnabled)
		{
			base.OnBeginDrag(IKDKPBFGCLO);
		}
	}

	public GameObject NBLENEFDOAL(int JFDBEBMJNEE)
	{
		if (BGPPGOBCEHC.OLDCFFCHHMK.Count == 0)
		{
			LoggerHelper.Error("[Tutorial] " + gameObject.name + " 虚拟列表内容为空");
			return null;
		}
		for (int i = 0; i < BGPPGOBCEHC.OLDCFFCHHMK.Count; i++)
		{
			if (i == JFDBEBMJNEE)
			{
				if (BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).FDMMKGKDJHI == null)
				{
					LoggerHelper.Error($"[Tutorial] {gameObject.name} 虚拟列表还未初始化renderData, 请在初始化后再调用获取!   Frame:{Time.frameCount}");
					break;
				}
				return BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).FDMMKGKDJHI.DNGMPHCIJAM;
			}
		}
		return null;
	}

	public void EIIEDBELKHI(IList<uint> IMMMFJKCAHE)
	{
		KPHJNNCMBMI = IMMMFJKCAHE;
	}

	public void OBMNFHECBON(GameObject BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		DADDPJKJCBI?.Invoke(BPNAMLNEDMJ, JFDBEBMJNEE);
	}

	private void FPAHAPCPCBB()
	{
		if (EHKIOBOKOFN != null)
		{
			FLDPHCBCHLC.ANGLPNEHDMB(EHKIOBOKOFN);
			EHKIOBOKOFN = null;
		}
	}

	public void BHLFAFJOPOJ(int CCFNJIAIHMB)
	{
		MGPNMGKAOEO = CCFNJIAIHMB;
	}

	private void MPCNKJNKGOL()
	{
		GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
		VerticalLayoutGroup component2 = content.GetComponent<VerticalLayoutGroup>();
		HorizontalLayoutGroup component3 = content.GetComponent<HorizontalLayoutGroup>();
		if (component != null)
		{
			BIOCKGJNEOP = component.spacing;
			LIAJHOKAFPH = component.padding;
			GNPBLFGJKDM = component.cellSize;
		}
		else if (component2 != null)
		{
			BIOCKGJNEOP = new Vector2(0f, component2.spacing);
			LIAJHOKAFPH = component2.padding;
		}
		else if (component3 != null)
		{
			BIOCKGJNEOP = new Vector2(component3.spacing, 0f);
			LIAJHOKAFPH = component3.padding;
		}
		JCJJLNCJPBK = content.anchoredPosition.x;
		ENDGMCLBCBG = content.anchoredPosition.y;
	}

	public void EOGOLICEBPL()
	{
		BGPPGOBCEHC.EOGOLICEBPL();
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		BGPPGOBCEHC.KBIEPEIGKDF();
	}

	public void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		BGPPGOBCEHC.GKHIABNLNHG(JFDBEBMJNEE);
	}

	public void PKHNBICPEKB(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		content.anchoredPosition = Vector2.zero;
		StopMovement();
		StartCoroutine(IHKJNGCBAEN(JFDBEBMJNEE, CGHPPHEPHGK, JJKNCOLEFOO));
	}
}
