using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuperScrollView;

[RequireComponent(typeof(ScrollRect))]
public class LoopGridView : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private class OJEOAIAGMFG
	{
		public NCBFNAAGEMK FHCHAOACHGK;

		public NADMOBMEEFH GIHAFHAGMIM;

		public Vector2 JBOCEIECABH;

		public float PKLDJFBLCAO;

		public float FAEKJAPCIJI;

		public bool BLCEMGKEPBJ;

		public void NIJCKENBIHJ()
		{
			FHCHAOACHGK = NCBFNAAGEMK.NoTargetSet;
			BLCEMGKEPBJ = false;
		}

		public OJEOAIAGMFG()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	private class ENDODFJLCPF
	{
		public int MCPFPHKEPMH;

		public int HDLEJGFJDHK;

		public int FBFLBCLGHAB;

		public int OIHONPPGIHD;

		public Vector2 JOGOFEHHLAF;

		public ENDODFJLCPF()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	[CompilerGenerated]
	private sealed class BEMCNCGIALC
	{
		public LoopGridView _003C_003E4__this;

		public Action<bool> endCallback;

		internal void BIPNKCIJOHK()
		{
			endCallback?.Invoke(obj: true);
		}

		internal void LCPBLHADAMA(Vector3 value)
		{
			_003C_003E4__this.JMOAHPELGOO.anchoredPosition3D = value;
			_003C_003E4__this.BBONMMKJFDF();
			_003C_003E4__this.PPDODOFJIEF();
		}

		internal Vector3 MCMBPCKNBCB()
		{
			return _003C_003E4__this.JMOAHPELGOO.anchoredPosition3D;
		}

		public BEMCNCGIALC()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	private Dictionary<string, DNNODLFFKAA> PKELODOKABD = new Dictionary<string, DNNODLFFKAA>();

	private List<DNNODLFFKAA> IOJKHPGPEDF = new List<DNNODLFFKAA>();

	[SerializeField]
	private List<GridViewItemPrefabConfData> mItemPrefabDataList = new List<GridViewItemPrefabConfData>();

	[SerializeField]
	private KHKLIJFHBKD mArrangeType;

	private RectTransform JMOAHPELGOO;

	private ScrollRect CAIECOMPLCA;

	private RectTransform CHMEPNKBNBC;

	private RectTransform PKMJLNHIDMJ;

	private int GBIIJKFIOHC;

	private int LJODNPKJANO = 1;

	[SerializeField]
	private RectOffset mPadding = new RectOffset();

	[SerializeField]
	private Vector2 mItemPadding = Vector2.zero;

	[SerializeField]
	private Vector2 mItemSize = Vector2.zero;

	[SerializeField]
	private Vector2 mItemRecycleDistance = new Vector2(50f, 50f);

	private Vector2 GMHJNKPEJMG = Vector2.zero;

	private Vector2 EMAKONDMHAG;

	private Vector2 GAFLCICMMPB;

	private Func<LoopGridView, int, int, int, LoopGridViewItem> NMOJPNGGADO;

	private List<FJPMBHCHGGK> HHGENBAJNLI = new List<FJPMBHCHGGK>();

	private List<FJPMBHCHGGK> GAICKMMHHLH = new List<FJPMBHCHGGK>();

	private bool IAILPILPLIJ;

	private int OCBJAMONJOE;

	private int KKEFLAFOHBH;

	public Action<PointerEventData> mOnBeginDragAction;

	public Action<PointerEventData> mOnDragingAction;

	public Action<PointerEventData> mOnEndDragAction;

	private float PPOJGKAPCPF;

	private float EKCIDMNKPKA = 0.3f;

	private float ODFEFEACFCJ = 0.1f;

	private float IENEAMEGAEO = 145f;

	[SerializeField]
	private bool mItemSnapEnable;

	[SerializeField]
	private JGAHDHCBCNN mGridFixedType;

	public Action<LoopGridView, LoopGridViewItem> mOnSnapItemFinished;

	public Action<LoopGridView> mOnSnapNearestChanged;

	private int FJDJGGPLELF = 1;

	[SerializeField]
	private Vector2 mViewPortSnapPivot = Vector2.zero;

	[SerializeField]
	private Vector2 mItemSnapPivot = Vector2.zero;

	private OJEOAIAGMFG HBGLIHECBNJ = new OJEOAIAGMFG();

	private Vector3 GNNNKOMNGGJ = Vector3.zero;

	private bool CLLILLNJOCC;

	private bool FPDAOIALEPB;

	private int ILNAIKDPAIJ;

	private readonly ENDODFJLCPF NFBBOJALOLA = new ENDODFJLCPF();

	private int GLMPIPIHDEL = 1;

	private ClickEventListener BOOJEHLMDEO;

	private ClickEventListener KDOFBEMIOAP;

	private NADMOBMEEFH PEJJGBBBNGL;

	private bool BNMHEPFDBGJ = true;

	private bool IHDODCEJECP;

	[SerializeField]
	[Tooltip("撑开后吃ChildAlignment")]
	private bool isMiddleFirstForChildAlignment;

	private TextAnchor JJMCNDHKJME;

	private bool NGMDPEMDIIF = true;

	private bool FFCJHLOPDCM;

	[SerializeField]
	private LoopGridViewItem.DNEDBAFKGHA visibleType;

	public KHKLIJFHBKD AOONHEONOMH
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

	public bool NNBMBEKBOEM => BNMHEPFDBGJ;

	public List<GridViewItemPrefabConfData> LHCACGOCLPJ => mItemPrefabDataList;

	public int OKNMDDOCCPI => GBIIJKFIOHC;

	public RectTransform DKCGJFAINGC => JMOAHPELGOO;

	public float OOLJNABNOPN => PKMJLNHIDMJ.rect.width;

	public float GPLLFLEIBFJ => PKMJLNHIDMJ.rect.height;

	public ScrollRect JCDPLPCPPDA
	{
		get
		{
			if (CAIECOMPLCA == null)
			{
				CAIECOMPLCA = gameObject.GetComponent<ScrollRect>();
			}
			return CAIECOMPLCA;
		}
	}

	public bool OCIOEKODNBC => IAILPILPLIJ;

	public bool HKJOIOMMKHG
	{
		get
		{
			return mItemSnapEnable;
		}
		set
		{
			mItemSnapEnable = value;
		}
	}

	public Vector2 NNMEHCHAHPN
	{
		get
		{
			return mItemSize;
		}
		set
		{
			EADEJGFFEEP(value);
		}
	}

	public Vector2 EOOHFOPAMBG
	{
		get
		{
			return mItemPadding;
		}
		set
		{
			CFKIAOEMANO(value);
		}
	}

	public Vector2 HOPGCDGFGHA => GMHJNKPEJMG;

	public RectOffset HHNFJCNFFPH
	{
		get
		{
			return mPadding;
		}
		set
		{
			LBKKLGOIBIJ(value);
		}
	}

	public NADMOBMEEFH LOFAIAHMFAA => PEJJGBBBNGL;

	public TextAnchor GCEBNGGJMCD
	{
		get
		{
			return JJMCNDHKJME;
		}
		set
		{
			if (JJMCNDHKJME != value)
			{
				JJMCNDHKJME = value;
				OIECHPGPHDK();
			}
		}
	}

	public bool CDLFEPGLAAM
	{
		get
		{
			return NGMDPEMDIIF;
		}
		set
		{
			NGMDPEMDIIF = value;
		}
	}

	public bool PNKPLKMAGAO
	{
		get
		{
			return FFCJHLOPDCM;
		}
		set
		{
			if (FFCJHLOPDCM != value)
			{
				FFCJHLOPDCM = value;
				FHNFCGCEONO();
			}
		}
	}

	public event Action<List<LoopGridViewItem>> PJLNOJGLAJF;

	public void HCGEOCMKBIB()
	{
		BNMHEPFDBGJ = true;
	}

	private NADMOBMEEFH DALNKPAAGJO(float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		Vector2 vector = new Vector2(MDLJCPCEJCM, JNMGEKPDOCF);
		NADMOBMEEFH nADMOBMEEFH = NLPFLPHJKAI(vector.x, vector.y);
		int fACEDMGOMKB = nADMOBMEEFH.FACEDMGOMKB;
		int mBADFIEFBJH = nADMOBMEEFH.MBADFIEFBJH;
		float num = 0f;
		NADMOBMEEFH result = new NADMOBMEEFH(-1, -1);
		_ = Vector2.zero;
		float num2 = float.MaxValue;
		for (int i = fACEDMGOMKB - 1; i <= fACEDMGOMKB + 1; i++)
		{
			for (int j = mBADFIEFBJH - 1; j <= mBADFIEFBJH + 1; j++)
			{
				if (i >= 0 && i < OCBJAMONJOE && j >= 0 && j < KKEFLAFOHBH)
				{
					num = (EGHMDKIAFKE(i, j) - vector).sqrMagnitude;
					if (num < num2)
					{
						num2 = num;
						result.FACEDMGOMKB = i;
						result.MBADFIEFBJH = j;
					}
				}
			}
		}
		return result;
	}

	private void PMIPMGEKABA(GameObject BPNAMLNEDMJ)
	{
		PFKACGGHHEP();
	}

	public Vector2 OIBLGLBDHCL(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		Vector2 vector = BMBDDDIALAH(MBGNAOPMGKG, EDKFLBJHOEB);
		float x = vector.x;
		float y = vector.y;
		if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			return new Vector2(x, 0f - y);
		}
		if (AOONHEONOMH == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			return new Vector2(x, y);
		}
		if (AOONHEONOMH == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			return new Vector2(0f - x, 0f - y);
		}
		if (AOONHEONOMH == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			return new Vector2(0f - x, y);
		}
		return Vector2.zero;
	}

	public int KCOOFKEJEOA(GameObject PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO == null)
		{
			return -1;
		}
		foreach (FJPMBHCHGGK item in GAICKMMHHLH)
		{
			LoopGridViewItem loopGridViewItem = item.AMIMBJODCHH;
			while (loopGridViewItem != null)
			{
				if (loopGridViewItem.gameObject == PJIBLJBPEAO)
				{
					return loopGridViewItem.CKBCDPFIMLH;
				}
				loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
			}
		}
		return -1;
	}

	private Vector2 OPFJDCJMDGD()
	{
		Vector2 pivot = JMOAHPELGOO.pivot;
		float num = pivot.x * OOLJNABNOPN;
		float y = (1f - pivot.x) * OOLJNABNOPN;
		return new Vector2(0f - num, y);
	}

	private void NBGAJEOCEDA()
	{
		Vector2 vector = KAPCJAJGKLM();
		if (GLMPIPIHDEL > 0 || !(NFBBOJALOLA.JOGOFEHHLAF == vector))
		{
			if (GLMPIPIHDEL > 0)
			{
				GLMPIPIHDEL--;
			}
			float num = vector.x - mItemRecycleDistance.x;
			float num2 = vector.y - mItemRecycleDistance.y;
			if (num < 0f)
			{
				num = 0f;
			}
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			NADMOBMEEFH nADMOBMEEFH = NLPFLPHJKAI(num, num2);
			NFBBOJALOLA.OIHONPPGIHD = nADMOBMEEFH.MBADFIEFBJH;
			NFBBOJALOLA.HDLEJGFJDHK = nADMOBMEEFH.FACEDMGOMKB;
			num = vector.x + mItemRecycleDistance.x + OOLJNABNOPN;
			num2 = vector.y + mItemRecycleDistance.y + GPLLFLEIBFJ;
			nADMOBMEEFH = NLPFLPHJKAI(num, num2);
			NFBBOJALOLA.FBFLBCLGHAB = nADMOBMEEFH.MBADFIEFBJH;
			NFBBOJALOLA.MCPFPHKEPMH = nADMOBMEEFH.FACEDMGOMKB;
			NFBBOJALOLA.JOGOFEHHLAF = vector;
		}
	}

	public void KLIHPBHEEFL()
	{
		if (GAICKMMHHLH.Count != 0)
		{
			PPDODOFJIEF();
			ODEAKJIFMIA();
			GIOGKEGPCDN();
			KGOFIEMJPIF();
			GKBBFCABKLL();
		}
	}

	private Vector2 DGKEMPGNHAA(Vector2 HIBJHKBGELE)
	{
		float x = 0f;
		float y = 0f;
		if (mArrangeType == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			x = 0f - HIBJHKBGELE.x + OOLJNABNOPN * mViewPortSnapPivot.x;
			y = 0f - HIBJHKBGELE.y - GPLLFLEIBFJ * (1f - mViewPortSnapPivot.y);
		}
		else if (mArrangeType == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			x = 0f - HIBJHKBGELE.x + OOLJNABNOPN * mViewPortSnapPivot.x;
			y = 0f - HIBJHKBGELE.y + GPLLFLEIBFJ * mViewPortSnapPivot.y;
		}
		else if (mArrangeType == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			x = 0f - HIBJHKBGELE.x - OOLJNABNOPN * (1f - mViewPortSnapPivot.x);
			y = 0f - HIBJHKBGELE.y - GPLLFLEIBFJ * (1f - mViewPortSnapPivot.y);
		}
		else if (mArrangeType == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			x = 0f - HIBJHKBGELE.x - OOLJNABNOPN * (1f - mViewPortSnapPivot.x);
			y = 0f - HIBJHKBGELE.y + GPLLFLEIBFJ * mViewPortSnapPivot.y;
		}
		return new Vector2(x, y);
	}

	public void EHBJFFNOIGA()
	{
	}

	public void HAAPDHGKGGB()
	{
		if (LJODNPKJANO <= 0)
		{
			LJODNPKJANO = 1;
		}
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			KKEFLAFOHBH = LJODNPKJANO;
			OCBJAMONJOE = GBIIJKFIOHC / KKEFLAFOHBH;
			if (GBIIJKFIOHC % KKEFLAFOHBH > 0)
			{
				OCBJAMONJOE++;
			}
			if (GBIIJKFIOHC <= KKEFLAFOHBH)
			{
				KKEFLAFOHBH = GBIIJKFIOHC;
			}
		}
		else
		{
			OCBJAMONJOE = LJODNPKJANO;
			KKEFLAFOHBH = GBIIJKFIOHC / OCBJAMONJOE;
			if (GBIIJKFIOHC % OCBJAMONJOE > 0)
			{
				KKEFLAFOHBH++;
			}
			if (GBIIJKFIOHC <= OCBJAMONJOE)
			{
				OCBJAMONJOE = GBIIJKFIOHC;
			}
		}
	}

	private void Update()
	{
		if (CLLILLNJOCC)
		{
			if (NGMDPEMDIIF)
			{
				HHCCLNNDABI();
			}
			if (FFCJHLOPDCM)
			{
				HBJBEGJOAEE();
			}
			GKBBFCABKLL();
			ONGKOMNOEHG();
			GIOGKEGPCDN();
			KGOFIEMJPIF();
			LMGJJOJDDCJ();
			if (BNMHEPFDBGJ)
			{
				BNMHEPFDBGJ = false;
				ICIBDOIHGAH();
			}
		}
	}

	public void GKIINAMNGGE()
	{
		MNAMOKAKLJM();
		OACBMODGPOD();
		HAAPDHGKGGB();
		GKBBFCABKLL();
		PFKACGGHHEP();
		PPDODOFJIEF();
	}

	public LoopGridViewItem PIJCOLNPJJD(string DGLEMEJCKGP)
	{
		DNNODLFFKAA value = null;
		if (!PKELODOKABD.TryGetValue(DGLEMEJCKGP, out value))
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = value.HECIANNKDEB();
		RectTransform component = loopGridViewItem.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		loopGridViewItem.JNKPPMPKJCH = this;
		return loopGridViewItem;
	}

	public void ALKGFNAALIH(JGAHDHCBCNN MCDPEDPICHB, int CCFNJIAIHMB)
	{
		if (mGridFixedType != MCDPEDPICHB || LJODNPKJANO != CCFNJIAIHMB)
		{
			mGridFixedType = MCDPEDPICHB;
			LJODNPKJANO = CCFNJIAIHMB;
			HAAPDHGKGGB();
			GKBBFCABKLL();
			if (GAICKMMHHLH.Count != 0)
			{
				ODEAKJIFMIA();
				PFKACGGHHEP();
				PPDODOFJIEF();
			}
		}
	}

	private void OKEDKKHMMPB(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		Vector2 vector = EGHMDKIAFKE(MBGNAOPMGKG, EDKFLBJHOEB);
		Vector2 hIBJHKBGELE = LCDOMIBGOEG(DKCGJFAINGC.anchoredPosition3D.x, DKCGJFAINGC.anchoredPosition3D.y);
		Vector2 vector2 = DGKEMPGNHAA(hIBJHKBGELE) - vector;
		if (!CAIECOMPLCA.horizontal)
		{
			vector2.x = 0f;
		}
		if (!CAIECOMPLCA.vertical)
		{
			vector2.y = 0f;
		}
		HBGLIHECBNJ.PKLDJFBLCAO = vector2.magnitude;
		HBGLIHECBNJ.FAEKJAPCIJI = 0f;
		HBGLIHECBNJ.JBOCEIECABH = vector2.normalized;
	}

	private Vector2 KAPCJAJGKLM()
	{
		Vector2 vector = LCDOMIBGOEG(DKCGJFAINGC.anchoredPosition3D.x, DKCGJFAINGC.anchoredPosition3D.y);
		return new Vector2(Mathf.Abs(vector.x), Mathf.Abs(vector.y));
	}

	private void JDLNENENKMD(PODENHLNMNM BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null)
		{
			if (BLBAOLKJKLI.HEAEOEKEKLN != null)
			{
				mItemSize = (Vector2)BLBAOLKJKLI.HEAEOEKEKLN;
			}
			if (BLBAOLKJKLI.NAEACFAENEN != null)
			{
				mItemPadding = (Vector2)BLBAOLKJKLI.NAEACFAENEN;
			}
			if (BLBAOLKJKLI.LAKNGCEJOOK != null)
			{
				mPadding = (RectOffset)BLBAOLKJKLI.LAKNGCEJOOK;
			}
			if (BLBAOLKJKLI.CJEJBPOHCBB != null)
			{
				mGridFixedType = (JGAHDHCBCNN)BLBAOLKJKLI.CJEJBPOHCBB;
			}
			if (BLBAOLKJKLI.LJODNPKJANO != null)
			{
				LJODNPKJANO = (int)BLBAOLKJKLI.LJODNPKJANO;
			}
		}
	}

	public void JPDAIMOFLDE(int FBLOLLOFEGM)
	{
		if (FBLOLLOFEGM >= 0 && FBLOLLOFEGM < OKNMDDOCCPI && GAICKMMHHLH.Count != 0)
		{
			NADMOBMEEFH nADMOBMEEFH = IKFOJDMGOMF(FBLOLLOFEGM);
			PNIHMIOHJNM(nADMOBMEEFH.FACEDMGOMKB, nADMOBMEEFH.MBADFIEFBJH);
		}
	}

	private Vector2 EPHAPALFPGE()
	{
		return NNMEHCHAHPN / 2f;
	}

	private void IOLFAANEBND()
	{
		if (GAICKMMHHLH.Count == 0)
		{
			HBGLIHECBNJ.NIJCKENBIHJ();
			return;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.SnapMoveFinish)
		{
			if (NADMOBMEEFH.DPCKPIFHMEG(HBGLIHECBNJ.GIHAFHAGMIM, PEJJGBBBNGL))
			{
				return;
			}
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.NoTargetSet;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.SnapMoving)
		{
			if (NADMOBMEEFH.DPCKPIFHMEG(HBGLIHECBNJ.GIHAFHAGMIM, PEJJGBBBNGL) || HBGLIHECBNJ.BLCEMGKEPBJ)
			{
				return;
			}
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.NoTargetSet;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.NoTargetSet)
		{
			if (DNIGDDMCCID(PEJJGBBBNGL.FACEDMGOMKB, PEJJGBBBNGL.MBADFIEFBJH) == null)
			{
				return;
			}
			HBGLIHECBNJ.GIHAFHAGMIM = PEJJGBBBNGL;
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.TargetHasSet;
			HBGLIHECBNJ.BLCEMGKEPBJ = false;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.TargetHasSet)
		{
			LoopGridViewItem loopGridViewItem = DNIGDDMCCID(HBGLIHECBNJ.GIHAFHAGMIM.FACEDMGOMKB, HBGLIHECBNJ.GIHAFHAGMIM.MBADFIEFBJH);
			if (loopGridViewItem == null)
			{
				HBGLIHECBNJ.NIJCKENBIHJ();
				return;
			}
			OKEDKKHMMPB(loopGridViewItem.KNMOONJHJPI, loopGridViewItem.HEJPILMKMAL);
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
		}
	}

	public void ODEAKJIFMIA()
	{
		for (int num = GAICKMMHHLH.Count - 1; num >= 0; num--)
		{
			FJPMBHCHGGK nLNIODAMACF = GAICKMMHHLH.get_Item(num);
			OBGBOJMJKMA(nLNIODAMACF);
		}
		GAICKMMHHLH.Clear();
	}

	private Vector2 LCDOMIBGOEG(float HCPINPGLEFJ, float LEJJMMPNBIO)
	{
		float num = Mathf.Max(DKCGJFAINGC.rect.width - OOLJNABNOPN, 0f);
		float num2 = Mathf.Max(DKCGJFAINGC.rect.height - GPLLFLEIBFJ, 0f);
		if (mArrangeType == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f - num, 0f);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f, num2);
		}
		else if (mArrangeType == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f - num, 0f);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f - num2, 0f);
		}
		else if (mArrangeType == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f, num);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f - num2, 0f);
		}
		else if (mArrangeType == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f, num);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f, num2);
		}
		return new Vector2(HCPINPGLEFJ, LEJJMMPNBIO);
	}

	public void CFKIAOEMANO(Vector2 AMJIDPCJLHE)
	{
		if (!(AMJIDPCJLHE == mItemPadding))
		{
			mItemPadding = AMJIDPCJLHE;
			OACBMODGPOD();
			GKBBFCABKLL();
			if (GAICKMMHHLH.Count != 0)
			{
				ODEAKJIFMIA();
				PFKACGGHHEP();
				PPDODOFJIEF();
			}
		}
	}

	public RectTransform DCMALHLEMIC()
	{
		return PKMJLNHIDMJ;
	}

	public virtual void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			HBGLIHECBNJ.NIJCKENBIHJ();
			IAILPILPLIJ = true;
			if (mOnBeginDragAction != null)
			{
				mOnBeginDragAction(IKDKPBFGCLO);
			}
		}
	}

	private void GMAAIEPNDLH()
	{
		RectTransform rectTransform = DKCGJFAINGC;
		if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.pivot = new Vector2(0f, 1f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(0f, 0f);
			rectTransform.pivot = new Vector2(0f, 0f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			rectTransform.anchorMin = new Vector2(1f, 1f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.pivot = new Vector2(1f, 1f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			rectTransform.anchorMin = new Vector2(1f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 0f);
			rectTransform.pivot = new Vector2(1f, 0f);
		}
	}

	private Vector2 IOJJGDHAOAJ()
	{
		Vector3 anchoredPosition3D = DKCGJFAINGC.anchoredPosition3D;
		return GPFLMCLDLMD(anchoredPosition3D.x, anchoredPosition3D.y);
	}

	public LoopGridViewItem HLGHJGFADJB(int FBLOLLOFEGM)
	{
		if (FBLOLLOFEGM < 0 || FBLOLLOFEGM >= OKNMDDOCCPI)
		{
			return null;
		}
		if (GAICKMMHHLH.Count == 0)
		{
			return null;
		}
		NADMOBMEEFH nADMOBMEEFH = IKFOJDMGOMF(FBLOLLOFEGM);
		return DNIGDDMCCID(nADMOBMEEFH.FACEDMGOMKB, nADMOBMEEFH.MBADFIEFBJH);
	}

	public TweenerCore<Vector3, Vector3, VectorOptions> MPMNCPDKJAH(int FBLOLLOFEGM, float MKLGCENPBKL, float AIJEGINEDJP = 0f, float FFEENLBCEIF = 0f, Action<bool> ECEEOMFCHKE = null)
	{
		if (OKNMDDOCCPI == 0)
		{
			return null;
		}
		if (FBLOLLOFEGM >= OKNMDDOCCPI)
		{
			FBLOLLOFEGM = OKNMDDOCCPI - 1;
		}
		if (FBLOLLOFEGM < 0)
		{
			FBLOLLOFEGM = 0;
		}
		NADMOBMEEFH nADMOBMEEFH = IKFOJDMGOMF(FBLOLLOFEGM);
		return JFALHMEBNEA(nADMOBMEEFH.FACEDMGOMKB, nADMOBMEEFH.MBADFIEFBJH, MKLGCENPBKL, AIJEGINEDJP, FFEENLBCEIF, ECEEOMFCHKE);
	}

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = false;
			PFKACGGHHEP();
			if (mOnEndDragAction != null)
			{
				mOnEndDragAction(IKDKPBFGCLO);
			}
		}
	}

	private void LAKODKHPMIP(FJPMBHCHGGK BPNAMLNEDMJ)
	{
		HHGENBAJNLI.Add(BPNAMLNEDMJ);
	}

	public void KHOMLCFHFDI(int FBLOLLOFEGM, float AIJEGINEDJP = 0f, float FFEENLBCEIF = 0f)
	{
		if (OKNMDDOCCPI != 0)
		{
			if (FBLOLLOFEGM >= OKNMDDOCCPI)
			{
				FBLOLLOFEGM = OKNMDDOCCPI - 1;
			}
			if (FBLOLLOFEGM < 0)
			{
				FBLOLLOFEGM = 0;
			}
			NADMOBMEEFH nADMOBMEEFH = IKFOJDMGOMF(FBLOLLOFEGM);
			FJNOHIMKDAD(nADMOBMEEFH.FACEDMGOMKB, nADMOBMEEFH.MBADFIEFBJH, AIJEGINEDJP, FFEENLBCEIF);
		}
	}

	private void OBGBOJMJKMA(FJPMBHCHGGK NLNIODAMACF)
	{
		if (NLNIODAMACF != null)
		{
			while (NLNIODAMACF.AMIMBJODCHH != null)
			{
				LoopGridViewItem oIAPNLFMIFI = NLNIODAMACF.EGPBIHMKMNJ();
				MPMEMMPGJID(oIAPNLFMIFI);
			}
			NLNIODAMACF.NIJCKENBIHJ();
			LAKODKHPMIP(NLNIODAMACF);
		}
	}

	public void PNIHMIOHJNM(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		if (GAICKMMHHLH.Count == 0)
		{
			return;
		}
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			FJPMBHCHGGK fJPMBHCHGGK = FEEENOLMIBA(MBGNAOPMGKG);
			if (fJPMBHCHGGK == null)
			{
				return;
			}
			LoopGridViewItem loopGridViewItem = fJPMBHCHGGK.HFOJMPIGFPA(EDKFLBJHOEB);
			if (!(loopGridViewItem == null))
			{
				LoopGridViewItem loopGridViewItem2 = OGOALPNMCAC(MBGNAOPMGKG, EDKFLBJHOEB);
				if (!(loopGridViewItem2 == null))
				{
					Vector3 anchoredPosition3D = loopGridViewItem.HEBBAPGFALO.anchoredPosition3D;
					fJPMBHCHGGK.NBBHBMCNDLC(loopGridViewItem, loopGridViewItem2);
					MPMEMMPGJID(loopGridViewItem);
					loopGridViewItem2.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
					LMGJJOJDDCJ();
				}
			}
			return;
		}
		FJPMBHCHGGK fJPMBHCHGGK2 = FEEENOLMIBA(EDKFLBJHOEB);
		if (fJPMBHCHGGK2 == null)
		{
			return;
		}
		LoopGridViewItem loopGridViewItem3 = fJPMBHCHGGK2.DHNHNCJMIOI(MBGNAOPMGKG);
		if (!(loopGridViewItem3 == null))
		{
			LoopGridViewItem loopGridViewItem4 = OGOALPNMCAC(MBGNAOPMGKG, EDKFLBJHOEB);
			if (!(loopGridViewItem4 == null))
			{
				Vector3 anchoredPosition3D2 = loopGridViewItem3.HEBBAPGFALO.anchoredPosition3D;
				fJPMBHCHGGK2.NBBHBMCNDLC(loopGridViewItem3, loopGridViewItem4);
				MPMEMMPGJID(loopGridViewItem3);
				loopGridViewItem4.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D2;
				LMGJJOJDDCJ();
			}
		}
	}

	private void MPMEMMPGJID(LoopGridViewItem OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null) && !string.IsNullOrEmpty(OIAPNLFMIFI.IOHDHNKAMDO))
		{
			DNNODLFFKAA value = null;
			if (PKELODOKABD.TryGetValue(OIAPNLFMIFI.IOHDHNKAMDO, out value))
			{
				value.IEJNHIHECKI(OIAPNLFMIFI);
			}
		}
	}

	public GridViewItemPrefabConfData KIGFONLLNDG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= mItemPrefabDataList.Count)
		{
			return null;
		}
		return mItemPrefabDataList.get_Item(JFDBEBMJNEE);
	}

	public void LBKKLGOIBIJ(RectOffset AMJIDPCJLHE)
	{
		if (AMJIDPCJLHE != mPadding)
		{
			mPadding = AMJIDPCJLHE;
			MNAMOKAKLJM();
			GKBBFCABKLL();
			if (GAICKMMHHLH.Count != 0)
			{
				ODEAKJIFMIA();
				PFKACGGHHEP();
				PPDODOFJIEF();
			}
		}
	}

	public void HFJOMIHNIOI(int ABJLICGLNLM, Func<LoopGridView, int, int, int, LoopGridViewItem> KNLKCGHBPDI, PODENHLNMNM PDHNEFKIAMJ = null, IFCIODALNHI PDFHJOCFOHM = null, List<GridViewItemPrefabConfData> BOPAKIAOLFK = null)
	{
		if (CLLILLNJOCC)
		{
			Debug.LogError("LoopGridView.InitListView method can be called only once.");
			return;
		}
		CLLILLNJOCC = true;
		PBOBPOPLJPO();
		DHNKLMHGFJC();
		if (BOPAKIAOLFK != null)
		{
			mItemPrefabDataList = BOPAKIAOLFK;
		}
		NCMDHKLKBCP();
		NMOJPNGGADO = KNLKCGHBPDI;
		GLMPIPIHDEL = 4;
		HBGLIHECBNJ.NIJCKENBIHJ();
		GBIIJKFIOHC = ABJLICGLNLM;
		GKIINAMNGGE();
	}

	private void BIIGIEBKOFH(FJPMBHCHGGK NLNIODAMACF)
	{
		int oIHONPPGIHD = NFBBOJALOLA.OIHONPPGIHD;
		int fBFLBCLGHAB = NFBBOJALOLA.FBFLBCLGHAB;
		int mBGNAOPMGKG = NLNIODAMACF.BIGKPIDLALL;
		while (NLNIODAMACF.AMIMBJODCHH != null && NLNIODAMACF.AMIMBJODCHH.HEJPILMKMAL < oIHONPPGIHD)
		{
			MPMEMMPGJID(NLNIODAMACF.EGPBIHMKMNJ());
		}
		while (NLNIODAMACF.PLMDONKADHH != null && (NLNIODAMACF.PLMDONKADHH.HEJPILMKMAL > fBFLBCLGHAB || NLNIODAMACF.PLMDONKADHH.CKBCDPFIMLH >= OKNMDDOCCPI))
		{
			MPMEMMPGJID(NLNIODAMACF.AAKHLKGHFNL());
		}
		if (NLNIODAMACF.AMIMBJODCHH == null)
		{
			LoopGridViewItem loopGridViewItem = OGOALPNMCAC(mBGNAOPMGKG, oIHONPPGIHD);
			if (loopGridViewItem == null)
			{
				return;
			}
			loopGridViewItem.HEBBAPGFALO.anchoredPosition3D = OIBLGLBDHCL(loopGridViewItem.KNMOONJHJPI, loopGridViewItem.HEJPILMKMAL);
			NLNIODAMACF.HCKPJJHBOCF(loopGridViewItem);
		}
		while (NLNIODAMACF.AMIMBJODCHH.HEJPILMKMAL > oIHONPPGIHD)
		{
			LoopGridViewItem loopGridViewItem2 = OGOALPNMCAC(mBGNAOPMGKG, NLNIODAMACF.AMIMBJODCHH.HEJPILMKMAL - 1);
			if (loopGridViewItem2 == null)
			{
				break;
			}
			loopGridViewItem2.HEBBAPGFALO.anchoredPosition3D = OIBLGLBDHCL(loopGridViewItem2.KNMOONJHJPI, loopGridViewItem2.HEJPILMKMAL);
			NLNIODAMACF.HCKPJJHBOCF(loopGridViewItem2);
		}
		while (NLNIODAMACF.PLMDONKADHH.HEJPILMKMAL < fBFLBCLGHAB)
		{
			LoopGridViewItem loopGridViewItem3 = OGOALPNMCAC(mBGNAOPMGKG, NLNIODAMACF.PLMDONKADHH.HEJPILMKMAL + 1);
			if (!(loopGridViewItem3 == null))
			{
				loopGridViewItem3.HEBBAPGFALO.anchoredPosition3D = OIBLGLBDHCL(loopGridViewItem3.KNMOONJHJPI, loopGridViewItem3.HEJPILMKMAL);
				NLNIODAMACF.FKPMEJDGPIH(loopGridViewItem3);
				continue;
			}
			break;
		}
	}

	private void ICIBDOIHGAH()
	{
		List<LoopGridViewItem> obj = MPMPDFCPKKC();
		PJLNOJGLAJF?.Invoke(obj);
	}

	public void FAKJHOECCBL(JGAHDHCBCNN MCDPEDPICHB)
	{
		ALKGFNAALIH(MCDPEDPICHB, LJODNPKJANO);
	}

	private bool HOFMJLPCJJL()
	{
		if (IAILPILPLIJ)
		{
			return false;
		}
		if (BOOJEHLMDEO != null && BOOJEHLMDEO.AOIGGMGMOLK)
		{
			return false;
		}
		if (KDOFBEMIOAP != null && KDOFBEMIOAP.AOIGGMGMOLK)
		{
			return false;
		}
		if (!CKDDOHOMMDD())
		{
			return false;
		}
		if (Mathf.Abs(CAIECOMPLCA.velocity.x) > IENEAMEGAEO)
		{
			return false;
		}
		if (Mathf.Abs(CAIECOMPLCA.velocity.y) > IENEAMEGAEO)
		{
			return false;
		}
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		Vector2 vector = LCDOMIBGOEG(anchoredPosition3D.x, anchoredPosition3D.y);
		if (Mathf.Abs(anchoredPosition3D.x - vector.x) > 3f)
		{
			return false;
		}
		if (Mathf.Abs(anchoredPosition3D.y - vector.y) > 3f)
		{
			return false;
		}
		return true;
	}

	private Vector2 ONODNFHOKMD()
	{
		RectTransform rectTransform = DKCGJFAINGC;
		float width = rectTransform.rect.width;
		float num = OOLJNABNOPN;
		float x = rectTransform.pivot.x;
		float x2 = rectTransform.anchorMin.x;
		float num2 = (rectTransform.anchorMax.x - x2) * OOLJNABNOPN;
		float a = 0f - ((1f - x) * width - (num * (1f - x2) - num2) - (1f - x) * num2);
		float b = x * width - (x2 * num + x * num2);
		return new Vector2(Mathf.Min(a, b), Mathf.Max(a, b));
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left && mOnDragingAction != null)
		{
			mOnDragingAction(IKDKPBFGCLO);
		}
	}

	private void ICJKIHFCDCM()
	{
		RectTransform pKMJLNHIDMJ = PKMJLNHIDMJ;
		if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			pKMJLNHIDMJ.pivot = new Vector2(0f, 1f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			pKMJLNHIDMJ.pivot = new Vector2(0f, 0f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			pKMJLNHIDMJ.pivot = new Vector2(1f, 1f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			pKMJLNHIDMJ.pivot = new Vector2(1f, 0f);
		}
	}

	public LoopGridViewItem PIJCOLNPJJD(int JFDBEBMJNEE = 0)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= mItemPrefabDataList.Count)
		{
			return null;
		}
		return PIJCOLNPJJD(mItemPrefabDataList.get_Item(JFDBEBMJNEE).mItemPrefab.name);
	}

	public void FHFAPLPACHG(int ODCLEJNOGJF, bool HAGCBPBCANE = true)
	{
		if (IHDODCEJECP || ODCLEJNOGJF < 0 || ODCLEJNOGJF == GBIIJKFIOHC)
		{
			return;
		}
		HBGLIHECBNJ.NIJCKENBIHJ();
		GBIIJKFIOHC = ODCLEJNOGJF;
		HAAPDHGKGGB();
		GKBBFCABKLL();
		PPDODOFJIEF();
		if (GBIIJKFIOHC == 0)
		{
			ODEAKJIFMIA();
			LMGJJOJDDCJ();
			return;
		}
		BBONMMKJFDF();
		KGOFIEMJPIF();
		LMGJJOJDDCJ();
		if (HAGCBPBCANE)
		{
			FJNOHIMKDAD(0, 0);
		}
	}

	private void HBJBEGJOAEE()
	{
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			int num = Mathf.FloorToInt((OOLJNABNOPN - (float)(HHNFJCNFFPH.left + HHNFJCNFFPH.right) - EOOHFOPAMBG.x * (float)(LJODNPKJANO - 1)) / (float)LJODNPKJANO);
			if (num > 0)
			{
				NNMEHCHAHPN = new Vector2(num, NNMEHCHAHPN.y);
			}
		}
		else if (mGridFixedType == JGAHDHCBCNN.RowCountFixed)
		{
			int num2 = Mathf.FloorToInt((GPLLFLEIBFJ - (float)(HHNFJCNFFPH.top + HHNFJCNFFPH.bottom) - EOOHFOPAMBG.y * (float)(LJODNPKJANO - 1)) / (float)LJODNPKJANO);
			if (num2 > 0)
			{
				NNMEHCHAHPN = new Vector2(NNMEHCHAHPN.x, num2);
			}
		}
	}

	private Vector2 KENJOJDNFPO()
	{
		Vector2 result = NNMEHCHAHPN / 2f;
		if (CAIECOMPLCA.horizontal)
		{
			return new Vector2(0f - result.x, result.y);
		}
		_ = CAIECOMPLCA.vertical;
		return result;
	}

	public void CHHMMJAGMHA()
	{
		OOBMAFNFHCM();
		ICIBDOIHGAH();
	}

	private LoopGridViewItem OGOALPNMCAC(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		int num = ELIJIJABGLN(MBGNAOPMGKG, EDKFLBJHOEB);
		if (num < 0 || num >= OKNMDDOCCPI)
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = NMOJPNGGADO?.Invoke(this, num, MBGNAOPMGKG, EDKFLBJHOEB);
		if (loopGridViewItem == null)
		{
			return null;
		}
		GIKAIJFCKOD(loopGridViewItem.HEBBAPGFALO);
		loopGridViewItem.OGIMJEELNCK = null;
		loopGridViewItem.DFIBDEPGFIF = null;
		loopGridViewItem.KNMOONJHJPI = MBGNAOPMGKG;
		loopGridViewItem.HEJPILMKMAL = EDKFLBJHOEB;
		loopGridViewItem.CKBCDPFIMLH = num;
		loopGridViewItem.KNMOPPAGIHK = ILNAIKDPAIJ;
		loopGridViewItem.HEBBAPGFALO.sizeDelta = NNMEHCHAHPN;
		return loopGridViewItem;
	}

	public int ELIJIJABGLN(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			return MBGNAOPMGKG * LJODNPKJANO + EDKFLBJHOEB;
		}
		return EDKFLBJHOEB * LJODNPKJANO + MBGNAOPMGKG;
	}

	private void BLJICFACINJ(bool IOGHBGJBGGE)
	{
		if (!mItemSnapEnable || GAICKMMHHLH.Count == 0 || !CKDDOHOMMDD())
		{
			return;
		}
		Vector2 vector = LCDOMIBGOEG(DKCGJFAINGC.anchoredPosition3D.x, DKCGJFAINGC.anchoredPosition3D.y);
		bool flag = vector.y != GNNNKOMNGGJ.y || vector.x != GNNNKOMNGGJ.x;
		GNNNKOMNGGJ = vector;
		if (!flag && FJDJGGPLELF > 0)
		{
			FJDJGGPLELF--;
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		NADMOBMEEFH nADMOBMEEFH = new NADMOBMEEFH(-1, -1);
		Vector2 vector2 = DGKEMPGNHAA(vector);
		nADMOBMEEFH = DALNKPAAGJO(vector2.x, vector2.y);
		if (nADMOBMEEFH.FACEDMGOMKB >= 0)
		{
			NADMOBMEEFH pEJJGBBBNGL = PEJJGBBBNGL;
			PEJJGBBBNGL = nADMOBMEEFH;
			if ((IOGHBGJBGGE || NADMOBMEEFH.IBNIKKECHNI(pEJJGBBBNGL, PEJJGBBBNGL)) && mOnSnapNearestChanged != null)
			{
				mOnSnapNearestChanged(this);
			}
		}
		else
		{
			PEJJGBBBNGL.FACEDMGOMKB = -1;
			PEJJGBBBNGL.MBADFIEFBJH = -1;
		}
	}

	public void MNAMOKAKLJM()
	{
		if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			EMAKONDMHAG.x = mPadding.left;
			EMAKONDMHAG.y = mPadding.top;
			GAFLCICMMPB.x = mPadding.right;
			GAFLCICMMPB.y = mPadding.bottom;
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			EMAKONDMHAG.x = mPadding.left;
			EMAKONDMHAG.y = mPadding.bottom;
			GAFLCICMMPB.x = mPadding.right;
			GAFLCICMMPB.y = mPadding.top;
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			EMAKONDMHAG.x = mPadding.right;
			EMAKONDMHAG.y = mPadding.top;
			GAFLCICMMPB.x = mPadding.left;
			GAFLCICMMPB.y = mPadding.bottom;
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			EMAKONDMHAG.x = mPadding.right;
			EMAKONDMHAG.y = mPadding.bottom;
			GAFLCICMMPB.x = mPadding.left;
			GAFLCICMMPB.y = mPadding.top;
		}
	}

	private void NCMDHKLKBCP()
	{
		foreach (GridViewItemPrefabConfData mItemPrefabData in mItemPrefabDataList)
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
			DNNODLFFKAA dNNODLFFKAA = new DNNODLFFKAA();
			dNNODLFFKAA.LPGHBBNLIFA(mItemPrefabData.mItemPrefab, mItemPrefabData.mInitCreateCount, JMOAHPELGOO, visibleType);
			PKELODOKABD.Add(text, dNNODLFFKAA);
			IOJKHPGPEDF.Add(dNNODLFFKAA);
		}
	}

	public void PPDODOFJIEF()
	{
		if (GLMPIPIHDEL <= 0)
		{
			GLMPIPIHDEL = 1;
		}
	}

	public Vector2 GJHBFDJGFDJ()
	{
		switch (mGridFixedType)
		{
		case JGAHDHCBCNN.ColumnCountFixed:
		{
			float x = 0f;
			float num2 = OOLJNABNOPN - ((float)HHNFJCNFFPH.left + (float)LJODNPKJANO * (NNMEHCHAHPN.x + EOOHFOPAMBG.x) + (float)HHNFJCNFFPH.right - EOOHFOPAMBG.x);
			if (num2 < 0f)
			{
				return Vector2.zero;
			}
			if ((int)JJMCNDHKJME % 3 != 0)
			{
				if ((int)JJMCNDHKJME % 3 == 1)
				{
					x = num2 / 2f;
				}
				else if ((int)JJMCNDHKJME % 3 == 2)
				{
					x = num2;
				}
			}
			return new Vector2(x, 0f);
		}
		case JGAHDHCBCNN.RowCountFixed:
		{
			float y = 0f;
			float num = GPLLFLEIBFJ - ((float)HHNFJCNFFPH.top + (float)LJODNPKJANO * (NNMEHCHAHPN.y + EOOHFOPAMBG.y) + (float)HHNFJCNFFPH.bottom - EOOHFOPAMBG.y);
			if (num < 0f)
			{
				return Vector2.zero;
			}
			if (JJMCNDHKJME > TextAnchor.UpperRight)
			{
				y = ((JJMCNDHKJME > TextAnchor.MiddleRight) ? num : (num / 2f));
			}
			return new Vector2(0f, y);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public List<LoopGridViewItem> MPMPDFCPKKC()
	{
		List<LoopGridViewItem> list = new List<LoopGridViewItem>();
		foreach (FJPMBHCHGGK item in GAICKMMHHLH)
		{
			LoopGridViewItem loopGridViewItem = item.AMIMBJODCHH;
			while (loopGridViewItem != null)
			{
				list.Add(loopGridViewItem);
				loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
			}
		}
		return list;
	}

	public List<GameObject> MNHIIJICEKM()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (FJPMBHCHGGK item in GAICKMMHHLH)
		{
			LoopGridViewItem loopGridViewItem = item.AMIMBJODCHH;
			while (loopGridViewItem != null)
			{
				list.Add(loopGridViewItem.gameObject);
				loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
			}
		}
		return list;
	}

	public void EDPABJKNDMA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	private void GGHAJKEDPCF()
	{
		foreach (DNNODLFFKAA item in IOJKHPGPEDF)
		{
			item.IJOLIHMLOHE(visibleType);
		}
		foreach (FJPMBHCHGGK item2 in GAICKMMHHLH)
		{
			LoopGridViewItem loopGridViewItem = item2.AMIMBJODCHH;
			while (loopGridViewItem != null)
			{
				loopGridViewItem.IJOLIHMLOHE(visibleType);
				loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
			}
		}
	}

	public void NMPCLDOGAFD(LoopGridViewItem.DNEDBAFKGHA HMPDEOHJCCK)
	{
		visibleType = HMPDEOHJCCK;
		GGHAJKEDPCF();
	}

	public void PFKACGGHHEP()
	{
		if (FJDJGGPLELF <= 0)
		{
			FJDJGGPLELF = 1;
		}
	}

	private bool CKDDOHOMMDD()
	{
		if (GBIIJKFIOHC == 0)
		{
			return false;
		}
		if (CAIECOMPLCA.horizontal && DKCGJFAINGC.rect.width > OOLJNABNOPN)
		{
			return true;
		}
		if (CAIECOMPLCA.vertical && DKCGJFAINGC.rect.height > GPLLFLEIBFJ)
		{
			return true;
		}
		return false;
	}

	public void NHMABIPIFGG(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		if (MBGNAOPMGKG < 0)
		{
			MBGNAOPMGKG = 0;
		}
		if (EDKFLBJHOEB < 0)
		{
			EDKFLBJHOEB = 0;
		}
		HBGLIHECBNJ.GIHAFHAGMIM.FACEDMGOMKB = MBGNAOPMGKG;
		HBGLIHECBNJ.GIHAFHAGMIM.MBADFIEFBJH = EDKFLBJHOEB;
		HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.TargetHasSet;
		HBGLIHECBNJ.BLCEMGKEPBJ = true;
	}

	private Vector2 KEFKCICDKPJ()
	{
		Vector2 pivot = JMOAHPELGOO.pivot;
		float num = pivot.y * GPLLFLEIBFJ;
		float y = (1f - pivot.y) * GPLLFLEIBFJ;
		return new Vector2(0f - num, y);
	}

	private void JBLHAHDBLPJ()
	{
		if (FFCJHLOPDCM)
		{
			HBJBEGJOAEE();
		}
	}

	private void GIKAIJFCKOD(RectTransform HEGABFLFDNF)
	{
		if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			HEGABFLFDNF.anchorMin = new Vector2(0f, 1f);
			HEGABFLFDNF.anchorMax = new Vector2(0f, 1f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			HEGABFLFDNF.anchorMin = new Vector2(0f, 0f);
			HEGABFLFDNF.anchorMax = new Vector2(0f, 0f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			HEGABFLFDNF.anchorMin = new Vector2(1f, 1f);
			HEGABFLFDNF.anchorMax = new Vector2(1f, 1f);
		}
		else if (AOONHEONOMH == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			HEGABFLFDNF.anchorMin = new Vector2(1f, 0f);
			HEGABFLFDNF.anchorMax = new Vector2(1f, 0f);
		}
		HEGABFLFDNF.pivot = new Vector2(0.5f, 0.5f);
	}

	private Vector2 NNPJMIEHJAG()
	{
		RectTransform rectTransform = DKCGJFAINGC;
		float height = rectTransform.rect.height;
		float num = GPLLFLEIBFJ;
		float y = rectTransform.pivot.y;
		float y2 = rectTransform.anchorMin.y;
		float num2 = (rectTransform.anchorMax.y - y2) * GPLLFLEIBFJ;
		float a = 0f - ((1f - y) * height - (num * (1f - y2) - num2) - (1f - y) * num2);
		float b = y * height - (y2 * num + y * num2);
		return new Vector2(Mathf.Min(a, b), Mathf.Max(a, b));
	}

	public Vector2 BMBDDDIALAH(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		float x = EMAKONDMHAG.x + (float)EDKFLBJHOEB * GMHJNKPEJMG.x;
		float y = EMAKONDMHAG.y + (float)MBGNAOPMGKG * GMHJNKPEJMG.y;
		Vector2 vector = GJHBFDJGFDJ();
		Vector2 vector2 = EPHAPALFPGE();
		return new Vector2(x, y) + vector + vector2;
	}

	private void CFKJMCNOJLK(GameObject BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	public void GIOGKEGPCDN()
	{
		ILNAIKDPAIJ++;
		if (GBIIJKFIOHC == 0)
		{
			if (GAICKMMHHLH.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return;
		}
		OBEOHENHJNK();
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			int count = GAICKMMHHLH.Count;
			int hDLEJGFJDHK = NFBBOJALOLA.HDLEJGFJDHK;
			int mCPFPHKEPMH = NFBBOJALOLA.MCPFPHKEPMH;
			for (int num = count - 1; num >= 0; num--)
			{
				FJPMBHCHGGK fJPMBHCHGGK = GAICKMMHHLH.get_Item(num);
				if (fJPMBHCHGGK.BIGKPIDLALL < hDLEJGFJDHK || fJPMBHCHGGK.BIGKPIDLALL > mCPFPHKEPMH)
				{
					OBGBOJMJKMA(fJPMBHCHGGK);
					GAICKMMHHLH.RemoveAt(num);
				}
			}
			if (GAICKMMHHLH.Count == 0)
			{
				FJPMBHCHGGK item = LLBMIEFBPEC(hDLEJGFJDHK);
				GAICKMMHHLH.Add(item);
			}
			while (GAICKMMHHLH.get_Item(0).BIGKPIDLALL > hDLEJGFJDHK)
			{
				FJPMBHCHGGK item2 = LLBMIEFBPEC(GAICKMMHHLH.get_Item(0).BIGKPIDLALL - 1);
				GAICKMMHHLH.Insert(0, item2);
			}
			while (GAICKMMHHLH.get_Item(GAICKMMHHLH.Count - 1).BIGKPIDLALL < mCPFPHKEPMH)
			{
				FJPMBHCHGGK item3 = LLBMIEFBPEC(GAICKMMHHLH.get_Item(GAICKMMHHLH.Count - 1).BIGKPIDLALL + 1);
				GAICKMMHHLH.Add(item3);
			}
			int count2 = GAICKMMHHLH.Count;
			for (int i = 0; i < count2; i++)
			{
				BIIGIEBKOFH(GAICKMMHHLH.get_Item(i));
			}
		}
		else
		{
			int count3 = GAICKMMHHLH.Count;
			int oIHONPPGIHD = NFBBOJALOLA.OIHONPPGIHD;
			int fBFLBCLGHAB = NFBBOJALOLA.FBFLBCLGHAB;
			for (int num2 = count3 - 1; num2 >= 0; num2--)
			{
				FJPMBHCHGGK fJPMBHCHGGK2 = GAICKMMHHLH.get_Item(num2);
				if (fJPMBHCHGGK2.BIGKPIDLALL < oIHONPPGIHD || fJPMBHCHGGK2.BIGKPIDLALL > fBFLBCLGHAB)
				{
					OBGBOJMJKMA(fJPMBHCHGGK2);
					GAICKMMHHLH.RemoveAt(num2);
				}
			}
			if (GAICKMMHHLH.Count == 0)
			{
				FJPMBHCHGGK item4 = LLBMIEFBPEC(oIHONPPGIHD);
				GAICKMMHHLH.Add(item4);
			}
			while (GAICKMMHHLH.get_Item(0).BIGKPIDLALL > oIHONPPGIHD)
			{
				FJPMBHCHGGK item5 = LLBMIEFBPEC(GAICKMMHHLH.get_Item(0).BIGKPIDLALL - 1);
				GAICKMMHHLH.Insert(0, item5);
			}
			while (GAICKMMHHLH.get_Item(GAICKMMHHLH.Count - 1).BIGKPIDLALL < fBFLBCLGHAB)
			{
				FJPMBHCHGGK item6 = LLBMIEFBPEC(GAICKMMHHLH.get_Item(GAICKMMHHLH.Count - 1).BIGKPIDLALL + 1);
				GAICKMMHHLH.Add(item6);
			}
			int count4 = GAICKMMHHLH.Count;
			for (int j = 0; j < count4; j++)
			{
				KMOMJLPBHMC(GAICKMMHHLH.get_Item(j));
			}
		}
		EHBJFFNOIGA();
	}

	private void GIGAJGABLDK()
	{
		if (!(DKCGJFAINGC == null))
		{
			if ((int)JJMCNDHKJME % 3 == 0)
			{
				DKCGJFAINGC.pivot = new Vector2(0f, DKCGJFAINGC.pivot.y);
			}
			else if ((int)JJMCNDHKJME % 3 == 1)
			{
				DKCGJFAINGC.pivot = new Vector2(0.5f, DKCGJFAINGC.pivot.y);
			}
			else if ((int)JJMCNDHKJME % 3 == 2)
			{
				DKCGJFAINGC.pivot = new Vector2(1f, DKCGJFAINGC.pivot.y);
			}
		}
	}

	public void JMGKEPAKEFK()
	{
		ONGKOMNOEHG(EGJMJPGDGIL: true);
	}

	public void OACBMODGPOD()
	{
		if (mItemSize.x > 0f && mItemSize.y > 0f)
		{
			GMHJNKPEJMG = mItemSize + mItemPadding;
			return;
		}
		if (mItemPrefabDataList.Count != 0)
		{
			GameObject mItemPrefab = mItemPrefabDataList.get_Item(0).mItemPrefab;
			if (!(mItemPrefab == null))
			{
				RectTransform component = mItemPrefab.GetComponent<RectTransform>();
				if (!(component == null))
				{
					mItemSize = component.rect.size;
					GMHJNKPEJMG = mItemSize + mItemPadding;
				}
			}
		}
		if (mItemSize.x <= 0f || mItemSize.y <= 0f)
		{
			Debug.LogError("Error, ItemSize is invaild.");
		}
	}

	public GridViewItemPrefabConfData ANILOEHACNJ(string OEGJLBAHNMI)
	{
		foreach (GridViewItemPrefabConfData mItemPrefabData in mItemPrefabDataList)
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

	private int PCJOGJECFDH()
	{
		if (!FPDAOIALEPB)
		{
			Debug.LogError("LoopGridView没有初始化前计算不出可显示个数!");
			return 1;
		}
		int num = 1;
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight || AOONHEONOMH == KHKLIJFHBKD.BottomLeftToTopRight)
			{
				return FPAGGMIHNPL(OOLJNABNOPN - (float)HHNFJCNFFPH.left, NNMEHCHAHPN.x, EOOHFOPAMBG.x);
			}
			return FPAGGMIHNPL(OOLJNABNOPN - (float)HHNFJCNFFPH.right, NNMEHCHAHPN.x, EOOHFOPAMBG.x);
		}
		if (AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight || AOONHEONOMH == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			return FPAGGMIHNPL(GPLLFLEIBFJ - (float)HHNFJCNFFPH.top, NNMEHCHAHPN.y, EOOHFOPAMBG.y);
		}
		return FPAGGMIHNPL(GPLLFLEIBFJ - (float)HHNFJCNFFPH.bottom, NNMEHCHAHPN.y, EOOHFOPAMBG.y);
	}

	public void KGOFIEMJPIF()
	{
		mItemRecycleDistance = new Vector2(OOLJNABNOPN / 3f, GPLLFLEIBFJ / 3f);
	}

	public void PBOBPOPLJPO()
	{
		if (FPDAOIALEPB)
		{
			return;
		}
		FPDAOIALEPB = true;
		CAIECOMPLCA = gameObject.GetComponent<ScrollRect>();
		if (CAIECOMPLCA == null)
		{
			Debug.LogError("ListView Init Failed! ScrollRect component not found!");
			return;
		}
		HBGLIHECBNJ.NIJCKENBIHJ();
		CHMEPNKBNBC = CAIECOMPLCA.GetComponent<RectTransform>();
		JMOAHPELGOO = CAIECOMPLCA.content;
		PKMJLNHIDMJ = CAIECOMPLCA.viewport;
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
	}

	private Vector2 GFJKMPBCGFK()
	{
		if (CAIECOMPLCA.horizontal)
		{
			return AOONHEONOMH switch
			{
				KHKLIJFHBKD.TopLeftToBottomRight => new Vector2(-HHNFJCNFFPH.left, 0f), 
				KHKLIJFHBKD.BottomLeftToTopRight => new Vector2(-HHNFJCNFFPH.left, 0f), 
				KHKLIJFHBKD.TopRightToBottomLeft => new Vector2(-HHNFJCNFFPH.right, 0f), 
				KHKLIJFHBKD.BottomRightToTopLeft => new Vector2(-HHNFJCNFFPH.right, 0f), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
		if (CAIECOMPLCA.vertical)
		{
			return AOONHEONOMH switch
			{
				KHKLIJFHBKD.TopLeftToBottomRight => new Vector2(0f, HHNFJCNFFPH.top), 
				KHKLIJFHBKD.BottomLeftToTopRight => new Vector2(0f, HHNFJCNFFPH.bottom), 
				KHKLIJFHBKD.TopRightToBottomLeft => new Vector2(0f, HHNFJCNFFPH.top), 
				KHKLIJFHBKD.BottomRightToTopLeft => new Vector2(0f, HHNFJCNFFPH.bottom), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
		return Vector2.zero;
	}

	public NADMOBMEEFH IKFOJDMGOMF(int FBLOLLOFEGM)
	{
		if (FBLOLLOFEGM < 0)
		{
			FBLOLLOFEGM = 0;
		}
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			int lMDKKNDEHKK = FBLOLLOFEGM / LJODNPKJANO;
			int nFOJCIHLHGK = FBLOLLOFEGM % LJODNPKJANO;
			return new NADMOBMEEFH(lMDKKNDEHKK, nFOJCIHLHGK);
		}
		int nFOJCIHLHGK2 = FBLOLLOFEGM / LJODNPKJANO;
		return new NADMOBMEEFH(FBLOLLOFEGM % LJODNPKJANO, nFOJCIHLHGK2);
	}

	public void BBONMMKJFDF()
	{
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		JMOAHPELGOO.anchoredPosition3D = GPFLMCLDLMD(anchoredPosition3D.x, anchoredPosition3D.y);
	}

	public LoopGridViewItem DNIGDDMCCID(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		if (GAICKMMHHLH.Count == 0)
		{
			return null;
		}
		if (mGridFixedType == JGAHDHCBCNN.ColumnCountFixed)
		{
			return FEEENOLMIBA(MBGNAOPMGKG)?.HFOJMPIGFPA(EDKFLBJHOEB);
		}
		return FEEENOLMIBA(EDKFLBJHOEB)?.DHNHNCJMIOI(MBGNAOPMGKG);
	}

	private void FLCLOHBKFMJ()
	{
		ALKGFNAALIH(mGridFixedType, LJODNPKJANO);
		JBLHAHDBLPJ();
	}

	private FJPMBHCHGGK FEEENOLMIBA(int NEGDFCHNILB)
	{
		if (NEGDFCHNILB < 0)
		{
			return null;
		}
		int count = GAICKMMHHLH.Count;
		if (count == 0)
		{
			return null;
		}
		if (NEGDFCHNILB < GAICKMMHHLH.get_Item(0).BIGKPIDLALL || NEGDFCHNILB > GAICKMMHHLH.get_Item(count - 1).BIGKPIDLALL)
		{
			return null;
		}
		int index = NEGDFCHNILB - GAICKMMHHLH.get_Item(0).BIGKPIDLALL;
		return GAICKMMHHLH.get_Item(index);
	}

	public TweenerCore<Vector3, Vector3, VectorOptions> JFALHMEBNEA(int MBGNAOPMGKG, int EDKFLBJHOEB, float MKLGCENPBKL, float AIJEGINEDJP = 0f, float FFEENLBCEIF = 0f, Action<bool> ECEEOMFCHKE = null)
	{
		BEMCNCGIALC CS_0024_003C_003E8__locals7 = new BEMCNCGIALC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.endCallback = ECEEOMFCHKE;
		CAIECOMPLCA.StopMovement();
		HBGLIHECBNJ.NIJCKENBIHJ();
		if (GBIIJKFIOHC == 0)
		{
			return null;
		}
		Vector2 vector = OIBLGLBDHCL(MBGNAOPMGKG, EDKFLBJHOEB);
		vector += KENJOJDNFPO();
		vector += GFJKMPBCGFK();
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		if (CAIECOMPLCA.horizontal && Mathf.Max(DKCGJFAINGC.rect.width - OOLJNABNOPN, 0f) > 0f)
		{
			Vector2 vector2 = ONODNFHOKMD();
			float x = vector.x;
			x = vector2.y + x * (0f - Mathf.Sign(x)) + AIJEGINEDJP;
			anchoredPosition3D.x = x;
		}
		if (CAIECOMPLCA.vertical && Mathf.Max(DKCGJFAINGC.rect.height - GPLLFLEIBFJ, 0f) > 0f)
		{
			Vector2 vector3 = NNPJMIEHJAG();
			float y = vector.y;
			y = vector3.x + y * Mathf.Sign(y) + FFEENLBCEIF;
			anchoredPosition3D.y = y;
		}
		if (anchoredPosition3D != JMOAHPELGOO.anchoredPosition3D)
		{
			AxisConstraint axisConstraint = (CAIECOMPLCA.horizontal ? AxisConstraint.X : AxisConstraint.Y);
			return DOTween.ToAxis(() => CS_0024_003C_003E8__locals7._003C_003E4__this.JMOAHPELGOO.anchoredPosition3D, (Vector3 value) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.JMOAHPELGOO.anchoredPosition3D = value;
				CS_0024_003C_003E8__locals7._003C_003E4__this.BBONMMKJFDF();
				CS_0024_003C_003E8__locals7._003C_003E4__this.PPDODOFJIEF();
			}, CAIECOMPLCA.horizontal ? anchoredPosition3D.x : anchoredPosition3D.y, MKLGCENPBKL, axisConstraint).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals7.endCallback?.Invoke(obj: true);
			}).SetEase(Ease.Linear);
		}
		return null;
	}

	public void NBMOCKPCHGI()
	{
		foreach (DNNODLFFKAA item in IOJKHPGPEDF)
		{
			item.NBMOCKPCHGI();
		}
		GBIIJKFIOHC = 0;
	}

	public void DHJKFFLFJED()
	{
		ICIBDOIHGAH();
	}

	public void HHCCLNNDABI()
	{
		int num = PCJOGJECFDH();
		if (num != 0)
		{
			ALKGFNAALIH(mGridFixedType, num);
		}
	}

	private FJPMBHCHGGK LLBMIEFBPEC(int NEGDFCHNILB)
	{
		FJPMBHCHGGK fJPMBHCHGGK = BMMHBMMEMIB();
		fJPMBHCHGGK.BIGKPIDLALL = NEGDFCHNILB;
		return fJPMBHCHGGK;
	}

	private Vector2 EGHMDKIAFKE(int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		Vector2 vector = BMBDDDIALAH(MBGNAOPMGKG, EDKFLBJHOEB);
		if (mArrangeType == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			float x = vector.x + mItemSize.x * mItemSnapPivot.x;
			float y = 0f - vector.y - mItemSize.y * (1f - mItemSnapPivot.y);
			return new Vector2(x, y);
		}
		if (mArrangeType == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			float x2 = vector.x + mItemSize.x * mItemSnapPivot.x;
			float y2 = vector.y + mItemSize.y * mItemSnapPivot.y;
			return new Vector2(x2, y2);
		}
		if (mArrangeType == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			float x3 = 0f - vector.x - mItemSize.x * (1f - mItemSnapPivot.x);
			float y3 = 0f - vector.y - mItemSize.y * (1f - mItemSnapPivot.y);
			return new Vector2(x3, y3);
		}
		if (mArrangeType == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			float x4 = 0f - vector.x - mItemSize.x * (1f - mItemSnapPivot.x);
			float y4 = vector.y + mItemSize.y * mItemSnapPivot.y;
			return new Vector2(x4, y4);
		}
		return Vector2.zero;
	}

	public void OOBMAFNFHCM()
	{
		if (!FPDAOIALEPB)
		{
			PBOBPOPLJPO();
			return;
		}
		GLMPIPIHDEL = 4;
		ODEAKJIFMIA();
		GIOGKEGPCDN();
		KGOFIEMJPIF();
		GKBBFCABKLL();
	}

	private void ONGKOMNOEHG(bool EGJMJPGDGIL = false, bool IOGHBGJBGGE = false)
	{
		if (!mItemSnapEnable)
		{
			return;
		}
		BLJICFACINJ(IOGHBGJBGGE: false);
		Vector2 vector = JMOAHPELGOO.anchoredPosition3D;
		if (!HOFMJLPCJJL())
		{
			EDPABJKNDMA();
			return;
		}
		IOLFAANEBND();
		if (HBGLIHECBNJ.FHCHAOACHGK != NCBFNAAGEMK.SnapMoving)
		{
			return;
		}
		if (Mathf.Abs(CAIECOMPLCA.velocity.x) + Mathf.Abs(CAIECOMPLCA.velocity.y) > 0f)
		{
			CAIECOMPLCA.StopMovement();
		}
		float fAEKJAPCIJI = HBGLIHECBNJ.FAEKJAPCIJI;
		HBGLIHECBNJ.FAEKJAPCIJI = Mathf.SmoothDamp(HBGLIHECBNJ.FAEKJAPCIJI, HBGLIHECBNJ.PKLDJFBLCAO, ref PPOJGKAPCPF, EKCIDMNKPKA);
		float num = HBGLIHECBNJ.FAEKJAPCIJI - fAEKJAPCIJI;
		if (EGJMJPGDGIL || Mathf.Abs(HBGLIHECBNJ.PKLDJFBLCAO - HBGLIHECBNJ.FAEKJAPCIJI) < ODFEFEACFCJ)
		{
			vector += (HBGLIHECBNJ.PKLDJFBLCAO - fAEKJAPCIJI) * HBGLIHECBNJ.JBOCEIECABH;
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoveFinish;
			if (mOnSnapItemFinished != null)
			{
				LoopGridViewItem loopGridViewItem = DNIGDDMCCID(PEJJGBBBNGL.FACEDMGOMKB, PEJJGBBBNGL.MBADFIEFBJH);
				if (loopGridViewItem != null)
				{
					mOnSnapItemFinished(this, loopGridViewItem);
				}
			}
		}
		else
		{
			vector += num * HBGLIHECBNJ.JBOCEIECABH;
		}
		JMOAHPELGOO.anchoredPosition3D = LCDOMIBGOEG(vector.x, vector.y);
	}

	private void KMOMJLPBHMC(FJPMBHCHGGK NLNIODAMACF)
	{
		int hDLEJGFJDHK = NFBBOJALOLA.HDLEJGFJDHK;
		int mCPFPHKEPMH = NFBBOJALOLA.MCPFPHKEPMH;
		int eDKFLBJHOEB = NLNIODAMACF.BIGKPIDLALL;
		while (NLNIODAMACF.AMIMBJODCHH != null && NLNIODAMACF.AMIMBJODCHH.KNMOONJHJPI < hDLEJGFJDHK)
		{
			MPMEMMPGJID(NLNIODAMACF.EGPBIHMKMNJ());
		}
		while (NLNIODAMACF.PLMDONKADHH != null && (NLNIODAMACF.PLMDONKADHH.KNMOONJHJPI > mCPFPHKEPMH || NLNIODAMACF.PLMDONKADHH.CKBCDPFIMLH >= OKNMDDOCCPI))
		{
			MPMEMMPGJID(NLNIODAMACF.AAKHLKGHFNL());
		}
		if (NLNIODAMACF.AMIMBJODCHH == null)
		{
			LoopGridViewItem loopGridViewItem = OGOALPNMCAC(hDLEJGFJDHK, eDKFLBJHOEB);
			if (loopGridViewItem == null)
			{
				return;
			}
			loopGridViewItem.HEBBAPGFALO.anchoredPosition3D = OIBLGLBDHCL(loopGridViewItem.KNMOONJHJPI, loopGridViewItem.HEJPILMKMAL);
			NLNIODAMACF.HCKPJJHBOCF(loopGridViewItem);
		}
		while (NLNIODAMACF.AMIMBJODCHH.KNMOONJHJPI > hDLEJGFJDHK)
		{
			LoopGridViewItem loopGridViewItem2 = OGOALPNMCAC(NLNIODAMACF.AMIMBJODCHH.KNMOONJHJPI - 1, eDKFLBJHOEB);
			if (loopGridViewItem2 == null)
			{
				break;
			}
			loopGridViewItem2.HEBBAPGFALO.anchoredPosition3D = OIBLGLBDHCL(loopGridViewItem2.KNMOONJHJPI, loopGridViewItem2.HEJPILMKMAL);
			NLNIODAMACF.HCKPJJHBOCF(loopGridViewItem2);
		}
		while (NLNIODAMACF.PLMDONKADHH.KNMOONJHJPI < mCPFPHKEPMH)
		{
			LoopGridViewItem loopGridViewItem3 = OGOALPNMCAC(NLNIODAMACF.PLMDONKADHH.KNMOONJHJPI + 1, eDKFLBJHOEB);
			if (!(loopGridViewItem3 == null))
			{
				loopGridViewItem3.HEBBAPGFALO.anchoredPosition3D = OIBLGLBDHCL(loopGridViewItem3.KNMOONJHJPI, loopGridViewItem3.HEJPILMKMAL);
				NLNIODAMACF.FKPMEJDGPIH(loopGridViewItem3);
				continue;
			}
			break;
		}
	}

	public void FJNOHIMKDAD(int MBGNAOPMGKG, int EDKFLBJHOEB, float AIJEGINEDJP = 0f, float FFEENLBCEIF = 0f)
	{
		CAIECOMPLCA.StopMovement();
		HBGLIHECBNJ.NIJCKENBIHJ();
		if (GBIIJKFIOHC != 0)
		{
			Vector2 vector = OIBLGLBDHCL(MBGNAOPMGKG, EDKFLBJHOEB);
			vector += KENJOJDNFPO();
			vector += GFJKMPBCGFK();
			Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
			if (CAIECOMPLCA.horizontal && Mathf.Max(DKCGJFAINGC.rect.width - OOLJNABNOPN, 0f) > 0f)
			{
				Vector2 vector2 = ONODNFHOKMD();
				float num = vector.x + AIJEGINEDJP;
				num = vector2.y + num * (0f - Mathf.Sign(num));
				anchoredPosition3D.x = num;
			}
			if (CAIECOMPLCA.vertical && Mathf.Max(DKCGJFAINGC.rect.height - GPLLFLEIBFJ, 0f) > 0f)
			{
				Vector2 vector3 = NNPJMIEHJAG();
				float num2 = vector.y + FFEENLBCEIF;
				num2 = vector3.x + num2 * Mathf.Sign(num2);
				anchoredPosition3D.y = num2;
			}
			if (anchoredPosition3D != JMOAHPELGOO.anchoredPosition3D)
			{
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
			}
			BBONMMKJFDF();
			PPDODOFJIEF();
		}
	}

	protected override void Awake()
	{
		PBOBPOPLJPO();
	}

	private void OBEOHENHJNK()
	{
		Vector2 vector = IOJJGDHAOAJ();
		if (GLMPIPIHDEL <= 0 && NFBBOJALOLA.JOGOFEHHLAF == vector)
		{
			return;
		}
		if (GLMPIPIHDEL > 0)
		{
			GLMPIPIHDEL--;
		}
		if (isMiddleFirstForChildAlignment && AOONHEONOMH == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			if (DKCGJFAINGC.rect.width - OOLJNABNOPN <= 0f)
			{
				DKCGJFAINGC.pivot = new Vector2(0.5f, DKCGJFAINGC.pivot.y);
			}
			else
			{
				GIGAJGABLDK();
			}
		}
		float hOKKNEINNOI = vector.x + mItemRecycleDistance.x;
		float iAHJGKOGDFH = Mathf.Max(vector.y - mItemRecycleDistance.y, 0f);
		NADMOBMEEFH nADMOBMEEFH = AIKNJHJDILC(hOKKNEINNOI, iAHJGKOGDFH);
		NFBBOJALOLA.OIHONPPGIHD = nADMOBMEEFH.MBADFIEFBJH;
		NFBBOJALOLA.HDLEJGFJDHK = nADMOBMEEFH.FACEDMGOMKB;
		hOKKNEINNOI = vector.x - mItemRecycleDistance.x - OOLJNABNOPN;
		iAHJGKOGDFH = vector.y + mItemRecycleDistance.y + GPLLFLEIBFJ;
		nADMOBMEEFH = AIKNJHJDILC(hOKKNEINNOI, iAHJGKOGDFH);
		NFBBOJALOLA.FBFLBCLGHAB = nADMOBMEEFH.MBADFIEFBJH;
		NFBBOJALOLA.MCPFPHKEPMH = nADMOBMEEFH.FACEDMGOMKB;
		NFBBOJALOLA.JOGOFEHHLAF = vector;
	}

	public void GLKDNEKAIGD()
	{
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		JMOAHPELGOO.anchoredPosition3D = LCDOMIBGOEG(anchoredPosition3D.x, anchoredPosition3D.y);
	}

	private FJPMBHCHGGK BMMHBMMEMIB()
	{
		int count = HHGENBAJNLI.Count;
		if (count == 0)
		{
			return new FJPMBHCHGGK();
		}
		FJPMBHCHGGK result = HHGENBAJNLI.get_Item(count - 1);
		HHGENBAJNLI.RemoveAt(count - 1);
		return result;
	}

	private void OIECHPGPHDK()
	{
		GIGAJGABLDK();
		KLIHPBHEEFL();
	}

	private int FPAGGMIHNPL(float LLJKAPBLKJJ, float CLNJDMBKPON, float OEIJOMBMHNI)
	{
		if (CLNJDMBKPON <= 0f)
		{
			return 0;
		}
		if (OEIJOMBMHNI < 0f)
		{
			return 0;
		}
		int num = 0;
		float num2 = LLJKAPBLKJJ;
		while (num2 > 0f)
		{
			if (num > 0)
			{
				num2 -= OEIJOMBMHNI;
			}
			num2 -= CLNJDMBKPON;
			if (num2 >= 0f)
			{
				num++;
			}
		}
		return num;
	}

	public void GKBBFCABKLL()
	{
		if (!JMOAHPELGOO)
		{
			return;
		}
		float num = EMAKONDMHAG.x + (float)KKEFLAFOHBH * GMHJNKPEJMG.x - mItemPadding.x + GAFLCICMMPB.x;
		float num2 = EMAKONDMHAG.y + (float)OCBJAMONJOE * GMHJNKPEJMG.y - mItemPadding.y + GAFLCICMMPB.y;
		if (JCDPLPCPPDA.horizontal)
		{
			if (!Mathf.Approximately(JMOAHPELGOO.rect.width, num))
			{
				JMOAHPELGOO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
			}
		}
		else if (JCDPLPCPPDA.vertical && !Mathf.Approximately(JMOAHPELGOO.rect.height, num2))
		{
			JMOAHPELGOO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
		}
	}

	public void EADEJGFFEEP(Vector2 MGIOHKEDDLC)
	{
		if (!(MGIOHKEDDLC == mItemSize))
		{
			mItemSize = MGIOHKEDDLC;
			OACBMODGPOD();
			GKBBFCABKLL();
			if (GAICKMMHHLH.Count != 0)
			{
				ODEAKJIFMIA();
				PFKACGGHHEP();
				PPDODOFJIEF();
			}
		}
	}

	private Vector2 GPFLMCLDLMD(float HCPINPGLEFJ, float LEJJMMPNBIO)
	{
		float num = Mathf.Max(DKCGJFAINGC.rect.width - OOLJNABNOPN, 0f);
		float num2 = Mathf.Max(DKCGJFAINGC.rect.height - GPLLFLEIBFJ, 0f);
		Vector2 vector = ONODNFHOKMD();
		Vector2 vector2 = NNPJMIEHJAG();
		if (mArrangeType == KHKLIJFHBKD.TopLeftToBottomRight)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, vector.x, vector.y);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, vector2.x, vector2.y);
		}
		else if (mArrangeType == KHKLIJFHBKD.BottomLeftToTopRight)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f - num, 0f);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f - num2, 0f);
		}
		else if (mArrangeType == KHKLIJFHBKD.BottomRightToTopLeft)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f, num);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f - num2, 0f);
		}
		else if (mArrangeType == KHKLIJFHBKD.TopRightToBottomLeft)
		{
			HCPINPGLEFJ = Mathf.Clamp(HCPINPGLEFJ, 0f, num);
			LEJJMMPNBIO = Mathf.Clamp(LEJJMMPNBIO, 0f, num2);
		}
		return new Vector2(HCPINPGLEFJ, LEJJMMPNBIO);
	}

	private void FHNFCGCEONO()
	{
		JBLHAHDBLPJ();
	}

	public void LMGJJOJDDCJ()
	{
		int count = IOJKHPGPEDF.Count;
		for (int i = 0; i < count; i++)
		{
			IOJKHPGPEDF.get_Item(i).KEFJEOHBJHF();
		}
	}

	private void DHNKLMHGFJC()
	{
		if (HKJOIOMMKHG)
		{
			BOOJEHLMDEO = null;
			KDOFBEMIOAP = null;
			Scrollbar scrollbar = null;
			Scrollbar scrollbar2 = null;
			if (CAIECOMPLCA.vertical && CAIECOMPLCA.verticalScrollbar != null)
			{
				scrollbar = CAIECOMPLCA.verticalScrollbar;
			}
			if (CAIECOMPLCA.horizontal && CAIECOMPLCA.horizontalScrollbar != null)
			{
				scrollbar2 = CAIECOMPLCA.horizontalScrollbar;
			}
			if (scrollbar != null)
			{
				ClickEventListener clickEventListener = (BOOJEHLMDEO = ClickEventListener.GMBACJEEACH(scrollbar.gameObject));
				clickEventListener.DDFHHAPKALE(PMIPMGEKABA);
				clickEventListener.LNFNHNPBBBN(CFKJMCNOJLK);
			}
			if (scrollbar2 != null)
			{
				ClickEventListener clickEventListener2 = (KDOFBEMIOAP = ClickEventListener.GMBACJEEACH(scrollbar2.gameObject));
				clickEventListener2.DDFHHAPKALE(PMIPMGEKABA);
				clickEventListener2.LNFNHNPBBBN(CFKJMCNOJLK);
			}
		}
	}

	private NADMOBMEEFH NLPFLPHJKAI(float HOKKNEINNOI, float IAHJGKOGDFH)
	{
		HOKKNEINNOI = Mathf.Abs(HOKKNEINNOI);
		IAHJGKOGDFH = Mathf.Abs(IAHJGKOGDFH);
		int num = Mathf.CeilToInt((IAHJGKOGDFH - EMAKONDMHAG.y) / GMHJNKPEJMG.y) - 1;
		int num2 = Mathf.CeilToInt((HOKKNEINNOI - EMAKONDMHAG.x) / GMHJNKPEJMG.x) - 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num >= OCBJAMONJOE)
		{
			num = OCBJAMONJOE - 1;
		}
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num2 >= KKEFLAFOHBH)
		{
			num2 = KKEFLAFOHBH - 1;
		}
		return new NADMOBMEEFH(num, num2);
	}

	private NADMOBMEEFH AIKNJHJDILC(float HOKKNEINNOI, float IAHJGKOGDFH)
	{
		int num = Mathf.CeilToInt((IAHJGKOGDFH - EMAKONDMHAG.y) / GMHJNKPEJMG.y) - 1;
		HOKKNEINNOI = JMOAHPELGOO.pivot.x * JMOAHPELGOO.sizeDelta.x - HOKKNEINNOI;
		int num2 = Mathf.CeilToInt((HOKKNEINNOI - EMAKONDMHAG.x) / GMHJNKPEJMG.x) - 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num >= OCBJAMONJOE)
		{
			num = OCBJAMONJOE - 1;
		}
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num2 >= KKEFLAFOHBH)
		{
			num2 = KKEFLAFOHBH - 1;
		}
		return new NADMOBMEEFH(num, num2);
	}
}
