using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class CompositeList : ScrollRect
{
	public enum BJJMCBJDEHL
	{
		Left,
		Center,
		Right
	}

	public enum GAIABICHIEH
	{
		Top,
		Center,
		Bottom
	}

	public enum CFGGGHAJOAP
	{
		LeftToRight,
		RightToLeft
	}

	public enum LHLKCHCBDEL
	{
		TopToBottom,
		BottomToTop
	}

	protected class HNEKLNLMDBJ
	{
		public GameObject DNGMPHCIJAM;

		public int PAPJDGEPNMB;

		public Vector2 FGCJGJGMKDD;

		public Vector2 MICLJJNHJEA;

		public HNEKLNLMDBJ()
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
	private sealed class GNDPFMHNKJI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CompositeList _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected F8, but got I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (nint)((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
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
				//IL_0004: Expected F8, but got I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (nint)((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GNDPFMHNKJI(int _003C_003E1__state)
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
			CompositeList compositeList = _003C_003E4__this;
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
				compositeList.normalizedPosition = compositeList.HOMFPICKJOF;
				compositeList.HJKKMHAPLAN = true;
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
	protected float m_Spacing;

	[SerializeField]
	protected BJJMCBJDEHL m_HorizontalAlign;

	[SerializeField]
	protected GAIABICHIEH m_VerticalAlign;

	[SerializeField]
	protected CFGGGHAJOAP m_HorizontalDirection;

	[SerializeField]
	protected LHLKCHCBDEL m_VerticalDirection;

	[SerializeField]
	protected List<GameObject> m_ItemPrefabs = new List<GameObject>();

	protected List<HNEKLNLMDBJ> FJCKKPPFOEF;

	protected Vector2 HOMFPICKJOF;

	private bool HJKKMHAPLAN;

	private bool DJCPHAIDLHM;

	protected int OGIACBIKDNO;

	public IIELPMBOKLM itemRenderer;

	public CAEOIFOMDCI itemTypeCollector;

	protected Vector2 FBACDBPNCLP = Vector2.zero;

	protected RectTransform AJCPPGBMDJO;

	protected bool KHDACMIJBPB = true;

	protected bool NGJIOBIBPIA = true;

	protected Dictionary<string, List<GameObject>> AJBNAEAOPKC;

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

	public float BIOCKGJNEOP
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

	public BJJMCBJDEHL JOCCNAGPHLN
	{
		get
		{
			return m_HorizontalAlign;
		}
		set
		{
			if (value != m_HorizontalAlign)
			{
				m_HorizontalAlign = value;
				EOGOLICEBPL();
			}
		}
	}

	public GAIABICHIEH CCIBMKBEKCM
	{
		get
		{
			return m_VerticalAlign;
		}
		set
		{
			if (value != m_VerticalAlign)
			{
				m_VerticalAlign = value;
				EOGOLICEBPL();
			}
		}
	}

	public CFGGGHAJOAP CLGKLIKFNKK
	{
		get
		{
			return m_HorizontalDirection;
		}
		set
		{
			if (value != m_HorizontalDirection)
			{
				m_HorizontalDirection = value;
				EOGOLICEBPL();
			}
		}
	}

	public LHLKCHCBDEL AJGBKNGFGAN
	{
		get
		{
			return m_VerticalDirection;
		}
		set
		{
			if (value != m_VerticalDirection)
			{
				m_VerticalDirection = value;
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
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(i));
				FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM = null;
			}
			if (OGIACBIKDNO < value)
			{
				for (int j = OGIACBIKDNO; j < value; j++)
				{
					HNEKLNLMDBJ item = new HNEKLNLMDBJ();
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

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (!Application.isPlaying)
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
		Rect rect = VirtualList.OGOAIPLCFON(AJCPPGBMDJO, FBACDBPNCLP.x, FBACDBPNCLP.y);
		Rect rect2 = VirtualList.OGOAIPLCFON(content, 0f, 0f);
		float num = rect2.width / content.rect.width;
		float num2 = rect2.height / content.rect.height;
		Vector2 vector = new Vector2((0f - content.rect.width) * content.pivot.x, (0f - content.rect.height) * content.pivot.y);
		for (int i = 0; i < OGIACBIKDNO; i++)
		{
			HNEKLNLMDBJ hNEKLNLMDBJ = FJCKKPPFOEF.get_Item(i);
			Vector2 vector2 = vector + hNEKLNLMDBJ.FGCJGJGMKDD;
			Vector2 point = new Vector2(rect2.x + hNEKLNLMDBJ.FGCJGJGMKDD.x * num, rect2.y + hNEKLNLMDBJ.FGCJGJGMKDD.y * num2);
			if (rect.Contains(point))
			{
				if (hNEKLNLMDBJ.DNGMPHCIJAM == null)
				{
					hNEKLNLMDBJ.DNGMPHCIJAM = BHOMIGOENMA(hNEKLNLMDBJ.PAPJDGEPNMB);
					hNEKLNLMDBJ.DNGMPHCIJAM.transform.localPosition = vector2;
					if (itemRenderer == null)
					{
						UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
					}
					else
					{
						itemRenderer(i, hNEKLNLMDBJ.PAPJDGEPNMB, hNEKLNLMDBJ.DNGMPHCIJAM);
					}
				}
				else if (nGJIOBIBPIA)
				{
					hNEKLNLMDBJ.DNGMPHCIJAM.transform.localPosition = vector2;
				}
			}
			else if (hNEKLNLMDBJ.DNGMPHCIJAM != null)
			{
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(i));
			}
		}
	}

	protected override void Awake()
	{
		AJCPPGBMDJO = GetComponent<RectTransform>();
		AJBNAEAOPKC = new Dictionary<string, List<GameObject>>();
		FJCKKPPFOEF = new List<HNEKLNLMDBJ>(OGIACBIKDNO);
		for (int i = 0; i < OGIACBIKDNO; i++)
		{
			HNEKLNLMDBJ item = new HNEKLNLMDBJ();
			FJCKKPPFOEF.Add(item);
		}
		EOGOLICEBPL();
		onValueChanged.AddListener(BDKNOKGCHKB);
		if (!DJCPHAIDLHM)
		{
			if (horizontal)
			{
				if (m_HorizontalDirection == CFGGGHAJOAP.LeftToRight)
				{
					HOMFPICKJOF = Vector2.zero;
				}
				else
				{
					HOMFPICKJOF = new Vector2(1f, 0f);
				}
			}
			else if (vertical)
			{
				if (m_VerticalDirection == LHLKCHCBDEL.TopToBottom)
				{
					HOMFPICKJOF = new Vector2(0f, 1f);
				}
				else
				{
					HOMFPICKJOF = Vector2.zero;
				}
			}
			else
			{
				HOMFPICKJOF = Vector2.zero;
			}
		}
		StartCoroutine(FALIDMOBJIL());
		base.Awake();
	}

	protected void LKKAGGCGMMP(HNEKLNLMDBJ OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !(OIAPNLFMIFI.DNGMPHCIJAM == null))
		{
			OIAPNLFMIFI.DNGMPHCIJAM.SetActive(value: false);
			string key = m_ItemPrefabs.get_Item(OIAPNLFMIFI.PAPJDGEPNMB).name;
			if (!AJBNAEAOPKC.TryGetValue(key, out var value))
			{
				value = new List<GameObject>();
				AJBNAEAOPKC.Add(key, value);
			}
			value.Add(OIAPNLFMIFI.DNGMPHCIJAM);
			OIAPNLFMIFI.DNGMPHCIJAM = null;
		}
	}

	[IteratorStateMachine(typeof(GNDPFMHNKJI))]
	private IEnumerator FALIDMOBJIL()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GNDPFMHNKJI(0)
		{
			_003C_003E4__this = this
		};
	}

	public void PBEGCAKLGJM(GameObject JOKHGFMKLHL)
	{
		m_ItemPrefabs.Add(JOKHGFMKLHL);
		KHDACMIJBPB = true;
	}

	private void BDKNOKGCHKB(Vector2 LNMBPJHDCHD)
	{
		KHDACMIJBPB = true;
	}

	protected GameObject BHOMIGOENMA(int PAPJDGEPNMB)
	{
		if (m_ItemPrefabs.Count >= PAPJDGEPNMB && PAPJDGEPNMB >= m_ItemPrefabs.Count)
		{
			throw new IndexOutOfRangeException($"can not find item prefab by type {PAPJDGEPNMB}");
		}
		GameObject gameObject = m_ItemPrefabs.get_Item(PAPJDGEPNMB);
		string key = gameObject.name;
		if (!AJBNAEAOPKC.TryGetValue(key, out var value))
		{
			value = new List<GameObject>();
			AJBNAEAOPKC.Add(key, value);
		}
		if (value.Count > 0)
		{
			GameObject gameObject2 = value.get_Item(value.Count - 1);
			gameObject2.SetActive(value: true);
			value.RemoveAt(value.Count - 1);
			return gameObject2;
		}
		GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject);
		gameObject3.transform.SetParent(content, worldPositionStays: false);
		gameObject3.SetActive(value: true);
		return gameObject3;
	}

	public void EOGOLICEBPL()
	{
		KHDACMIJBPB = true;
		NGJIOBIBPIA = true;
	}

	public bool EEBILMMCOOC(int JFDBEBMJNEE)
	{
		if (m_ItemPrefabs.Count < JFDBEBMJNEE && JFDBEBMJNEE < m_ItemPrefabs.Count)
		{
			m_ItemPrefabs.RemoveAt(JFDBEBMJNEE);
			return true;
		}
		return false;
	}

	public void BMFHODACGAE()
	{
		m_ItemPrefabs.Clear();
	}

	protected void JEBJHIKPALK()
	{
		if (!NGJIOBIBPIA)
		{
			return;
		}
		NGJIOBIBPIA = false;
		if (itemTypeCollector == null)
		{
			throw new NotSupportedException("You should assign itemTypeCollector first!!!");
		}
		float num = (horizontal ? (m_PaddingLeft + m_PaddingRight) : (m_PaddingTop + m_PaddingBottom));
		float num2 = 0f;
		List<Rect> list = new List<Rect>();
		for (int i = 0; i < m_ItemPrefabs.Count; i++)
		{
			Rect rect = m_ItemPrefabs.get_Item(i).GetComponent<RectTransform>().rect;
			list.Add(rect);
		}
		for (int j = 0; j < OGIACBIKDNO; j++)
		{
			HNEKLNLMDBJ hNEKLNLMDBJ = FJCKKPPFOEF.get_Item(j);
			IEEFODFFLHE iEEFODFFLHE = itemTypeCollector(j);
			hNEKLNLMDBJ.PAPJDGEPNMB = iEEFODFFLHE.PAPJDGEPNMB;
			hNEKLNLMDBJ.MICLJJNHJEA = list.get_Item(hNEKLNLMDBJ.PAPJDGEPNMB).size;
			if (iEEFODFFLHE.MICLJJNHJEA > 0f)
			{
				if (horizontal)
				{
					hNEKLNLMDBJ.MICLJJNHJEA.x = iEEFODFFLHE.MICLJJNHJEA;
				}
				else
				{
					hNEKLNLMDBJ.MICLJJNHJEA.y = iEEFODFFLHE.MICLJJNHJEA;
				}
			}
			num += (horizontal ? hNEKLNLMDBJ.MICLJJNHJEA.x : hNEKLNLMDBJ.MICLJJNHJEA.y);
			float num3 = (horizontal ? hNEKLNLMDBJ.MICLJJNHJEA.y : hNEKLNLMDBJ.MICLJJNHJEA.x);
			if (num3 > num2)
			{
				num2 = num3;
			}
			if (FBACDBPNCLP.x < hNEKLNLMDBJ.MICLJJNHJEA.x)
			{
				FBACDBPNCLP.x = hNEKLNLMDBJ.MICLJJNHJEA.x;
			}
			if (FBACDBPNCLP.y < hNEKLNLMDBJ.MICLJJNHJEA.y)
			{
				FBACDBPNCLP.y = hNEKLNLMDBJ.MICLJJNHJEA.y;
			}
		}
		num += m_Spacing * (float)(OGIACBIKDNO - 1);
		Vector3 position = content.position;
		content.anchorMax = new Vector2(0.5f, 0.5f);
		content.anchorMin = new Vector2(0.5f, 0.5f);
		float num4 = 0f;
		float num5 = 0f;
		if (horizontal)
		{
			num4 = num;
			num5 = num2 + m_PaddingTop + m_PaddingBottom;
		}
		else
		{
			num4 = num2 + m_PaddingLeft + m_PaddingRight;
			num5 = num;
		}
		num4 = Mathf.Max(AJCPPGBMDJO.rect.width, num4);
		num5 = Mathf.Max(AJCPPGBMDJO.rect.height, num5);
		content.sizeDelta = new Vector2(num4, num5);
		content.position = position;
		Vector2 zero = Vector2.zero;
		Vector2 zero2 = Vector2.zero;
		if (horizontal)
		{
			switch (m_VerticalAlign)
			{
			case GAIABICHIEH.Top:
				zero2.y = -1f;
				zero.y = num5 - m_PaddingTop;
				break;
			case GAIABICHIEH.Center:
				zero2.y = 0f;
				zero.y = num5 * 0.5f;
				break;
			case GAIABICHIEH.Bottom:
				zero2.y = 1f;
				zero.y = m_PaddingBottom;
				break;
			}
			if (m_HorizontalDirection == CFGGGHAJOAP.LeftToRight)
			{
				zero.x = m_PaddingLeft;
				zero2.x = 1f;
			}
			else
			{
				zero.x = content.sizeDelta.x - m_PaddingRight;
				zero2.x = -1f;
			}
			for (int k = 0; k < OGIACBIKDNO; k++)
			{
				HNEKLNLMDBJ hNEKLNLMDBJ2 = FJCKKPPFOEF.get_Item(k);
				hNEKLNLMDBJ2.FGCJGJGMKDD = new Vector2(zero.x + zero2.x * hNEKLNLMDBJ2.MICLJJNHJEA.x * 0.5f, zero.y + zero2.y * hNEKLNLMDBJ2.MICLJJNHJEA.y * 0.5f);
				zero.x += zero2.x * hNEKLNLMDBJ2.MICLJJNHJEA.x + zero2.x * m_Spacing;
			}
		}
		else
		{
			switch (m_HorizontalAlign)
			{
			case BJJMCBJDEHL.Left:
				zero.x = m_PaddingLeft;
				zero2.x = 1f;
				break;
			case BJJMCBJDEHL.Center:
				zero.x = num4 * 0.5f;
				zero2.x = 0f;
				break;
			case BJJMCBJDEHL.Right:
				zero.x = num4 - m_PaddingRight;
				zero2.x = -1f;
				break;
			}
			if (m_VerticalDirection == LHLKCHCBDEL.TopToBottom)
			{
				zero.y = num5 - m_PaddingTop;
				zero2.y = -1f;
			}
			else
			{
				zero.y = m_PaddingBottom;
				zero2.y = 1f;
			}
			for (int l = 0; l < OGIACBIKDNO; l++)
			{
				HNEKLNLMDBJ hNEKLNLMDBJ3 = FJCKKPPFOEF.get_Item(l);
				hNEKLNLMDBJ3.FGCJGJGMKDD = new Vector2(zero.x + zero2.x * hNEKLNLMDBJ3.MICLJJNHJEA.x * 0.5f, zero.y + zero2.y * hNEKLNLMDBJ3.MICLJJNHJEA.y * 0.5f);
				zero.y += zero2.y * hNEKLNLMDBJ3.MICLJJNHJEA.y + zero2.y * m_Spacing;
			}
		}
	}
}
