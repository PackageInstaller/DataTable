using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuperScrollView;

public class LoopStaggeredGridView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private Dictionary<string, PFNPAIIFGAK> PKELODOKABD = new Dictionary<string, PFNPAIIFGAK>();

	private List<PFNPAIIFGAK> IOJKHPGPEDF = new List<PFNPAIIFGAK>();

	[SerializeField]
	private List<StaggeredGridItemPrefabConfData> mItemPrefabDataList = new List<StaggeredGridItemPrefabConfData>();

	[SerializeField]
	private NALAEBGNPGP mArrangeType;

	private RectTransform JMOAHPELGOO;

	private ScrollRect CAIECOMPLCA;

	private int NGNKMGHFEKK;

	private List<BGOJKGDLOJC> GAICKMMHHLH = new List<BGOJKGDLOJC>();

	private List<ALBFJDCANID> EDLPHLABKJO = new List<ALBFJDCANID>();

	private RectTransform CHMEPNKBNBC;

	private RectTransform PKMJLNHIDMJ;

	private float PBACLEGONIP = 20f;

	private int GBIIJKFIOHC;

	private bool FIIOGKEDHEO;

	private Func<LoopStaggeredGridView, int, LoopStaggeredGridViewItem> LJIKJHPOLPD;

	private Vector3[] GNFPNIBBHJK = new Vector3[4];

	private Vector3[] ANAEGKMCJFC = new Vector3[4];

	private float FPMFKFJGAOF = 300f;

	private float CAEACJCOCNL = 200f;

	private float GOMMLKDBJKC = 300f;

	private float MPBHDGCLCLB = 200f;

	private bool IAILPILPLIJ;

	private PointerEventData PJFOGBKOFEB;

	public Action mOnBeginDragAction;

	public Action mOnDragingAction;

	public Action mOnEndDragAction;

	private Vector3 OEPCJIHKCIA = Vector3.zero;

	private bool CLLILLNJOCC;

	private int ILNAIKDPAIJ;

	private OJKPAILCEDA GJHEDHINBKM;

	public NALAEBGNPGP AOONHEONOMH
	{
		get
		{
			return mArrangeType;
		}
		set
		{
			mArrangeType = value;
		}
	}

	public List<StaggeredGridItemPrefabConfData> LHCACGOCLPJ => mItemPrefabDataList;

	public int NGPDFBFIFDL => ILNAIKDPAIJ;

	public bool OAJFBIPKEBA => FIIOGKEDHEO;

	public int OKNMDDOCCPI => GBIIJKFIOHC;

	public RectTransform DKCGJFAINGC => JMOAHPELGOO;

	public ScrollRect JCDPLPCPPDA => CAIECOMPLCA;

	public bool OCIOEKODNBC => IAILPILPLIJ;

	public OJKPAILCEDA JCCFLBCCLNB => GJHEDHINBKM;

	public bool ACIECADOCDA => CLLILLNJOCC;

	public float FCBAPBJEOMG
	{
		get
		{
			if (FIIOGKEDHEO)
			{
				return PKMJLNHIDMJ.rect.height;
			}
			return PKMJLNHIDMJ.rect.width;
		}
	}

	public float OOLJNABNOPN => PKMJLNHIDMJ.rect.width;

	public float GPLLFLEIBFJ => PKMJLNHIDMJ.rect.height;

	public int PDHPGKNLDAO => EDLPHLABKJO.Count;

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = false;
			PJFOGBKOFEB = null;
			if (mOnEndDragAction != null)
			{
				mOnEndDragAction();
			}
		}
	}

	public void NEAGEGMOMMB(int FBLOLLOFEGM, float MKEMAJFGGCH)
	{
		CAIECOMPLCA.StopMovement();
		if (GBIIJKFIOHC == 0 || FBLOLLOFEGM < 0)
		{
			return;
		}
		CCELPHINHJE();
		GKBBFCABKLL();
		float num = FCBAPBJEOMG;
		float num2 = CDLKBHKPKGI();
		if (num2 <= num)
		{
			if (OAJFBIPKEBA)
			{
				NMMLGNEOLJH(JMOAHPELGOO, 0f);
			}
			else
			{
				EFGDMKOEEIC(JMOAHPELGOO, 0f);
			}
			return;
		}
		if (FBLOLLOFEGM >= GBIIJKFIOHC)
		{
			FBLOLLOFEGM = GBIIJKFIOHC - 1;
		}
		float num3 = JCOBLOCHGAK(FBLOLLOFEGM);
		if (num3 < 0f)
		{
			return;
		}
		if (OAJFBIPKEBA)
		{
			float num4 = ((mArrangeType == NALAEBGNPGP.TopToBottom) ? 1 : (-1));
			float num5 = num3 + MKEMAJFGGCH;
			if (num5 < 0f)
			{
				num5 = 0f;
			}
			if (num2 - num5 >= num)
			{
				NMMLGNEOLJH(JMOAHPELGOO, num4 * num5);
				return;
			}
			NMMLGNEOLJH(JMOAHPELGOO, num4 * (num2 - num));
			DJEJJENLCMB(num + 100f, num + 100f, num, num);
			LMGJJOJDDCJ();
			GKBBFCABKLL();
			num2 = CDLKBHKPKGI();
			if (num2 - num5 >= num)
			{
				NMMLGNEOLJH(JMOAHPELGOO, num4 * num5);
			}
			else
			{
				NMMLGNEOLJH(JMOAHPELGOO, num4 * (num2 - num));
			}
			return;
		}
		float num6 = ((mArrangeType == NALAEBGNPGP.RightToLeft) ? 1 : (-1));
		float num7 = num3 + MKEMAJFGGCH;
		if (num7 < 0f)
		{
			num7 = 0f;
		}
		if (num2 - num7 >= num)
		{
			EFGDMKOEEIC(JMOAHPELGOO, num6 * num7);
			return;
		}
		EFGDMKOEEIC(JMOAHPELGOO, num6 * (num2 - num));
		DJEJJENLCMB(num + 100f, num + 100f, num, num);
		LMGJJOJDDCJ();
		GKBBFCABKLL();
		num2 = CDLKBHKPKGI();
		if (num2 - num7 >= num)
		{
			EFGDMKOEEIC(JMOAHPELGOO, num6 * num7);
		}
		else
		{
			EFGDMKOEEIC(JMOAHPELGOO, num6 * (num2 - num));
		}
	}

	private void LJLIBLFHDHP(RectTransform HEGABFLFDNF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xE3*/;
		}
		/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void FKICHKDDCOK()
	{
		DJEJJENLCMB(FPMFKFJGAOF, GOMMLKDBJKC, CAEACJCOCNL, MPBHDGCLCLB);
		GKBBFCABKLL();
	}

	private void IHFKOBGLMII()
	{
		if (GJHEDHINBKM.OJLMHPMIEND != null)
		{
			return;
		}
		GJHEDHINBKM.OJLMHPMIEND = new float[NGNKMGHFEKK];
		float num = GJHEDHINBKM.PJNMNDJMMCP * (float)NGNKMGHFEKK;
		float num2 = 0f;
		num2 = ((!OAJFBIPKEBA) ? ((GPLLFLEIBFJ - GJHEDHINBKM.KLHGNEOMGLN - GJHEDHINBKM.JNODBMMODFG - num) / (float)(NGNKMGHFEKK - 1)) : ((OOLJNABNOPN - GJHEDHINBKM.KLHGNEOMGLN - GJHEDHINBKM.JNODBMMODFG - num) / (float)(NGNKMGHFEKK - 1)));
		float num3 = GJHEDHINBKM.KLHGNEOMGLN;
		for (int i = 0; i < NGNKMGHFEKK; i++)
		{
			if (OAJFBIPKEBA)
			{
				GJHEDHINBKM.OJLMHPMIEND[i] = num3;
			}
			else
			{
				GJHEDHINBKM.OJLMHPMIEND[i] = 0f - num3;
			}
			num3 = num3 + GJHEDHINBKM.PJNMNDJMMCP + num2;
		}
	}

	private unsafe void NMECCHDLIEP(RectTransform HEGABFLFDNF)
	{
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I8
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0063->IL0063: Incompatible stack heights: 1 vs 0
		//IL_004a->IL005c: Incompatible stack heights: 0 vs 1
		//IL_005c->IL005c: Incompatible stack heights: 2 vs 1
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			goto IL_0016;
		}
		goto IL_004d;
		IL_0016:
		if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
		{
			if (checked((nint)/*Error near IL_0019: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
			{
				if ((int)(*(double*)(nint)/*Error near IL_0021: Stack underflow*/) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0031: Stack underflow*/ <= -8842245326901143757L)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0033: Stack underflow*/ != /*Error near IL_0033: Stack underflow*/)
				{
					goto IL_004b;
				}
				if ((int)/*Error near IL_0039: Stack underflow*/ >= (int)(*(ushort*)(*(short*)55)))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003b: Stack underflow*/ != /*Error near IL_003b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003e: Stack underflow*/ <= /*Error near IL_003b: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0040: Stack underflow*/ == /*Error near IL_0040: Stack underflow*/)
				{
					if (/*Error near IL_0042: Stack underflow*/ > /*Error near IL_0042: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0048: Stack underflow*/ < (int)checked((byte)(*unchecked((uint*)(nint)/*Error near IL_0045: Stack underflow*/))))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004a: Stack underflow*/ >= /*Error near IL_004a: Stack underflow*/)
					{
						goto IL_004b;
					}
				}
				else
				{
					if (/*Error near IL_0053: Stack underflow*/ != /*Error near IL_0053: Stack underflow*/)
					{
						if ((int)/*Error near IL_0058: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_005a: Stack underflow*/ > /*Error near IL_005a: Stack underflow*/)
						{
							goto IL_000d;
						}
						goto IL_005a;
					}
					if (/*Error near IL_0059: Stack underflow*/ != /*Error near IL_0059: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						_ = (sbyte)/*Error near IL_005a: Stack underflow*/;
						/*Error near IL_005a: ldarg 68 (out-of-bounds)*/;
					}
				}
				goto IL_005c;
			}
			_ = /*Error near IL_0063: Stack underflow*// /*Error near IL_0063: Stack underflow*/;
		}
		/*Error near IL_0063: Unknown opcode: 0xC7*/;
		IL_005a:
		_003F val = /*Error near IL_005a: ldarg 68 (out-of-bounds)*/;
		goto IL_005c;
		IL_004b:
		if (/*Error near IL_004d: Stack underflow*/ <= /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_004d;
		IL_005c:
		if ((int)/*Error near IL_005f: Stack underflow*/ < (int)checked((byte)val))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0064: Stack underflow*/ >= /*Error near IL_0064: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0066: Stack underflow*/ >= /*Error near IL_0066: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ == /*Error near IL_0067: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0067: Read out of bounds.*/;
		IL_000d:
		if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
		{
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			goto IL_0016;
		}
		goto IL_004d;
		IL_004d:
		if ((int)/*Error near IL_0053: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_004e: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0058: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005a: Stack underflow*/ > /*Error near IL_005a: Stack underflow*/)
		{
			goto IL_000d;
		}
		goto IL_005a;
	}

	private void NMMLGNEOLJH(RectTransform HEGABFLFDNF, float JNMGEKPDOCF)
	{
		Vector3 anchoredPosition3D = HEGABFLFDNF.anchoredPosition3D;
		anchoredPosition3D.y = JNMGEKPDOCF;
		HEGABFLFDNF.anchoredPosition3D = anchoredPosition3D;
	}

	public void LMGJJOJDDCJ()
	{
		int count = IOJKHPGPEDF.Count;
		for (int i = 0; i < count; i++)
		{
			IOJKHPGPEDF.get_Item(i).KEFJEOHBJHF();
		}
	}

	public LoopStaggeredGridViewItem DNNHEBLEOPB(int NEGDFCHNILB, int GKJFAEFFFGH)
	{
		if (GKJFAEFFFGH < 0)
		{
			return null;
		}
		if (GBIIJKFIOHC == 0)
		{
			return null;
		}
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = null;
		int num = 0;
		List<int> list = GAICKMMHHLH.get_Item(NEGDFCHNILB).POOOGPGCPMO;
		int count = list.Count;
		if (count > GKJFAEFFFGH)
		{
			num = list.get_Item(GKJFAEFFFGH);
			loopStaggeredGridViewItem = LJIKJHPOLPD(this, num);
			if (loopStaggeredGridViewItem == null)
			{
				return null;
			}
			loopStaggeredGridViewItem.EGBHPIOMCFM = GJHEDHINBKM.OJLMHPMIEND[NEGDFCHNILB];
			loopStaggeredGridViewItem.NDPKDCOAHLF = GKJFAEFFFGH;
			loopStaggeredGridViewItem.CKBCDPFIMLH = num;
			loopStaggeredGridViewItem.KNMOPPAGIHK = ILNAIKDPAIJ;
			return loopStaggeredGridViewItem;
		}
		if (count != GKJFAEFFFGH)
		{
			return null;
		}
		int count2 = EDLPHLABKJO.Count;
		if (count2 >= GBIIJKFIOHC)
		{
			return null;
		}
		num = count2;
		loopStaggeredGridViewItem = LJIKJHPOLPD(this, num);
		if (loopStaggeredGridViewItem == null)
		{
			return null;
		}
		list.Add(num);
		ALBFJDCANID aLBFJDCANID = new ALBFJDCANID();
		aLBFJDCANID.GAEAECLKKCF = NEGDFCHNILB;
		aLBFJDCANID.DGFAPGEIEDG = GKJFAEFFFGH;
		EDLPHLABKJO.Add(aLBFJDCANID);
		loopStaggeredGridViewItem.EGBHPIOMCFM = GJHEDHINBKM.OJLMHPMIEND[NEGDFCHNILB];
		loopStaggeredGridViewItem.NDPKDCOAHLF = GKJFAEFFFGH;
		loopStaggeredGridViewItem.CKBCDPFIMLH = num;
		loopStaggeredGridViewItem.KNMOPPAGIHK = ILNAIKDPAIJ;
		return loopStaggeredGridViewItem;
	}

	public float CDLKBHKPKGI()
	{
		if (FIIOGKEDHEO)
		{
			return JMOAHPELGOO.rect.height;
		}
		return JMOAHPELGOO.rect.width;
	}

	public BGOJKGDLOJC FMMLMJLBBDD(int JFDBEBMJNEE)
	{
		int count = GAICKMMHHLH.Count;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= count)
		{
			return null;
		}
		return GAICKMMHHLH.get_Item(JFDBEBMJNEE);
	}

	public ALBFJDCANID NFHFHNBPFLK(int FBLOLLOFEGM)
	{
		int count = EDLPHLABKJO.Count;
		if (FBLOLLOFEGM < 0 || FBLOLLOFEGM >= count)
		{
			return null;
		}
		return EDLPHLABKJO.get_Item(FBLOLLOFEGM);
	}

	private void CCELPHINHJE()
	{
		int count = GAICKMMHHLH.Count;
		for (int i = 0; i < count; i++)
		{
			GAICKMMHHLH.get_Item(i).FDHFCAKNNID();
		}
	}

	public void HBHOBOKBGFC(int ABJLICGLNLM, OJKPAILCEDA ADLGIPHDHPD, Func<LoopStaggeredGridView, int, LoopStaggeredGridViewItem> LHOIKDIAECE, EMBGEKKIBKK PDFHJOCFOHM = null)
	{
		GJHEDHINBKM = ADLGIPHDHPD;
		if (GJHEDHINBKM == null)
		{
			Debug.LogError("layoutParam can not be null!");
		}
		else
		{
			if (!GJHEDHINBKM.ANMNMAIBHPE())
			{
				return;
			}
			if (PDFHJOCFOHM != null)
			{
				FPMFKFJGAOF = PDFHJOCFOHM.FPMFKFJGAOF;
				CAEACJCOCNL = PDFHJOCFOHM.CAEACJCOCNL;
				GOMMLKDBJKC = PDFHJOCFOHM.GOMMLKDBJKC;
				MPBHDGCLCLB = PDFHJOCFOHM.MPBHDGCLCLB;
				PBACLEGONIP = PDFHJOCFOHM.PBACLEGONIP;
			}
			CAIECOMPLCA = gameObject.GetComponent<ScrollRect>();
			if (CAIECOMPLCA == null)
			{
				Debug.LogError("LoopStaggeredGridView Init Failed! ScrollRect component not found!");
				return;
			}
			if (FPMFKFJGAOF <= CAEACJCOCNL)
			{
				Debug.LogError("mDistanceForRecycle0 should be bigger than mDistanceForNew0");
			}
			if (GOMMLKDBJKC <= MPBHDGCLCLB)
			{
				Debug.LogError("mDistanceForRecycle1 should be bigger than mDistanceForNew1");
			}
			CHMEPNKBNBC = CAIECOMPLCA.GetComponent<RectTransform>();
			JMOAHPELGOO = CAIECOMPLCA.content;
			PKMJLNHIDMJ = CAIECOMPLCA.viewport;
			NGNKMGHFEKK = GJHEDHINBKM.IMPNIAODJDG;
			if (PKMJLNHIDMJ == null)
			{
				PKMJLNHIDMJ = CHMEPNKBNBC;
			}
			if (CAIECOMPLCA.horizontalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && CAIECOMPLCA.horizontalScrollbar != null)
			{
				Debug.LogError("ScrollRect.horizontalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
			}
			if (CAIECOMPLCA.verticalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && CAIECOMPLCA.verticalScrollbar != null)
			{
				Debug.LogError("ScrollRect.verticalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
			}
			FIIOGKEDHEO = mArrangeType == NALAEBGNPGP.TopToBottom || mArrangeType == NALAEBGNPGP.BottomToTop;
			CAIECOMPLCA.horizontal = !FIIOGKEDHEO;
			CAIECOMPLCA.vertical = FIIOGKEDHEO;
			FHJEMMBFJOG(PKMJLNHIDMJ);
			LJLIBLFHDHP(JMOAHPELGOO);
			NMECCHDLIEP(JMOAHPELGOO);
			NCMDHKLKBCP();
			LJIKJHPOLPD = LHOIKDIAECE;
			if (CLLILLNJOCC)
			{
				Debug.LogError("LoopStaggeredGridView.InitListView method can be called only once.");
			}
			CLLILLNJOCC = true;
			PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
			JMOAHPELGOO.anchoredPosition3D = Vector3.zero;
			GBIIJKFIOHC = ABJLICGLNLM;
			IHFKOBGLMII();
			GAICKMMHHLH.Clear();
			for (int i = 0; i < NGNKMGHFEKK; i++)
			{
				BGOJKGDLOJC bGOJKGDLOJC = new BGOJKGDLOJC();
				bGOJKGDLOJC.LPGHBBNLIFA(this, GBIIJKFIOHC, i, DNNHEBLEOPB);
				GAICKMMHHLH.Add(bGOJKGDLOJC);
			}
			GKBBFCABKLL();
		}
	}

	public StaggeredGridItemPrefabConfData ANILOEHACNJ(string OEGJLBAHNMI)
	{
		foreach (StaggeredGridItemPrefabConfData mItemPrefabData in mItemPrefabDataList)
		{
			if (mItemPrefabData.mItemPrefab == null)
			{
				Debug.LogError("A item prefab is null ");
			}
			else if (OEGJLBAHNMI == mItemPrefabData.mItemPrefab.name)
			{
				return mItemPrefabData;
			}
		}
		return null;
	}

	public void KLIHPBHEEFL()
	{
		int count = GAICKMMHHLH.Count;
		for (int i = 0; i < count; i++)
		{
			GAICKMMHHLH.get_Item(i).KLIHPBHEEFL();
		}
	}

	public void FHFAPLPACHG(int ODCLEJNOGJF, bool HAGCBPBCANE = true)
	{
		if (ODCLEJNOGJF == GBIIJKFIOHC)
		{
			return;
		}
		int count = GAICKMMHHLH.Count;
		GBIIJKFIOHC = ODCLEJNOGJF;
		for (int i = 0; i < count; i++)
		{
			GAICKMMHHLH.get_Item(i).FHFAPLPACHG(GBIIJKFIOHC);
		}
		GKBBFCABKLL();
		if (GBIIJKFIOHC == 0)
		{
			EDLPHLABKJO.Clear();
			LMGJJOJDDCJ();
			return;
		}
		int count2 = EDLPHLABKJO.Count;
		if (count2 > GBIIJKFIOHC)
		{
			EDLPHLABKJO.RemoveRange(GBIIJKFIOHC, count2 - GBIIJKFIOHC);
		}
		if (HAGCBPBCANE)
		{
			NEAGEGMOMMB(0, 0f);
		}
		else if (count2 > GBIIJKFIOHC)
		{
			NEAGEGMOMMB(GBIIJKFIOHC - 1, 0f);
		}
	}

	public void DJEJJENLCMB(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		ILNAIKDPAIJ++;
		bool flag = true;
		int num = 0;
		int num2 = 9999;
		int count = GAICKMMHHLH.Count;
		for (int i = 0; i < count; i++)
		{
			GAICKMMHHLH.get_Item(i).MOIKDNDMMGK(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ);
		}
		while (flag)
		{
			num++;
			if (num >= num2)
			{
				Debug.LogError("UpdateListView while loop " + num + " times! something is wrong!");
				break;
			}
			int index = APHCDBCFJKP();
			flag = GAICKMMHHLH.get_Item(index).HPLICMDONGN(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ);
		}
	}

	private void NCMDHKLKBCP()
	{
		foreach (StaggeredGridItemPrefabConfData mItemPrefabData in mItemPrefabDataList)
		{
			if (mItemPrefabData.mItemPrefab == null)
			{
				Debug.LogError("A item prefab is null ");
				continue;
			}
			string text = mItemPrefabData.mItemPrefab.name;
			if (PKELODOKABD.ContainsKey(text))
			{
				Debug.LogError("A item prefab with name " + text + " has existed!");
				continue;
			}
			RectTransform component = mItemPrefabData.mItemPrefab.GetComponent<RectTransform>();
			if (component == null)
			{
				Debug.LogError("RectTransform component is not found in the prefab " + text);
				continue;
			}
			LJLIBLFHDHP(component);
			FHJEMMBFJOG(component);
			if (mItemPrefabData.mItemPrefab.GetComponent<LoopStaggeredGridViewItem>() == null)
			{
				mItemPrefabData.mItemPrefab.AddComponent<LoopStaggeredGridViewItem>();
			}
			PFNPAIIFGAK pFNPAIIFGAK = new PFNPAIIFGAK();
			pFNPAIIFGAK.LPGHBBNLIFA(mItemPrefabData.mItemPrefab, mItemPrefabData.mPadding, mItemPrefabData.mInitCreateCount, JMOAHPELGOO);
			PKELODOKABD.Add(text, pFNPAIIFGAK);
			IOJKHPGPEDF.Add(pFNPAIIFGAK);
		}
	}

	public void GKBBFCABKLL()
	{
		int count = GAICKMMHHLH.Count;
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			float num2 = GAICKMMHHLH.get_Item(i).CNFKCLJHEPF();
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (FIIOGKEDHEO)
		{
			if (JMOAHPELGOO.rect.height != num)
			{
				JMOAHPELGOO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
			}
		}
		else if (JMOAHPELGOO.rect.width != num)
		{
			JMOAHPELGOO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
		}
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			OCCCGBGPAAA(IKDKPBFGCLO);
			if (mOnDragingAction != null)
			{
				mOnDragingAction();
			}
		}
	}

	private void KGBGGIOICOB(RectTransform HEGABFLFDNF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xE3*/;
		}
		/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = true;
			OCCCGBGPAAA(IKDKPBFGCLO);
			if (mOnBeginDragAction != null)
			{
				mOnBeginDragAction();
			}
		}
	}

	public LoopStaggeredGridViewItem HLGHJGFADJB(int FBLOLLOFEGM)
	{
		ALBFJDCANID aLBFJDCANID = NFHFHNBPFLK(FBLOLLOFEGM);
		if (aLBFJDCANID == null)
		{
			return null;
		}
		return FMMLMJLBBDD(aLBFJDCANID.GAEAECLKKCF).LEKCBCDJGKO(aLBFJDCANID.DGFAPGEIEDG);
	}

	public void EMCNILHKIPN()
	{
		int count = GAICKMMHHLH.Count;
		for (int i = 0; i < count; i++)
		{
			GAICKMMHHLH.get_Item(i).FJMOMGDEIOC();
		}
	}

	public void BCHFPAIGGDC(int FBLOLLOFEGM)
	{
		ALBFJDCANID aLBFJDCANID = NFHFHNBPFLK(FBLOLLOFEGM);
		if (aLBFJDCANID != null)
		{
			FMMLMJLBBDD(aLBFJDCANID.GAEAECLKKCF).BCHFPAIGGDC(aLBFJDCANID.DGFAPGEIEDG);
		}
	}

	public LoopStaggeredGridViewItem PIJCOLNPJJD(string DGLEMEJCKGP)
	{
		PFNPAIIFGAK value = null;
		if (!PKELODOKABD.TryGetValue(DGLEMEJCKGP, out value))
		{
			return null;
		}
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = value.HECIANNKDEB();
		RectTransform component = loopStaggeredGridViewItem.GetComponent<RectTransform>();
		component.SetParent(JMOAHPELGOO);
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		loopStaggeredGridViewItem.OOMDAECOEBK = this;
		return loopStaggeredGridViewItem;
	}

	private int APHCDBCFJKP()
	{
		float num = float.MaxValue;
		int count = GAICKMMHHLH.Count;
		int result = 0;
		for (int i = 0; i < count; i++)
		{
			float num2 = GAICKMMHHLH.get_Item(i).IMMBKAMAKCP();
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private void Update()
	{
		if (CLLILLNJOCC)
		{
			FKICHKDDCOK();
			LMGJJOJDDCJ();
			OEPCJIHKCIA = JMOAHPELGOO.anchoredPosition3D;
		}
	}

	public void FPBHPFEDGEB(int ABJLICGLNLM, OJKPAILCEDA ADLGIPHDHPD)
	{
		if (!CLLILLNJOCC)
		{
			Debug.LogError("ResetLayoutParam can not use before LoopStaggeredGridView.InitListView are called!");
			return;
		}
		CAIECOMPLCA.StopMovement();
		FHFAPLPACHG(0);
		ODEAKJIFMIA();
		LMGJJOJDDCJ();
		GJHEDHINBKM = ADLGIPHDHPD;
		if (GJHEDHINBKM == null)
		{
			Debug.LogError("layoutParam can not be null!");
		}
		else if (GJHEDHINBKM.ANMNMAIBHPE())
		{
			NGNKMGHFEKK = GJHEDHINBKM.IMPNIAODJDG;
			PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
			JMOAHPELGOO.anchoredPosition3D = Vector3.zero;
			GBIIJKFIOHC = ABJLICGLNLM;
			IHFKOBGLMII();
			GAICKMMHHLH.Clear();
			for (int i = 0; i < NGNKMGHFEKK; i++)
			{
				BGOJKGDLOJC bGOJKGDLOJC = new BGOJKGDLOJC();
				bGOJKGDLOJC.LPGHBBNLIFA(this, GBIIJKFIOHC, i, DNNHEBLEOPB);
				GAICKMMHHLH.Add(bGOJKGDLOJC);
			}
			GKBBFCABKLL();
		}
	}

	public void JPDAIMOFLDE(int FBLOLLOFEGM)
	{
		ALBFJDCANID aLBFJDCANID = NFHFHNBPFLK(FBLOLLOFEGM);
		if (aLBFJDCANID != null)
		{
			FMMLMJLBBDD(aLBFJDCANID.GAEAECLKKCF).HONPNAIJHAA(aLBFJDCANID.DGFAPGEIEDG);
		}
	}

	public void MPMEMMPGJID(LoopStaggeredGridViewItem OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null) && !string.IsNullOrEmpty(OIAPNLFMIFI.IOHDHNKAMDO))
		{
			PFNPAIIFGAK value = null;
			if (PKELODOKABD.TryGetValue(OIAPNLFMIFI.IOHDHNKAMDO, out value))
			{
				value.IEJNHIHECKI(OIAPNLFMIFI);
			}
		}
	}

	private void OCCCGBGPAAA(PointerEventData IKDKPBFGCLO)
	{
		if (PJFOGBKOFEB == null)
		{
			PJFOGBKOFEB = new PointerEventData(EventSystem.current);
		}
		PJFOGBKOFEB.button = IKDKPBFGCLO.button;
		PJFOGBKOFEB.position = IKDKPBFGCLO.position;
		PJFOGBKOFEB.pointerPressRaycast = IKDKPBFGCLO.pointerPressRaycast;
		PJFOGBKOFEB.pointerCurrentRaycast = IKDKPBFGCLO.pointerCurrentRaycast;
	}

	public float JCOBLOCHGAK(int FBLOLLOFEGM)
	{
		if (FBLOLLOFEGM < 0 || FBLOLLOFEGM >= EDLPHLABKJO.Count)
		{
			return -1f;
		}
		ALBFJDCANID aLBFJDCANID = EDLPHLABKJO.get_Item(FBLOLLOFEGM);
		return GAICKMMHHLH.get_Item(aLBFJDCANID.GAEAECLKKCF).OIBLGLBDHCL(aLBFJDCANID.DGFAPGEIEDG);
	}

	public void LEGFODDCFFP(bool HAGCBPBCANE = true)
	{
		PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
		if (HAGCBPBCANE)
		{
			JMOAHPELGOO.anchoredPosition3D = Vector3.zero;
		}
	}

	public void ODEAKJIFMIA()
	{
		int count = GAICKMMHHLH.Count;
		for (int i = 0; i < count; i++)
		{
			GAICKMMHHLH.get_Item(i).ODEAKJIFMIA();
		}
	}

	private void EFGDMKOEEIC(RectTransform HEGABFLFDNF, float MDLJCPCEJCM)
	{
		Vector3 anchoredPosition3D = HEGABFLFDNF.anchoredPosition3D;
		anchoredPosition3D.x = MDLJCPCEJCM;
		HEGABFLFDNF.anchoredPosition3D = anchoredPosition3D;
	}

	private unsafe void FHJEMMBFJOG(RectTransform HEGABFLFDNF)
	{
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I8
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0063->IL0063: Incompatible stack heights: 1 vs 0
		//IL_004a->IL005c: Incompatible stack heights: 0 vs 1
		//IL_005c->IL005c: Incompatible stack heights: 2 vs 1
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			goto IL_0016;
		}
		goto IL_004d;
		IL_0016:
		if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
		{
			if (checked((nint)/*Error near IL_0019: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
			{
				if ((int)(*(double*)(nint)/*Error near IL_0021: Stack underflow*/) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0031: Stack underflow*/ <= -8842245326901143757L)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0033: Stack underflow*/ != /*Error near IL_0033: Stack underflow*/)
				{
					goto IL_004b;
				}
				if ((int)/*Error near IL_0039: Stack underflow*/ >= (int)(*(ushort*)(*(short*)55)))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003b: Stack underflow*/ != /*Error near IL_003b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003e: Stack underflow*/ <= /*Error near IL_003b: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0040: Stack underflow*/ == /*Error near IL_0040: Stack underflow*/)
				{
					if (/*Error near IL_0042: Stack underflow*/ > /*Error near IL_0042: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0048: Stack underflow*/ < (int)checked((byte)(*unchecked((uint*)(nint)/*Error near IL_0045: Stack underflow*/))))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004a: Stack underflow*/ >= /*Error near IL_004a: Stack underflow*/)
					{
						goto IL_004b;
					}
				}
				else
				{
					if (/*Error near IL_0053: Stack underflow*/ != /*Error near IL_0053: Stack underflow*/)
					{
						if ((int)/*Error near IL_0058: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_005a: Stack underflow*/ > /*Error near IL_005a: Stack underflow*/)
						{
							goto IL_000d;
						}
						goto IL_005a;
					}
					if (/*Error near IL_0059: Stack underflow*/ != /*Error near IL_0059: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						_ = (sbyte)/*Error near IL_005a: Stack underflow*/;
						/*Error near IL_005a: ldarg 68 (out-of-bounds)*/;
					}
				}
				goto IL_005c;
			}
			_ = /*Error near IL_0063: Stack underflow*// /*Error near IL_0063: Stack underflow*/;
		}
		/*Error near IL_0063: Unknown opcode: 0xC7*/;
		IL_005a:
		_003F val = /*Error near IL_005a: ldarg 68 (out-of-bounds)*/;
		goto IL_005c;
		IL_004b:
		if (/*Error near IL_004d: Stack underflow*/ <= /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_004d;
		IL_005c:
		if ((int)/*Error near IL_005f: Stack underflow*/ < (int)checked((byte)val))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0064: Stack underflow*/ >= /*Error near IL_0064: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0066: Stack underflow*/ >= /*Error near IL_0066: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ == /*Error near IL_0067: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0067: Read out of bounds.*/;
		IL_000d:
		if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
		{
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			goto IL_0016;
		}
		goto IL_004d;
		IL_004d:
		if ((int)/*Error near IL_0053: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_004e: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0058: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005a: Stack underflow*/ > /*Error near IL_005a: Stack underflow*/)
		{
			goto IL_000d;
		}
		goto IL_005a;
	}
}
