using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class DraggableList : MonoBehaviour
{
	public RectTransform PanelRoot;

	public RectOffset Padding;

	public Vector2 CellSize;

	public Vector2 Spacing;

	public RectTransform.Axis Direction = RectTransform.Axis.Vertical;

	public Action<int> BeginEvent;

	public Action<int, int> DragEvent;

	public Action<int> EndEvent;

	private ScrollRect PCHIJDPGCKE;

	private float OHCLPPIHFBE = 1f;

	private List<DraggableItem> DMOFLMGEEMO = new List<DraggableItem>();

	private Vector2 MNMONHALFDI = Vector2.zero;

	private Vector2 NNPJDFNAOIN = Vector2.down;

	private DraggableItem MHDCDDJLAAK;

	private int MGCMJABFOLB;

	private int MOHLNCNMAKL;

	private int BAOABCHGBNE(Vector2 OPADFCOKLIM)
	{
		int num = 0;
		num = ((Direction != RectTransform.Axis.Horizontal) ? ((int)((OPADFCOKLIM - MNMONHALFDI).y / NNPJDFNAOIN.y)) : ((int)((OPADFCOKLIM - MNMONHALFDI).x / NNPJDFNAOIN.x)));
		return Mathf.Clamp(num, 0, DMOFLMGEEMO.Count - 1);
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	private void OnDisable()
	{
		MHDCDDJLAAK = null;
	}

	private void Start()
	{
		if (PanelRoot != null)
		{
			OHCLPPIHFBE = PanelRoot.rect.height / (float)Screen.height;
		}
	}

	private void LPGHBBNLIFA()
	{
		if (PCHIJDPGCKE != null)
		{
			return;
		}
		PCHIJDPGCKE = GetComponent<ScrollRect>();
		if (!(PCHIJDPGCKE.content != null))
		{
			return;
		}
		GridLayoutGroup component = PCHIJDPGCKE.content.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			component.enabled = false;
			CellSize = component.cellSize;
			Spacing = component.spacing;
			Padding = component.padding;
			if (Direction == RectTransform.Axis.Horizontal)
			{
				MNMONHALFDI = Vector2.right * Padding.left;
				NNPJDFNAOIN = Vector2.right * (CellSize.x + Spacing.x);
			}
			else
			{
				MNMONHALFDI = Vector2.down * Padding.top;
				NNPJDFNAOIN = Vector2.down * (CellSize.y + Spacing.y);
			}
		}
		if (PanelRoot == null)
		{
			Debug.LogError("缺少配置PanelRoot，会导致坐标转换错误，请配置PanelRoot!");
		}
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -102;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -102;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public void BBAHFHJFANH()
	{
		DMOFLMGEEMO.Clear();
		if (PCHIJDPGCKE == null || PCHIJDPGCKE.content == null)
		{
			return;
		}
		DraggableItem[] componentsInChildren = PCHIJDPGCKE.content.GetComponentsInChildren<DraggableItem>(includeInactive: false);
		foreach (DraggableItem draggableItem in componentsInChildren)
		{
			if (draggableItem.IsDraggable)
			{
				draggableItem.JPDNDGKMNAF(BONEDDNPILJ, DIHJNMIPNJM);
				DMOFLMGEEMO.Add(draggableItem);
			}
		}
	}

	private void Update()
	{
		if (MHDCDDJLAAK == null)
		{
			return;
		}
		Vector2 vector = CHIILLHLECB();
		vector = ((Direction != RectTransform.Axis.Horizontal) ? (Vector2.up * vector.y) : (Vector2.right * vector.x));
		MHDCDDJLAAK.IKFEKJOELCN(vector - NNPJDFNAOIN / 2f);
		int num = BAOABCHGBNE(vector);
		if (num == MOHLNCNMAKL)
		{
			return;
		}
		if (MOHLNCNMAKL > num)
		{
			for (int i = num; i < MOHLNCNMAKL; i++)
			{
				DraggableItem draggableItem = DMOFLMGEEMO.get_Item(i);
				Vector2 pLBJLNMMDCI = MNMONHALFDI + NNPJDFNAOIN * (i + 1);
				draggableItem.PDPOEGBNICF(pLBJLNMMDCI);
			}
		}
		else
		{
			for (int j = MOHLNCNMAKL + 1; j <= num; j++)
			{
				DraggableItem draggableItem2 = DMOFLMGEEMO.get_Item(j);
				Vector2 pLBJLNMMDCI2 = MNMONHALFDI + NNPJDFNAOIN * (j - 1);
				draggableItem2.PDPOEGBNICF(pLBJLNMMDCI2);
			}
		}
		DMOFLMGEEMO.RemoveAt(MOHLNCNMAKL);
		DMOFLMGEEMO.Insert(num, MHDCDDJLAAK);
		MGCMJABFOLB = MOHLNCNMAKL;
		MOHLNCNMAKL = num;
		DragEvent?.Invoke(MGCMJABFOLB, MOHLNCNMAKL);
	}

	private Vector2 CHIILLHLECB()
	{
		Vector3 zero = Vector3.zero;
		zero = GFInput.mousePosition;
		if (zero == Vector3.zero)
		{
			LoggerHelper.Error("输入点为零，输入数据存在异常，需要检查平台宏定义生效状况");
		}
		zero -= new Vector3(Screen.width / 2, Screen.height / 2, 0f);
		zero *= OHCLPPIHFBE;
		if (PCHIJDPGCKE.content == null || PanelRoot == null)
		{
			return zero;
		}
		Vector3 position = PanelRoot.TransformPoint(zero);
		return PCHIJDPGCKE.content.InverseTransformPoint(position);
	}

	public void NFKCGPDCNOM()
	{
		if (Direction == RectTransform.Axis.Horizontal)
		{
			DMOFLMGEEMO.Sort((DraggableItem a, DraggableItem b) => a.transform.localPosition.x.CompareTo(b.transform.localPosition.x));
		}
		else
		{
			DMOFLMGEEMO.Sort((DraggableItem a, DraggableItem b) => -a.transform.localPosition.y.CompareTo(b.transform.localPosition.y));
		}
	}

	private void DIHJNMIPNJM(DraggableItem OIAPNLFMIFI)
	{
		if (MHDCDDJLAAK != null)
		{
			Vector2 pLBJLNMMDCI = MNMONHALFDI + NNPJDFNAOIN * MOHLNCNMAKL;
			MHDCDDJLAAK.PDPOEGBNICF(pLBJLNMMDCI);
			MHDCDDJLAAK = null;
			EndEvent?.Invoke(MOHLNCNMAKL);
		}
	}

	private void BONEDDNPILJ(DraggableItem OIAPNLFMIFI)
	{
		MOHLNCNMAKL = BAOABCHGBNE(OIAPNLFMIFI.transform.localPosition);
		MHDCDDJLAAK = OIAPNLFMIFI;
		OIAPNLFMIFI.transform.SetParent(PCHIJDPGCKE.content.parent);
		OIAPNLFMIFI.transform.SetParent(PCHIJDPGCKE.content.transform);
		BeginEvent?.Invoke(MOHLNCNMAKL);
	}
}
