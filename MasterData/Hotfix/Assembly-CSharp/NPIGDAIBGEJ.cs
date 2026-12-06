using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

internal sealed class NPIGDAIBGEJ : IDisposable
{
	private sealed class KGDCOEDDFKE
	{
		public LoopGridViewItem BBIPLPPPFFN;

		public int JGHOMMNALCB = -1;
	}

	[CompilerGenerated]
	private sealed class JGGBHKCBANE
	{
		public NPIGDAIBGEJ _003C_003E4__this;

		public Action<LoopGridViewItem> create;

		internal void HOEFKHLNKJP(int index, LoopGridViewItem item)
		{
			KGDCOEDDFKE kGDCOEDDFKE = (KGDCOEDDFKE)item.NBDMNNLCMBP;
			_003C_003E4__this.BJDOOBMGAJD(kGDCOEDDFKE);
			kGDCOEDDFKE.JGHOMMNALCB = index;
			_003C_003E4__this.LLMEOLIABLG(index, item);
		}

		public JGGBHKCBANE()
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

		internal void BKCCEEPOPLL(LoopGridViewItem item)
		{
			item.transform.SetParent(_003C_003E4__this.MEEDMDMIPFM, worldPositionStays: false);
			KGDCOEDDFKE item2 = (KGDCOEDDFKE)(item.NBDMNNLCMBP = new KGDCOEDDFKE
			{
				BBIPLPPPFFN = item
			});
			_003C_003E4__this.DKFIOGEGPGO.Add(item2);
			create(item);
		}
	}

	private readonly GridLayoutGroup BHBICJDKKBG;

	private readonly bool CFDNCABOICH;

	private readonly LayoutElement HBALGIGIEFA;

	private readonly float GLJHBOIKPJH;

	private readonly float NAFEGONDAMG;

	private readonly float GALPKPPNHHL;

	private readonly float ALEOKGPCMED;

	private readonly RectTransform HKIFEAOGDOM;

	private readonly RectTransform IGCMLFPNIFG;

	private readonly SuperGridScrollerController LBMHMAJPAPD;

	private readonly LoopGridView AIFEGFNAIOI;

	private readonly BagVirtualItemSource CCIDEKENFCB;

	private readonly List<ScrollRect> FOIOMBFMIJP = new List<ScrollRect>();

	private readonly List<KGDCOEDDFKE> DKFIOGEGPGO = new List<KGDCOEDDFKE>();

	private readonly Action<int, LoopGridViewItem> LLMEOLIABLG;

	private readonly Action<int, LoopGridViewItem> LALGHMBAKPP;

	private readonly Action<LoopGridViewItem> LAEBJJLMGHE;

	private bool FFGMPEKMIGJ;

	private int NHBGGDMCNFK;

	private Vector2 EEKJDMBFNGK;

	private float FAMOEBKFMIF = -1f;

	private bool DDEJHIAABPM = true;

	private Rect DALCFENCIEN;

	private RectTransform IMHLMLPGGNM;

	private int GELAEKMINPM = -1;

	[CompilerGenerated]
	private readonly RectTransform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	[CompilerGenerated]
	private Action LLABAMNCKOJ__BackingField;

	public RectTransform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
	}

	public int PLOJGEPEHHL
	{
		[CompilerGenerated]
		get
		{
			return FNDDKMCFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNDDKMCFKFH__BackingField = value;
		}
	}

	public Action GOHLJIEEFKF
	{
		[CompilerGenerated]
		get
		{
			return LLABAMNCKOJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LLABAMNCKOJ__BackingField = value;
		}
	}

	public void Dispose()
	{
		if (CCIDEKENFCB != null)
		{
			CCIDEKENFCB.NIJCKENBIHJ(EGNHHKGAPCB);
		}
		GOHLJIEEFKF = null;
		foreach (ScrollRect item in FOIOMBFMIJP)
		{
			if (item != null)
			{
				item.onValueChanged.RemoveListener(OnScroll);
			}
		}
		foreach (KGDCOEDDFKE item2 in DKFIOGEGPGO)
		{
			BJDOOBMGAJD(item2);
			LAEBJJLMGHE(item2.BBIPLPPPFFN);
			item2.BBIPLPPPFFN.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(item2.BBIPLPPPFFN.gameObject);
		}
		DKFIOGEGPGO.Clear();
		if (IMHLMLPGGNM != null)
		{
			UnityEngine.Object.Destroy(IMHLMLPGGNM.gameObject);
		}
		HKIFEAOGDOM.gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(HKIFEAOGDOM.gameObject);
		if (BHBICJDKKBG != null)
		{
			BHBICJDKKBG.enabled = CFDNCABOICH;
		}
		if (!(HBALGIGIEFA == null))
		{
			HBALGIGIEFA.minHeight = GLJHBOIKPJH;
			HBALGIGIEFA.preferredHeight = NAFEGONDAMG;
			HBALGIGIEFA.minWidth = GALPKPPNHHL;
			HBALGIGIEFA.preferredWidth = ALEOKGPCMED;
		}
	}

	private Transform EGNHHKGAPCB(int JFDBEBMJNEE)
	{
		if (FFGMPEKMIGJ || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PLOJGEPEHHL || AIFEGFNAIOI == null)
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = AIFEGFNAIOI.HLGHJGFADJB(JFDBEBMJNEE);
		KGDCOEDDFKE kGDCOEDDFKE = ((loopGridViewItem != null) ? (loopGridViewItem.NBDMNNLCMBP as KGDCOEDDFKE) : null);
		if (kGDCOEDDFKE == null || kGDCOEDDFKE.JGHOMMNALCB != JFDBEBMJNEE)
		{
			return null;
		}
		return loopGridViewItem.transform;
	}

	private void CKOOPPOOOCE()
	{
		foreach (KGDCOEDDFKE item in DKFIOGEGPGO)
		{
			if (item.JGHOMMNALCB >= 0 && AIFEGFNAIOI.HLGHJGFADJB(item.JGHOMMNALCB) != item.BBIPLPPPFFN)
			{
				BJDOOBMGAJD(item);
			}
		}
	}

	public void LHJOGKCFBBF()
	{
		foreach (KGDCOEDDFKE item in DKFIOGEGPGO)
		{
			if (item.JGHOMMNALCB >= 0)
			{
				int jGHOMMNALCB = item.JGHOMMNALCB;
				BJDOOBMGAJD(item);
				item.JGHOMMNALCB = jGHOMMNALCB;
				LLMEOLIABLG(jGHOMMNALCB, item.BBIPLPPPFFN);
			}
		}
		GOHLJIEEFKF?.Invoke();
	}

	public void BFIMKEGFBBE(int CCFNJIAIHMB)
	{
		PLOJGEPEHHL = CCFNJIAIHMB;
		DDEJHIAABPM = true;
		ENENBDMNBKF();
		LBMHMAJPAPD.NDHGHLJMJKB = CCFNJIAIHMB;
		CKOOPPOOOCE();
		GOHLJIEEFKF?.Invoke();
	}

	private void OnScroll(Vector2 OPADFCOKLIM)
	{
		COLDJCAAFOG();
	}

	private void BJDOOBMGAJD(KGDCOEDDFKE HPFIIAAENEO)
	{
		if (HPFIIAAENEO.JGHOMMNALCB >= 0)
		{
			LALGHMBAKPP(HPFIIAAENEO.JGHOMMNALCB, HPFIIAAENEO.BBIPLPPPFFN);
			HPFIIAAENEO.JGHOMMNALCB = -1;
		}
	}

	public RectTransform MCDNNIMBPLL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PLOJGEPEHHL)
		{
			return null;
		}
		if (IMHLMLPGGNM == null)
		{
			IMHLMLPGGNM = FCMHJLKADPB("BackpackDetailAnchor", MEEDMDMIPFM);
			IMHLMLPGGNM.gameObject.AddComponent<IgnoreAutoScrollFade>();
			IMHLMLPGGNM.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
		}
		GELAEKMINPM = JFDBEBMJNEE;
		DHHMPHLOOAK();
		return IMHLMLPGGNM;
	}

	private static Matrix4x4 DAHNKGPELFA(Transform NMHIDLMLBHE, Transform AODDFOAGLPO)
	{
		Matrix4x4 matrix4x = Matrix4x4.identity;
		while (NMHIDLMLBHE != AODDFOAGLPO && NMHIDLMLBHE != null)
		{
			matrix4x = Matrix4x4.TRS(NMHIDLMLBHE.localPosition, NMHIDLMLBHE.localRotation, NMHIDLMLBHE.localScale) * matrix4x;
			NMHIDLMLBHE = NMHIDLMLBHE.parent;
		}
		return matrix4x;
	}

	private void DHHMPHLOOAK()
	{
		if (!(IMHLMLPGGNM == null) && GELAEKMINPM >= 0)
		{
			IMHLMLPGGNM.gameObject.SetActive(GELAEKMINPM < PLOJGEPEHHL);
			if (GELAEKMINPM < PLOJGEPEHHL)
			{
				Rect rect = GPBDJLOPBDI(GELAEKMINPM);
				IMHLMLPGGNM.anchoredPosition = new Vector2(rect.xMin - MEEDMDMIPFM.rect.xMin, rect.yMax - MEEDMDMIPFM.rect.yMax);
				IMHLMLPGGNM.sizeDelta = rect.size;
			}
		}
	}

	public NPIGDAIBGEJ(ScrollListChild IMJEPJKHLDA, Action<LoopGridViewItem> LGAKHOFBHKD, Action<int, LoopGridViewItem> PEGKPGKABMP, Action<int, LoopGridViewItem> CKDLFCKEGOD, Action<LoopGridViewItem> MMBHNNOPFIP)
	{
		JGGBHKCBANE CS_0024_003C_003E8__locals7 = new JGGBHKCBANE();
		CS_0024_003C_003E8__locals7.create = LGAKHOFBHKD;
		base._002Ector();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		EIJPCJIILFC__BackingField = IMJEPJKHLDA.transform as RectTransform;
		BHBICJDKKBG = IMJEPJKHLDA.GetComponent<GridLayoutGroup>();
		if (BHBICJDKKBG == null || IMJEPJKHLDA.childItem == null)
		{
			throw new InvalidOperationException("Backpack virtual grid requires a GridLayoutGroup and item prefab.");
		}
		if (BHBICJDKKBG.startAxis != GridLayoutGroup.Axis.Horizontal || BHBICJDKKBG.startCorner != GridLayoutGroup.Corner.UpperLeft || BHBICJDKKBG.constraint == GridLayoutGroup.Constraint.FixedRowCount)
		{
			throw new InvalidOperationException("Unsupported backpack grid arrangement.");
		}
		LLMEOLIABLG = PEGKPGKABMP;
		LALGHMBAKPP = CKDLFCKEGOD;
		LAEBJJLMGHE = MMBHNNOPFIP;
		CFDNCABOICH = BHBICJDKKBG.enabled;
		BHBICJDKKBG.enabled = false;
		HBALGIGIEFA = IMJEPJKHLDA.GetComponent<LayoutElement>();
		if (HBALGIGIEFA == null)
		{
			HBALGIGIEFA = IMJEPJKHLDA.gameObject.AddComponent<LayoutElement>();
		}
		GLJHBOIKPJH = HBALGIGIEFA.minHeight;
		NAFEGONDAMG = HBALGIGIEFA.preferredHeight;
		GALPKPPNHHL = HBALGIGIEFA.minWidth;
		ALEOKGPCMED = HBALGIGIEFA.preferredWidth;
		Transform parent = MEEDMDMIPFM.parent;
		while (parent != null)
		{
			ScrollRect component = parent.GetComponent<ScrollRect>();
			if (component != null)
			{
				FOIOMBFMIJP.Add(component);
				component.onValueChanged.AddListener(OnScroll);
			}
			parent = parent.parent;
		}
		HKIFEAOGDOM = FCMHJLKADPB("VirtualBackpackViewport", MEEDMDMIPFM);
		HKIFEAOGDOM.gameObject.AddComponent<IgnoreAutoScrollFade>();
		HKIFEAOGDOM.gameObject.SetActive(value: false);
		IGCMLFPNIFG = FCMHJLKADPB("Content", HKIFEAOGDOM);
		IGCMLFPNIFG.gameObject.AddComponent<ScrollListChild>().childItem = IMJEPJKHLDA.childItem;
		GridLayoutGroup gridLayoutGroup = IGCMLFPNIFG.gameObject.AddComponent<GridLayoutGroup>();
		gridLayoutGroup.cellSize = BHBICJDKKBG.cellSize;
		gridLayoutGroup.spacing = BHBICJDKKBG.spacing;
		gridLayoutGroup.padding = BHBICJDKKBG.padding;
		gridLayoutGroup.childAlignment = BHBICJDKKBG.childAlignment;
		gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
		gridLayoutGroup.constraintCount = 1;
		ScrollRect scrollRect = HKIFEAOGDOM.gameObject.AddComponent<ScrollRect>();
		scrollRect.content = IGCMLFPNIFG;
		scrollRect.viewport = HKIFEAOGDOM;
		scrollRect.horizontal = false;
		scrollRect.vertical = true;
		scrollRect.enabled = false;
		AIFEGFNAIOI = HKIFEAOGDOM.gameObject.AddComponent<LoopGridView>();
		AIFEGFNAIOI.enabled = false;
		AIFEGFNAIOI.PBOBPOPLJPO();
		LBMHMAJPAPD = HKIFEAOGDOM.gameObject.AddComponent<SuperGridScrollerController>();
		LBMHMAJPAPD.FNDPOPNPFMI = (LoopGridViewItem item) =>
		{
			item.transform.SetParent(CS_0024_003C_003E8__locals7._003C_003E4__this.MEEDMDMIPFM, worldPositionStays: false);
			KGDCOEDDFKE item2 = (KGDCOEDDFKE)(item.NBDMNNLCMBP = new KGDCOEDDFKE
			{
				BBIPLPPPFFN = item
			});
			CS_0024_003C_003E8__locals7._003C_003E4__this.DKFIOGEGPGO.Add(item2);
			CS_0024_003C_003E8__locals7.create(item);
		};
		LBMHMAJPAPD.PLPAJEHLGFB = (int index, LoopGridViewItem item) =>
		{
			KGDCOEDDFKE kGDCOEDDFKE = (KGDCOEDDFKE)item.NBDMNNLCMBP;
			CS_0024_003C_003E8__locals7._003C_003E4__this.BJDOOBMGAJD(kGDCOEDDFKE);
			kGDCOEDDFKE.JGHOMMNALCB = index;
			CS_0024_003C_003E8__locals7._003C_003E4__this.LLMEOLIABLG(index, item);
		};
		LBMHMAJPAPD.NDHGHLJMJKB = 0;
		IGCMLFPNIFG.anchorMin = (IGCMLFPNIFG.anchorMax = (IGCMLFPNIFG.pivot = new Vector2(0f, 1f)));
		LBMHMAJPAPD.enabled = false;
		HKIFEAOGDOM.gameObject.SetActive(value: true);
		CCIDEKENFCB = IMJEPJKHLDA.GetComponent<BagVirtualItemSource>();
		if (CCIDEKENFCB == null)
		{
			CCIDEKENFCB = IMJEPJKHLDA.gameObject.AddComponent<BagVirtualItemSource>();
		}
		CCIDEKENFCB.IIHONMJGNGD = IMJEPJKHLDA.BJPHPFFLPPA;
		CCIDEKENFCB.HHFCJAAJMJI = EGNHHKGAPCB;
	}

	internal static Rect KEJAMFCGLEA(Transform FEJNILNCPEL, Transform BHPNAHLMIHE, Rect ODKMBEEDKME)
	{
		Transform transform = FEJNILNCPEL;
		while (transform != null && BHPNAHLMIHE != transform && !BHPNAHLMIHE.IsChildOf(transform))
		{
			transform = transform.parent;
		}
		Matrix4x4 matrix4x = DAHNKGPELFA(BHPNAHLMIHE, transform).inverse * DAHNKGPELFA(FEJNILNCPEL, transform);
		Vector2 lhs = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 lhs2 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < 4; i++)
		{
			Vector2 rhs = matrix4x.MultiplyPoint3x4(new Vector3((i < 2) ? ODKMBEEDKME.xMin : ODKMBEEDKME.xMax, (i % 2 == 0) ? ODKMBEEDKME.yMin : ODKMBEEDKME.yMax));
			lhs = Vector2.Min(lhs, rhs);
			lhs2 = Vector2.Max(lhs2, rhs);
		}
		return Rect.MinMaxRect(lhs.x, lhs.y, lhs2.x, lhs2.y);
	}

	public void HBCPCMCHKAA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PLOJGEPEHHL)
		{
			return;
		}
		Canvas.ForceUpdateCanvases();
		ENENBDMNBKF();
		foreach (ScrollRect item in FOIOMBFMIJP)
		{
			NCGOPKDBLGJ.CGIOBPOKJAL(item, MEEDMDMIPFM, GPBDJLOPBDI(JFDBEBMJNEE));
		}
		COLDJCAAFOG();
	}

	private static RectTransform FCMHJLKADPB(string LOFOELMBDBM, Transform NMMILDIJDLE)
	{
		RectTransform component = new GameObject(LOFOELMBDBM, typeof(RectTransform)).GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		Vector2 vector = (component.pivot = new Vector2(0f, 1f));
		Vector2 anchorMin = (component.anchorMax = vector);
		component.anchorMin = anchorMin;
		component.anchoredPosition = Vector2.zero;
		return component;
	}

	public void COLDJCAAFOG(bool BLIBIKINDEL = false)
	{
		if (FFGMPEKMIGJ || MEEDMDMIPFM == null || !MEEDMDMIPFM.gameObject.activeInHierarchy)
		{
			return;
		}
		FFGMPEKMIGJ = true;
		try
		{
			ENENBDMNBKF();
			Rect rect = MEEDMDMIPFM.rect;
			foreach (ScrollRect item in FOIOMBFMIJP)
			{
				RectTransform rectTransform = NCGOPKDBLGJ.DIMGECHGCHI(item);
				if (!(rectTransform == null))
				{
					Rect rect2 = KEJAMFCGLEA(rectTransform, MEEDMDMIPFM, rectTransform.rect);
					rect.yMin = Mathf.Max(rect.yMin, rect2.yMin);
					rect.yMax = Mathf.Min(rect.yMax, rect2.yMax);
				}
			}
			if (BLIBIKINDEL && rect.height <= 0f && FOIOMBFMIJP.Count > 0)
			{
				RectTransform rectTransform2 = NCGOPKDBLGJ.DIMGECHGCHI(FOIOMBFMIJP.get_Item(0));
				rect = MEEDMDMIPFM.rect;
				rect.yMin = Mathf.Max(rect.yMin, rect.yMax - rectTransform2.rect.height);
			}
			if (DDEJHIAABPM || !(rect == DALCFENCIEN))
			{
				DDEJHIAABPM = false;
				DALCFENCIEN = rect;
				GOHLJIEEFKF?.Invoke();
				if (rect.height <= 0f || PLOJGEPEHHL == 0)
				{
					AIFEGFNAIOI.ODEAKJIFMIA();
					AIFEGFNAIOI.LMGJJOJDDCJ();
					CKOOPPOOOCE();
					return;
				}
				HKIFEAOGDOM.sizeDelta = new Vector2(MEEDMDMIPFM.rect.width, rect.height);
				HKIFEAOGDOM.anchoredPosition = new Vector2(0f, rect.yMax - MEEDMDMIPFM.rect.yMax);
				IGCMLFPNIFG.anchoredPosition = new Vector2(0f, MEEDMDMIPFM.rect.yMax - rect.yMax);
				AIFEGFNAIOI.PPDODOFJIEF();
				AIFEGFNAIOI.GIOGKEGPCDN();
				AIFEGFNAIOI.LMGJJOJDDCJ();
				CKOOPPOOOCE();
			}
		}
		finally
		{
			FFGMPEKMIGJ = false;
		}
	}

	public Rect GPBDJLOPBDI(int JFDBEBMJNEE)
	{
		int num = Mathf.Min(PLOJGEPEHHL, NHBGGDMCNFK);
		float num2 = MEEDMDMIPFM.rect.width - (float)BHBICJDKKBG.padding.horizontal - (float)num * EEKJDMBFNGK.x - (float)Mathf.Max(0, num - 1) * BHBICJDKKBG.spacing.x;
		float x = MEEDMDMIPFM.rect.xMin + (float)BHBICJDKKBG.padding.left + num2 * (float)((int)BHBICJDKKBG.childAlignment % 3) * 0.5f + (float)(JFDBEBMJNEE % NHBGGDMCNFK) * (EEKJDMBFNGK.x + BHBICJDKKBG.spacing.x);
		float num3 = MEEDMDMIPFM.rect.yMax - (float)BHBICJDKKBG.padding.top - (float)(JFDBEBMJNEE / NHBGGDMCNFK) * (EEKJDMBFNGK.y + BHBICJDKKBG.spacing.y);
		return new Rect(x, num3 - EEKJDMBFNGK.y, EEKJDMBFNGK.x, EEKJDMBFNGK.y);
	}

	private void ENENBDMNBKF()
	{
		float width = MEEDMDMIPFM.rect.width;
		if (!Mathf.Approximately(width, FAMOEBKFMIF) || AIFEGFNAIOI.OKNMDDOCCPI != PLOJGEPEHHL)
		{
			FAMOEBKFMIF = width;
			DDEJHIAABPM = true;
			NHBGGDMCNFK = ((BHBICJDKKBG.constraint == GridLayoutGroup.Constraint.FixedColumnCount) ? BHBICJDKKBG.constraintCount : Mathf.Max(1, Mathf.FloorToInt((width - (float)BHBICJDKKBG.padding.horizontal + BHBICJDKKBG.spacing.x + 0.001f) / (BHBICJDKKBG.cellSize.x + BHBICJDKKBG.spacing.x))));
			EEKJDMBFNGK = BHBICJDKKBG.cellSize;
			if (BHBICJDKKBG.controlChild && BHBICJDKKBG.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
			{
				EEKJDMBFNGK.x = Mathf.FloorToInt((width - (float)BHBICJDKKBG.padding.horizontal - (float)(NHBGGDMCNFK - 1) * BHBICJDKKBG.spacing.x) / (float)NHBGGDMCNFK);
			}
			int num = Mathf.CeilToInt((float)PLOJGEPEHHL / (float)NHBGGDMCNFK);
			float num2 = (float)BHBICJDKKBG.padding.vertical + Mathf.Max(0f, (float)num * (EEKJDMBFNGK.y + BHBICJDKKBG.spacing.y) - BHBICJDKKBG.spacing.y);
			HBALGIGIEFA.minHeight = num2;
			HBALGIGIEFA.preferredHeight = num2;
			bool flag = BHBICJDKKBG.constraint == GridLayoutGroup.Constraint.FixedColumnCount;
			int num3 = ((!flag) ? 1 : NHBGGDMCNFK);
			int num4 = (flag ? NHBGGDMCNFK : Mathf.CeilToInt(Mathf.Sqrt(PLOJGEPEHHL)));
			HBALGIGIEFA.minWidth = ((GALPKPPNHHL >= 0f) ? GALPKPPNHHL : ((float)BHBICJDKKBG.padding.horizontal + (EEKJDMBFNGK.x + BHBICJDKKBG.spacing.x) * (float)num3 - BHBICJDKKBG.spacing.x));
			HBALGIGIEFA.preferredWidth = ((ALEOKGPCMED >= 0f) ? ALEOKGPCMED : ((float)BHBICJDKKBG.padding.horizontal + (EEKJDMBFNGK.x + BHBICJDKKBG.spacing.x) * (float)num4 - BHBICJDKKBG.spacing.x));
			MEEDMDMIPFM.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
			IGCMLFPNIFG.sizeDelta = new Vector2(width, num2);
			AIFEGFNAIOI.NNMEHCHAHPN = EEKJDMBFNGK;
			AIFEGFNAIOI.CDLFEPGLAAM = false;
			AIFEGFNAIOI.PNKPLKMAGAO = false;
			AIFEGFNAIOI.ALKGFNAALIH(JGAHDHCBCNN.ColumnCountFixed, Mathf.Max(1, Mathf.Min(PLOJGEPEHHL, NHBGGDMCNFK)));
			AIFEGFNAIOI.GKIINAMNGGE();
			DHHMPHLOOAK();
		}
	}
}
