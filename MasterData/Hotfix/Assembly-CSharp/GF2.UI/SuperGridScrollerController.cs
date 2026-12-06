using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GF2.UI;

[RequireComponent(typeof(LoopGridView))]
public class SuperGridScrollerController : MonoBehaviour, NFNBDDBENEL, NNANODBMIKL, BDKIMGAMFOB
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OAIFBHNCDJF
	{
		public SuperGridScrollerController _003C_003E4__this;

		public int curIndex;

		public int visibleCountOffset;
	}

	[CompilerGenerated]
	private sealed class KGPIEMMFGAO
	{
		public Dictionary<uint, int> id2Index;

		public KGPIEMMFGAO()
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

		internal int FJDLFCCCCCK(uint id)
		{
			if (!id2Index.TryGetValue(id, out var value))
			{
				return -1;
			}
			return value;
		}
	}

	[CompilerGenerated]
	private Action<int, LoopGridViewItem> CAEFEOKAEDP__BackingField;

	[CompilerGenerated]
	private Action<LoopGridViewItem> DHPABNPIFEE__BackingField;

	private LoopGridView IGCIDAJENEB;

	private GridLayoutGroup JBBIPALNKPI;

	private bool GMGOIDMFEID;

	private Func<uint, int> PJBLOFMHKLI;

	public Action<int, LoopGridViewItem> PLPAJEHLGFB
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

	public Action<LoopGridViewItem> FNDPOPNPFMI
	{
		[CompilerGenerated]
		get
		{
			return DHPABNPIFEE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DHPABNPIFEE__BackingField = value;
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

	public RectTransform NGKDJOAJPGD
	{
		get
		{
			if ((bool)IGCIDAJENEB)
			{
				return IGCIDAJENEB.DKCGJFAINGC;
			}
			return null;
		}
	}

	public bool NNBMBEKBOEM
	{
		get
		{
			if (IGCIDAJENEB != null)
			{
				return IGCIDAJENEB.NNBMBEKBOEM;
			}
			return false;
		}
	}

	public int NDHGHLJMJKB
	{
		get
		{
			return IGCIDAJENEB.OKNMDDOCCPI;
		}
		set
		{
			if (!GMGOIDMFEID)
			{
				Awake();
			}
			IGCIDAJENEB.FHFAPLPACHG(value, HAGCBPBCANE: false);
			IGCIDAJENEB.HCGEOCMKBIB();
		}
	}

	public float ABIEAFHLELM
	{
		get
		{
			if (IGCIDAJENEB == null || IGCIDAJENEB.JCDPLPCPPDA == null)
			{
				return 0f;
			}
			return IGCIDAJENEB.JCDPLPCPPDA.verticalNormalizedPosition;
		}
		set
		{
			if (!(IGCIDAJENEB == null) && !(IGCIDAJENEB.JCDPLPCPPDA == null))
			{
				IGCIDAJENEB.JCDPLPCPPDA.verticalNormalizedPosition = value;
			}
		}
	}

	public bool LOAIICGOGCJ
	{
		get
		{
			if (IGCIDAJENEB == null || IGCIDAJENEB.JCDPLPCPPDA == null)
			{
				return false;
			}
			return IGCIDAJENEB.JCDPLPCPPDA.vertical;
		}
		set
		{
			if (!(IGCIDAJENEB == null) && !(IGCIDAJENEB.JCDPLPCPPDA == null))
			{
				IGCIDAJENEB.JCDPLPCPPDA.vertical = value;
			}
		}
	}

	public float PMJBFFBCHJI
	{
		get
		{
			if (IGCIDAJENEB == null || IGCIDAJENEB.JCDPLPCPPDA == null)
			{
				return 0f;
			}
			return IGCIDAJENEB.JCDPLPCPPDA.horizontalNormalizedPosition;
		}
		set
		{
			if (!(IGCIDAJENEB == null) && !(IGCIDAJENEB.JCDPLPCPPDA == null))
			{
				IGCIDAJENEB.JCDPLPCPPDA.horizontalNormalizedPosition = value;
			}
		}
	}

	public bool EBIJOMFBNKF
	{
		get
		{
			if (IGCIDAJENEB == null || IGCIDAJENEB.JCDPLPCPPDA == null)
			{
				return false;
			}
			return IGCIDAJENEB.JCDPLPCPPDA.horizontal;
		}
		set
		{
			if (!(IGCIDAJENEB == null) && !(IGCIDAJENEB.JCDPLPCPPDA == null))
			{
				IGCIDAJENEB.JCDPLPCPPDA.horizontal = value;
			}
		}
	}

	public event Action<List<LoopGridViewItem>> PJLNOJGLAJF;

	public event Action<PointerEventData> BONEDDNPILJ;

	public event Action<PointerEventData> DIHJNMIPNJM;

	public event Action<int> GCCDNBOHKMK;

	public event Action CGECMKLPJAO;

	public event Action KDNAGCJIADK;

	public event Action NMECDPIEDPL;

	public event Action<LoopGridViewItem> LHHHPBKIBJF;

	public void LIENBGFOBEN()
	{
		PECEMJDDLEG(445);
	}

	public TweenerCore<Vector3, Vector3, VectorOptions> OEHKGIICFEE(int JFDBEBMJNEE, Action<bool> ECEEOMFCHKE = null)
	{
		float aIJEGINEDJP = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<RectTransform>().sizeDelta.x * 0.225f;
		float mKLGCENPBKL = 0.35f;
		return NEFJKEMKFAH(JFDBEBMJNEE, mKLGCENPBKL, aIJEGINEDJP, 0f, ECEEOMFCHKE);
	}

	private void OLHPBJMCEAA(PointerEventData LBOJDPGAFCH)
	{
		DIHJNMIPNJM?.Invoke(LBOJDPGAFCH);
	}

	public LoopGridView CMDGJDNFBFF()
	{
		return IGCIDAJENEB;
	}

	public GameObject NBLENEFDOAL(int JFDBEBMJNEE)
	{
		LoopGridViewItem loopGridViewItem = IGCIDAJENEB.HLGHJGFADJB(JFDBEBMJNEE);
		if (loopGridViewItem == null)
		{
			return null;
		}
		return loopGridViewItem.gameObject;
	}

	public void GDHKJHHKLAN(int JFDBEBMJNEE)
	{
		IGCIDAJENEB.JPDAIMOFLDE(JFDBEBMJNEE);
		KDNAGCJIADK?.Invoke();
	}

	[CompilerGenerated]
	private float JPJPOBBOCBM(ref OAIFBHNCDJF P_0)
	{
		int value = P_0.curIndex - P_0.visibleCountOffset;
		value = Mathf.Clamp(value, 0, NDHGHLJMJKB - 1);
		int value2 = P_0.curIndex + P_0.visibleCountOffset;
		value2 = Mathf.Clamp(value2, 0, NDHGHLJMJKB - 1);
		float num = CNFALGADPKG(P_0.curIndex, ref P_0);
		float num2 = 0f;
		float num3 = 0f;
		if (value != P_0.curIndex)
		{
			float num4 = CNFALGADPKG(value, ref P_0);
			if (num4 != 0f)
			{
				num2 = num4;
			}
		}
		if (value2 != P_0.curIndex)
		{
			float num5 = CNFALGADPKG(value2, ref P_0);
			if (num5 != 0f)
			{
				num3 = num5;
			}
		}
		if (num == 0f)
		{
			if (num2 != 0f)
			{
				return num2;
			}
			return num3;
		}
		if (num2 != 0f)
		{
			return num2;
		}
		if (num3 != 0f)
		{
			return num3;
		}
		if (LOAIICGOGCJ)
		{
			float num6 = IGCIDAJENEB.NNMEHCHAHPN.y + IGCIDAJENEB.EOOHFOPAMBG.y;
			if (num > 0f)
			{
				if (value2 != P_0.curIndex)
				{
					num += num6;
				}
			}
			else if (value != P_0.curIndex)
			{
				num -= num6;
			}
		}
		else
		{
			float num7 = IGCIDAJENEB.NNMEHCHAHPN.x + IGCIDAJENEB.EOOHFOPAMBG.x;
			if (num > 0f)
			{
				if (value2 != P_0.curIndex)
				{
					num += num7;
				}
			}
			else if (value != P_0.curIndex)
			{
				num -= num7;
			}
		}
		return num;
	}

	public void OOBMAFNFHCM()
	{
		ADGHJJJGHNM();
		IGCIDAJENEB.KLIHPBHEEFL();
		CGECMKLPJAO?.Invoke();
	}

	public TweenerCore<Vector3, Vector3, VectorOptions> IDOHFNOLPHK(int JFDBEBMJNEE, float MKLGCENPBKL, Action<bool> ECEEOMFCHKE = null)
	{
		if (IGCIDAJENEB.JCDPLPCPPDA.horizontal)
		{
			float num = IGCIDAJENEB.OOLJNABNOPN;
			float x = IGCIDAJENEB.NNMEHCHAHPN.x;
			float num2 = 0f;
			switch (IGCIDAJENEB.AOONHEONOMH)
			{
			case KHKLIJFHBKD.TopLeftToBottomRight:
			case KHKLIJFHBKD.BottomLeftToTopRight:
				num2 = IGCIDAJENEB.HHNFJCNFFPH.left;
				break;
			case KHKLIJFHBKD.TopRightToBottomLeft:
			case KHKLIJFHBKD.BottomRightToTopLeft:
				num2 = IGCIDAJENEB.HHNFJCNFFPH.right;
				break;
			}
			float aIJEGINEDJP = num / 2f - x / 2f - num2;
			return IGCIDAJENEB.MPMNCPDKJAH(JFDBEBMJNEE, MKLGCENPBKL, aIJEGINEDJP, 0f, ECEEOMFCHKE);
		}
		float num3 = IGCIDAJENEB.GPLLFLEIBFJ;
		float y = IGCIDAJENEB.NNMEHCHAHPN.y;
		float num4 = 0f;
		switch (IGCIDAJENEB.AOONHEONOMH)
		{
		case KHKLIJFHBKD.TopLeftToBottomRight:
		case KHKLIJFHBKD.TopRightToBottomLeft:
			num4 = IGCIDAJENEB.HHNFJCNFFPH.top;
			break;
		case KHKLIJFHBKD.BottomLeftToTopRight:
		case KHKLIJFHBKD.BottomRightToTopLeft:
			num4 = IGCIDAJENEB.HHNFJCNFFPH.bottom;
			break;
		}
		float fFEENLBCEIF = num4 - num3 / 2f + y / 2f;
		return IGCIDAJENEB.MPMNCPDKJAH(JFDBEBMJNEE, MKLGCENPBKL, 0f, fFEENLBCEIF, ECEEOMFCHKE);
	}

	private LoopGridViewItem NFDEBNOFKEH(LoopGridView CMPPNDPBHJB, int FBLOLLOFEGM, int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		LoopGridViewItem loopGridViewItem = CMPPNDPBHJB.PIJCOLNPJJD();
		if (loopGridViewItem == null)
		{
			LoggerHelper.Error(ENGMGLPAKGK.LFABLBHJIIM(gameObject) + " 未能正确实例化虚拟列表Item, 请检查是否挂载Prefab!");
			return null;
		}
		if (!loopGridViewItem.LNNPDIMKPEC)
		{
			loopGridViewItem.LNNPDIMKPEC = true;
			FNDPOPNPFMI?.Invoke(loopGridViewItem);
		}
		PLPAJEHLGFB?.Invoke(FBLOLLOFEGM, loopGridViewItem);
		LHHHPBKIBJF?.Invoke(loopGridViewItem);
		return loopGridViewItem;
	}

	public Tweener DNLBPLGKNKJ(float MKLGCENPBKL)
	{
		JBBIPALNKPI = IGCIDAJENEB.JCDPLPCPPDA.content.GetComponent<GridLayoutGroup>();
		if (!JBBIPALNKPI)
		{
			return null;
		}
		return DOTween.To(() => IGCIDAJENEB.HHNFJCNFFPH, (RectOffset DABKGMIDOMD) =>
		{
			RectOffset iMBDBDFDNLH = new RectOffset(DABKGMIDOMD.left, DABKGMIDOMD.right, IGCIDAJENEB.HHNFJCNFFPH.top, IGCIDAJENEB.HHNFJCNFFPH.bottom);
			IGCIDAJENEB.HHNFJCNFFPH = iMBDBDFDNLH;
		}, JBBIPALNKPI.padding, MKLGCENPBKL);
	}

	public void FFBODONHIOJ()
	{
		ADGHJJJGHNM();
		IGCIDAJENEB.OOBMAFNFHCM();
		NMECDPIEDPL?.Invoke();
	}

	[CompilerGenerated]
	private void EOJKHMOBFLE(RectOffset DABKGMIDOMD)
	{
		RectOffset iMBDBDFDNLH = new RectOffset(DABKGMIDOMD.left, DABKGMIDOMD.right, IGCIDAJENEB.HHNFJCNFFPH.top, IGCIDAJENEB.HHNFJCNFFPH.bottom);
		IGCIDAJENEB.HHNFJCNFFPH = iMBDBDFDNLH;
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE, bool IBNEEGGFFAD = true, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		IGCIDAJENEB.KHOMLCFHFDI(JFDBEBMJNEE);
		ECEEOMFCHKE?.Invoke();
		GCCDNBOHKMK?.Invoke(JFDBEBMJNEE);
	}

	public int KCOOFKEJEOA(GameObject PJIBLJBPEAO)
	{
		return IGCIDAJENEB.KCOOFKEJEOA(PJIBLJBPEAO);
	}

	public void PECEMJDDLEG(int DFIPCHCFOGH)
	{
		RectOffset gIAJJBPAAAL = new RectOffset(IGCIDAJENEB.HHNFJCNFFPH.left, DFIPCHCFOGH, IGCIDAJENEB.HHNFJCNFFPH.top, IGCIDAJENEB.HHNFJCNFFPH.bottom);
		LBKKLGOIBIJ(gIAJJBPAAAL);
	}

	private void ADGHJJJGHNM()
	{
		if (IGCIDAJENEB.OOLJNABNOPN == 0f && IGCIDAJENEB.GPLLFLEIBFJ == 0f)
		{
			LoggerHelper.Error("<color=red>虚拟列表: " + gameObject.name + "尝试在宽高都是0时调用Refresh接口!");
			LoggerHelper.Error("<color=red>虚拟列表: " + gameObject.name + "尝试在宽高都是0时调用Refresh接口!</color>");
			LoggerHelper.Error("<color=red>虚拟列表: " + gameObject.name + "尝试在宽高都是0时调用Refresh接口!</color>");
		}
	}

	public TweenerCore<Vector3, Vector3, VectorOptions> NEFJKEMKFAH(int JFDBEBMJNEE, float MKLGCENPBKL, float AIJEGINEDJP = 0f, float FFEENLBCEIF = 0f, Action<bool> ECEEOMFCHKE = null)
	{
		return IGCIDAJENEB.MPMNCPDKJAH(JFDBEBMJNEE, MKLGCENPBKL, AIJEGINEDJP, FFEENLBCEIF, ECEEOMFCHKE);
	}

	public void ACJOBJIEFBO()
	{
		IGCIDAJENEB.FJNOHIMKDAD(0, 0);
	}

	public void NMPCLDOGAFD(LoopGridViewItem.DNEDBAFKGHA HMPDEOHJCCK)
	{
		IGCIDAJENEB.NMPCLDOGAFD(HMPDEOHJCCK);
	}

	private void Start()
	{
	}

	public LoopGridView KEDAMGPDDGJ()
	{
		if (!IGCIDAJENEB)
		{
			IGCIDAJENEB = gameObject.GetComponent<LoopGridView>();
			IGCIDAJENEB.PBOBPOPLJPO();
		}
		return IGCIDAJENEB;
	}

	public void BHDBKABGMBO(bool NMBFAHLNFFF)
	{
		IGCIDAJENEB.JCDPLPCPPDA.enabled = NMBFAHLNFFF;
	}

	public void JDMHGECDCBO()
	{
		IGCIDAJENEB.JCDPLPCPPDA.StopMovement();
	}

	public void NBMOCKPCHGI()
	{
		IGCIDAJENEB.NBMOCKPCHGI();
	}

	public bool NFPCBJLKFBL(int JFDBEBMJNEE)
	{
		return IGCIDAJENEB.HLGHJGFADJB(JFDBEBMJNEE) != null;
	}

	public void HCGEOCMKBIB()
	{
		if (!GMGOIDMFEID)
		{
			Awake();
		}
		IGCIDAJENEB.HCGEOCMKBIB();
	}

	public int FOFDJMEODGG(uint KOKKEMABOMA)
	{
		return PJBLOFMHKLI?.Invoke(KOKKEMABOMA) ?? (-1);
	}

	[CompilerGenerated]
	private RectOffset BLPCMPGGCHA()
	{
		return IGCIDAJENEB.HHNFJCNFFPH;
	}

	[CompilerGenerated]
	private float CNFALGADPKG(int DAPLHMPBLLP, ref OAIFBHNCDJF P_1)
	{
		GameObject gameObject = NBLENEFDOAL(DAPLHMPBLLP);
		if (null == gameObject)
		{
			return 0f;
		}
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (null == component)
		{
			return 0f;
		}
		return NNHAJKKJGGJ.HJEBELBOCIJ(component, IGCIDAJENEB.JCDPLPCPPDA);
	}

	private void Awake()
	{
		if (GMGOIDMFEID)
		{
			return;
		}
		GMGOIDMFEID = true;
		if (!IGCIDAJENEB)
		{
			IGCIDAJENEB = gameObject.GetComponent<LoopGridView>();
			IGCIDAJENEB.PBOBPOPLJPO();
		}
		LayoutGroup component = IGCIDAJENEB.JCDPLPCPPDA.content.GetComponent<LayoutGroup>();
		if ((bool)component)
		{
			component.enabled = false;
		}
		if (!JBBIPALNKPI)
		{
			JBBIPALNKPI = IGCIDAJENEB.JCDPLPCPPDA.content.GetComponent<GridLayoutGroup>();
		}
		if ((bool)JBBIPALNKPI)
		{
			JBBIPALNKPI.enabled = false;
			IGCIDAJENEB.NNMEHCHAHPN = JBBIPALNKPI.cellSize;
			RectOffset iMBDBDFDNLH = new RectOffset(JBBIPALNKPI.padding.left, JBBIPALNKPI.padding.right, JBBIPALNKPI.padding.top, JBBIPALNKPI.padding.bottom);
			IGCIDAJENEB.HHNFJCNFFPH = iMBDBDFDNLH;
			IGCIDAJENEB.EOOHFOPAMBG = JBBIPALNKPI.spacing;
			IGCIDAJENEB.GCEBNGGJMCD = JBBIPALNKPI.childAlignment;
			IGCIDAJENEB.PNKPLKMAGAO = JBBIPALNKPI.controlChild;
			switch (JBBIPALNKPI.constraint)
			{
			case GridLayoutGroup.Constraint.Flexible:
				IGCIDAJENEB.CDLFEPGLAAM = true;
				IGCIDAJENEB.FAKJHOECCBL(JGAHDHCBCNN.ColumnCountFixed);
				IGCIDAJENEB.HHCCLNNDABI();
				break;
			case GridLayoutGroup.Constraint.FixedColumnCount:
				IGCIDAJENEB.CDLFEPGLAAM = false;
				IGCIDAJENEB.ALKGFNAALIH(JGAHDHCBCNN.ColumnCountFixed, JBBIPALNKPI.constraintCount);
				break;
			case GridLayoutGroup.Constraint.FixedRowCount:
				IGCIDAJENEB.CDLFEPGLAAM = false;
				IGCIDAJENEB.ALKGFNAALIH(JGAHDHCBCNN.RowCountFixed, JBBIPALNKPI.constraintCount);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		RectTransform content = IGCIDAJENEB.JCDPLPCPPDA.content;
		ContentSizeFitter component2 = content.GetComponent<ContentSizeFitter>();
		if ((bool)component2 && component2.enabled)
		{
			component2.enabled = false;
		}
		List<GridViewItemPrefabConfData> list = null;
		NAAEKJCOIAI component3 = content.GetComponent<NAAEKJCOIAI>();
		if (component3 != null && component3.BJPHPFFLPPA != null)
		{
			list = new List<GridViewItemPrefabConfData>
			{
				new GridViewItemPrefabConfData
				{
					mItemPrefab = component3?.BJPHPFFLPPA
				}
			};
			IGCIDAJENEB.HFJOMIHNIOI(0, NFDEBNOFKEH, null, null, list);
			IGCIDAJENEB.PJLNOJGLAJF += OKEPKOIMAFL;
			LoopGridView iGCIDAJENEB = IGCIDAJENEB;
			iGCIDAJENEB.mOnBeginDragAction = (Action<PointerEventData>)Delegate.Combine(iGCIDAJENEB.mOnBeginDragAction, new Action<PointerEventData>(EBBHGBHBHFJ));
			LoopGridView iGCIDAJENEB2 = IGCIDAJENEB;
			iGCIDAJENEB2.mOnEndDragAction = (Action<PointerEventData>)Delegate.Combine(iGCIDAJENEB2.mOnEndDragAction, new Action<PointerEventData>(OLHPBJMCEAA));
		}
		else
		{
			LoggerHelper.Error("虚拟列表content下Prefab为空：" + ENGMGLPAKGK.LFABLBHJIIM(IGCIDAJENEB.JCDPLPCPPDA.content.gameObject));
		}
	}

	public void LGJHPDKMJEA(Func<uint, int> APLIDBADNJG)
	{
		PJBLOFMHKLI = APLIDBADNJG;
	}

	private void OnDestroy()
	{
		FNDPOPNPFMI = null;
		PLPAJEHLGFB = null;
		IGCIDAJENEB.PJLNOJGLAJF -= OKEPKOIMAFL;
		LoopGridView iGCIDAJENEB = IGCIDAJENEB;
		iGCIDAJENEB.mOnBeginDragAction = (Action<PointerEventData>)Delegate.Remove(iGCIDAJENEB.mOnBeginDragAction, new Action<PointerEventData>(EBBHGBHBHFJ));
		LoopGridView iGCIDAJENEB2 = IGCIDAJENEB;
		iGCIDAJENEB2.mOnEndDragAction = (Action<PointerEventData>)Delegate.Remove(iGCIDAJENEB2.mOnEndDragAction, new Action<PointerEventData>(OLHPBJMCEAA));
		BONEDDNPILJ = null;
		DIHJNMIPNJM = null;
	}

	private void EBBHGBHBHFJ(PointerEventData LBOJDPGAFCH)
	{
		BONEDDNPILJ?.Invoke(LBOJDPGAFCH);
	}

	public void NENPBJGEFNC()
	{
		JBBIPALNKPI = IGCIDAJENEB.JCDPLPCPPDA.content.GetComponent<GridLayoutGroup>();
		if ((bool)JBBIPALNKPI)
		{
			RectOffset iMBDBDFDNLH = new RectOffset(JBBIPALNKPI.padding.left, JBBIPALNKPI.padding.right, IGCIDAJENEB.HHNFJCNFFPH.top, IGCIDAJENEB.HHNFJCNFFPH.bottom);
			IGCIDAJENEB.HHNFJCNFFPH = iMBDBDFDNLH;
		}
	}

	public void CHMBEHKCGJE(GameObject PJIBLJBPEAO, bool IBNEEGGFFAD = true, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		if (PJIBLJBPEAO == null)
		{
			LoggerHelper.Error("ScrollTo失败! Go is null");
			return;
		}
		int num = KCOOFKEJEOA(PJIBLJBPEAO);
		if (num == -1)
		{
			LoggerHelper.Error("ScrollTo失败! Target Not Found! Go:" + ENGMGLPAKGK.LFABLBHJIIM(PJIBLJBPEAO));
		}
		else
		{
			CHMBEHKCGJE(num, IBNEEGGFFAD, ECEEOMFCHKE, LCBOIIFIONF);
		}
	}

	public Tweener CLKJNOICLFK()
	{
		return DNLBPLGKNKJ(0.35f);
	}

	private void OKEPKOIMAFL(List<LoopGridViewItem> OBDPAEDIGKK)
	{
		PJLNOJGLAJF?.Invoke(OBDPAEDIGKK);
		GCCDNBOHKMK?.Invoke(-1);
	}

	public void EIIEDBELKHI(IList<uint> IMMMFJKCAHE)
	{
		KGPIEMMFGAO CS_0024_003C_003E8__locals4 = new KGPIEMMFGAO();
		if (IMMMFJKCAHE == null || IMMMFJKCAHE.Count == 0)
		{
			PJBLOFMHKLI = null;
			return;
		}
		CS_0024_003C_003E8__locals4.id2Index = new Dictionary<uint, int>(IMMMFJKCAHE.Count);
		for (int i = 0; i < IMMMFJKCAHE.Count; i++)
		{
			if (!CS_0024_003C_003E8__locals4.id2Index.ContainsKey(IMMMFJKCAHE.get_Item(i)))
			{
				CS_0024_003C_003E8__locals4.id2Index.Add(IMMMFJKCAHE.get_Item(i), i);
			}
		}
		LGJHPDKMJEA((uint id) => (!CS_0024_003C_003E8__locals4.id2Index.TryGetValue(id, out var value)) ? (-1) : value);
	}

	public void GKBBFCABKLL()
	{
		if (null != IGCIDAJENEB)
		{
			IGCIDAJENEB.GKBBFCABKLL();
		}
	}

	public LoopGridViewItem LKJODPPBHEN(int JFDBEBMJNEE)
	{
		LoopGridViewItem loopGridViewItem = IGCIDAJENEB.HLGHJGFADJB(JFDBEBMJNEE);
		if (loopGridViewItem == null)
		{
			return null;
		}
		return loopGridViewItem;
	}

	public List<LoopGridViewItem> MPMPDFCPKKC()
	{
		return IGCIDAJENEB.MPMPDFCPKKC();
	}

	public void OOBMAFNFHCM(int JFDBEBMJNEE)
	{
		GDHKJHHKLAN(JFDBEBMJNEE);
	}

	public void FHFAPLPACHG(int CCFNJIAIHMB)
	{
		if (!GMGOIDMFEID)
		{
			Awake();
		}
		IGCIDAJENEB.FHFAPLPACHG(CCFNJIAIHMB, HAGCBPBCANE: false);
	}

	public void LBKKLGOIBIJ(RectOffset GIAJJBPAAAL)
	{
		IGCIDAJENEB.HHNFJCNFFPH = GIAJJBPAAAL;
	}

	public void CHHMMJAGMHA()
	{
		if (!GMGOIDMFEID)
		{
			Awake();
		}
		IGCIDAJENEB.CHHMMJAGMHA();
	}

	public void HDEDIAFPEKN(int MAAAEGGLGON, int EFAPDDJHCIG = 0, float MKLGCENPBKL = 0f)
	{
		OAIFBHNCDJF oAIFBHNCDJF = default;
		oAIFBHNCDJF._003C_003E4__this = this;
		oAIFBHNCDJF.curIndex = MAAAEGGLGON;
		oAIFBHNCDJF.visibleCountOffset = EFAPDDJHCIG;
		if (oAIFBHNCDJF.curIndex >= 0 && oAIFBHNCDJF.curIndex < NDHGHLJMJKB)
		{
			float num = JPJPOBBOCBM(ref oAIFBHNCDJF);
			RectTransform content = IGCIDAJENEB.JCDPLPCPPDA.content;
			if (num == 0f)
			{
				MKLGCENPBKL = 0f;
			}
			if (LOAIICGOGCJ)
			{
				float endValue = content.anchoredPosition.y + num;
				content.DOAnchorPosY(endValue, MKLGCENPBKL);
			}
			else
			{
				float endValue = content.anchoredPosition.x + num;
				content.DOAnchorPosX(endValue, MKLGCENPBKL);
			}
		}
	}

	public IReadOnlyList<GameObject> MNHIIJICEKM()
	{
		return IGCIDAJENEB.MNHIIJICEKM();
	}

	public void CHCCOMGOCDF()
	{
		Canvas.ForceUpdateCanvases();
		FFBODONHIOJ();
	}

	public SuperGridScrollerController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
