using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[SelectionBase]
[AddComponentMenu("ExtendUI/Virtual List View", 37)]
[DisallowMultipleComponent]
public class VirtualListView : ScrollRect
{
	[Serializable]
	public class VirtualListViewEvent : UnityEvent<int, GameObject>
	{
	}

	public enum CALGMLDHKEM
	{
		Horizontal,
		Vertical
	}

	private struct MCALGACPCLJ
	{
		public int FKGCAHLAGBP;

		public int MPNDBHLEIEH;
	}

	[SerializeField]
	private GameObject m_templet;

	[SerializeField]
	private CALGMLDHKEM m_scrollType;

	[SerializeField]
	protected RectOffset m_Padding = new RectOffset();

	[SerializeField]
	protected GridLayoutGroup.Corner m_StartCorner;

	[SerializeField]
	protected GridLayoutGroup.Axis m_StartAxis;

	[SerializeField]
	protected Vector2 m_CellSize = new Vector2(100f, 100f);

	[SerializeField]
	protected Vector2 m_Spacing = Vector2.zero;

	[SerializeField]
	protected GridLayoutGroup.Constraint m_Constraint;

	[SerializeField]
	protected int m_ConstraintCount = 2;

	[HideInInspector]
	[SerializeField]
	private int m_visibleColumn = 1;

	[HideInInspector]
	[SerializeField]
	private int m_visibleRow = 1;

	[SerializeField]
	[HideInInspector]
	private int m_itemCount;

	[SerializeField]
	private VirtualListViewEvent m_OnShowNewItem = new VirtualListViewEvent();

	[SerializeField]
	private VirtualListViewEvent m_OnHideItem = new VirtualListViewEvent();

	private List<RectTransform> LJCAPFKNAGH = new List<RectTransform>();

	private LinkedList<MCALGACPCLJ> LOMHIJOPGLB = new LinkedList<MCALGACPCLJ>();

	private int PINKCEPEMJI = 1;

	private int JDHLHIKLIPN = 1;

	private Vector2 PLNODMDBAGF;

	private Vector2 LMCILLIGLDM;

	public GameObject NAKMADIKOGL
	{
		get
		{
			return m_templet;
		}
		set
		{
			m_templet = value;
			IBEKIMBBLHJ();
		}
	}

	public CALGMLDHKEM MKLDLMFGADA
	{
		get
		{
			return m_scrollType;
		}
		set
		{
			m_scrollType = value;
			CFAAFHPHNOF(value);
		}
	}

	public RectOffset LIAJHOKAFPH
	{
		get
		{
			return m_Padding;
		}
		set
		{
			CFICCADAICH(ref m_Padding, value);
		}
	}

	public GridLayoutGroup.Corner KFHABMDOPGM
	{
		get
		{
			return m_StartCorner;
		}
		set
		{
			CFICCADAICH(ref m_StartCorner, value);
		}
	}

	public GridLayoutGroup.Axis DHAGLDDILOA => m_StartAxis;

	public Vector2 GNPBLFGJKDM
	{
		get
		{
			return m_CellSize;
		}
		set
		{
			CFICCADAICH(ref m_CellSize, value);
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
			CFICCADAICH(ref m_Spacing, value);
		}
	}

	public GridLayoutGroup.Constraint LFKKPKBFHAC
	{
		get
		{
			return m_Constraint;
		}
		set
		{
			CFICCADAICH(ref m_Constraint, value);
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
			CFICCADAICH(ref m_ConstraintCount, Mathf.Max(1, value));
		}
	}

	private int LOIEMIPEFPI
	{
		get
		{
			return m_itemCount;
		}
		set
		{
			HGIGBNPEKFG(value);
		}
	}

	public VirtualListViewEvent EKHOFAJBAPF
	{
		get
		{
			return m_OnShowNewItem;
		}
		set
		{
			m_OnShowNewItem = value;
		}
	}

	public VirtualListViewEvent DPEMKEJANEE
	{
		get
		{
			return m_OnHideItem;
		}
		set
		{
			m_OnHideItem = value;
		}
	}

	public int HNIPDHHICPD
	{
		get
		{
			Vector2 vector = CADAPIANACE();
			int num = Mathf.FloorToInt(vector.x);
			int num2 = Mathf.FloorToInt(vector.y);
			if (MKLDLMFGADA != CALGMLDHKEM.Horizontal)
			{
				num2--;
			}
			else
			{
				num--;
			}
			num2 = Mathf.Clamp(num2, 0, num2);
			num = Mathf.Clamp(num, 0, num);
			return num * num2;
		}
	}

	public int KEHGILCFAGA
	{
		get
		{
			Vector2 vector = CADAPIANACE();
			return Mathf.FloorToInt(vector.x) * Mathf.FloorToInt(vector.y);
		}
	}

	protected void CFICCADAICH<T>(ref T OPECJMCDENM, T OHIONKIABCO)
	{
		if ((OPECJMCDENM != null || OHIONKIABCO != null) && (OPECJMCDENM == null || !OPECJMCDENM.Equals(OHIONKIABCO)))
		{
			OPECJMCDENM = OHIONKIABCO;
			SetDirty();
		}
	}

	protected override void SetNormalizedPosition(float IMBDBDFDNLH, int AINAKKLMPEA)
	{
		base.SetNormalizedPosition(IMBDBDFDNLH, AINAKKLMPEA);
		HHOIKPGOIGF();
	}

	private void GALJGCEAGHK(RectTransform ODKMBEEDKME, Vector2 HIBJHKBGELE, Vector2 MICLJJNHJEA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Not a type handle*/;
		}
		/*Error near IL_0023: Read out of bounds.*/;
	}

	protected override void SetContentAnchoredPosition(Vector2 OPADFCOKLIM)
	{
		base.SetContentAnchoredPosition(OPADFCOKLIM);
		HHOIKPGOIGF();
	}

	public void HGIGBNPEKFG(int CCFNJIAIHMB)
	{
		m_itemCount = CCFNJIAIHMB;
		NIOGHGCMGNP();
		Vector2 vector = CADAPIANACE();
		m_visibleColumn = (int)vector.x;
		m_visibleRow = (int)vector.y;
		if (MKLDLMFGADA == CALGMLDHKEM.Horizontal)
		{
			m_visibleColumn++;
		}
		else
		{
			m_visibleRow++;
		}
		NIOGHGCMGNP();
		if (m_templet != null)
		{
			IBEKIMBBLHJ();
		}
		SetNormalizedPosition(0f, (int)MKLDLMFGADA);
	}

	private Vector2 JGGPIHGDODB(int ODCLEJNOGJF)
	{
		int num = 1;
		int num2 = 1;
		if (m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			num = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)m_ConstraintCount - 0.001f);
			num2 = m_ConstraintCount;
		}
		else if (m_Constraint == GridLayoutGroup.Constraint.FixedRowCount)
		{
			num2 = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)m_ConstraintCount - 0.001f);
			num = m_ConstraintCount;
		}
		else
		{
			float height = viewport.rect.height;
			int num3 = Mathf.Max(1, Mathf.FloorToInt((height - (float)LIAJHOKAFPH.vertical + BIOCKGJNEOP.x + 0.001f) / (GNPBLFGJKDM.y + BIOCKGJNEOP.y)));
			num2 = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)num3);
			num = num3;
		}
		float x = (float)LIAJHOKAFPH.horizontal + (GNPBLFGJKDM.x + BIOCKGJNEOP.x) * (float)num2 - BIOCKGJNEOP.x;
		JDHLHIKLIPN = num;
		PINKCEPEMJI = num2;
		return new Vector2(x, viewport.rect.height);
	}

	private Vector2 PPKMNPMJANG(int BIAKCBCOBFL, int ANIPGKFACOL, int JFDBEBMJNEE)
	{
		int num = ((DHAGLDDILOA != GridLayoutGroup.Axis.Horizontal) ? ANIPGKFACOL : BIAKCBCOBFL);
		int num2;
		int num3;
		if (DHAGLDDILOA == GridLayoutGroup.Axis.Horizontal)
		{
			num2 = JFDBEBMJNEE % num;
			num3 = JFDBEBMJNEE / num;
		}
		else
		{
			num2 = JFDBEBMJNEE / num;
			num3 = JFDBEBMJNEE % num;
		}
		float x = (GNPBLFGJKDM.x + BIOCKGJNEOP.x) * (float)num2 + (float)LIAJHOKAFPH.left;
		float y = (GNPBLFGJKDM.y + BIOCKGJNEOP.y) * (float)num3 + (float)LIAJHOKAFPH.top;
		return new Vector2(x, y);
	}

	private void NIOGHGCMGNP()
	{
		Vector2 vector = MHPPCIHFNBN(m_itemCount);
		content.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0f, vector.x);
		content.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0f, vector.y);
	}

	protected override void Awake()
	{
		base.Awake();
		if (content != null && viewport != null)
		{
			PLNODMDBAGF = content.anchoredPosition;
			LMCILLIGLDM = PLNODMDBAGF;
			Vector2 vector = CADAPIANACE();
			m_visibleColumn = (int)vector.x;
			m_visibleRow = (int)vector.y;
			if (MKLDLMFGADA == CALGMLDHKEM.Horizontal)
			{
				m_visibleColumn++;
			}
			else
			{
				m_visibleRow++;
			}
			NIOGHGCMGNP();
			if (m_templet != null && Application.isPlaying)
			{
				IBEKIMBBLHJ();
			}
		}
	}

	private void CFAAFHPHNOF(CALGMLDHKEM HJDOPEGDFHI)
	{
		switch (HJDOPEGDFHI)
		{
		case CALGMLDHKEM.Horizontal:
			horizontal = true;
			vertical = false;
			m_StartAxis = GridLayoutGroup.Axis.Vertical;
			break;
		case CALGMLDHKEM.Vertical:
			horizontal = false;
			vertical = true;
			m_StartAxis = GridLayoutGroup.Axis.Horizontal;
			break;
		}
		SetDirty();
	}

	private Vector2 CADAPIANACE()
	{
		Vector2 size = viewport.rect.size;
		int num;
		int num2;
		if (MKLDLMFGADA == CALGMLDHKEM.Horizontal)
		{
			num = Mathf.CeilToInt((size.x - (float)LIAJHOKAFPH.left) / (GNPBLFGJKDM.x + BIOCKGJNEOP.x));
			num2 = Mathf.FloorToInt((size.y - (float)LIAJHOKAFPH.top) / (GNPBLFGJKDM.y + BIOCKGJNEOP.y));
		}
		else
		{
			num = Mathf.FloorToInt((size.x - (float)LIAJHOKAFPH.left) / (GNPBLFGJKDM.x + BIOCKGJNEOP.x));
			num2 = Mathf.CeilToInt((size.y - (float)LIAJHOKAFPH.top) / (GNPBLFGJKDM.y + BIOCKGJNEOP.y));
		}
		return new Vector2(num, num2);
	}

	private void IBEKIMBBLHJ()
	{
		int num = m_visibleColumn * m_visibleRow;
		if (LOIEMIPEFPI < m_visibleColumn * m_visibleRow)
		{
			num = LOIEMIPEFPI;
		}
		int num2 = num - LJCAPFKNAGH.Count;
		_ = LJCAPFKNAGH.Count;
		LOMHIJOPGLB.Clear();
		for (int i = 0; i < num2; i++)
		{
			RectTransform component = UnityEngine.Object.Instantiate(NAKMADIKOGL, content).GetComponent<RectTransform>();
			component.anchorMin = Vector2.up;
			component.anchorMax = Vector2.up;
			component.sizeDelta = GNPBLFGJKDM;
			LJCAPFKNAGH.Add(component);
		}
		for (int j = 0; j < num; j++)
		{
			if (!LJCAPFKNAGH.get_Item(j).gameObject.activeSelf)
			{
				LJCAPFKNAGH.get_Item(j).gameObject.SetActive(value: true);
			}
			LOMHIJOPGLB.AddLast(new MCALGACPCLJ
			{
				FKGCAHLAGBP = j,
				MPNDBHLEIEH = j
			});
			EKHOFAJBAPF.Invoke(j, LJCAPFKNAGH.get_Item(j).gameObject);
		}
		for (int k = num; k < LJCAPFKNAGH.Count; k++)
		{
			if (LJCAPFKNAGH.get_Item(k).gameObject.activeSelf)
			{
				LJCAPFKNAGH.get_Item(k).gameObject.SetActive(value: false);
			}
		}
		for (int l = 0; l < LJCAPFKNAGH.Count; l++)
		{
			Vector2 vector = PPKMNPMJANG(PINKCEPEMJI, JDHLHIKLIPN, l);
			LJCAPFKNAGH.get_Item(l).localPosition = vector;
			GALJGCEAGHK(LJCAPFKNAGH.get_Item(l), vector, GNPBLFGJKDM);
		}
	}

	private Vector2 MLNBBEOLLAL(int ODCLEJNOGJF)
	{
		int num = 1;
		int num2 = 1;
		if (m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			num = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)m_ConstraintCount - 0.001f);
			num2 = m_ConstraintCount;
		}
		else if (m_Constraint == GridLayoutGroup.Constraint.FixedRowCount)
		{
			num = m_ConstraintCount;
			num2 = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)num);
		}
		else
		{
			float width = viewport.rect.width;
			int num3 = Mathf.Max(1, Mathf.FloorToInt((width - (float)LIAJHOKAFPH.horizontal + BIOCKGJNEOP.x + 0.001f) / (GNPBLFGJKDM.x + BIOCKGJNEOP.x)));
			Debug.LogFormat("width:{0}, {1}", width, num3);
			num = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)num3);
			num2 = num3;
		}
		float y = (float)LIAJHOKAFPH.vertical + (GNPBLFGJKDM.y + BIOCKGJNEOP.y) * (float)num - BIOCKGJNEOP.y;
		JDHLHIKLIPN = num;
		PINKCEPEMJI = num2;
		return new Vector2(viewport.rect.width, y);
	}

	private Vector2 MHPPCIHFNBN(int ODCLEJNOGJF)
	{
		if (MKLDLMFGADA == CALGMLDHKEM.Horizontal)
		{
			return JGGPIHGDODB(ODCLEJNOGJF);
		}
		return MLNBBEOLLAL(ODCLEJNOGJF);
	}

	public GameObject HECIANNKDEB(int JFDBEBMJNEE)
	{
		foreach (MCALGACPCLJ item in LOMHIJOPGLB)
		{
			if (item.FKGCAHLAGBP == JFDBEBMJNEE)
			{
				return LJCAPFKNAGH.get_Item(item.MPNDBHLEIEH).gameObject;
			}
		}
		return null;
	}

	private void HHOIKPGOIGF()
	{
		if (!Application.isPlaying || LOIEMIPEFPI == 0)
		{
			return;
		}
		Vector2 vector = content.anchoredPosition - PLNODMDBAGF;
		if ((content.anchoredPosition - LMCILLIGLDM).sqrMagnitude < 1f)
		{
			return;
		}
		LMCILLIGLDM = content.anchoredPosition;
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		if (MKLDLMFGADA == CALGMLDHKEM.Horizontal)
		{
			float num4 = 0f - vector.x;
			num = m_Padding.left;
			num2 = m_Spacing.x;
			num3 = Mathf.Clamp(Mathf.FloorToInt((num4 - num) / (GNPBLFGJKDM.x + num2)), 0, PINKCEPEMJI) * JDHLHIKLIPN;
		}
		else
		{
			float y = vector.y;
			num = m_Padding.top;
			num2 = m_Spacing.y;
			num3 = Mathf.Clamp(Mathf.FloorToInt((y - num) / (GNPBLFGJKDM.y + num2)), 0, JDHLHIKLIPN) * PINKCEPEMJI;
		}
		int num5 = Mathf.Min(num3 + m_visibleRow * m_visibleColumn, m_itemCount) - 1;
		num3 = Mathf.Min(num3, m_itemCount);
		int[] array = new int[2] { num3, num5 };
		int[] array2 = new int[2]
		{
			LOMHIJOPGLB.First.Value.FKGCAHLAGBP,
			LOMHIJOPGLB.Last.Value.FKGCAHLAGBP
		};
		if (array[0] > array2[0])
		{
			while (LOMHIJOPGLB.First.Value.FKGCAHLAGBP < array[0] && LOMHIJOPGLB.Last.Value.FKGCAHLAGBP < array[1])
			{
				MCALGACPCLJ value = new MCALGACPCLJ
				{
					FKGCAHLAGBP = LOMHIJOPGLB.Last.Value.FKGCAHLAGBP + 1,
					MPNDBHLEIEH = LOMHIJOPGLB.First.Value.MPNDBHLEIEH
				};
				DPEMKEJANEE.Invoke(LOMHIJOPGLB.First.Value.FKGCAHLAGBP, LJCAPFKNAGH.get_Item(LOMHIJOPGLB.First.Value.MPNDBHLEIEH).gameObject);
				LOMHIJOPGLB.RemoveFirst();
				LOMHIJOPGLB.AddLast(value);
				EKHOFAJBAPF.Invoke(LOMHIJOPGLB.Last.Value.FKGCAHLAGBP, LJCAPFKNAGH.get_Item(LOMHIJOPGLB.Last.Value.MPNDBHLEIEH).gameObject);
				Vector2 hIBJHKBGELE = PPKMNPMJANG(PINKCEPEMJI, JDHLHIKLIPN, value.FKGCAHLAGBP);
				GALJGCEAGHK(LJCAPFKNAGH.get_Item(value.MPNDBHLEIEH), hIBJHKBGELE, GNPBLFGJKDM);
			}
		}
		else if (array[0] < array2[0])
		{
			while (LOMHIJOPGLB.Last.Value.FKGCAHLAGBP > array[1] && LOMHIJOPGLB.First.Value.FKGCAHLAGBP > array[0])
			{
				MCALGACPCLJ value2 = new MCALGACPCLJ
				{
					FKGCAHLAGBP = LOMHIJOPGLB.First.Value.FKGCAHLAGBP - 1,
					MPNDBHLEIEH = LOMHIJOPGLB.Last.Value.MPNDBHLEIEH
				};
				DPEMKEJANEE.Invoke(LOMHIJOPGLB.Last.Value.FKGCAHLAGBP, LJCAPFKNAGH.get_Item(LOMHIJOPGLB.Last.Value.MPNDBHLEIEH).gameObject);
				LOMHIJOPGLB.RemoveLast();
				LOMHIJOPGLB.AddFirst(value2);
				EKHOFAJBAPF.Invoke(LOMHIJOPGLB.First.Value.FKGCAHLAGBP, LJCAPFKNAGH.get_Item(LOMHIJOPGLB.First.Value.MPNDBHLEIEH).gameObject);
				Vector2 hIBJHKBGELE2 = PPKMNPMJANG(PINKCEPEMJI, JDHLHIKLIPN, value2.FKGCAHLAGBP);
				GALJGCEAGHK(LJCAPFKNAGH.get_Item(value2.MPNDBHLEIEH), hIBJHKBGELE2, GNPBLFGJKDM);
			}
		}
	}
}
