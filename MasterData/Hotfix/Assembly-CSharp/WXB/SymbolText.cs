using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace WXB;

[AddComponentMenu("UI/SymbolText")]
[RequireComponent(typeof(RectTransform))]
public class SymbolText : Text, FGANGLLJFLN
{
	private static List<SymbolText> AHDPMBENOHB;

	public static HashSet<SymbolText> ActiveList;

	private static FIELNDEOJKJ AIIKIPLKECB;

	[NonSerialized]
	protected LinkedList<IIHFENCJAGM> GONMEHODAOP = new LinkedList<IIHFENCJAGM>();

	[SerializeField]
	internal float wordSpacing = -1f;

	public static Func<Font, float> WorldSpacingByFont;

	[SerializeField]
	private string m_SegmentElement = "Empty";

	protected bool KCIDFJMDBCL;

	protected bool KCDKKJGJMOP;

	protected bool GNHPGAOAPGO;

	[SerializeField]
	private int m_MinLineHeight = 10;

	[SerializeField]
	private CKCADBKLFPD m_LineAlignment = CKCADBKLFPD.Bottom;

	private DFFIGFFNPIC KPCMOAPMKAF;

	public List<NIHBKMJAKPI> mLines = new List<NIHBKMJAKPI>();

	[SerializeField]
	private bool m_isCheckFontY;

	private SymbolTextGroupRoot JINEOBGPDKM;

	private ILBDMBKPNMG EAGOJHJPOAB = new ILBDMBKPNMG();

	protected static List<IIHFENCJAGM> FIPOPFMHMLB;

	[CompilerGenerated]
	private Func<DMJKHOEKMKG, LMGHDNDMFCE> PGJHPEBEFDL__BackingField;

	private Vector2 HHJDAKFPBEJ = new Vector2(-1000f, -1000f);

	private List<DAAJIIMIKPN> MCAFKIDLCJB = new List<DAAJIIMIKPN>();

	public static Mesh OBDPHKMCGED => Graphic.workerMesh;

	protected FIELNDEOJKJ IDHIIDONIOL => AIIKIPLKECB;

	public int LGPAJACHNAB
	{
		get
		{
			int num = 0;
			foreach (DFFIGFFNPIC.DFFIIHKLOJI item in JLPMIMFLNNN.DNKHHNJPBIO)
			{
				if (item != null && item.NMHIDLMLBHE is CPHJAFAIBON)
				{
					num++;
				}
			}
			return num;
		}
	}

	public override string EFAOABPGIJN
	{
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(m_Text))
				{
					m_Text = "";
					SetVerticesDirty();
					EJNFPIPKOCA();
				}
			}
			else if (m_Text != value)
			{
				m_Text = value;
				SetVerticesDirty();
				SetLayoutDirty();
				EJNFPIPKOCA();
			}
		}
	}

	public AJIEJDBINKM BFJLIJLCNDM => (AJIEJDBINKM)alignment;

	public int NCJCNHICCCB
	{
		get
		{
			return m_MinLineHeight;
		}
		set
		{
			if (m_MinLineHeight != value)
			{
				m_MinLineHeight = value;
				SetAllDirty();
			}
		}
	}

	public CKCADBKLFPD OCFDEGFMFBN
	{
		get
		{
			return m_LineAlignment;
		}
		set
		{
			if (m_LineAlignment != value)
			{
				m_LineAlignment = value;
				SetAllDirty();
			}
		}
	}

	public DFFIGFFNPIC JLPMIMFLNNN
	{
		get
		{
			if (KPCMOAPMKAF == null)
			{
				KPCMOAPMKAF = new DFFIGFFNPIC(this);
			}
			return KPCMOAPMKAF;
		}
	}

	public bool DHIPLELFAKJ
	{
		get
		{
			return m_isCheckFontY;
		}
		set
		{
			if (m_isCheckFontY != value)
			{
				m_isCheckFontY = value;
				SetVerticesDirty();
			}
		}
	}

	public override float FDPBPPNLIOM
	{
		get
		{
			FCJALFIHGLB();
			return JMMEJFEOOIE() / pixelsPerUnit;
		}
	}

	public override float IKKKEBJPIPO
	{
		get
		{
			FCJALFIHGLB();
			return JKDFEMFMAAD();
		}
	}

	public ILBDMBKPNMG OMGCMPMJPAC => EAGOJHJPOAB;

	public DBIANFOEHMN EFMILNNJGHC
	{
		get
		{
			if (string.IsNullOrEmpty(m_SegmentElement))
			{
				return null;
			}
			return DJBLJHDDCAJ.GMBACJEEACH(m_SegmentElement);
		}
	}

	public Func<DMJKHOEKMKG, LMGHDNDMFCE> OBIOCJOMPKC
	{
		[CompilerGenerated]
		get
		{
			return PGJHPEBEFDL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PGJHPEBEFDL__BackingField = value;
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (IIHFENCJAGM item in GONMEHODAOP)
		{
			MHIJPGMPHFG(item);
		}
		GONMEHODAOP.Clear();
		DHGBFLBHKGB();
	}

	protected void DHGBFLBHKGB()
	{
		MCAFKIDLCJB.ForEach((DAAJIIMIKPN d) =>
		{
			if (d != null)
			{
				ADJLBABJODD.GBCNPCHKCBF(d);
			}
		});
		MCAFKIDLCJB.Clear();
	}

	static SymbolText()
	{
		AHDPMBENOHB = new List<SymbolText>();
		ActiveList = new HashSet<SymbolText>();
		AIIKIPLKECB = new FIELNDEOJKJ();
		WorldSpacingByFont = null;
		FIPOPFMHMLB = new List<IIHFENCJAGM>();
		Font.textureRebuilt += KMMGAJMHCCO;
	}

	public void APNLEDLGPGN()
	{
		JLPMIMFLNNN.GCOIBHGFMOC();
		mLines.Clear();
		float num = rectTransform.rect.width;
		if (num <= 0f)
		{
			num = 10f;
		}
		EAGOJHJPOAB.NIJCKENBIHJ();
		foreach (IIHFENCJAGM item in GONMEHODAOP)
		{
			if (item is GAMMNOIDJAP)
			{
				GAMMNOIDJAP gAMMNOIDJAP = item as GAMMNOIDJAP;
				EAGOJHJPOAB.LDLOOKIHCMO(gAMMNOIDJAP.ODKMBEEDKME);
			}
		}
		mLines.Add(new NIHBKMJAKPI(Vector2.zero));
		Vector2 FCAMGODHEKP = Vector2.zero;
		float mGKACLJINJA = pixelsPerUnit;
		foreach (IIHFENCJAGM item2 in GONMEHODAOP)
		{
			item2.IPPLJAEKFGE(ref FCAMGODHEKP, mLines, num, mGKACLJINJA);
		}
		for (int i = 0; i < mLines.Count; i++)
		{
			mLines.get_Item(i).JNMGEKPDOCF = Mathf.Max(mLines.get_Item(i).JNMGEKPDOCF, m_MinLineHeight);
		}
	}

	public override void SetLayoutDirty()
	{
		base.SetLayoutDirty();
		SetMaterialDirty();
		AOMLDOEEHOM();
		GNHPGAOAPGO = true;
	}

	protected override void OnDestroy()
	{
		if (KPCMOAPMKAF != null)
		{
			KPCMOAPMKAF.GCOIBHGFMOC();
		}
		DHGBFLBHKGB();
		base.OnDestroy();
		NIJCKENBIHJ();
	}

	private static void KMMGAJMHCCO(Font PPOHPBNCOJC)
	{
		if (AHDPMBENOHB.Count != 0)
		{
			return;
		}
		foreach (SymbolText active in ActiveList)
		{
			if (!(active == null) && !(active.font == PPOHPBNCOJC) && active.BEPHMHJPONB(PPOHPBNCOJC))
			{
				AHDPMBENOHB.Add(active);
			}
		}
		int count = AHDPMBENOHB.Count;
		for (int i = 0; i < count; i++)
		{
			AHDPMBENOHB.get_Item(i).HOOAMLGMJKM();
		}
		AHDPMBENOHB.Clear();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (JINEOBGPDKM == null)
		{
			JINEOBGPDKM = GetComponentInParent<SymbolTextGroupRoot>();
		}
		if (JINEOBGPDKM != null)
		{
			JINEOBGPDKM.LDLOOKIHCMO(this);
		}
		ActiveList.Add(this);
	}

	public void HIMNJJIPJEK()
	{
		int childCount = rectTransform.childCount;
		List<Component> list = global::HEBADPJFAAP<Component>.GMBACJEEACH();
		for (int i = 0; i < childCount; i++)
		{
			DAAJIIMIKPN component;
			if ((component = rectTransform.GetChild(i).GetComponent<DAAJIIMIKPN>()) != null)
			{
				list.Add(component as Component);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			CKPHOEBPNLN.BGEOHDGJPOC(list.get_Item(j).gameObject);
		}
		global::HEBADPJFAAP<Component>.GCOIBHGFMOC(list);
	}

	private void EAAEKNONIBH()
	{
		if (pixelsPerUnit <= 0f)
		{
			return;
		}
		DHGBFLBHKGB();
		JLPMIMFLNNN.GCOIBHGFMOC();
		float x = rectTransform.rect.size.x;
		if (!(x <= 0f))
		{
			float MDLJCPCEJCM = 0f;
			uint LCPDOKBEDEK = 0u;
			for (LinkedListNode<IIHFENCJAGM> linkedListNode = GONMEHODAOP.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				linkedListNode.Value.DILPHDJAIMG(x, JLPMIMFLNNN, ref MDLJCPCEJCM, ref LCPDOKBEDEK, mLines, 0f, 0f);
			}
			JINEOBGPDKM?.OnHrefChangedDelegate();
		}
	}

	public override void Rebuild(CanvasUpdate OHLLHOPBMBI)
	{
		if (!canvasRenderer.cull && !(pixelsPerUnit >= 10f) && OHLLHOPBMBI == CanvasUpdate.PreRender)
		{
			FCJALFIHGLB();
			base.Rebuild(OHLLHOPBMBI);
		}
	}

	protected FIELNDEOJKJ.PALLJGMOBIP IFLCPLKFJFF()
	{
		FIELNDEOJKJ.PALLJGMOBIP result = new FIELNDEOJKJ.PALLJGMOBIP
		{
			BFJLIJLCNDM = AJIEJDBINKM.Null,
			MHKLKGLANFF = font,
			CMOOPCGNONF = fontStyle,
			JANPGDKKKIN = fontSize,
			MMDKNPEHOJJ = color,
			OJMBNIEPHOE = false,
			CBONCODIJLB = false,
			CLMJDFBEBED = false,
			LDDALIAFBCE = 320,
			OCFDEGFMFBN = OCFDEGFMFBN
		};
		BaseMeshEffect component = GetComponent<BaseMeshEffect>();
		if (component != null)
		{
			if (component is Outline)
			{
				Outline outline = component as Outline;
				result.OMDPMFDBGBO = CLGGIBJLNAJ.Outline;
				result.HCCFOHFCGHI = outline.effectColor;
				result.KOGNPAGPIFG = outline.effectDistance;
			}
			else if (component is Shadow)
			{
				Shadow shadow = component as Shadow;
				result.OMDPMFDBGBO = CLGGIBJLNAJ.Shadow;
				result.HCCFOHFCGHI = shadow.effectColor;
				result.KOGNPAGPIFG = shadow.effectDistance;
			}
			else
			{
				result.OMDPMFDBGBO = CLGGIBJLNAJ.Null;
			}
		}
		else
		{
			result.OMDPMFDBGBO = CLGGIBJLNAJ.Null;
		}
		return result;
	}

	public void PNHEEMFLIBF()
	{
		NIJCKENBIHJ();
		FIPOPFMHMLB.Clear();
		IDHIIDONIOL.PHLAAPBMOEI(this, text, IFLCPLKFJFF(), FIPOPFMHMLB, OBIOCJOMPKC);
		FIPOPFMHMLB.ForEach((IIHFENCJAGM AFDHMAGKNFB) =>
		{
			GONMEHODAOP.AddLast(AFDHMAGKNFB);
		});
		FIPOPFMHMLB.Clear();
	}

	public override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		SetMaterialDirty();
	}

	public override void SetClipRect(Rect JDNGIDONNBB, bool PFLKAJKPOMF)
	{
		base.SetClipRect(JDNGIDONNBB, PFLKAJKPOMF);
		if (!IsActive() || MCAFKIDLCJB.Count == 0)
		{
			return;
		}
		foreach (DAAJIIMIKPN item in MCAFKIDLCJB)
		{
			item.CLCJHIAAIOG(JDNGIDONNBB, PFLKAJKPOMF);
		}
	}

	public void HOOAMLGMJKM()
	{
		if ((bool)this && !m_DisableFontTextureRebuiltCallback && IsActive())
		{
			if (CanvasUpdateRegistry.IsRebuildingGraphics() || CanvasUpdateRegistry.IsRebuildingLayout())
			{
				UpdateGeometry();
			}
			else
			{
				SetAllDirty();
			}
		}
	}

	public float JKDFEMFMAAD()
	{
		float num = 0f;
		for (int i = 0; i < mLines.Count; i++)
		{
			num += mLines.get_Item(i).JNMGEKPDOCF;
		}
		return num;
	}

	public bool AACECAOIBIC(int CHMMJHLJCGN, ref Rect ODKMBEEDKME)
	{
		DFFIGFFNPIC.DFFIIHKLOJI dFFIIHKLOJI = null;
		int num = 0;
		foreach (DFFIGFFNPIC.DFFIIHKLOJI item in JLPMIMFLNNN.DNKHHNJPBIO)
		{
			if (item != null && item.NMHIDLMLBHE is CPHJAFAIBON)
			{
				if (num == CHMMJHLJCGN)
				{
					dFFIIHKLOJI = item;
					break;
				}
				num++;
			}
		}
		if (dFFIIHKLOJI != null)
		{
			ODKMBEEDKME = GAFJOHPFLNK(dFFIIHKLOJI);
			return true;
		}
		return false;
	}

	protected virtual void EJNFPIPKOCA()
	{
		KCIDFJMDBCL = true;
		KCDKKJGJMOP = true;
		SetMaterialDirty();
		DHGBFLBHKGB();
		if (isActiveAndEnabled)
		{
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
		}
	}

	private void FCJALFIHGLB()
	{
		if (KCIDFJMDBCL)
		{
			PNHEEMFLIBF();
			KCIDFJMDBCL = false;
			APNLEDLGPGN();
			GNHPGAOAPGO = false;
			EAAEKNONIBH();
			KCDKKJGJMOP = false;
		}
		if (GNHPGAOAPGO)
		{
			APNLEDLGPGN();
			GNHPGAOAPGO = false;
			EAAEKNONIBH();
			KCDKKJGJMOP = false;
		}
		if (KCDKKJGJMOP)
		{
			EAAEKNONIBH();
			KCDKKJGJMOP = false;
		}
	}

	public override void SetAllDirty()
	{
		base.SetAllDirty();
		EJNFPIPKOCA();
	}

	protected override void OnRectTransformDimensionsChange()
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		if (CanvasUpdateRegistry.IsRebuildingLayout())
		{
			if (!(HHJDAKFPBEJ == rectTransform.rect.size))
			{
				SetLayoutDirty();
			}
			return;
		}
		if (HHJDAKFPBEJ != rectTransform.rect.size)
		{
			SetVerticesDirty();
		}
		SetLayoutDirty();
	}

	protected override void Awake()
	{
		KPCMOAPMKAF = new DFFIGFFNPIC(this);
		base.Awake();
		KCIDFJMDBCL = true;
		KCDKKJGJMOP = true;
		HIMNJJIPJEK();
	}

	public DAAJIIMIKPN BCFIMLKEHKI(LHMINFJNPFI PAPJDGEPNMB, long JJHIEGJDPCP, Action<DAAJIIMIKPN, object> CCDLNINDFCO, object PDHMIFOADMN = null)
	{
		for (int i = 0; i < MCAFKIDLCJB.Count; i++)
		{
			DAAJIIMIKPN dAAJIIMIKPN = MCAFKIDLCJB.get_Item(i);
			if (dAAJIIMIKPN.PAPJDGEPNMB == PAPJDGEPNMB && dAAJIIMIKPN.JJHIEGJDPCP == JJHIEGJDPCP)
			{
				return MCAFKIDLCJB.get_Item(i);
			}
		}
		DAAJIIMIKPN dAAJIIMIKPN2 = ADJLBABJODD.CPHAJOBJLKL(gameObject, PAPJDGEPNMB);
		dAAJIIMIKPN2.JJHIEGJDPCP = JJHIEGJDPCP;
		MCAFKIDLCJB.Add(dAAJIIMIKPN2);
		CCDLNINDFCO(dAAJIIMIKPN2, PDHMIFOADMN);
		return dAAJIIMIKPN2;
	}

	public float JMMEJFEOOIE()
	{
		float num = 0f;
		float num2 = 0f;
		LinkedListNode<IIHFENCJAGM> linkedListNode = GONMEHODAOP.First;
		while (linkedListNode != null)
		{
			IIHFENCJAGM value = linkedListNode.Value;
			linkedListNode = linkedListNode.Next;
			num += value.IBBEGEDOOMP();
			if (value.EFHNDKHKEBN())
			{
				if (num2 < num)
				{
					num2 = num;
				}
				num = 0f;
			}
			value = null;
		}
		if (num2 < num)
		{
			num2 = num;
		}
		return num2;
	}

	public void JKMMHMNKEEP(SymbolTextGroupRoot IIHMKDNGOAA)
	{
		if (JINEOBGPDKM == null)
		{
			JINEOBGPDKM = GetComponentInParent<SymbolTextGroupRoot>();
			if (IIHMKDNGOAA != JINEOBGPDKM)
			{
				IIHMKDNGOAA.BPHECINOEEH(this, HLMFEMPKOEP: false);
			}
		}
	}

	private Rect GAFJOHPFLNK(DFFIGFFNPIC.DFFIIHKLOJI NMHIDLMLBHE)
	{
		return NMHIDLMLBHE?.ODKMBEEDKME ?? default(Rect);
	}

	protected void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		for (int i = 0; i < MCAFKIDLCJB.Count; i++)
		{
			MCAFKIDLCJB.get_Item(i).GKBDMBHOAFP(deltaTime);
		}
	}

	public CPHJAFAIBON LOJPFABDOCH(int CHMMJHLJCGN)
	{
		int num = 0;
		foreach (DFFIGFFNPIC.DFFIIHKLOJI item in JLPMIMFLNNN.DNKHHNJPBIO)
		{
			if (item != null && item.NMHIDLMLBHE is CPHJAFAIBON result)
			{
				if (num == CHMMJHLJCGN)
				{
					return result;
				}
				num++;
			}
		}
		return null;
	}

	[CompilerGenerated]
	private void NIOJPCLBPIJ(IIHFENCJAGM AFDHMAGKNFB)
	{
		GONMEHODAOP.AddLast(AFDHMAGKNFB);
	}

	public void AOMLDOEEHOM()
	{
		DHGBFLBHKGB();
		SetVerticesDirty();
		SetMaterialDirty();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		DHGBFLBHKGB();
		if (JINEOBGPDKM != null)
		{
			JINEOBGPDKM.BPHECINOEEH(this);
		}
		ActiveList.Remove(this);
	}

	public bool BEPHMHJPONB(Font PPOHPBNCOJC)
	{
		foreach (IIHFENCJAGM item in GONMEHODAOP)
		{
			if (item is MJMJMNBGDBI && ((MJMJMNBGDBI)item).LKNGCMLKGGK == PPOHPBNCOJC)
			{
				return true;
			}
		}
		return false;
	}

	private float OBFGECPBIFO(Font MHKLKGLANFF)
	{
		if (wordSpacing == -1f && WorldSpacingByFont != null)
		{
			return WorldSpacingByFont(MHKLKGLANFF);
		}
		return wordSpacing;
	}

	float FGANGLLJFLN.NNFLBGMNAPL(Font MHKLKGLANFF)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OBFGECPBIFO
		return this.OBFGECPBIFO(MHKLKGLANFF);
	}

	protected override void UpdateGeometry()
	{
		VertexHelper vertexHelper = CKPHOEBPNLN.JJDLGHJLFBJ;
		if (rectTransform != null && rectTransform.rect.width >= 0f && rectTransform.rect.height >= 0f && !JLPMIMFLNNN.JCKLKPMBLED)
		{
			Rect rect = rectTransform.rect;
			Vector2 vector = new Vector2((0f - rectTransform.pivot.x) * rect.width, rectTransform.pivot.y * rect.height);
			float num = JKDFEMFMAAD();
			Vector2 zero = Vector2.zero;
			switch (alignment)
			{
			case TextAnchor.MiddleLeft:
			case TextAnchor.MiddleCenter:
			case TextAnchor.MiddleRight:
				zero.y = (rect.height - num) / 2f;
				break;
			default:
				zero.y = rect.height - num;
				break;
			case TextAnchor.UpperLeft:
			case TextAnchor.UpperCenter:
			case TextAnchor.UpperRight:
				break;
			}
			zero.x += vector.x;
			zero.y += vector.y;
			vertexHelper.Clear();
			float mGKACLJINJA = pixelsPerUnit;
			m_DisableFontTextureRebuiltCallback = true;
			if (alignByGeometry)
			{
				vector = Vector2.zero;
				KPCMOAPMKAF.ANPDABLKCIB(ref vector, mGKACLJINJA, mLines.get_Item(0).JNMGEKPDOCF);
				zero -= vector;
			}
			for (int i = 0; i < mLines.Count; i++)
			{
				mLines.get_Item(i).GBOCHNIMIFF = float.MaxValue;
				mLines.get_Item(i).KNANNLAAHBJ = float.MinValue;
			}
			KPCMOAPMKAF.NFDIALHDKIK(mGKACLJINJA);
			KPCMOAPMKAF.MNCDGGGKNPH(vertexHelper, rect, zero, mGKACLJINJA, Graphic.workerMesh, material);
			m_DisableFontTextureRebuiltCallback = false;
			HHJDAKFPBEJ = rectTransform.rect.size;
		}
		else
		{
			vertexHelper.Clear();
			canvasRenderer.Clear();
			HHJDAKFPBEJ = Vector2.zero;
		}
	}

	protected static void MHIJPGMPHFG(IIHFENCJAGM NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE == null)
		{
			Debug.LogErrorFormat("FreeNode error! node == null");
			return;
		}
		NMHIDLMLBHE.GCOIBHGFMOC();
		NMHIDLMLBHE = null;
	}

	public static void HCPODHDHPEG(Font PPOHPBNCOJC)
	{
		foreach (SymbolText active in ActiveList)
		{
			if (active.wordSpacing == -1f && active.BEPHMHJPONB(PPOHPBNCOJC))
			{
				active.SetAllDirty();
			}
		}
	}

	protected override void UpdateMaterial()
	{
		if (!IsActive() || MCAFKIDLCJB.Count == 0)
		{
			return;
		}
		List<Component> list = global::HEBADPJFAAP<Component>.GMBACJEEACH();
		GetComponents(typeof(IMaterialModifier), list);
		for (int i = 0; i < MCAFKIDLCJB.Count; i++)
		{
			DAAJIIMIKPN dAAJIIMIKPN = MCAFKIDLCJB.get_Item(i);
			if (dAAJIIMIKPN.LDOHCJGIJIK == null)
			{
				dAAJIIMIKPN.LDOHCJGIJIK = this.material;
			}
			Material material = dAAJIIMIKPN.LDOHCJGIJIK;
			for (int j = 0; j < list.Count; j++)
			{
				material = (list.get_Item(j) as IMaterialModifier).GetModifiedMaterial(material);
			}
			dAAJIIMIKPN.FPIHNPKDHGP(material);
		}
		global::HEBADPJFAAP<Component>.GCOIBHGFMOC(list);
	}
}
