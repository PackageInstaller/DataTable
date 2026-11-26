using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.TextCore;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

[LuaCallCSharp(GenFlag.No)]
[ExecuteAlways]
[AddComponentMenu("LUI/LHyperText", 20)]
public class LHyperText : LTextMeshProUGUI, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, ITextMeshProWriterPlay
{
	private class LinkRegion
	{
		public int linkIdx;

		public string linkId;

		public int lineIdx;

		public Rect localRect;
	}

	private class ImagePlaceholder
	{
		public string id;

		public string name;

		public float width;

		public float size;

		public float offsetX;

		public float offsetY;

		public Color color = Color.white;

		public bool clickable;

		public bool autoSize;
	}

	private static readonly Regex s_ImgTagRegex = new Regex("<img\\b([^>]*?)/>", RegexOptions.Compiled);

	private static readonly Regex s_AttrRegex = new Regex("(\\w+)\\s*=\\s*(\"([^\"]*)\"|([^\\s\"]+))", RegexOptions.Compiled);

	private static readonly Regex s_LinkTagRegex = new Regex("<link=([^>]+)>(.*?)</link>", RegexOptions.Compiled | RegexOptions.Singleline);

	private static string ExplainLinkParamTag = "explain#";

	private static readonly Regex s_ColorTagRegex = new Regex("<color=#([^>]+)>(.*?)</color>", RegexOptions.Compiled | RegexOptions.Singleline);

	private float mImgAutoWidthScaleParam = 0.8f;

	private float mImgAutoSizeScaleParam = 0.8f;

	[SerializeField]
	private PageNameIntroOptions.LayoutStyleForPage m_ExplainLayoutStyle;

	private bool m_isExplainLink;

	private static float ImgDefaultWidth = 48f;

	private static string mExplainLinkImgAtlasPath = "UI/Icon/HyperTextIcon/";

	private static string mExplainLinkImgPathPostfix = ".png";

	private List<LinkRegion> m_linkRegions = new List<LinkRegion>();

	private Coroutine mCoro_BuildLinkRegions;

	private bool m_isPointerInside;

	private int m_currentHoverRegionIdx = -1;

	private Vector3 m_lastFrameMousePos;

	private bool mIsBanHoverCheckFlag;

	private Coroutine mCoro_BanHoverCheck;

	private bool m_isWriterPlaying;

	private int m_writerNextImageIdx;

	private int m_writerNextUnderlineRegionIdx;

	private LTextMeshProWriter m_cachedWriter;

	[SerializeField]
	[Tooltip("启用图文混排（<img .../> 标签）")]
	private bool m_EnableImageMix;

	[SerializeField]
	[Tooltip("启用超链接（<link=xxx>...</link> 自动变色 + 下划线 + 点击回调）")]
	private bool m_EnableHyperLink;

	[SerializeField]
	[Tooltip("超链接颜色（启用超链接时生效）")]
	private Color m_HyperLinkColor = new Color(12f / 255f, 134f / 255f, 186f / 255f, 1f);

	[SerializeField]
	[Tooltip("启用超链接下划线")]
	private bool m_HyperLinkUnderline = true;

	[SerializeField]
	[Tooltip("超链接下划线使用虚线样式（需配置虚线 Sprite）")]
	private bool m_HyperLinkDashedUnderline;

	[SerializeField]
	[Tooltip("虚线下划线 Sprite（Image Type 为 Tiled，Sprite 应包含短横线+空白的图案）")]
	private Sprite m_DashUnderlineSprite;

	[SerializeField]
	[Tooltip("虚线下划线高度（像素）")]
	private float m_DashUnderlineHeight = 2f;

	[SerializeField]
	[Tooltip("虚线下划线 Y 偏移（相对于文字底部）")]
	private float m_DashUnderlineOffsetY = -2f;

	[SerializeField]
	[Tooltip("启用链接背景图（覆盖链接文字区域，渲染在文字下方，悬停时显示）")]
	private bool m_EnableLinkBg;

	[SerializeField]
	[Tooltip("链接背景 Sprite")]
	private Sprite m_LinkBgSprite;

	[SerializeField]
	[Tooltip("链接背景颜色是否跟随链接文字颜色")]
	private bool m_LinkBgFollowLinkColor = true;

	[SerializeField]
	[Tooltip("链接背景自定义颜色（关闭跟随时生效）")]
	private Color m_LinkBgColor = new Color(1f, 1f, 1f, 0.3f);

	[SerializeField]
	[Tooltip("链接背景 Y 偏移（相对于链接区域底部）")]
	private float m_LinkBgOffsetY;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("链接背景高度百分比（0~1，相对于链接区域原始高度）")]
	private float m_LinkBgHeightPercent = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("链接背景透明度")]
	private float m_LinkBgAlpha = 1f;

	[SerializeField]
	[Tooltip("开启后，导航按钮在 onSelected 时触发链接点击；关闭时在 onClick 时触发")]
	private bool m_TriggerNavLinkOnSelected;

	private UnityAction<string> m_ImageClick;

	private UnityAction<string> m_LinkClick;

	private readonly List<LButton> m_controllerNavTargets = new List<LButton>();

	private readonly List<ImagePlaceholder> m_placeholders = new List<ImagePlaceholder>();

	private readonly List<LImage> m_imagePool = new List<LImage>();

	private readonly List<LImage> m_underlinePool = new List<LImage>();

	private readonly List<LImage> m_linkBgPool = new List<LImage>();

	private RectTransform m_linkBgContainer;

	private readonly List<int> m_phStart = new List<int>();

	private readonly List<int> m_phEnd = new List<int>();

	private readonly List<int> m_phPrecomputedStart = new List<int>();

	private readonly List<int> m_phPrecomputedEnd = new List<int>();

	private readonly List<int> m_phProcessedDotStart = new List<int>();

	private readonly List<int> m_phProcessedDotEnd = new List<int>();

	private int m_textVisualVersion;

	[SerializeField]
	[HideInInspector]
	private string m_rawText;

	private string m_lastProcessed;

	private bool m_isApplying;

	private bool m_listenedEvent;

	private static readonly HashSet<string> s_KnownTagNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"align", "allcaps", "alpha", "b", "br", "color", "cspace", "font", "font-weight", "gradient",
		"i", "indent", "line-height", "line-indent", "link", "lowercase", "margin", "margin-left", "margin-right", "mark",
		"material", "mspace", "nobr", "noparse", "page", "pos", "rotate", "s", "size", "smallcaps",
		"space", "sprite", "strikethrough", "style", "sub", "sup", "u", "uppercase", "voffset", "width",
		"img"
	};

	private bool m_placeScheduled;

	private Coroutine m_placeRoutine;

	private bool m_deferredGrowScheduled;

	public bool triggerNavLinkOnSelected
	{
		get
		{
			return m_TriggerNavLinkOnSelected;
		}
		set
		{
			if (m_TriggerNavLinkOnSelected != value)
			{
				m_TriggerNavLinkOnSelected = value;
				if (m_linkRegions.Count > 0)
				{
					InitNavTargets();
				}
			}
		}
	}

	public Color hyperLinkColor
	{
		get
		{
			return m_HyperLinkColor;
		}
		set
		{
			if (!(m_HyperLinkColor == value))
			{
				m_HyperLinkColor = value;
				if (m_EnableHyperLink)
				{
					ApplyProcessedText();
				}
			}
		}
	}

	public bool hyperLinkUnderline
	{
		get
		{
			return m_HyperLinkUnderline;
		}
		set
		{
			if (m_HyperLinkUnderline != value)
			{
				m_HyperLinkUnderline = value;
				if (m_EnableHyperLink)
				{
					ApplyProcessedText();
				}
			}
		}
	}

	public bool hyperLinkDashedUnderline
	{
		get
		{
			return m_HyperLinkDashedUnderline;
		}
		set
		{
			if (m_HyperLinkDashedUnderline != value)
			{
				m_HyperLinkDashedUnderline = value;
				if (m_EnableHyperLink)
				{
					ApplyProcessedText();
				}
			}
		}
	}

	public Sprite dashUnderlineSprite
	{
		get
		{
			return m_DashUnderlineSprite;
		}
		set
		{
			if (!(m_DashUnderlineSprite == value))
			{
				m_DashUnderlineSprite = value;
				PlaceDashUnderlines();
			}
		}
	}

	public float dashUnderlineHeight
	{
		get
		{
			return m_DashUnderlineHeight;
		}
		set
		{
			if (!Mathf.Approximately(m_DashUnderlineHeight, value))
			{
				m_DashUnderlineHeight = value;
				PlaceDashUnderlines();
			}
		}
	}

	public float dashUnderlineOffsetY
	{
		get
		{
			return m_DashUnderlineOffsetY;
		}
		set
		{
			if (!Mathf.Approximately(m_DashUnderlineOffsetY, value))
			{
				m_DashUnderlineOffsetY = value;
				PlaceDashUnderlines();
			}
		}
	}

	public bool enableImageMix
	{
		get
		{
			return m_EnableImageMix;
		}
		set
		{
			if (m_EnableImageMix != value)
			{
				m_EnableImageMix = value;
				if (!m_EnableImageMix)
				{
					HideAllImages();
				}
				ApplyProcessedText();
			}
		}
	}

	public bool enableHyperLink
	{
		get
		{
			return m_EnableHyperLink;
		}
		set
		{
			if (m_EnableHyperLink != value)
			{
				m_EnableHyperLink = value;
				ApplyProcessedText();
			}
		}
	}

	public override string text
	{
		get
		{
			string rawText;
			if (!m_isApplying)
			{
				rawText = m_rawText;
				if (rawText == null)
				{
					return base.text;
				}
			}
			else
			{
				rawText = base.text;
			}
			return rawText;
		}
		set
		{
			if (m_isApplying)
			{
				base.text = value;
			}
			else if (!(m_rawText == value))
			{
				EventAdapter<EHyperTextEvent>.GetInstance().Dispatch(EHyperTextEvent.OnTextChanged, VarList.Get() < (object)this);
				m_rawText = value;
				ApplyProcessedText();
			}
		}
	}

	public event Action OnNavTargetsInitedDelegate;

	public void SetImageClickCallback(UnityAction<string> cb)
	{
		m_ImageClick = cb;
	}

	public void SetLinkClickCallback(UnityAction<string> cb)
	{
		m_LinkClick = cb;
	}

	protected override void Awake()
	{
		base.Awake();
		if (m_rawText == null)
		{
			m_rawText = base.text;
			if (!string.IsNullOrEmpty(m_rawText) && (m_EnableImageMix || m_EnableHyperLink))
			{
				ApplyProcessedText();
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (!m_listenedEvent)
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTMPTextChanged);
			m_listenedEvent = true;
		}
		if (!string.IsNullOrEmpty(m_rawText))
		{
			if (m_EnableImageMix || m_EnableHyperLink)
			{
				ApplyProcessedText();
			}
		}
		else if (!string.IsNullOrEmpty(base.text))
		{
			m_rawText = base.text;
			if (m_EnableImageMix || m_EnableHyperLink)
			{
				ApplyProcessedText();
			}
		}
		if (m_EnableImageMix && m_placeholders.Count > 0)
		{
			SchedulePlaceImages();
		}
	}

	protected override void OnDisable()
	{
		if (m_placeRoutine != null)
		{
			StopCoroutine(m_placeRoutine);
			m_placeRoutine = null;
		}
		m_placeScheduled = false;
		if (m_listenedEvent)
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTMPTextChanged);
			m_listenedEvent = false;
		}
		DispatchHyperTextDisableEvent();
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		DispatchHyperTextDestroyEvent();
		m_ImageClick = null;
		m_LinkClick = null;
		ClearNavTargets();
		m_placeholders.Clear();
		m_imagePool.Clear();
		m_underlinePool.Clear();
		DestroyLinkBgPool();
		base.OnDestroy();
	}

	private void DispatchHyperTextDisableEvent()
	{
		EventAdapter<EHyperTextEvent>.GetInstance().Dispatch(EHyperTextEvent.OnDisable, VarList.Get() < (object)this);
	}

	private void DispatchHyperTextDestroyEvent()
	{
		EventAdapter<EHyperTextEvent>.GetInstance().Dispatch(EHyperTextEvent.OnDestroy, VarList.Get() < (object)this);
	}

	private void ApplyProcessedText(bool ensureImagePool = true)
	{
		InvalidateGeneratedVisuals();
		m_placeholders.Clear();
		m_phStart.Clear();
		m_phEnd.Clear();
		m_phPrecomputedStart.Clear();
		m_phPrecomputedEnd.Clear();
		m_phProcessedDotStart.Clear();
		m_phProcessedDotEnd.Clear();
		ClearNavTargets();
		string text = m_rawText ?? string.Empty;
		if (m_EnableHyperLink && text.IndexOf("<link=", StringComparison.Ordinal) >= 0)
		{
			text = s_LinkTagRegex.Replace(text, WrapHyperLink);
		}
		if (m_EnableImageMix && text.IndexOf("<img", StringComparison.Ordinal) >= 0)
		{
			text = ProcessImageTags(text);
		}
		if (ensureImagePool && m_EnableImageMix && m_placeholders.Count > 0)
		{
			EnsureImagePool(m_placeholders.Count);
		}
		m_isApplying = true;
		try
		{
			base.text = text;
			m_lastProcessed = text;
		}
		finally
		{
			m_isApplying = false;
		}
	}

	private string WrapHyperLink(Match m)
	{
		string text = m.Groups.get_Item(1).Value.Trim().Trim('"');
		string value = m.Groups.get_Item(2).Value;
		if (text.StartsWith(ExplainLinkParamTag))
		{
			m_isExplainLink = true;
		}
		else
		{
			m_isExplainLink = false;
		}
		if (!m_isExplainLink)
		{
			string text2 = ColorUtility.ToHtmlStringRGB(m_HyperLinkColor);
			if (m_HyperLinkUnderline && !m_HyperLinkDashedUnderline)
			{
				return "<color=#" + text2 + "><u><link=" + text + ">" + value + "</link></u></color>";
			}
			return "<color=#" + text2 + "><link=" + text + ">" + value + "</link></color>";
		}
		string text3 = ColorUtility.ToHtmlStringRGB(m_HyperLinkColor);
		bool flag = false;
		string text4 = "";
		bool flag2 = false;
		foreach (Match item in s_ColorTagRegex.Matches(value))
		{
			flag2 = true;
			if (!flag)
			{
				flag = true;
				text3 = item.Groups.get_Item(1).Value.Trim().Trim('"');
			}
			string value2 = item.Groups.get_Item(2).Value;
			text4 += value2;
		}
		if (!flag2)
		{
			text4 = value;
		}
		if (!m_HyperLinkDashedUnderline)
		{
			return "<color=#" + text3 + "><link=" + text + "><u>" + text4 + "</u></link></color>";
		}
		return "<color=#" + text3 + "><link=" + text + ">" + text4 + "</link></color>";
	}

	private string ProcessImageTags(string src)
	{
		StringBuilder stringBuilder = new StringBuilder(src.Length + 32);
		int num = 0;
		m_phPrecomputedStart.Clear();
		m_phPrecomputedEnd.Clear();
		m_phProcessedDotStart.Clear();
		m_phProcessedDotEnd.Clear();
		int num2 = 0;
		foreach (Match item in s_ImgTagRegex.Matches(src))
		{
			if (item.Index > num)
			{
				int num3 = item.Index - num;
				stringBuilder.Append(src, num, num3);
				num2 += CountVisibleChars(src, num, num3);
			}
			ImagePlaceholder imagePlaceholder = ParseImgTag(item.Groups.get_Item(1).Value);
			if (imagePlaceholder == null || string.IsNullOrEmpty(imagePlaceholder.name) || imagePlaceholder.width <= 0f)
			{
				stringBuilder.Append(item.Value);
				num2 += CountVisibleChars(src, item.Index, item.Length);
			}
			else
			{
				if (imagePlaceholder.autoSize)
				{
					float lineHeightPx = GetLineHeightPx();
					imagePlaceholder.width = lineHeightPx * mImgAutoWidthScaleParam;
					if (imagePlaceholder.width <= 0f)
					{
						imagePlaceholder.width = ImgDefaultWidth;
					}
				}
				m_placeholders.Add(imagePlaceholder);
				float dotAdvancePx = GetDotAdvancePx();
				int num4 = Mathf.Max(1, Mathf.FloorToInt(imagePlaceholder.width / Mathf.Max(0.01f, dotAdvancePx)));
				float num5 = imagePlaceholder.width / (float)num4;
				stringBuilder.Append('\u200b');
				stringBuilder.Append("<nobr><color=#00000000><mspace=");
				stringBuilder.Append(num5.ToString("0.####"));
				stringBuilder.Append("px>");
				m_phProcessedDotStart.Add(stringBuilder.Length);
				m_phPrecomputedStart.Add(num2);
				stringBuilder.Append('.', num4);
				m_phProcessedDotEnd.Add(stringBuilder.Length - 1);
				num2 += num4;
				m_phPrecomputedEnd.Add(num2 - 1);
				stringBuilder.Append("</mspace></color></nobr>");
				stringBuilder.Append('\u200b');
			}
			num = item.Index + item.Length;
		}
		if (num < src.Length)
		{
			stringBuilder.Append(src, num, src.Length - num);
		}
		return stringBuilder.ToString();
	}

	private static int CountVisibleChars(string s, int offset, int len)
	{
		int num = 0;
		int num2 = offset + len;
		int num3 = offset;
		while (num3 < num2)
		{
			if (s.get_Chars(num3) == '<')
			{
				int num4 = num3 + 1;
				if (num4 < num2 && s.get_Chars(num4) == '/')
				{
					num4++;
				}
				int i;
				for (i = num4; i < num2; i++)
				{
					char c = s.get_Chars(i);
					if ((c < 'a' || c > 'z') && (c < 'A' || c > 'Z') && c != '-')
					{
						break;
					}
				}
				if (i > num4)
				{
					string item = s.Substring(num4, i - num4);
					if (s_KnownTagNames.Contains(item))
					{
						int j;
						for (j = i; j < num2 && s.get_Chars(j) != '>'; j++)
						{
						}
						if (j < num2)
						{
							num3 = j + 1;
							continue;
						}
					}
				}
				num++;
				num3++;
			}
			else
			{
				num++;
				num3++;
			}
		}
		return num;
	}

	private static ImagePlaceholder ParseImgTag(string attrs)
	{
		ImagePlaceholder imagePlaceholder = new ImagePlaceholder();
		foreach (Match item in s_AttrRegex.Matches(attrs))
		{
			string text = item.Groups.get_Item(1).Value.ToLowerInvariant();
			string text2 = (item.Groups.get_Item(3).Success ? item.Groups.get_Item(3).Value : item.Groups.get_Item(4).Value);
			switch (text)
			{
			case "id":
				imagePlaceholder.id = text2;
				break;
			case "name":
				imagePlaceholder.name = text2;
				break;
			case "w":
			case "width":
			{
				if (float.TryParse(text2, out var result4))
				{
					imagePlaceholder.width = result4;
				}
				break;
			}
			case "size":
			{
				if (float.TryParse(text2, out var result))
				{
					imagePlaceholder.size = result;
				}
				break;
			}
			case "x":
			{
				if (float.TryParse(text2, out var result2))
				{
					imagePlaceholder.offsetX = result2;
				}
				break;
			}
			case "y":
			{
				if (float.TryParse(text2, out var result3))
				{
					imagePlaceholder.offsetY = result3;
				}
				break;
			}
			case "c":
			case "color":
			{
				if (ColorUtility.TryParseHtmlString(text2, out var color))
				{
					imagePlaceholder.color = color;
				}
				break;
			}
			case "click":
				imagePlaceholder.clickable = text2 == "1" || string.Equals(text2, "true", StringComparison.OrdinalIgnoreCase);
				break;
			}
		}
		bool flag = imagePlaceholder.size > 0f || imagePlaceholder.width > 0f;
		if (imagePlaceholder.width <= 0f)
		{
			imagePlaceholder.width = ImgDefaultWidth;
		}
		if (string.IsNullOrEmpty(imagePlaceholder.id))
		{
			imagePlaceholder.id = imagePlaceholder.name;
		}
		if (imagePlaceholder.size <= 0f && imagePlaceholder.width > 0f)
		{
			imagePlaceholder.size = imagePlaceholder.width;
		}
		imagePlaceholder.autoSize = !flag;
		return imagePlaceholder;
	}

	private float GetLineHeightPx()
	{
		TMP_FontAsset tMP_FontAsset = font;
		if (tMP_FontAsset == null)
		{
			if (!(fontSize > 0f))
			{
				return 14f;
			}
			return fontSize;
		}
		FaceInfo faceInfo = tMP_FontAsset.faceInfo;
		float num = ((faceInfo.pointSize > 0) ? ((float)faceInfo.pointSize) : 1f);
		float num2 = ((fontSize > 0f) ? fontSize : 14f);
		float num3 = num2 / num;
		float num4 = (faceInfo.ascentLine - faceInfo.descentLine) * num3;
		if (!(num4 > 0f))
		{
			return num2;
		}
		return num4;
	}

	private float GetDotAdvancePx()
	{
		float result = Mathf.Max(1f, ((fontSize > 0f) ? fontSize : 14f) * 0.25f);
		TMP_FontAsset tMP_FontAsset = font;
		if (tMP_FontAsset == null)
		{
			return result;
		}
		Dictionary<uint, TMP_Character> characterLookupTable = tMP_FontAsset.characterLookupTable;
		if (characterLookupTable == null)
		{
			return result;
		}
		if (!characterLookupTable.TryGetValue(46u, out var value) || value == null || value.glyph == null)
		{
			return result;
		}
		float horizontalAdvance = value.glyph.metrics.horizontalAdvance;
		float num = ((tMP_FontAsset.faceInfo.pointSize > 0) ? ((float)tMP_FontAsset.faceInfo.pointSize) : 1f);
		float num2 = ((fontSize > 0f) ? fontSize : 14f);
		float num3 = horizontalAdvance * num2 / num;
		if (!(num3 > 0f))
		{
			return result;
		}
		return num3;
	}

	private void OnTMPTextChanged(UnityEngine.Object obj)
	{
		if (!(obj != this))
		{
			SchedulePlaceImages();
			ScheduleBuildRegions();
		}
	}

	private void SchedulePlaceImages()
	{
		if (!m_placeScheduled)
		{
			m_placeScheduled = true;
			if (isActiveAndEnabled)
			{
				m_placeRoutine = StartCoroutine(PlaceImagesRoutine());
			}
			else
			{
				m_placeScheduled = false;
			}
		}
	}

	private IEnumerator PlaceImagesRoutine()
	{
		yield return null;
		m_placeRoutine = null;
		DoPlaceImagesDeferred();
	}

	private void DoPlaceImagesDeferred()
	{
		m_placeScheduled = false;
		if (!(this == null))
		{
			if (!m_EnableImageMix || m_placeholders.Count == 0)
			{
				HideAllImages();
			}
			else
			{
				PlaceImages();
			}
		}
	}

	private void PlaceImages()
	{
		LocatePlaceholderCharIndices();
		int count = m_placeholders.Count;
		if (count > m_imagePool.Count)
		{
			count = m_imagePool.Count;
			ScheduleDeferredPoolGrow();
		}
		for (int i = 0; i < count; i++)
		{
			ImagePlaceholder imagePlaceholder = m_placeholders.get_Item(i);
			LImage lImage = m_imagePool.get_Item(i);
			if (lImage == null)
			{
				continue;
			}
			if (i >= m_phStart.Count || i >= m_phEnd.Count)
			{
				if (lImage.gameObject.activeSelf)
				{
					lImage.gameObject.SetActive(value: false);
				}
				continue;
			}
			int num = m_phStart.get_Item(i);
			int num2 = m_phEnd.get_Item(i);
			if (num < 0 || num2 < 0 || num >= textInfo.characterCount || num2 >= textInfo.characterCount)
			{
				if (lImage.gameObject.activeSelf)
				{
					lImage.gameObject.SetActive(value: false);
				}
				continue;
			}
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[num];
			TMP_CharacterInfo tMP_CharacterInfo2 = textInfo.characterInfo[num2];
			RectTransform rectTransform = lImage.rectTransform;
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			float num3 = (tMP_CharacterInfo.bottomLeft.x + tMP_CharacterInfo2.topRight.x) * 0.5f;
			float num4;
			float num5;
			if (imagePlaceholder.autoSize)
			{
				num4 = tMP_CharacterInfo.ascender - tMP_CharacterInfo.descender;
				num4 *= mImgAutoSizeScaleParam;
				num5 = (tMP_CharacterInfo.ascender + tMP_CharacterInfo.descender) * 0.5f;
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
			}
			else
			{
				num4 = imagePlaceholder.size;
				num5 = tMP_CharacterInfo.baseLine;
				rectTransform.pivot = new Vector2(0.5f, 0f);
			}
			rectTransform.sizeDelta = new Vector2(num4, num4);
			rectTransform.localPosition = new Vector3(num3 + imagePlaceholder.offsetX, num5 + imagePlaceholder.offsetY, 0f);
			Color targetColor = imagePlaceholder.color;
			lImage.color = new Color(targetColor.r, targetColor.g, targetColor.b, 0f);
			LoadImage(imagePlaceholder.name, lImage, targetColor, m_textVisualVersion);
			LHyperImageClicker lHyperImageClicker = lImage.GetComponent<LHyperImageClicker>();
			if (imagePlaceholder.clickable)
			{
				if (lHyperImageClicker == null)
				{
					lHyperImageClicker = lImage.gameObject.AddComponent<LHyperImageClicker>();
				}
				lHyperImageClicker.Bind(imagePlaceholder.id, GetImageClick);
				lImage.raycastTarget = true;
			}
			else
			{
				if (lHyperImageClicker != null)
				{
					lHyperImageClicker.Bind(null, null);
				}
				lImage.raycastTarget = false;
			}
		}
		for (int j = count; j < m_imagePool.Count; j++)
		{
			if (m_imagePool.get_Item(j) != null && m_imagePool.get_Item(j).gameObject.activeSelf)
			{
				m_imagePool.get_Item(j).gameObject.SetActive(value: false);
			}
		}
	}

	private void LoadImage(string path, LImage img, Color targetColor, int textVisualVersion)
	{
		if (!Application.isPlaying || string.IsNullOrEmpty(path) || img == null)
		{
			return;
		}
		try
		{
			string path2 = path;
			if (m_isExplainLink)
			{
				path2 = mExplainLinkImgAtlasPath + path + mExplainLinkImgPathPostfix;
			}
			img.LoadSprite(path2, isAtlas: true, ELImageLoadType.None, () =>
			{
				if (img != null && textVisualVersion == m_textVisualVersion)
				{
					img.color = targetColor;
					if (m_isWriterPlaying)
					{
						int num = m_imagePool.IndexOf(img);
						if (num >= 0 && num < m_writerNextImageIdx && !img.gameObject.activeSelf)
						{
							img.gameObject.SetActive(value: true);
						}
					}
					else if (!img.gameObject.activeSelf)
					{
						img.gameObject.SetActive(value: true);
					}
				}
			});
		}
		catch (Exception)
		{
			MJLog.LogError($"无法正确加载图文混排图片，请确保图片存在且是图集内的，图片路径：{path}");
		}
	}

	private UnityAction<string> GetImageClick()
	{
		return m_ImageClick;
	}

	private void LocatePlaceholderCharIndices()
	{
		m_phStart.Clear();
		m_phEnd.Clear();
		if (textInfo == null || textInfo.characterInfo == null)
		{
			return;
		}
		int num = Mathf.Min(m_phProcessedDotStart.Count, m_phProcessedDotEnd.Count);
		if (num == m_placeholders.Count)
		{
			int num2 = 0;
			int characterCount = textInfo.characterCount;
			for (int i = 0; i < num; i++)
			{
				int num3 = m_phProcessedDotStart.get_Item(i);
				int num4 = m_phProcessedDotEnd.get_Item(i);
				int num5 = -1;
				int num6 = -1;
				for (int j = num2; j < characterCount; j++)
				{
					TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[j];
					if (tMP_CharacterInfo.index < num3)
					{
						continue;
					}
					if (tMP_CharacterInfo.index > num4)
					{
						break;
					}
					if (tMP_CharacterInfo.character == '.')
					{
						if (num5 < 0)
						{
							num5 = j;
						}
						num6 = j;
					}
				}
				if (num5 < 0 || num6 < num5)
				{
					m_phStart.Add(-1);
					m_phEnd.Add(-1);
					continue;
				}
				bool flag = true;
				for (int k = num5; k <= num6; k++)
				{
					TMP_CharacterInfo tMP_CharacterInfo2 = textInfo.characterInfo[k];
					if (tMP_CharacterInfo2.character != '.' || tMP_CharacterInfo2.index < num3 || tMP_CharacterInfo2.index > num4)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					m_phStart.Add(-1);
					m_phEnd.Add(-1);
				}
				else
				{
					m_phStart.Add(num5);
					m_phEnd.Add(num6);
					num2 = num6 + 1;
				}
			}
			return;
		}
		int characterCount2 = textInfo.characterCount;
		int num7 = Mathf.Min(m_phPrecomputedStart.Count, m_phPrecomputedEnd.Count);
		int num8 = -1;
		for (int l = 0; l < num7; l++)
		{
			int m = m_phPrecomputedStart.get_Item(l);
			int num9 = m_phPrecomputedEnd.get_Item(l);
			if (m < 0 || num9 < 0)
			{
				m_phStart.Add(-1);
				m_phEnd.Add(-1);
				continue;
			}
			if (m <= num8)
			{
				m = num8 + 1;
			}
			for (; m < characterCount2 && textInfo.characterInfo[m].character != '.'; m++)
			{
			}
			if (m >= characterCount2)
			{
				m_phStart.Add(-1);
				m_phEnd.Add(-1);
				continue;
			}
			int num10 = num9 - m_phPrecomputedStart.get_Item(l) + 1;
			if (num10 <= 0)
			{
				m_phStart.Add(-1);
				m_phEnd.Add(-1);
				continue;
			}
			int num11 = m + num10 - 1;
			if (num11 >= characterCount2)
			{
				m_phStart.Add(-1);
				m_phEnd.Add(-1);
				continue;
			}
			for (int n = m; n <= num11; n++)
			{
				if (textInfo.characterInfo[n].character != '.')
				{
					num11 = -1;
					break;
				}
			}
			if (num11 < m)
			{
				m_phStart.Add(-1);
				m_phEnd.Add(-1);
			}
			else
			{
				m_phStart.Add(m);
				m_phEnd.Add(num11);
				num8 = num11;
			}
		}
	}

	private void EnsureImagePool(int count)
	{
		for (int num = m_imagePool.Count - 1; num >= 0; num--)
		{
			if (m_imagePool.get_Item(num) == null)
			{
				m_imagePool.RemoveAt(num);
			}
		}
		int childCount = base.rectTransform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = base.rectTransform.GetChild(i);
			if (!(child == null) && child.name.StartsWith("HyperImage_", StringComparison.Ordinal))
			{
				LImage component = child.GetComponent<LImage>();
				if (!(component == null) && !m_imagePool.Contains(component))
				{
					m_imagePool.Add(component);
				}
			}
		}
		while (m_imagePool.Count < count)
		{
			GameObject gameObject = new GameObject("HyperImage_" + m_imagePool.Count, typeof(RectTransform))
			{
				layer = base.gameObject.layer
			};
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(base.rectTransform, worldPositionStays: false);
			rectTransform.localRotation = Quaternion.identity;
			rectTransform.localScale = Vector3.one;
			LImage lImage = gameObject.AddComponent<LImage>();
			lImage.preserveAspect = true;
			lImage.raycastTarget = false;
			gameObject.SetActive(value: false);
			m_imagePool.Add(lImage);
		}
	}

	private void ScheduleDeferredPoolGrow()
	{
		if (!m_deferredGrowScheduled)
		{
			m_deferredGrowScheduled = true;
			StartCoroutine(DoDeferredPoolGrowRoutine());
		}
	}

	private IEnumerator DoDeferredPoolGrowRoutine()
	{
		yield return null;
		DoDeferredPoolGrow();
	}

	private void DoDeferredPoolGrow()
	{
		m_deferredGrowScheduled = false;
		if (!(this == null) && m_EnableImageMix && m_placeholders.Count > m_imagePool.Count)
		{
			EnsureImagePool(m_placeholders.Count);
			SetAllDirty();
		}
	}

	private void HideAllImages()
	{
		for (int i = 0; i < m_imagePool.Count; i++)
		{
			if (m_imagePool.get_Item(i) != null && m_imagePool.get_Item(i).gameObject.activeSelf)
			{
				m_imagePool.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	private void InvalidateGeneratedVisuals()
	{
		m_textVisualVersion++;
		HideAllImages();
		HideAllUnderlines();
		HideAllLinkBgs();
		if (mCoro_BuildLinkRegions != null)
		{
			StopCoroutine(mCoro_BuildLinkRegions);
			mCoro_BuildLinkRegions = null;
		}
		m_linkRegions.Clear();
		m_currentHoverRegionIdx = -1;
	}

	private void EnsureUnderlinePool(int count)
	{
		for (int num = m_underlinePool.Count - 1; num >= 0; num--)
		{
			if (m_underlinePool.get_Item(num) == null)
			{
				m_underlinePool.RemoveAt(num);
			}
		}
		int childCount = base.rectTransform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = base.rectTransform.GetChild(i);
			if (!(child == null) && child.name.StartsWith("HyperUL_", StringComparison.Ordinal))
			{
				LImage component = child.GetComponent<LImage>();
				if (!(component == null) && !m_underlinePool.Contains(component))
				{
					m_underlinePool.Add(component);
				}
			}
		}
		while (m_underlinePool.Count < count)
		{
			GameObject gameObject = new GameObject("HyperUL_" + m_underlinePool.Count, typeof(RectTransform))
			{
				layer = base.gameObject.layer
			};
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(base.rectTransform, worldPositionStays: false);
			rectTransform.localRotation = Quaternion.identity;
			rectTransform.localScale = Vector3.one;
			LImage lImage = gameObject.AddComponent<LImage>();
			lImage.raycastTarget = false;
			m_underlinePool.Add(lImage);
		}
	}

	private void HideAllUnderlines()
	{
		for (int i = 0; i < m_underlinePool.Count; i++)
		{
			if (m_underlinePool.get_Item(i) != null && m_underlinePool.get_Item(i).gameObject.activeSelf)
			{
				m_underlinePool.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	private void PlaceDashUnderlines()
	{
		if (!m_EnableHyperLink || !m_HyperLinkUnderline || !m_HyperLinkDashedUnderline || m_DashUnderlineSprite == null)
		{
			HideAllUnderlines();
			return;
		}
		int count = m_linkRegions.Count;
		if (count == 0)
		{
			HideAllUnderlines();
			return;
		}
		EnsureUnderlinePool(count);
		for (int i = 0; i < count; i++)
		{
			LinkRegion linkRegion = m_linkRegions.get_Item(i);
			LImage lImage = m_underlinePool.get_Item(i);
			if (lImage == null)
			{
				continue;
			}
			if (m_isWriterPlaying)
			{
				if (lImage.gameObject.activeSelf)
				{
					lImage.gameObject.SetActive(value: false);
				}
			}
			else if (!lImage.gameObject.activeSelf)
			{
				lImage.gameObject.SetActive(value: true);
			}
			lImage.sprite = m_DashUnderlineSprite;
			lImage.type = Image.Type.Tiled;
			lImage.raycastTarget = false;
			Color color = m_HyperLinkColor;
			if (textInfo != null && linkRegion.linkIdx < textInfo.linkCount)
			{
				TMP_LinkInfo tMP_LinkInfo = textInfo.linkInfo[linkRegion.linkIdx];
				int linkTextfirstCharacterIndex = tMP_LinkInfo.linkTextfirstCharacterIndex;
				int num = linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength;
				for (int j = linkTextfirstCharacterIndex; j < num && j < textInfo.characterCount; j++)
				{
					if (textInfo.characterInfo[j].isVisible)
					{
						color = textInfo.characterInfo[j].color;
						break;
					}
				}
			}
			lImage.color = color;
			RectTransform rectTransform = lImage.rectTransform;
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.pivot = new Vector2(0f, 0.5f);
			rectTransform.sizeDelta = new Vector2(linkRegion.localRect.width, m_DashUnderlineHeight);
			rectTransform.localPosition = new Vector3(linkRegion.localRect.xMin, linkRegion.localRect.yMin + m_DashUnderlineOffsetY, 0f);
		}
		for (int k = count; k < m_underlinePool.Count; k++)
		{
			if (m_underlinePool.get_Item(k) != null && m_underlinePool.get_Item(k).gameObject.activeSelf)
			{
				m_underlinePool.get_Item(k).gameObject.SetActive(value: false);
			}
		}
		if (m_isWriterPlaying)
		{
			m_writerNextUnderlineRegionIdx = 0;
		}
	}

	private void EnsureLinkBgPool(int count)
	{
		if (m_linkBgContainer == null)
		{
			GameObject gameObject = new GameObject($"{base.gameObject.name}_LinkBgContainer", typeof(RectTransform), typeof(LayoutElement));
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(transform.parent, worldPositionStays: false);
			int siblingIndex = transform.GetSiblingIndex();
			gameObject.transform.SetSiblingIndex(siblingIndex);
			m_linkBgContainer = gameObject.GetComponent<RectTransform>();
			gameObject.GetComponent<LayoutElement>().ignoreLayout = true;
			SyncLinkBgContainerTransform();
		}
		while (m_linkBgPool.Count < count)
		{
			int count2 = m_linkBgPool.Count;
			GameObject gameObject2 = new GameObject($"{base.gameObject.name}_LinkBg_{count2}", typeof(RectTransform), typeof(LImage));
			gameObject2.layer = base.gameObject.layer;
			gameObject2.transform.SetParent(m_linkBgContainer, worldPositionStays: false);
			gameObject2.SetActive(value: false);
			LImage component = gameObject2.GetComponent<LImage>();
			component.raycastTarget = false;
			m_linkBgPool.Add(component);
		}
	}

	private void SyncLinkBgContainerTransform()
	{
		if (!(m_linkBgContainer == null))
		{
			RectTransform rectTransform = (RectTransform)transform;
			m_linkBgContainer.anchorMin = rectTransform.anchorMin;
			m_linkBgContainer.anchorMax = rectTransform.anchorMax;
			m_linkBgContainer.pivot = rectTransform.pivot;
			m_linkBgContainer.anchoredPosition = rectTransform.anchoredPosition;
			m_linkBgContainer.sizeDelta = rectTransform.sizeDelta;
		}
	}

	private void PlaceLinkBgs()
	{
		if (!m_EnableLinkBg || m_LinkBgSprite == null)
		{
			HideAllLinkBgs();
			return;
		}
		int count = m_linkRegions.Count;
		if (count == 0)
		{
			HideAllLinkBgs();
			return;
		}
		EnsureLinkBgPool(count);
		SyncLinkBgContainerTransform();
		for (int i = 0; i < count; i++)
		{
			LinkRegion linkRegion = m_linkRegions.get_Item(i);
			LImage lImage = m_linkBgPool.get_Item(i);
			if (lImage == null)
			{
				continue;
			}
			lImage.sprite = m_LinkBgSprite;
			lImage.type = Image.Type.Sliced;
			lImage.raycastTarget = false;
			Color color = m_LinkBgColor;
			if (m_LinkBgFollowLinkColor)
			{
				color = m_HyperLinkColor;
				if (textInfo != null && linkRegion.linkIdx < textInfo.linkCount)
				{
					TMP_LinkInfo tMP_LinkInfo = textInfo.linkInfo[linkRegion.linkIdx];
					int linkTextfirstCharacterIndex = tMP_LinkInfo.linkTextfirstCharacterIndex;
					int num = linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength;
					for (int j = linkTextfirstCharacterIndex; j < num && j < textInfo.characterCount; j++)
					{
						if (textInfo.characterInfo[j].isVisible)
						{
							color = textInfo.characterInfo[j].color;
							break;
						}
					}
				}
			}
			lImage.color = new Color(color.r, color.g, color.b, color.a * m_LinkBgAlpha);
			float y = linkRegion.localRect.height * Mathf.Clamp01(m_LinkBgHeightPercent);
			RectTransform rectTransform = lImage.rectTransform;
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.pivot = new Vector2(0.5f, 0f);
			rectTransform.sizeDelta = new Vector2(linkRegion.localRect.width, y);
			rectTransform.localPosition = new Vector3(linkRegion.localRect.xMin + linkRegion.localRect.width * 0.5f, linkRegion.localRect.yMin + m_LinkBgOffsetY, 0f);
			lImage.gameObject.SetActive(value: false);
		}
		for (int k = count; k < m_linkBgPool.Count; k++)
		{
			if (m_linkBgPool.get_Item(k) != null && m_linkBgPool.get_Item(k).gameObject.activeSelf)
			{
				m_linkBgPool.get_Item(k).gameObject.SetActive(value: false);
			}
		}
	}

	private void HideAllLinkBgs()
	{
		for (int i = 0; i < m_linkBgPool.Count; i++)
		{
			if (m_linkBgPool.get_Item(i) != null && m_linkBgPool.get_Item(i).gameObject.activeSelf)
			{
				m_linkBgPool.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	private void DestroyLinkBgPool()
	{
		m_linkBgPool.Clear();
		if (m_linkBgContainer != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(m_linkBgContainer.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_linkBgContainer.gameObject);
			}
			m_linkBgContainer = null;
		}
	}

	private void ShowLinkBgsByLinkId(string linkId)
	{
		if (!m_EnableLinkBg || m_LinkBgSprite == null)
		{
			return;
		}
		int num = Mathf.Min(m_linkRegions.Count, m_linkBgPool.Count);
		for (int i = 0; i < num; i++)
		{
			if (m_linkRegions.get_Item(i).linkId == linkId && m_linkBgPool.get_Item(i) != null)
			{
				m_linkBgPool.get_Item(i).gameObject.SetActive(value: true);
			}
		}
	}

	private void HideLinkBgsByLinkId(string linkId)
	{
		if (!m_EnableLinkBg)
		{
			return;
		}
		int num = Mathf.Min(m_linkRegions.Count, m_linkBgPool.Count);
		for (int i = 0; i < num; i++)
		{
			if (m_linkRegions.get_Item(i).linkId == linkId && m_linkBgPool.get_Item(i) != null)
			{
				m_linkBgPool.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	protected override void OnSetText()
	{
		isSetText = true;
		staticTextKey = "";
	}

	private void Update()
	{
		CheckLinkHover();
	}

	private void CheckLinkHover()
	{
		if (!mIsBanHoverCheckFlag && m_isPointerInside)
		{
			Vector3 virtualMousePosition = InputManager.GetVirtualMousePosition();
			if (!(virtualMousePosition == m_lastFrameMousePos))
			{
				m_lastFrameMousePos = virtualMousePosition;
				RefreshHoverRegion(virtualMousePosition);
			}
		}
	}

	private void RefreshHoverRegion(Vector2 screenPosition)
	{
		int regionIdxAtScreenPosition = GetRegionIdxAtScreenPosition(screenPosition);
		if (regionIdxAtScreenPosition != m_currentHoverRegionIdx)
		{
			SetHoverRegion(regionIdxAtScreenPosition);
		}
	}

	private void BuildLinkRegions()
	{
		m_linkRegions.Clear();
		if (textInfo == null)
		{
			return;
		}
		for (int i = 0; i < textInfo.linkCount; i++)
		{
			List<Rect> linkLineBounds = GetLinkLineBounds(i);
			string linkID = textInfo.linkInfo[i].GetLinkID();
			for (int j = 0; j < linkLineBounds.Count; j++)
			{
				m_linkRegions.Add(new LinkRegion
				{
					linkIdx = i,
					linkId = linkID,
					lineIdx = j,
					localRect = linkLineBounds.get_Item(j)
				});
			}
		}
	}

	private IEnumerator DelayedBuildLinkRegions()
	{
		yield return null;
		BuildLinkRegions();
		PlaceDashUnderlines();
		PlaceLinkBgs();
		InitNavTargets();
	}

	private void ScheduleBuildRegions()
	{
		if (mCoro_BuildLinkRegions != null)
		{
			StopCoroutine(mCoro_BuildLinkRegions);
		}
		mCoro_BuildLinkRegions = StartCoroutine(DelayedBuildLinkRegions());
	}

	public List<Rect> GetLinkLineBounds(int linkIdx)
	{
		List<Rect> list = new List<Rect>();
		if (textInfo == null || linkIdx < 0 || linkIdx >= textInfo.linkCount)
		{
			return list;
		}
		TMP_LinkInfo tMP_LinkInfo = textInfo.linkInfo[linkIdx];
		int linkTextfirstCharacterIndex = tMP_LinkInfo.linkTextfirstCharacterIndex;
		int num = linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength;
		int num2 = -1;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		bool flag = false;
		for (int i = linkTextfirstCharacterIndex; i < num; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (!tMP_CharacterInfo.isVisible)
			{
				continue;
			}
			if (tMP_CharacterInfo.lineNumber != num2)
			{
				if (flag)
				{
					list.Add(Rect.MinMaxRect(num3, num5, num4, num6));
					flag = false;
				}
				num2 = tMP_CharacterInfo.lineNumber;
				num3 = float.MaxValue;
				num4 = float.MinValue;
				num5 = float.MaxValue;
				num6 = float.MinValue;
			}
			Vector3 bottomLeft = tMP_CharacterInfo.bottomLeft;
			Vector3 topLeft = tMP_CharacterInfo.topLeft;
			Vector3 topRight = tMP_CharacterInfo.topRight;
			Vector3 bottomRight = tMP_CharacterInfo.bottomRight;
			float num7 = Mathf.Min(bottomLeft.x, topLeft.x, topRight.x, bottomRight.x);
			float num8 = Mathf.Max(bottomLeft.x, topLeft.x, topRight.x, bottomRight.x);
			float num9 = Mathf.Min(bottomLeft.y, topLeft.y, topRight.y, bottomRight.y);
			float num10 = Mathf.Max(bottomLeft.y, topLeft.y, topRight.y, bottomRight.y);
			if (num7 < num3)
			{
				num3 = num7;
			}
			if (num8 > num4)
			{
				num4 = num8;
			}
			if (num9 < num5)
			{
				num5 = num9;
			}
			if (num10 > num6)
			{
				num6 = num10;
			}
			flag = true;
		}
		if (flag)
		{
			list.Add(Rect.MinMaxRect(num3, num5, num4, num6));
		}
		return list;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Camera pressEventCamera = eventData.pressEventCamera;
		int num = TMP_TextUtilities.FindIntersectingLink(this, eventData.position, pressEventCamera);
		if (num < 0)
		{
			return;
		}
		string linkID = textInfo.linkInfo[num].GetLinkID();
		if (!m_isExplainLink)
		{
			if (m_EnableHyperLink && m_LinkClick != null && textInfo != null && textInfo.linkInfo != null && textInfo.linkCount != 0)
			{
				try
				{
					m_LinkClick(linkID);
				}
				catch (Exception arg)
				{
					Debug.LogError($"[LHyperText] LinkClick callback error: {arg}");
				}
			}
		}
		else
		{
			OnClickWordExplainLink(num, linkID, eventData.position);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		m_isPointerInside = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		m_isPointerInside = false;
		Vector3 virtualMousePosition = InputManager.GetVirtualMousePosition();
		if (GetRegionIdxAtScreenPosition(virtualMousePosition) == -1)
		{
			SetHoverRegion(-1);
		}
	}

	private void OnClickWordExplainLink(int linkIndex, string linkIdStr, Vector2 click_screenPos, bool isHover = false)
	{
		OnClickWordExplainLink(linkIndex, linkIdStr, click_screenPos, isHover, null);
	}

	private void OnClickWordExplainLink(int linkIndex, string linkIdStr, Vector2 click_screenPos, bool isHover, Rect? knownTargetRect)
	{
		List<Rect> linkLineBounds = GetLinkLineBounds(linkIndex);
		if (linkLineBounds.Count == 0)
		{
			return;
		}
		if (!isHover)
		{
			ShowLinkBgsByLinkId(linkIdStr);
		}
		Rect targetRect;
		Vector2 clickScreenPos;
		if (knownTargetRect.HasValue)
		{
			targetRect = knownTargetRect.Value;
			clickScreenPos = LocalRectToScreenPoint(targetRect.center);
		}
		else
		{
			targetRect = linkLineBounds.get_Item(0);
			CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(rectTransform, click_screenPos.x, click_screenPos.y, out var x, out var y);
			Vector2 vector = new Vector2(x, y);
			for (int i = 0; i < linkLineBounds.Count; i++)
			{
				Rect rect = linkLineBounds.get_Item(i);
				if (rect.min.x < vector.x && rect.max.x > vector.x && rect.min.y < vector.y && rect.max.y > vector.y)
				{
					targetRect = rect;
					break;
				}
			}
			clickScreenPos = click_screenPos;
		}
		GetLinkScreenBounds(targetRect, out var screenPosMin, out var screenPosMax);
		int num = ParseExplainIntroId(linkIdStr);
		PageNameIntroduce pageNameIntroduce = UIManager.GetPage("pageNameIntroduce") as PageNameIntroduce;
		bool flag = pageNameIntroduce != null && (pageNameIntroduce.IsPlayingCloseAnim() || ShouldReplaceIntroPageOnNav(isHover));
		if (pageNameIntroduce == null && UIManager.CheckPageInPriorityPageData("pageNameIntroduce"))
		{
			return;
		}
		if (pageNameIntroduce != null && !flag)
		{
			EUIStatus status = pageNameIntroduce.status;
			if (status != EUIStatus.Opened && status != EUIStatus.Showed)
			{
				return;
			}
		}
		PageNameIntroOptions pageNameIntroOptions = CreatePageNameIntroOptions(num, clickScreenPos, screenPosMin, screenPosMax, isHover);
		if (pageNameIntroduce == null)
		{
			UIManager.Open("pageNameIntroduce", pageNameIntroOptions);
			return;
		}
		if (flag)
		{
			pageNameIntroduce.RefreshByOption(pageNameIntroOptions);
			return;
		}
		int originIntroID = pageNameIntroduce.GetOriginIntroID();
		if (!pageNameIntroduce.GetIsHoverState())
		{
			if (originIntroID != num)
			{
				pageNameIntroduce.AddNewIntroWndToList(num, isHover);
				BanHoverCheckForFrames();
			}
		}
		else if (!isHover && originIntroID == num)
		{
			pageNameIntroduce.SetPageFixedFromHover();
		}
	}

	private Vector2 LocalRectToScreenPoint(Vector2 localPoint)
	{
		Vector3 worldPoint = rectTransform.TransformPoint(new Vector3(localPoint.x, localPoint.y, 0f));
		return RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, worldPoint);
	}

	private void GetLinkScreenBounds(Rect targetRect, out Vector2 screenPosMin, out Vector2 screenPosMax)
	{
		Vector3 position = new Vector3(targetRect.min.x, targetRect.min.y, 0f);
		Vector3 position2 = new Vector3(targetRect.max.x, targetRect.max.y, 0f);
		Vector3 worldPoint = rectTransform.TransformPoint(position);
		Vector3 worldPoint2 = rectTransform.TransformPoint(position2);
		Camera uiCamera = CameraManager.uiCamera;
		screenPosMin = RectTransformUtility.WorldToScreenPoint(uiCamera, worldPoint);
		screenPosMax = RectTransformUtility.WorldToScreenPoint(uiCamera, worldPoint2);
	}

	private static int ParseExplainIntroId(string linkIdStr)
	{
		int result = 0;
		string[] array = linkIdStr.Split("#");
		if (array.Length >= 2)
		{
			int.TryParse(array[1], out result);
		}
		return result;
	}

	private PageNameIntroOptions CreatePageNameIntroOptions(int introId, Vector2 clickScreenPos, Vector2 screenPosMin, Vector2 screenPosMax, bool isHover)
	{
		PageNameIntroOptions pageNameIntroOptions = ClassManager.Get<PageNameIntroOptions>();
		pageNameIntroOptions.introduceID = introId;
		pageNameIntroOptions.LayoutStyle = m_ExplainLayoutStyle;
		pageNameIntroOptions.click_screenPos = clickScreenPos;
		pageNameIntroOptions.linkWord_screenPos_min = screenPosMin;
		pageNameIntroOptions.linkWord_screenPos_max = screenPosMax;
		pageNameIntroOptions.isHover = isHover;
		pageNameIntroOptions.onClose = OnNameIntroPageClose;
		pageNameIntroOptions.MyHyperText = this;
		return pageNameIntroOptions;
	}

	private bool ShouldReplaceIntroPageOnNav(bool isHover)
	{
		if (m_TriggerNavLinkOnSelected && InputManager.IsEnableGamePad)
		{
			return !isHover;
		}
		return false;
	}

	private int GetRegionIdxAtScreenPosition(Vector2 screenPosition)
	{
		if (m_linkRegions.Count == 0)
		{
			return -1;
		}
		Camera worldCamera = GetComponentInParent<Canvas>().worldCamera;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPosition, worldCamera, out var localPoint))
		{
			return -1;
		}
		for (int i = 0; i < m_linkRegions.Count; i++)
		{
			Rect localRect = m_linkRegions.get_Item(i).localRect;
			if (localRect.Contains(localPoint))
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsMouseInAnyLinkRegion()
	{
		Vector3 virtualMousePosition = InputManager.GetVirtualMousePosition();
		return GetRegionIdxAtScreenPosition(virtualMousePosition) >= 0;
	}

	public bool IsMouseInIntroLinkRegion(int introId)
	{
		Vector3 virtualMousePosition = InputManager.GetVirtualMousePosition();
		int regionIdxAtScreenPosition = GetRegionIdxAtScreenPosition(virtualMousePosition);
		if (regionIdxAtScreenPosition < 0 || regionIdxAtScreenPosition >= m_linkRegions.Count)
		{
			return false;
		}
		return ParseExplainIntroId(m_linkRegions.get_Item(regionIdxAtScreenPosition).linkId) == introId;
	}

	private void SetHoverRegion(int newIdx)
	{
		if (mIsBanHoverCheckFlag || m_currentHoverRegionIdx == newIdx)
		{
			return;
		}
		if (m_currentHoverRegionIdx != -1)
		{
			if (m_currentHoverRegionIdx > m_linkRegions.Count - 1)
			{
				return;
			}
			LinkRegion linkRegion = m_linkRegions.get_Item(m_currentHoverRegionIdx);
			HideLinkBgsByLinkId(linkRegion.linkId);
			OnHoverExitLinkWord(linkRegion.linkId);
		}
		if (newIdx != -1)
		{
			if (newIdx > m_linkRegions.Count - 1)
			{
				return;
			}
			LinkRegion linkRegion2 = m_linkRegions.get_Item(newIdx);
			ShowLinkBgsByLinkId(linkRegion2.linkId);
			Vector3 virtualMousePosition = InputManager.GetVirtualMousePosition();
			OnClickWordExplainLink(linkRegion2.linkIdx, linkRegion2.linkId, virtualMousePosition, isHover: true);
		}
		m_currentHoverRegionIdx = newIdx;
	}

	private void OnHoverExitLinkWord(string linkIdStr)
	{
		int result = 0;
		string[] array = linkIdStr.Split("#");
		if (array.Length >= 2)
		{
			int.TryParse(array[1], out result);
			if (array.Length > 2)
			{
				int.TryParse(array[2], out result);
			}
		}
		if (!(UIManager.GetPage("pageNameIntroduce") is PageNameIntroduce pageNameIntroduce))
		{
			return;
		}
		int originIntroID = pageNameIntroduce.GetOriginIntroID();
		if (originIntroID == 0)
		{
			return;
		}
		if (pageNameIntroduce.GetIsHoverState())
		{
			if (originIntroID == result)
			{
				pageNameIntroduce.ClosePageWithFirstWndAnim();
			}
		}
		else if (!pageNameIntroduce.CheckIntroIdInExtraFixedList(result) && originIntroID != result)
		{
			pageNameIntroduce.RemoveOneWndWithOutAnim(result);
		}
	}

	public void BanHoverCheckForFrames()
	{
		if (mCoro_BanHoverCheck != null)
		{
			StopCoroutine(mCoro_BanHoverCheck);
		}
		mCoro_BanHoverCheck = StartCoroutine(CoroBanHoverCheck());
	}

	private IEnumerator CoroBanHoverCheck()
	{
		mIsBanHoverCheckFlag = true;
		yield return null;
		mIsBanHoverCheckFlag = false;
	}

	private void OnNameIntroPageClose()
	{
		HideAllLinkBgs();
	}

	public void SetNavTargetsEnabled(bool enabled)
	{
		foreach (LButton controllerNavTarget in m_controllerNavTargets)
		{
			if (!(controllerNavTarget == null))
			{
				ILNavigation iLNavigation = controllerNavTarget;
				if (iLNavigation != null)
				{
					Navigation navigation = controllerNavTarget.navigation;
					navigation.mode = (enabled ? Navigation.Mode.Automatic : Navigation.Mode.None);
					iLNavigation.SetNavigation(navigation);
				}
			}
		}
	}

	public bool HasHyperLinkButtons()
	{
		for (int i = 0; i < m_controllerNavTargets.Count; i++)
		{
			if (m_controllerNavTargets.get_Item(i) != null)
			{
				return true;
			}
		}
		return false;
	}

	public void RebuildNavTargets()
	{
		InitNavTargets();
	}

	private void InitNavTargets()
	{
		ClearNavTargets();
		if (!m_EnableHyperLink || m_linkRegions.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_linkRegions.Count; i++)
		{
			LinkRegion linkRegion = m_linkRegions.get_Item(i);
			if (!string.IsNullOrEmpty(linkRegion.linkId))
			{
				Rect localRect = linkRegion.localRect;
				GameObject gameObject = new GameObject($"HyperNavBtn_{i}_{linkRegion.linkIdx}", typeof(RectTransform), typeof(CanvasRenderer));
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				RectTransform component = gameObject.GetComponent<RectTransform>();
				component.anchorMin = Vector2.zero;
				component.anchorMax = Vector2.zero;
				component.pivot = new Vector2(0.5f, 0.5f);
				component.localPosition = localRect.center;
				component.sizeDelta = localRect.size + new Vector2(30f, 0f);
				LButton lButton = gameObject.AddComponent<LButton>();
				BindNavTargetLinkTrigger(lButton, linkRegion);
				lButton.SetShouldBeManaged(shouldBeNavigated: true);
				m_controllerNavTargets.Add(lButton);
			}
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		OnNavTargetsInitedDelegate?.Invoke();
	}

	private void BindNavTargetLinkTrigger(LButton btn, LinkRegion region)
	{
		if (btn == null || region == null)
		{
			return;
		}
		LinkRegion capturedRegion = region;
		if (m_TriggerNavLinkOnSelected)
		{
			btn.onSelected.AddListener(() =>
			{
				OnClickLinkRegion(capturedRegion);
			});
		}
		else
		{
			btn.onClick.AddListener(() =>
			{
				OnClickLinkRegion(capturedRegion);
			});
		}
	}

	private void ClearNavTargets()
	{
		foreach (LButton controllerNavTarget in m_controllerNavTargets)
		{
			if (controllerNavTarget != null)
			{
				UnityEngine.Object.Destroy(controllerNavTarget.gameObject);
			}
		}
		m_controllerNavTargets.Clear();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		foreach (LButton controllerNavTarget in m_controllerNavTargets)
		{
			if (controllerNavTarget != null)
			{
				controllerNavTarget.gameObject.SetActive(InputManager.IsEnableGamePad);
			}
		}
	}

	private void OnClickLinkRegion(LinkRegion region)
	{
		if (region == null || string.IsNullOrEmpty(region.linkId))
		{
			return;
		}
		if (region.linkId.StartsWith(ExplainLinkParamTag))
		{
			OnClickWordExplainLink(region.linkIdx, region.linkId, Vector2.zero, isHover: false, region.localRect);
		}
		else if (m_EnableHyperLink && m_LinkClick != null)
		{
			try
			{
				m_LinkClick(region.linkId);
			}
			catch (Exception arg)
			{
				Debug.LogError($"[LHyperText] LinkClick callback error: {arg}");
			}
		}
	}

	public void OnStartPlay(LTextMeshProWriter writer)
	{
		m_cachedWriter = writer;
		m_isWriterPlaying = true;
		m_writerNextImageIdx = 0;
		m_writerNextUnderlineRegionIdx = 0;
		HideAllImages();
		HideAllUnderlines();
	}

	public void OnPlay(LTextMeshProWriter writer)
	{
		if (!m_isWriterPlaying)
		{
			return;
		}
		float currentTime = writer.CurrentTime;
		float timeInterval = writer.timeInterval;
		float charFadeDuration = writer.charFadeDuration;
		if (m_EnableImageMix)
		{
			int num = Mathf.Min(m_placeholders.Count, m_imagePool.Count);
			while (m_writerNextImageIdx < num)
			{
				int writerNextImageIdx = m_writerNextImageIdx;
				if (writerNextImageIdx >= m_phStart.Count)
				{
					break;
				}
				int num2 = m_phStart.get_Item(writerNextImageIdx);
				if (num2 < 0)
				{
					m_writerNextImageIdx++;
					continue;
				}
				float num3 = (float)num2 * timeInterval;
				if (!(currentTime >= num3))
				{
					break;
				}
				LImage lImage = m_imagePool.get_Item(writerNextImageIdx);
				if (lImage != null && lImage.sprite != null && !lImage.gameObject.activeSelf)
				{
					lImage.gameObject.SetActive(value: true);
				}
				m_writerNextImageIdx++;
			}
		}
		if (!m_EnableHyperLink || !m_HyperLinkUnderline || !m_HyperLinkDashedUnderline || !(m_DashUnderlineSprite != null) || textInfo == null)
		{
			return;
		}
		int num4 = Mathf.Min(m_linkRegions.Count, m_underlinePool.Count);
		while (m_writerNextUnderlineRegionIdx < num4)
		{
			int writerNextUnderlineRegionIdx = m_writerNextUnderlineRegionIdx;
			LinkRegion region = m_linkRegions.get_Item(writerNextUnderlineRegionIdx);
			int linkRegionLastCharIndex = GetLinkRegionLastCharIndex(region);
			if (linkRegionLastCharIndex < 0)
			{
				m_writerNextUnderlineRegionIdx++;
				continue;
			}
			float num5 = (float)linkRegionLastCharIndex * timeInterval + charFadeDuration;
			if (currentTime >= num5)
			{
				LImage lImage2 = m_underlinePool.get_Item(writerNextUnderlineRegionIdx);
				if (lImage2 != null && !lImage2.gameObject.activeSelf)
				{
					lImage2.gameObject.SetActive(value: true);
				}
				m_writerNextUnderlineRegionIdx++;
				continue;
			}
			break;
		}
	}

	public void OnStopPlay(LTextMeshProWriter writer)
	{
		m_isWriterPlaying = false;
		m_cachedWriter = null;
		if (m_EnableImageMix)
		{
			int num = Mathf.Min(m_placeholders.Count, m_imagePool.Count);
			for (int i = 0; i < num; i++)
			{
				LImage lImage = m_imagePool.get_Item(i);
				if (lImage != null && lImage.sprite != null && !lImage.gameObject.activeSelf)
				{
					lImage.gameObject.SetActive(value: true);
				}
			}
		}
		if (!m_EnableHyperLink || !m_HyperLinkUnderline || !m_HyperLinkDashedUnderline || !(m_DashUnderlineSprite != null))
		{
			return;
		}
		int num2 = Mathf.Min(m_linkRegions.Count, m_underlinePool.Count);
		for (int j = 0; j < num2; j++)
		{
			LImage lImage2 = m_underlinePool.get_Item(j);
			if (lImage2 != null && !lImage2.gameObject.activeSelf)
			{
				lImage2.gameObject.SetActive(value: true);
			}
		}
	}

	private int GetLinkRegionLastCharIndex(LinkRegion region)
	{
		if (textInfo == null || region.linkIdx < 0 || region.linkIdx >= textInfo.linkCount)
		{
			return -1;
		}
		TMP_LinkInfo tMP_LinkInfo = textInfo.linkInfo[region.linkIdx];
		int linkTextfirstCharacterIndex = tMP_LinkInfo.linkTextfirstCharacterIndex;
		int num = linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength - 1;
		for (int num2 = num; num2 >= linkTextfirstCharacterIndex; num2--)
		{
			if (num2 < textInfo.characterCount)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[num2];
				if (tMP_CharacterInfo.isVisible && tMP_CharacterInfo.lineNumber == GetRegionLineNumber(region))
				{
					return num2;
				}
			}
		}
		return num;
	}

	private int GetRegionLineNumber(LinkRegion region)
	{
		if (textInfo == null || region.linkIdx < 0 || region.linkIdx >= textInfo.linkCount)
		{
			return -1;
		}
		TMP_LinkInfo tMP_LinkInfo = textInfo.linkInfo[region.linkIdx];
		int linkTextfirstCharacterIndex = tMP_LinkInfo.linkTextfirstCharacterIndex;
		int num = linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength;
		int num2 = 0;
		int num3 = -1;
		for (int i = linkTextfirstCharacterIndex; i < num && i < textInfo.characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (tMP_CharacterInfo.isVisible && tMP_CharacterInfo.lineNumber != num3)
			{
				if (num2 == region.lineIdx)
				{
					return tMP_CharacterInfo.lineNumber;
				}
				num3 = tMP_CharacterInfo.lineNumber;
				num2++;
			}
		}
		return num3;
	}
}
