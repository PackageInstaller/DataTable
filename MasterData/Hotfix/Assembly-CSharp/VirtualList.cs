using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class VirtualList : ScrollRect
{
	public enum HBLGKGPNHFP
	{
		Horizontal,
		Vertical
	}

	public enum GCPNPLPNCAK
	{
		Flexible,
		FixedColumnCount,
		FixedRowCount
	}

	public enum OFHCFNEGIGH
	{
		UpperLeft,
		UpperRight,
		LowerLeft,
		LowerRight
	}

	[CompilerGenerated]
	private sealed class NNBEKJFELIK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualList _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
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
				throw /*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public NNBEKJFELIK(int _003C_003E1__state)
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
			VirtualList virtualList = _003C_003E4__this;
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
				virtualList.normalizedPosition = virtualList.HOMFPICKJOF;
				virtualList.HJKKMHAPLAN = true;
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
	private sealed class FNJIMLJGPHC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualList _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public FNJIMLJGPHC(int _003C_003E1__state)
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
			VirtualList virtualList = _003C_003E4__this;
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
				if (!virtualList.EDCAFCEGCJI)
				{
					virtualList.EDCAFCEGCJI = true;
				}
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
	private sealed class DIEDAHOKFLD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualList _003C_003E4__this;

		public int index;

		public bool needAni;

		public TweenCallback callback;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ == (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ == (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public DIEDAHOKFLD(int _003C_003E1__state)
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
			VirtualList virtualList = _003C_003E4__this;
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
				foreach (JNCINLDJEPM item in virtualList.FJCKKPPFOEF)
				{
					if (item.DNGMPHCIJAM != null)
					{
						float x = item.DNGMPHCIJAM.DNGMPHCIJAM.transform.localPosition.x;
						if (!Mathf.Approximately(x - item.FGCJGJGMKDD.x, virtualList.JCJJLNCJPBK))
						{
							virtualList.JCJJLNCJPBK = x - item.FGCJGJGMKDD.x - virtualList.OEIOOKIGLFB;
						}
						float x2 = item.DNGMPHCIJAM.DNGMPHCIJAM.transform.localPosition.x;
						if (!Mathf.Approximately(x2 - item.FGCJGJGMKDD.y, virtualList.ENDGMCLBCBG))
						{
							virtualList.ENDGMCLBCBG = x2 - item.FGCJGJGMKDD.y - virtualList.FIPNLNBMFJD;
						}
						break;
					}
				}
				virtualList.ELDCBBOMDHP(index, needAni, callback);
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
	private sealed class JDEJHLKLNIJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VirtualList _003C_003E4__this;

		public int index;

		public bool needAni;

		public TweenCallback callback;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ == ~/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ == ~/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JDEJHLKLNIJ(int _003C_003E1__state)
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
			VirtualList virtualList = _003C_003E4__this;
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
				virtualList.GBLMPMMILEK(index, needAni, callback);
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

	[SerializeField]
	protected float m_PaddingLeft;

	[SerializeField]
	protected float m_PaddingRight;

	[SerializeField]
	protected float m_PaddingBottom;

	[SerializeField]
	protected float m_PaddingTop;

	[SerializeField]
	protected Vector2 m_CellSize;

	[SerializeField]
	protected Vector2 m_Spacing;

	[SerializeField]
	protected OFHCFNEGIGH m_StartCorner;

	[SerializeField]
	protected HBLGKGPNHFP m_StartAxis;

	[SerializeField]
	protected GCPNPLPNCAK m_Constraint;

	[SerializeField]
	protected int m_ConstraintCount;

	[SerializeField]
	protected bool m_ControlChildWidth;

	[SerializeField]
	protected bool m_ControlChildHeight;

	protected List<Tweener> FJMOPAELCMP;

	private bool MJPCMJLHMGP;

	private bool EDCAFCEGCJI = true;

	protected bool NGJIOBIBPIA = true;

	protected Vector2 HOMFPICKJOF;

	private bool HJKKMHAPLAN;

	private bool DJCPHAIDLHM;

	public AHDMOIJOMLJ itemRenderer;

	public NMIPLHPADGB itemProvider;

	protected RectTransform AJCPPGBMDJO;

	protected bool KHDACMIJBPB = true;

	protected List<JNCINLDJEPM> FJCKKPPFOEF;

	protected List<OONLPLPJHMF> JEKBCECGHJP;

	protected int OGIACBIKDNO;

	private static Vector3[] OAFJKNEONNM = new Vector3[4];

	private float JCJJLNCJPBK;

	private float ENDGMCLBCBG;

	public float OEIOOKIGLFB
	{
		get
		{
			return m_PaddingLeft;
		}
		set
		{
			if (value != m_PaddingLeft)
			{
				m_PaddingLeft = value;
				EOGOLICEBPL();
			}
		}
	}

	public float DFIPCHCFOGH
	{
		get
		{
			return m_PaddingRight;
		}
		set
		{
			if (value != m_PaddingRight)
			{
				m_PaddingRight = value;
				EOGOLICEBPL();
			}
		}
	}

	public float HJPJIPAALBD
	{
		get
		{
			return m_PaddingBottom;
		}
		set
		{
			if (value != m_PaddingBottom)
			{
				m_PaddingBottom = value;
				EOGOLICEBPL();
			}
		}
	}

	public float FIPNLNBMFJD
	{
		get
		{
			return m_PaddingTop;
		}
		set
		{
			if (value != m_PaddingTop)
			{
				m_PaddingTop = value;
				EOGOLICEBPL();
			}
		}
	}

	public Vector2 GNPBLFGJKDM
	{
		get
		{
			if (m_ControlChildWidth)
			{
				return new Vector2(content.rect.size.x - (m_PaddingLeft + m_PaddingRight), m_CellSize.y);
			}
			if (m_ControlChildHeight)
			{
				return new Vector2(m_CellSize.x, content.rect.size.y - (m_PaddingBottom + m_PaddingTop));
			}
			return m_CellSize;
		}
		set
		{
			if (value != m_CellSize)
			{
				m_CellSize = value;
				EOGOLICEBPL();
			}
		}
	}

	public GCPNPLPNCAK LFKKPKBFHAC
	{
		get
		{
			return m_Constraint;
		}
		set
		{
			if (value != m_Constraint)
			{
				m_Constraint = value;
				EOGOLICEBPL();
			}
		}
	}

	public int MGPNMGKAOEO
	{
		get
		{
			return m_ConstraintCount;
		}
		set
		{
			if (value != m_ConstraintCount)
			{
				m_ConstraintCount = value;
				EOGOLICEBPL();
			}
		}
	}

	public Vector2 BIOCKGJNEOP
	{
		get
		{
			return m_Spacing;
		}
		set
		{
			if (value != m_Spacing)
			{
				m_Spacing = value;
				EOGOLICEBPL();
			}
		}
	}

	public bool MJKOLIEECPF
	{
		get
		{
			return MJPCMJLHMGP;
		}
		set
		{
			MJPCMJLHMGP = value;
		}
	}

	public HBLGKGPNHFP DHAGLDDILOA
	{
		get
		{
			return m_StartAxis;
		}
		set
		{
			if (value != m_StartAxis)
			{
				m_StartAxis = value;
				EOGOLICEBPL();
			}
		}
	}

	public OFHCFNEGIGH KFHABMDOPGM
	{
		get
		{
			return m_StartCorner;
		}
		set
		{
			if (value != m_StartCorner)
			{
				m_StartCorner = value;
				EOGOLICEBPL();
			}
		}
	}

	public Vector2 JCNCMIHNCOF
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ > 1)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
		set
		{
			if (HJKKMHAPLAN)
			{
				normalizedPosition = value;
				return;
			}
			DJCPHAIDLHM = true;
			HOMFPICKJOF = value;
		}
	}

	public float ABIEAFHLELM
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE6*/;
		}
		set
		{
			if (HJKKMHAPLAN)
			{
				verticalNormalizedPosition = value;
				return;
			}
			DJCPHAIDLHM = true;
			HOMFPICKJOF.y = value;
		}
	}

	public float PMJBFFBCHJI
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE5*/;
		}
		set
		{
			if (HJKKMHAPLAN)
			{
				horizontalNormalizedPosition = value;
				return;
			}
			DJCPHAIDLHM = true;
			HOMFPICKJOF.x = value;
		}
	}

	public int NDHGHLJMJKB
	{
		get
		{
			return OGIACBIKDNO;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value == OGIACBIKDNO)
			{
				return;
			}
			for (int i = 0; i < OGIACBIKDNO; i++)
			{
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM);
				FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM = null;
			}
			if (OGIACBIKDNO < value)
			{
				for (int j = OGIACBIKDNO; j < value; j++)
				{
					JNCINLDJEPM item = new JNCINLDJEPM();
					if (FJCKKPPFOEF == null)
					{
						FJCKKPPFOEF = new List<JNCINLDJEPM>(OGIACBIKDNO);
					}
					FJCKKPPFOEF.Add(item);
				}
			}
			else
			{
				FJCKKPPFOEF.RemoveRange(value, OGIACBIKDNO - value);
			}
			EOGOLICEBPL();
			OGIACBIKDNO = value;
		}
	}

	public event Action<int> GMPGLIMNNPH;

	public event Action BKCPODLAPDI;

	public void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		Rect rect = OGOAIPLCFON(AJCPPGBMDJO, m_CellSize.x, m_CellSize.y);
		Rect rect2 = OGOAIPLCFON(content, 0f, 0f);
		float num = rect2.width / content.rect.width;
		float num2 = rect2.height / content.rect.height;
		Vector2 vector = new Vector2((0f - content.rect.width) * content.pivot.x, (0f - content.rect.height) * content.pivot.y);
		JNCINLDJEPM jNCINLDJEPM = FJCKKPPFOEF.get_Item(JFDBEBMJNEE);
		_ = vector + jNCINLDJEPM.FGCJGJGMKDD;
		Vector2 point = new Vector2(rect2.x + jNCINLDJEPM.FGCJGJGMKDD.x * num, rect2.y + jNCINLDJEPM.FGCJGJGMKDD.y * num2);
		if (!rect.Contains(point))
		{
			return;
		}
		if (jNCINLDJEPM.DNGMPHCIJAM != null)
		{
			if (itemRenderer == null)
			{
				UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
			}
			else
			{
				itemRenderer(JFDBEBMJNEE, jNCINLDJEPM.DNGMPHCIJAM);
			}
		}
		else
		{
			OOBMAFNFHCM();
		}
	}

	public OONLPLPJHMF EAOHFPOHKPH(int JFDBEBMJNEE)
	{
		Rect rect = OGOAIPLCFON(AJCPPGBMDJO, m_CellSize.x, m_CellSize.y);
		Rect rect2 = OGOAIPLCFON(content, 0f, 0f);
		float num = rect2.width / content.rect.width;
		float num2 = rect2.height / content.rect.height;
		Vector2 vector = new Vector2((0f - content.rect.width) * content.pivot.x, (0f - content.rect.height) * content.pivot.y);
		JNCINLDJEPM jNCINLDJEPM = FJCKKPPFOEF.get_Item(JFDBEBMJNEE);
		_ = vector + jNCINLDJEPM.FGCJGJGMKDD;
		Vector2 point = new Vector2(rect2.x + jNCINLDJEPM.FGCJGJGMKDD.x * num, rect2.y + jNCINLDJEPM.FGCJGJGMKDD.y * num2);
		if (rect.Contains(point) && jNCINLDJEPM.DNGMPHCIJAM != null)
		{
			if (itemRenderer != null)
			{
				return jNCINLDJEPM.DNGMPHCIJAM;
			}
			UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
		}
		return null;
	}

	public void EOGOLICEBPL()
	{
		KHDACMIJBPB = true;
		NGJIOBIBPIA = true;
	}

	public void OOBMAFNFHCM()
	{
		for (int i = 0; i < OGIACBIKDNO; i++)
		{
			if (FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM != null)
			{
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM);
				FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM = null;
			}
		}
		KHDACMIJBPB = true;
	}

	protected OONLPLPJHMF BHOMIGOENMA()
	{
		if (JEKBCECGHJP.Count > 0)
		{
			OONLPLPJHMF oONLPLPJHMF = JEKBCECGHJP.get_Item(JEKBCECGHJP.Count - 1);
			oONLPLPJHMF.DNGMPHCIJAM.SetActive(value: true);
			JEKBCECGHJP.RemoveAt(JEKBCECGHJP.Count - 1);
			return oONLPLPJHMF;
		}
		if (itemProvider == null)
		{
			UnityEngine.Debug.LogError("You should assign itemProvider first!!!");
			return new OONLPLPJHMF();
		}
		OONLPLPJHMF oONLPLPJHMF2 = itemProvider();
		if (oONLPLPJHMF2 == null)
		{
			UnityEngine.Debug.LogError("You should make sure itemProvider return GameObject !!!");
			return new OONLPLPJHMF();
		}
		oONLPLPJHMF2.DNGMPHCIJAM.transform.SetParent(content, worldPositionStays: false);
		oONLPLPJHMF2.DNGMPHCIJAM.transform.localScale = Vector3.one;
		RectTransform obj = oONLPLPJHMF2.DNGMPHCIJAM.transform as RectTransform;
		obj.anchorMax = new Vector2(0.5f, 0.5f);
		obj.anchorMin = new Vector2(0.5f, 0.5f);
		oONLPLPJHMF2.DNGMPHCIJAM.SetActive(value: true);
		return oONLPLPJHMF2;
	}

	public void ELDCBBOMDHP(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		if (JFDBEBMJNEE <= 0 || JFDBEBMJNEE > OGIACBIKDNO)
		{
			return;
		}
		if (horizontal)
		{
			float num = GNPBLFGJKDM.x + BIOCKGJNEOP.x;
			float num2 = viewport.rect.size.x / 2f;
			float num3 = 0f - (num * (float)(JFDBEBMJNEE - 1) + OEIOOKIGLFB + num2);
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
				return;
			}
			content.anchoredPosition = new Vector2(num3, content.anchoredPosition.y);
			GMPGLIMNNPH?.Invoke(JFDBEBMJNEE);
		}
		else
		{
			float num4 = GNPBLFGJKDM.y + BIOCKGJNEOP.y;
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
				return;
			}
			content.anchoredPosition = new Vector2(content.anchoredPosition.x, num6);
			GMPGLIMNNPH?.Invoke(JFDBEBMJNEE);
		}
	}

	[IteratorStateMachine(typeof(DIEDAHOKFLD))]
	private IEnumerator IHKJNGCBAEN(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DIEDAHOKFLD(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			needAni = CGHPPHEPHGK,
			callback = JJKNCOLEFOO
		};
	}

	private Vector2 EPDMBBHCJCJ()
	{
		return m_StartCorner switch
		{
			OFHCFNEGIGH.LowerLeft => new Vector2(GNPBLFGJKDM.x + m_Spacing.x, GNPBLFGJKDM.y + m_Spacing.y), 
			OFHCFNEGIGH.LowerRight => new Vector2(0f - GNPBLFGJKDM.x - m_Spacing.x, GNPBLFGJKDM.y + m_Spacing.y), 
			OFHCFNEGIGH.UpperLeft => new Vector2(GNPBLFGJKDM.x + m_Spacing.x, 0f - GNPBLFGJKDM.y - m_Spacing.y), 
			OFHCFNEGIGH.UpperRight => new Vector2(0f - GNPBLFGJKDM.x - m_Spacing.x, 0f - GNPBLFGJKDM.y - m_Spacing.y), 
			_ => Vector2.zero, 
		};
	}

	private Vector2 INCGIDIJFCN()
	{
		return m_StartCorner switch
		{
			OFHCFNEGIGH.LowerLeft => new Vector2(m_PaddingLeft + GNPBLFGJKDM.x * 0.5f, m_PaddingBottom + GNPBLFGJKDM.y * 0.5f), 
			OFHCFNEGIGH.LowerRight => new Vector2(content.sizeDelta.x - m_PaddingRight - m_CellSize.x * 0.5f, m_PaddingBottom + GNPBLFGJKDM.y * 0.5f), 
			OFHCFNEGIGH.UpperLeft => new Vector2(m_PaddingLeft + GNPBLFGJKDM.x * 0.5f, content.sizeDelta.y - m_PaddingTop - GNPBLFGJKDM.y * 0.5f), 
			OFHCFNEGIGH.UpperRight => new Vector2(content.sizeDelta.x - m_PaddingRight - GNPBLFGJKDM.x * 0.5f, content.sizeDelta.y - m_PaddingTop - GNPBLFGJKDM.y * 0.5f), 
			_ => Vector2.zero, 
		};
	}

	[IteratorStateMachine(typeof(JDEJHLKLNIJ))]
	private IEnumerator IOMIGENKEGH(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JDEJHLKLNIJ(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			needAni = CGHPPHEPHGK,
			callback = JJKNCOLEFOO
		};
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

	protected override void OnEnable()
	{
		base.OnEnable();
		EOGOLICEBPL();
	}

	public void NAPJFBNMBFF()
	{
		if (FJMOPAELCMP == null)
		{
			return;
		}
		foreach (Tweener item in FJMOPAELCMP)
		{
			item.Complete(withCallbacks: true);
		}
		FJMOPAELCMP = null;
	}

	public void MGFHHLEMPDJ(int JFDBEBMJNEE = 1)
	{
		ELDCBBOMDHP(JFDBEBMJNEE);
	}

	public void OCJKLPDEBDF(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		StopMovement();
		StartCoroutine(IOMIGENKEGH(JFDBEBMJNEE, CGHPPHEPHGK, JJKNCOLEFOO));
	}

	public void JLMBLHALKNH(bool FCBGGNNBBGD = false)
	{
		if (!MJPCMJLHMGP)
		{
			float num = (float)Screen.width / (float)Screen.height / 1.7777778f;
			float num2 = (num * content.rect.width - m_PaddingLeft - m_PaddingRight) / (m_Spacing.x + m_CellSize.x * num);
			float num3 = (float)Mathf.CeilToInt(num2) - num2;
			int num4 = Mathf.FloorToInt(num2);
			if (num3 < 0.1f)
			{
				num4 = Mathf.CeilToInt(num2);
			}
			int num5 = 0;
			num5 = ((OGIACBIKDNO <= num4) ? OGIACBIKDNO : num4);
			LFKKPKBFHAC = GCPNPLPNCAK.FixedColumnCount;
			MGPNMGKAOEO = num5;
			EDCAFCEGCJI = FCBGGNNBBGD;
			MJPCMJLHMGP = true;
		}
	}

	protected void LKKAGGCGMMP(OONLPLPJHMF OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !(OIAPNLFMIFI.DNGMPHCIJAM == null))
		{
			OIAPNLFMIFI.DNGMPHCIJAM.name = "item_";
			OIAPNLFMIFI.DNGMPHCIJAM.SetActive(value: false);
			JEKBCECGHJP.Add(OIAPNLFMIFI);
		}
	}

	protected override void Awake()
	{
		if (content != null && Application.isPlaying)
		{
			LayoutGroup component = content.GetComponent<LayoutGroup>();
			ContentSizeFitter component2 = content.GetComponent<ContentSizeFitter>();
			GridLayout component3 = content.GetComponent<GridLayout>();
			if (component != null)
			{
				component.enabled = false;
			}
			if ((bool)component2)
			{
				component2.enabled = false;
			}
			if ((bool)component3)
			{
				component3.enabled = false;
			}
		}
		AJCPPGBMDJO = GetComponent<RectTransform>();
		JEKBCECGHJP = new List<OONLPLPJHMF>(OGIACBIKDNO);
		FJCKKPPFOEF = new List<JNCINLDJEPM>(OGIACBIKDNO);
		for (int i = 0; i < OGIACBIKDNO; i++)
		{
			JNCINLDJEPM item = new JNCINLDJEPM();
			FJCKKPPFOEF.Add(item);
		}
		EOGOLICEBPL();
		onValueChanged.AddListener(BDKNOKGCHKB);
		if (!DJCPHAIDLHM)
		{
			switch (m_StartCorner)
			{
			case OFHCFNEGIGH.LowerLeft:
				HOMFPICKJOF = Vector2.zero;
				break;
			case OFHCFNEGIGH.LowerRight:
				HOMFPICKJOF = new Vector2(1f, 0f);
				break;
			case OFHCFNEGIGH.UpperLeft:
				HOMFPICKJOF = new Vector2(0f, 1f);
				break;
			case OFHCFNEGIGH.UpperRight:
				HOMFPICKJOF = Vector2.one;
				break;
			}
		}
		StartCoroutine(FALIDMOBJIL());
		base.Awake();
	}

	public static Rect OGOAIPLCFON(RectTransform ODKMBEEDKME, float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		ODKMBEEDKME.GetWorldCorners(OAFJKNEONNM);
		float num = Mathf.Abs(OAFJKNEONNM[2].x - OAFJKNEONNM[0].x);
		float num2 = Mathf.Abs(OAFJKNEONNM[2].y - OAFJKNEONNM[0].y);
		FGCMPAFPBJP = FGCMPAFPBJP * num / ODKMBEEDKME.rect.width;
		KLCPEBDGJAM = KLCPEBDGJAM * num2 / ODKMBEEDKME.rect.height;
		return new Rect(OAFJKNEONNM[0].x - FGCMPAFPBJP, OAFJKNEONNM[0].y - KLCPEBDGJAM, num + FGCMPAFPBJP * 2f, num2 + KLCPEBDGJAM * 2f);
	}

	public void JGHIKIBDKHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	public void PKHNBICPEKB(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		content.anchoredPosition = Vector2.zero;
		StopMovement();
		StartCoroutine(IHKJNGCBAEN(JFDBEBMJNEE, CGHPPHEPHGK, JJKNCOLEFOO));
	}

	[IteratorStateMachine(typeof(FNJIMLJGPHC))]
	private IEnumerator MMIOMLMBOFH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FNJIMLJGPHC(0)
		{
			_003C_003E4__this = this
		};
	}

	protected void JEBJHIKPALK()
	{
		if (!NGJIOBIBPIA)
		{
			return;
		}
		NGJIOBIBPIA = false;
		int b = 1;
		int b2 = 1;
		switch (m_Constraint)
		{
		case GCPNPLPNCAK.Flexible:
			if (m_StartAxis == HBLGKGPNHFP.Horizontal)
			{
				int num = Mathf.FloorToInt((content.rect.width - m_PaddingLeft - m_PaddingRight + m_Spacing.x) / (m_Spacing.x + m_CellSize.x));
				if (OGIACBIKDNO > num)
				{
					b = num;
					b2 = Mathf.CeilToInt((float)OGIACBIKDNO * 1f / (float)num);
				}
				else
				{
					b = OGIACBIKDNO;
				}
			}
			else
			{
				int num2 = Mathf.FloorToInt((content.rect.height - m_PaddingTop - m_PaddingBottom + m_Spacing.y) / (m_Spacing.y + m_CellSize.y));
				if (OGIACBIKDNO > num2)
				{
					b2 = num2;
					b = Mathf.CeilToInt((float)OGIACBIKDNO * 1f / (float)num2);
				}
				else
				{
					b2 = OGIACBIKDNO;
				}
			}
			break;
		case GCPNPLPNCAK.FixedColumnCount:
			if (OGIACBIKDNO > m_ConstraintCount)
			{
				b = m_ConstraintCount;
				b2 = Mathf.CeilToInt((float)OGIACBIKDNO * 1f / (float)m_ConstraintCount);
			}
			else
			{
				b = m_ConstraintCount;
			}
			break;
		case GCPNPLPNCAK.FixedRowCount:
			if (OGIACBIKDNO > m_ConstraintCount)
			{
				b2 = m_ConstraintCount;
				b = (int)Mathf.Ceil((float)OGIACBIKDNO * 1f / (float)m_ConstraintCount);
			}
			else
			{
				b2 = m_ConstraintCount;
			}
			break;
		}
		b = Mathf.Max(1, b);
		b2 = Mathf.Max(1, b2);
		if (m_Constraint != GCPNPLPNCAK.Flexible)
		{
			Vector3 position = content.position;
			content.anchorMax = new Vector2(0.5f, 0.5f);
			content.anchorMin = new Vector2(0.5f, 0.5f);
			float num3 = 0f;
			float num4 = 0f;
			num3 = ((!m_ControlChildWidth) ? (m_PaddingLeft + m_PaddingRight + (float)b * GNPBLFGJKDM.x + (float)(b - 1) * m_Spacing.x) : AJCPPGBMDJO.rect.size.x);
			num4 = ((!m_ControlChildHeight) ? (m_PaddingBottom + m_PaddingTop + (float)b2 * GNPBLFGJKDM.y + (float)(b2 - 1) * m_Spacing.y) : AJCPPGBMDJO.rect.size.y);
			if (m_StartCorner == OFHCFNEGIGH.LowerRight || m_StartCorner == OFHCFNEGIGH.UpperRight)
			{
				num3 = Mathf.Max(AJCPPGBMDJO.rect.width, num3);
			}
			if (m_StartCorner == OFHCFNEGIGH.UpperLeft || m_StartCorner == OFHCFNEGIGH.UpperRight)
			{
				num4 = Mathf.Max(AJCPPGBMDJO.rect.height, num4);
			}
			content.sizeDelta = new Vector2(num3, num4);
			content.position = position;
		}
		Vector2 vector = INCGIDIJFCN();
		Vector2 vector2 = EPDMBBHCJCJ();
		for (int i = 0; i < OGIACBIKDNO; i++)
		{
			JNCINLDJEPM jNCINLDJEPM = FJCKKPPFOEF.get_Item(i);
			int num5 = 0;
			int num6 = 0;
			if (m_StartAxis == HBLGKGPNHFP.Horizontal)
			{
				num5 = i % b;
				num6 = i / b;
			}
			else
			{
				num6 = i % b2;
				num5 = i / b2;
			}
			jNCINLDJEPM.FGCJGJGMKDD = new Vector2(vector.x + vector2.x * (float)num5, vector.y + vector2.y * (float)num6);
		}
	}

	public void GBLMPMMILEK(int JFDBEBMJNEE, bool CGHPPHEPHGK = false, TweenCallback JJKNCOLEFOO = null)
	{
		if (JFDBEBMJNEE <= 0 || JFDBEBMJNEE > OGIACBIKDNO)
		{
			return;
		}
		if (horizontal)
		{
			float num = GNPBLFGJKDM.x + BIOCKGJNEOP.x;
			float num2 = viewport.rect.size.x / 2f;
			float num3 = 0f - (num * (float)GFMath.CeilToInt(JFDBEBMJNEE / MGPNMGKAOEO) + OEIOOKIGLFB + num2);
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
				return;
			}
			content.anchoredPosition = new Vector2(num3, content.anchoredPosition.y);
			GMPGLIMNNPH?.Invoke(JFDBEBMJNEE);
		}
		else
		{
			float num4 = GNPBLFGJKDM.y + BIOCKGJNEOP.y;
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
				return;
			}
			content.anchoredPosition = new Vector2(content.anchoredPosition.x, num6);
			GMPGLIMNNPH?.Invoke(JFDBEBMJNEE);
		}
	}

	[IteratorStateMachine(typeof(NNBEKJFELIK))]
	private IEnumerator FALIDMOBJIL()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NNBEKJFELIK(0)
		{
			_003C_003E4__this = this
		};
	}

	private void BDKNOKGCHKB(Vector2 LNMBPJHDCHD)
	{
		KHDACMIJBPB = true;
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (m_CellSize.x <= 0f || m_CellSize.y <= 0f || (m_Constraint != GCPNPLPNCAK.Flexible && m_ConstraintCount <= 0) || !Application.isPlaying)
		{
			return;
		}
		bool nGJIOBIBPIA = NGJIOBIBPIA;
		JEBJHIKPALK();
		if (!(KHDACMIJBPB | nGJIOBIBPIA))
		{
			return;
		}
		KHDACMIJBPB = false;
		Rect rect = OGOAIPLCFON(AJCPPGBMDJO, m_CellSize.x, m_CellSize.y);
		Rect rect2 = OGOAIPLCFON(content, 0f, 0f);
		float num = rect2.width / content.rect.width;
		float num2 = rect2.height / content.rect.height;
		Vector2 vector = new Vector2((0f - content.rect.width) * content.pivot.x, (0f - content.rect.height) * content.pivot.y);
		for (int i = 0; i < OGIACBIKDNO; i++)
		{
			JNCINLDJEPM jNCINLDJEPM = FJCKKPPFOEF.get_Item(i);
			Vector2 vector2 = vector + jNCINLDJEPM.FGCJGJGMKDD;
			Vector2 point = new Vector2(rect2.x + jNCINLDJEPM.FGCJGJGMKDD.x * num, rect2.y + jNCINLDJEPM.FGCJGJGMKDD.y * num2);
			if (rect.Contains(point))
			{
				if (jNCINLDJEPM.DNGMPHCIJAM == null)
				{
					OONLPLPJHMF oONLPLPJHMF = BHOMIGOENMA();
					if (m_ControlChildWidth)
					{
						oONLPLPJHMF.INCHCPJLNJL(content.rect.size.x - (m_PaddingLeft + m_PaddingRight));
						oONLPLPJHMF.EHLKCHNKAHG(m_CellSize.y);
					}
					if (m_ControlChildHeight)
					{
						oONLPLPJHMF.EHLKCHNKAHG(content.rect.size.y - (0f - (m_PaddingBottom + m_PaddingTop)));
						oONLPLPJHMF.INCHCPJLNJL(m_CellSize.x);
					}
					if (!m_ControlChildWidth && !m_ControlChildHeight)
					{
						oONLPLPJHMF.INCHCPJLNJL(m_CellSize.x);
						oONLPLPJHMF.EHLKCHNKAHG(m_CellSize.y);
					}
					oONLPLPJHMF.DNGMPHCIJAM.transform.localPosition = vector2;
					oONLPLPJHMF.DNGMPHCIJAM.name = $"item_{i}";
					jNCINLDJEPM.DNGMPHCIJAM = oONLPLPJHMF;
					if (itemRenderer == null)
					{
						UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
					}
					else
					{
						itemRenderer(i, oONLPLPJHMF);
						if (!EDCAFCEGCJI)
						{
							FJMOPAELCMP = UITweenManager.PDBGDMEOACA(jNCINLDJEPM.DNGMPHCIJAM.DNGMPHCIJAM.transform, 0f, 1f, 0.5f, PMFMEPMDNFD: false, null, Ease.InExpo);
						}
					}
				}
				else if (nGJIOBIBPIA)
				{
					jNCINLDJEPM.DNGMPHCIJAM.DNGMPHCIJAM.transform.localPosition = vector2;
				}
			}
			else if (jNCINLDJEPM.DNGMPHCIJAM != null)
			{
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM);
				jNCINLDJEPM.DNGMPHCIJAM = null;
			}
			BKCPODLAPDI?.Invoke();
		}
		if (!EDCAFCEGCJI)
		{
			StartCoroutine(MMIOMLMBOFH());
		}
	}
}
