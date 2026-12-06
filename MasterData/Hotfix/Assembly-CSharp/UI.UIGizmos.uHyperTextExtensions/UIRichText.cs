using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.UIGizmos.uHyperTextExtensions;

[DisallowMultipleComponent]
public class UIRichText : Text, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
	public class ANHGGBGJHAL
	{
		public int INLLLLLKLDA;

		public int BCNKIMADGBP;

		public string NDLPGCBHKBJ;

		public float FGCMPAFPBJP;

		public float KLCPEBDGJAM;

		public Vector3 HIBJHKBGELE;

		public ANHGGBGJHAL()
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

	private class EMGCJOCBMNH
	{
		public int INLLLLLKLDA;

		public int BCNKIMADGBP;

		public string LOFOELMBDBM;

		public string BBKGKIFPFEJ;

		public List<Rect> IKMMIINHKJK = new List<Rect>();
	}

	private UIRichTextGroupRoot JINEOBGPDKM;

	private Dictionary<int, Vector2> AAMLBLEDOND = new Dictionary<int, Vector2>();

	private List<MatchCollection> LBAGEDKDDBK = new List<MatchCollection>();

	private List<ANHGGBGJHAL> HJAAAHNCJBK = new List<ANHGGBGJHAL>();

	private bool LOJPBJOAEFA;

	private List<int> COJEHPNOHAD = new List<int>();

	private static readonly Regex CJFKOBBBIKM = new Regex("<quad name=(.+?) width=(\\d*\\.?\\d+%?) height=(\\d*\\.?\\d+%?)/>", RegexOptions.Singleline);

	private static readonly Regex NMEDDDPAAFA = new Regex("(<color=.*?>)(.*?)(</color>)", RegexOptions.IgnoreCase);

	private static readonly Regex LCKMMDCPHPB = new Regex("(<b>)(.*?)(</b>)", RegexOptions.IgnoreCase);

	private static readonly Regex DDPOJEHFDBH = new Regex("(<i>)(.*?)(</i>)", RegexOptions.IgnoreCase);

	private static readonly Regex DHKEJEBFKPD = new Regex("(<size=.*?>)(.*?)(</size>)", RegexOptions.IgnoreCase);

	private static readonly Regex ABLHOCDFBCF = new Regex("\\n");

	private static readonly Regex FEHEDIINGGC = new Regex(" ");

	[NonSerialized]
	private ACICOKFFIJG BONFJOENLPC = new ACICOKFFIJG();

	private string MHEBLGLLOEK;

	public bool HrefWork = true;

	public bool HrefWork_Color = true;

	public float underlinecull = 0.2f;

	private static Vector3[] JOEDFPFAGAL = new Vector3[4];

	private static UIVertex[] CEDHAKKIMPN = new UIVertex[4];

	[SerializeField]
	private float m_underlineOffset = -10f;

	private readonly List<EMGCJOCBMNH> PCDELFANAML = new List<EMGCJOCBMNH>();

	private static readonly StringBuilder FJAHAEIIKME = new StringBuilder();

	private static readonly Regex DACDLHDOFFB = new Regex("<(keyword|url)=([^>]+)>(.*?)</\\1>", RegexOptions.Singleline);

	public Action<string, PointerEventData> onRichTextClick;

	public bool IsShowFloatingDialog = true;

	public KOOODOBOGBA.OFPKOLFGBEM GroupType = KOOODOBOGBA.OFPKOLFGBEM.Default;

	public FPIOHMIHDHC HyperlinkDataType;

	private int DLPGHDGKKAH;

	private int MGBCBBFLGOP = -1;

	private int BGKNGEKOPHD = -1;

	private PointerEventData BHPCLGFBPDD;

	private List<string> MJDGMDJEJCG = new List<string>();

	public UIRichTextGroupRoot JBGCGKHEGDH => JINEOBGPDKM;

	public ACICOKFFIJG MCLGCBHPCCE => BONFJOENLPC;

	public override string EFAOABPGIJN
	{
		set
		{
			base.text = value;
			NFABACPIAFL();
		}
	}

	public int LGPAJACHNAB => PCDELFANAML.Count;

	private int KNGEKKEDDAE
	{
		get
		{
			return BGKNGEKOPHD;
		}
		set
		{
			BGKNGEKOPHD = value;
		}
	}

	private PointerEventData LBOJDPGAFCH
	{
		get
		{
			return BHPCLGFBPDD;
		}
		set
		{
			BHPCLGFBPDD = value;
		}
	}

	public override float FDPBPPNLIOM
	{
		get
		{
			TextGenerationSettings generationSettings = GetGenerationSettings(Vector2.zero);
			return cachedTextGeneratorForLayout.GetPreferredWidth(MHEBLGLLOEK, generationSettings) / pixelsPerUnit;
		}
	}

	public override float IKKKEBJPIPO
	{
		get
		{
			TextGenerationSettings generationSettings = GetGenerationSettings(new Vector2(rectTransform.rect.size.x, 0f));
			return cachedTextGeneratorForLayout.GetPreferredHeight(MHEBLGLLOEK, generationSettings) / pixelsPerUnit;
		}
	}

	private void DIAOCBNCOLB(PointerEventData IKDKPBFGCLO)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			List<Rect> iKMMIINHKJK = item.IKMMIINHKJK;
			for (int i = 0; i < iKMMIINHKJK.Count; i++)
			{
				if (!iKMMIINHKJK.get_Item(i).Contains(localPoint))
				{
					continue;
				}
				if (item.BBKGKIFPFEJ == "url")
				{
					try
					{
						Application.OpenURL(item.LOFOELMBDBM);
						return;
					}
					catch (Exception ex)
					{
						Debug.LogError("打开URL失败: " + item.LOFOELMBDBM + ", 错误: " + ex.Message);
						return;
					}
				}
				MNNIEEPKAOI.ICNGDIJOFHK bLBAOLKJKLI = new MNNIEEPKAOI.ICNGDIJOFHK
				{
					NBOGCAGPHDJ = this,
					NKHAGOGMOFE = item.LOFOELMBDBM,
					GEPIDPABBHJ = HyperlinkDataType,
					LBOJDPGAFCH = IKDKPBFGCLO,
					KLHFEKGGHDN = iKMMIINHKJK.get_Item(i),
					PGPKOMJJPLB = item.BBKGKIFPFEJ
				};
				if (IsShowFloatingDialog)
				{
					Singleton<NBADOACPLGH>.Instance.MKHHAAMADHL(bLBAOLKJKLI, GroupType);
				}
				if (onRichTextClick != null)
				{
					onRichTextClick(item.LOFOELMBDBM, IKDKPBFGCLO);
				}
				return;
			}
		}
		if (onRichTextClick != null)
		{
			onRichTextClick("", IKDKPBFGCLO);
		}
	}

	private bool GBGBDEPACHJ()
	{
		if (KNGEKKEDDAE != MGBCBBFLGOP)
		{
			NFABACPIAFL();
			MGBCBBFLGOP = KNGEKKEDDAE;
			return true;
		}
		return false;
	}

	public void NFABACPIAFL()
	{
		DLPGHDGKKAH = 3;
	}

	private void FOOKNJKPOJE()
	{
		if (LBOJDPGAFCH == null || PCDELFANAML.Count == 0)
		{
			if (MCLGCBHPCCE.DOPNDNCHIAB)
			{
				NIDLGMADGPG();
			}
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, LBOJDPGAFCH.position, LBOJDPGAFCH.enterEventCamera, out var localPoint);
		Rect rect = default;
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			List<Rect> iKMMIINHKJK = item.IKMMIINHKJK;
			for (int i = 0; i < iKMMIINHKJK.Count; i++)
			{
				if (iKMMIINHKJK.get_Item(i).Contains(localPoint))
				{
					rect = iKMMIINHKJK.get_Item(i);
				}
			}
		}
		if (rect == default(Rect))
		{
			Singleton<NBADOACPLGH>.Instance.AJLKBBEGDIH();
		}
		else
		{
			Singleton<NBADOACPLGH>.Instance.CGNKKJKGCNG(this, rect);
		}
	}

	public void DBINALOGIDH()
	{
		NFABACPIAFL();
		KNGEKKEDDAE = -1;
		Singleton<NBADOACPLGH>.Instance.AJLKBBEGDIH();
	}

	public void BDAPIBLHKGO()
	{
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			if (!MJDGMDJEJCG.Contains(item.LOFOELMBDBM))
			{
				MJDGMDJEJCG.Add(item.LOFOELMBDBM);
			}
		}
		SetAllDirty();
	}

	public List<Rect> HCEINCDMPKO(string IHCHOJFOAAJ)
	{
		if (string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			return HCEINCDMPKO();
		}
		List<Rect> list = new List<Rect>();
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			if (item.LOFOELMBDBM == IHCHOJFOAAJ)
			{
				list.AddRange(item.IKMMIINHKJK);
				return list;
			}
		}
		return null;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		DIAOCBNCOLB(IKDKPBFGCLO);
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
	}

	protected void JGMHAAHNHEM()
	{
		MHEBLGLLOEK = JNKIEDCDGHE();
		if (JINEOBGPDKM != null)
		{
			JINEOBGPDKM.JOAGKMDEIAK(this);
		}
		COJEHPNOHAD.Clear();
		HJAAAHNCJBK.Clear();
		if (MHEBLGLLOEK.IndexOf("<quad name=") == -1)
		{
			return;
		}
		HJAAAHNCJBK.Clear();
		LBAGEDKDDBK.Clear();
		LBAGEDKDDBK.Add(NMEDDDPAAFA.Matches(text));
		LBAGEDKDDBK.Add(LCKMMDCPHPB.Matches(text));
		LBAGEDKDDBK.Add(DDPOJEHFDBH.Matches(text));
		LBAGEDKDDBK.Add(DHKEJEBFKPD.Matches(text));
		LBAGEDKDDBK.Add(DACDLHDOFFB.Matches(MHEBLGLLOEK));
		MatchCollection matchCollection = CJFKOBBBIKM.Matches(MHEBLGLLOEK);
		MatchCollection matchCollection2 = ABLHOCDFBCF.Matches(MHEBLGLLOEK);
		MatchCollection matchCollection3 = FEHEDIINGGC.Matches(MHEBLGLLOEK);
		int num = 0;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int num5 = 0;
		foreach (Match item2 in matchCollection)
		{
			foreach (MatchCollection item3 in LBAGEDKDDBK)
			{
				foreach (Match item4 in item3)
				{
					if (item4.Index < item2.Index && item4.Index > num4)
					{
						num4 = item4.Index;
						if (item4.Groups.get_Item(1).Index < item2.Index)
						{
							num += item4.Groups.get_Item(1).Length;
						}
						if (item4.Groups.get_Item(3).Index < item2.Index)
						{
							num += item4.Groups.get_Item(3).Length;
						}
					}
				}
			}
			foreach (Match item5 in matchCollection2)
			{
				if (item5.Index < item2.Index && item5.Index > num2)
				{
					num2 = item5.Index;
					num++;
				}
			}
			foreach (Match item6 in matchCollection3)
			{
				if (item6.Index < item2.Index && item6.Index > num3)
				{
					num3 = item6.Index;
					num++;
				}
			}
			int item = Mathf.Max(0, item2.Index - num + FEHEDIINGGC.Matches(item2.Groups.get_Item(0).Value).Count * num5) * 4 + 3;
			num5++;
			COJEHPNOHAD.Add(item);
			num += item2.Length;
		}
	}

	public Rect AOLKCOOPDGE()
	{
		if (PCDELFANAML.Count > MCLGCBHPCCE.PPJAOBFGOMO && PCDELFANAML.get_Item(MCLGCBHPCCE.PPJAOBFGOMO).IKMMIINHKJK.Count > 0)
		{
			return GAFJOHPFLNK(MCLGCBHPCCE.PPJAOBFGOMO);
		}
		return default;
	}

	protected string JNKIEDCDGHE()
	{
		PCDELFANAML.Clear();
		if (text.IndexOf("<keyword=") == -1 && text.IndexOf("<url=") == -1)
		{
			return text;
		}
		HJAAAHNCJBK.Clear();
		LBAGEDKDDBK.Clear();
		LBAGEDKDDBK.Add(NMEDDDPAAFA.Matches(text));
		LBAGEDKDDBK.Add(LCKMMDCPHPB.Matches(text));
		LBAGEDKDDBK.Add(DDPOJEHFDBH.Matches(text));
		LBAGEDKDDBK.Add(DHKEJEBFKPD.Matches(text));
		MatchCollection matchCollection = ABLHOCDFBCF.Matches(text);
		MatchCollection matchCollection2 = FEHEDIINGGC.Matches(text);
		MatchCollection matchCollection3 = CJFKOBBBIKM.Matches(text);
		FJAHAEIIKME.Length = 0;
		int num = 0;
		MatchCollection matchCollection4 = DACDLHDOFFB.Matches(text);
		bool flag = false;
		foreach (Match item in matchCollection4)
		{
			int num2 = 0;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			int num6 = -1;
			foreach (MatchCollection item2 in LBAGEDKDDBK)
			{
				foreach (Match item3 in item2)
				{
					if (item3.Index < item.Index && item3.Index > num5)
					{
						num5 = item3.Index;
						if (item3.Groups.get_Item(1).Index < item.Index)
						{
							num2 += item3.Groups.get_Item(1).Length;
						}
						if (item3.Groups.get_Item(3).Index < item.Index)
						{
							num2 += item3.Groups.get_Item(3).Length;
						}
					}
				}
			}
			foreach (Match item4 in matchCollection)
			{
				if (item4.Index < item.Index && item4.Index > num3)
				{
					num3 = item4.Index;
					num2++;
				}
			}
			foreach (Match item5 in matchCollection2)
			{
				if (item5.Index < item.Index && item5.Index > num4)
				{
					num4 = item5.Index;
					num2++;
				}
			}
			foreach (Match item6 in matchCollection3)
			{
				if (item6.Index < item.Index && item6.Index > num6)
				{
					num6 = item6.Index;
					num2 += item6.Length - 4;
				}
			}
			FJAHAEIIKME.Append(text.Substring(num, item.Index - num));
			string value = item.Groups.get_Item(1).Value;
			string value2 = item.Groups.get_Item(2).Value;
			string value3 = item.Groups.get_Item(3).Value;
			int num7 = Mathf.Max(0, (FJAHAEIIKME.Length - num2) * 4);
			int num8 = Mathf.Max(0, (FJAHAEIIKME.Length + value3.Length - num2 - FEHEDIINGGC.Matches(value3).Count - 1) * 4 + 3);
			if (num7 != num8)
			{
				EMGCJOCBMNH eMGCJOCBMNH = new EMGCJOCBMNH
				{
					INLLLLLKLDA = num7,
					BCNKIMADGBP = num8,
					LOFOELMBDBM = value2,
					BBKGKIFPFEJ = value
				};
				PCDELFANAML.Add(eMGCJOCBMNH);
				if (!flag && eMGCJOCBMNH.INLLLLLKLDA == KNGEKKEDDAE)
				{
					flag = true;
				}
			}
			FJAHAEIIKME.Append(value3);
			num = item.Index + item.Length;
		}
		FJAHAEIIKME.Append(text.Substring(num, text.Length - num));
		FJAHAEIIKME.Append("<color=#3487e0>");
		if (HrefWork && PCDELFANAML.Count > 0)
		{
			FJAHAEIIKME.Append("_");
		}
		FJAHAEIIKME.Append("</color>");
		return FJAHAEIIKME.ToString();
	}

	public void ECFJIGDLCKK(ref List<int> JPFCMHEDDEJ)
	{
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			if (int.TryParse(item.LOFOELMBDBM, out var result))
			{
				JPFCMHEDDEJ.Add(result);
			}
		}
	}

	private void GGMDJMDOAGG()
	{
		KNGEKKEDDAE = -1;
		if (LBOJDPGAFCH == null || PCDELFANAML.Count == 0)
		{
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, LBOJDPGAFCH.position, LBOJDPGAFCH.enterEventCamera, out var localPoint);
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			List<Rect> iKMMIINHKJK = item.IKMMIINHKJK;
			for (int i = 0; i < iKMMIINHKJK.Count; i++)
			{
				if (iKMMIINHKJK.get_Item(i).Contains(localPoint))
				{
					KNGEKKEDDAE = item.INLLLLLKLDA;
					if (GBGBDEPACHJ())
					{
						return;
					}
				}
			}
		}
		GBGBDEPACHJ();
	}

	public void BDDJJBKBGOE()
	{
		MJDGMDJEJCG.Clear();
		SetAllDirty();
	}

	public void CJBCHLHLLCE(ref List<List<Rect>> GBPENAAFJII)
	{
		if (GBPENAAFJII == null)
		{
			return;
		}
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			GBPENAAFJII.Add(item.IKMMIINHKJK);
		}
	}

	private Rect GAFJOHPFLNK(int OGDJMLEPNMA)
	{
		if (PCDELFANAML.Count <= OGDJMLEPNMA)
		{
			return default;
		}
		if (PCDELFANAML.get_Item(OGDJMLEPNMA).IKMMIINHKJK == null || PCDELFANAML.get_Item(OGDJMLEPNMA).IKMMIINHKJK.Count == 0)
		{
			UpdateGeometry();
		}
		if (PCDELFANAML.get_Item(OGDJMLEPNMA).IKMMIINHKJK.Count > 0)
		{
			return PCDELFANAML.get_Item(OGDJMLEPNMA).IKMMIINHKJK.get_Item(0);
		}
		return default;
	}

	public void EDGMLECEGOB(Action<string, PointerEventData> EKKHGACDHMG, bool LMIFAPIKJAL = true, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		onRichTextClick = EKKHGACDHMG;
		IsShowFloatingDialog = LMIFAPIKJAL;
		GroupType = EPCAPMFKLCA;
	}

	private void Update()
	{
		if (LOJPBJOAEFA)
		{
			LOJPBJOAEFA = false;
		}
		if (DLPGHDGKKAH > 0)
		{
			DLPGHDGKKAH--;
			SetAllDirty();
		}
		FOOKNJKPOJE();
	}

	protected override void OnPopulateMesh(VertexHelper NPPGMPBJDAF)
	{
		m_DisableFontTextureRebuiltCallback = true;
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		cachedTextGenerator.Populate(MHEBLGLLOEK, generationSettings);
		Rect rect = rectTransform.rect;
		Vector2 textAnchorPivot = Text.GetTextAnchorPivot(alignment);
		Vector2 zero = Vector2.zero;
		zero.x = ((textAnchorPivot.x == 1f) ? rect.xMax : rect.xMin);
		zero.y = ((textAnchorPivot.y == 0f) ? rect.yMin : rect.yMax);
		Vector2 vector = PixelAdjustPoint(zero) - zero;
		IList<UIVertex> verts = cachedTextGenerator.verts;
		float num = 1f / pixelsPerUnit;
		int count = verts.Count;
		NPPGMPBJDAF.Clear();
		if (vector != Vector2.zero)
		{
			for (int i = 0; i < count; i++)
			{
				int num2 = i & 3;
				CEDHAKKIMPN[num2] = verts.get_Item(i);
				CEDHAKKIMPN[num2].position *= num;
				CEDHAKKIMPN[num2].position.x += vector.x;
				CEDHAKKIMPN[num2].position.y += vector.y;
				if (num2 == 3)
				{
					NPPGMPBJDAF.AddUIVertexQuad(CEDHAKKIMPN);
				}
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				int num3 = j & 3;
				CEDHAKKIMPN[num3] = verts.get_Item(j);
				CEDHAKKIMPN[num3].position *= num;
				if (num3 == 3)
				{
					NPPGMPBJDAF.AddUIVertexQuad(CEDHAKKIMPN);
				}
			}
		}
		m_DisableFontTextureRebuiltCallback = false;
		UIVertex vertex = default;
		for (int k = 0; k < COJEHPNOHAD.Count; k++)
		{
			int num4 = COJEHPNOHAD.get_Item(k);
			if (num4 < NPPGMPBJDAF.currentVertCount)
			{
				int i2 = num4 + k * 4 - 2;
				NPPGMPBJDAF.PopulateUIVertex(ref vertex, i2);
				Vector3 position = vertex.position;
				i2 = num4 + k * 4;
				NPPGMPBJDAF.PopulateUIVertex(ref vertex, i2);
				position = (position + vertex.position) * 0.5f;
				AAMLBLEDOND.set_Item(k, (Vector2)position);
				LOJPBJOAEFA = true;
				NPPGMPBJDAF.PopulateUIVertex(ref vertex, i2 - 3);
				Vector3 position2 = vertex.position;
				int num5 = i2;
				int num6 = i2 - 3;
				while (num5 > num6)
				{
					NPPGMPBJDAF.PopulateUIVertex(ref vertex, i2);
					vertex.position = position2;
					NPPGMPBJDAF.SetUIVertex(vertex, num5);
					num5--;
				}
			}
		}
		if (COJEHPNOHAD.Count != 0)
		{
			COJEHPNOHAD.Clear();
		}
		if (!HrefWork)
		{
			if (!HrefWork_Color)
			{
				return;
			}
			UIVertex vertex2 = default;
			{
				foreach (EMGCJOCBMNH item in PCDELFANAML)
				{
					item.IKMMIINHKJK.Clear();
					int l = item.INLLLLLKLDA;
					for (int bCNKIMADGBP = item.BCNKIMADGBP; l <= bCNKIMADGBP && l < NPPGMPBJDAF.currentVertCount; l++)
					{
						NPPGMPBJDAF.PopulateUIVertex(ref vertex2, l);
						NPPGMPBJDAF.SetUIVertex(vertex2, l);
					}
				}
				return;
			}
		}
		foreach (EMGCJOCBMNH item2 in PCDELFANAML)
		{
			item2.IKMMIINHKJK.Clear();
			if (item2.INLLLLLKLDA >= NPPGMPBJDAF.currentVertCount)
			{
				continue;
			}
			NPPGMPBJDAF.PopulateUIVertex(ref vertex, item2.INLLLLLKLDA);
			Vector3 position3 = vertex.position;
			Bounds bounds = new Bounds(position3, Vector3.zero);
			int num7 = item2.INLLLLLKLDA;
			float x = position3.x;
			float x2 = position3.x;
			int m = item2.INLLLLLKLDA;
			for (int bCNKIMADGBP2 = item2.BCNKIMADGBP; m <= bCNKIMADGBP2 && m < NPPGMPBJDAF.currentVertCount; m++)
			{
				NPPGMPBJDAF.PopulateUIVertex(ref vertex, m);
				position3 = vertex.position;
				bool flag = false;
				if (m > num7 + 1)
				{
					float num8 = (x2 - x) / (float)(m - num7 - 1);
					float f = position3.x - x2;
					int num9 = 94;
					if (num8 != 0f && Mathf.Abs(f) > Mathf.Abs(num8 * (float)num9))
					{
						flag = true;
					}
				}
				x2 = position3.x;
				if (((double)position3.x < (double)bounds.min.x - 0.0001) | flag)
				{
					item2.IKMMIINHKJK.Add(new Rect(bounds.min, bounds.size));
					bounds = new Bounds(position3, Vector3.zero);
					x = position3.x;
					num7 = m;
				}
				else
				{
					bounds.Encapsulate(position3);
				}
				if (HrefWork_Color)
				{
					UIVertex vertex3 = default;
					NPPGMPBJDAF.PopulateUIVertex(ref vertex3, m);
					NPPGMPBJDAF.SetUIVertex(vertex3, m);
				}
			}
			item2.IKMMIINHKJK.Add(new Rect(bounds.min, bounds.size));
		}
		if (PCDELFANAML.Count <= 0 || NPPGMPBJDAF.currentVertCount < 4)
		{
			return;
		}
		for (int n = 0; n < 4; n++)
		{
			NPPGMPBJDAF.PopulateUIVertex(ref CEDHAKKIMPN[n], NPPGMPBJDAF.currentVertCount - 4 + n);
		}
		for (int num10 = 0; num10 < 4; num10++)
		{
			NPPGMPBJDAF.SetUIVertex(UIVertex.simpleVert, NPPGMPBJDAF.currentVertCount - 4 + num10);
		}
		float num11 = (CEDHAKKIMPN[0].uv0.x - CEDHAKKIMPN[3].uv0.x) * underlinecull;
		CEDHAKKIMPN[0].uv0.x -= num11;
		CEDHAKKIMPN[1].uv0.x -= num11;
		CEDHAKKIMPN[2].uv0.x += num11;
		CEDHAKKIMPN[3].uv0.x += num11;
		float num12 = (CEDHAKKIMPN[0].uv0.y - CEDHAKKIMPN[1].uv0.y) * underlinecull;
		CEDHAKKIMPN[0].uv0.y -= num12;
		CEDHAKKIMPN[1].uv0.y += num12;
		CEDHAKKIMPN[2].uv0.y += num12;
		CEDHAKKIMPN[3].uv0.y -= num12;
		m_underlineOffset = 0f;
		float num13 = CEDHAKKIMPN[0].position.y - CEDHAKKIMPN[2].position.y + m_underlineOffset;
		float num14 = -1f;
		float num15 = num13;
		float num16 = -2f * ((float)fontSize / 20f);
		num15 += num14;
		num16 -= num14;
		foreach (EMGCJOCBMNH item3 in PCDELFANAML)
		{
			if (item3.INLLLLLKLDA >= NPPGMPBJDAF.currentVertCount)
			{
				continue;
			}
			for (int num17 = 0; num17 < item3.IKMMIINHKJK.Count; num17++)
			{
				Rect rect2 = item3.IKMMIINHKJK.get_Item(num17);
				JOEDFPFAGAL[0] = new Vector3(rect2.x, rect2.y + num15 + num16, 0f);
				JOEDFPFAGAL[1] = new Vector3(rect2.x + rect2.width, rect2.y + num15 + num16, 0f);
				JOEDFPFAGAL[2] = new Vector3(rect2.x + rect2.width, rect2.y + num16, 0f);
				JOEDFPFAGAL[3] = new Vector3(rect2.x, rect2.y + num16, 0f);
				for (int num18 = 0; num18 < 4; num18++)
				{
					Color32 color = CEDHAKKIMPN[num18].color;
					color.a = 179;
					CEDHAKKIMPN[num18].color = color;
					CEDHAKKIMPN[num18].position = JOEDFPFAGAL[num18];
				}
				NPPGMPBJDAF.AddUIVertexQuad(CEDHAKKIMPN);
			}
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (JINEOBGPDKM != null)
		{
			JINEOBGPDKM.BPHECINOEEH(this);
		}
	}

	public void DFBFJFLNMHG(ref List<string> JPFCMHEDDEJ)
	{
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			JPFCMHEDDEJ.Add(item.LOFOELMBDBM);
		}
	}

	private void NIDLGMADGPG()
	{
		if (MCLGCBHPCCE != null && MCLGCBHPCCE.DOPNDNCHIAB)
		{
			Rect rect = default;
			if (PCDELFANAML.Count > MCLGCBHPCCE.PPJAOBFGOMO && PCDELFANAML.get_Item(MCLGCBHPCCE.PPJAOBFGOMO).IKMMIINHKJK.Count > 0)
			{
				rect = GAFJOHPFLNK(MCLGCBHPCCE.PPJAOBFGOMO);
			}
			if (rect == default(Rect))
			{
				Singleton<NBADOACPLGH>.Instance.AJLKBBEGDIH();
			}
			else
			{
				Singleton<NBADOACPLGH>.Instance.CGNKKJKGCNG(this, rect);
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (JINEOBGPDKM == null)
		{
			JINEOBGPDKM = GetComponentInParent<UIRichTextGroupRoot>();
		}
		if (JINEOBGPDKM != null)
		{
			JINEOBGPDKM.LDLOOKIHCMO(this);
		}
		NFABACPIAFL();
	}

	public void JKMMHMNKEEP(UIRichTextGroupRoot IIHMKDNGOAA)
	{
		if (JINEOBGPDKM == null)
		{
			JINEOBGPDKM = GetComponentInParent<UIRichTextGroupRoot>();
			if (IIHMKDNGOAA != JINEOBGPDKM)
			{
				IIHMKDNGOAA.BPHECINOEEH(this, HLMFEMPKOEP: false);
			}
		}
	}

	public override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		JGMHAAHNHEM();
	}

	public void INJMMEAGMBA()
	{
		if (MCLGCBHPCCE == null || !MCLGCBHPCCE.DOPNDNCHIAB)
		{
			return;
		}
		EMGCJOCBMNH eMGCJOCBMNH = null;
		if (PCDELFANAML.Count > MCLGCBHPCCE.PPJAOBFGOMO)
		{
			eMGCJOCBMNH = PCDELFANAML.get_Item(MCLGCBHPCCE.PPJAOBFGOMO);
		}
		if (eMGCJOCBMNH != null)
		{
			MNNIEEPKAOI.ICNGDIJOFHK bLBAOLKJKLI = new MNNIEEPKAOI.ICNGDIJOFHK
			{
				NBOGCAGPHDJ = this,
				NKHAGOGMOFE = eMGCJOCBMNH.LOFOELMBDBM,
				GEPIDPABBHJ = HyperlinkDataType,
				LBOJDPGAFCH = LBOJDPGAFCH,
				KLHFEKGGHDN = GAFJOHPFLNK(MCLGCBHPCCE.PPJAOBFGOMO),
				PGPKOMJJPLB = eMGCJOCBMNH.BBKGKIFPFEJ
			};
			if (IsShowFloatingDialog)
			{
				Singleton<NBADOACPLGH>.Instance.JIOCMLOKJCE(bLBAOLKJKLI, GroupType);
			}
			if (onRichTextClick != null)
			{
				onRichTextClick(eMGCJOCBMNH.LOFOELMBDBM, null);
			}
		}
		else if (onRichTextClick != null)
		{
			onRichTextClick("", null);
		}
	}

	public string KALONFBKLBJ(ref Vector3 HIBJHKBGELE)
	{
		if (LBOJDPGAFCH == null)
		{
			return null;
		}
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, LBOJDPGAFCH.position, LBOJDPGAFCH.enterEventCamera, out var localPoint);
			List<Rect> iKMMIINHKJK = item.IKMMIINHKJK;
			for (int i = 0; i < iKMMIINHKJK.Count; i++)
			{
				Rect rect = iKMMIINHKJK.get_Item(i);
				if (rect.Contains(localPoint))
				{
					HIBJHKBGELE = rect.center;
					return item.LOFOELMBDBM;
				}
			}
		}
		return null;
	}

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		NFABACPIAFL();
		LBOJDPGAFCH = IKDKPBFGCLO;
	}

	public List<Rect> HCEINCDMPKO()
	{
		List<Rect> list = new List<Rect>();
		foreach (EMGCJOCBMNH item in PCDELFANAML)
		{
			list.AddRange(item.IKMMIINHKJK);
		}
		return list;
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		NFABACPIAFL();
		KNGEKKEDDAE = -1;
		LBOJDPGAFCH = null;
		Singleton<NBADOACPLGH>.Instance.AJLKBBEGDIH();
	}

	public bool AACECAOIBIC(int CHMMJHLJCGN, ref Rect ODKMBEEDKME)
	{
		if (PCDELFANAML.Count > CHMMJHLJCGN && PCDELFANAML.get_Item(CHMMJHLJCGN).IKMMIINHKJK.Count > 0)
		{
			ODKMBEEDKME = GAFJOHPFLNK(CHMMJHLJCGN);
			return true;
		}
		return false;
	}

	public void BDAPIBLHKGO(string IHCHOJFOAAJ)
	{
		if (!MJDGMDJEJCG.Contains(IHCHOJFOAAJ))
		{
			MJDGMDJEJCG.Add(IHCHOJFOAAJ);
			SetAllDirty();
		}
	}
}
