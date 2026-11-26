using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.UI.CoroutineTween;
using Lens.Framework.UI.Events;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.BigWorld.Config;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Framework.UI;

[ExecuteAlways]
[AddComponentMenu("LUI/LText", 10)]
public class LText : Text, II18NTranslator, IUnbindable
{
	[Serializable]
	public class TweenCompleteEvent : UnityEvent2
	{
	}

	private struct Line
	{
		private int _startVertexIndex;

		private int _endVertexIndex;

		private int _vertexCount;

		public int StartVertexIndex => _startVertexIndex;

		public int EndVertexIndex => _endVertexIndex;

		public int VertexCount => _vertexCount;

		public Line(int startVertexIndex, int length)
		{
			_startVertexIndex = startVertexIndex;
			_endVertexIndex = length * 6 - 1 + startVertexIndex;
			_vertexCount = length * 6;
		}
	}

	public enum HorizontalAligmentType
	{
		Left,
		Center,
		Right
	}

	[SerializeField]
	public string m_StaticTextKey;

	private AssetHandle styleHandle;

	protected List<UIVertex> m_VetexList = new List<UIVertex>();

	private float m_leftMargin;

	private float m_rightMargin;

	[Tooltip("自定义字间距（和自动换行不兼容）")]
	[SerializeField]
	public float m_LetterSpacing;

	[SerializeField]
	private bool m_NumberMode;

	[SerializeField]
	private string m_Format = "{0:#}";

	[SerializeField]
	private float m_Duration = 0.5f;

	[SerializeField]
	private TweenCompleteEvent m_OnTweenComplete = new TweenCompleteEvent();

	private YTweenRunner<YFloatTween> m_TweenRunner;

	[SerializeField]
	public string m_StyleName;

	[SerializeField]
	private bool m_regionCheck;

	[SerializeField]
	private LTextSpacingConfig m_TextSpacing;

	private bool m_HasOutline;

	private Color m_OutlineColor;

	private float m_OutlineWidth;

	private bool m_usingOutlineMaterial;

	[SerializeField]
	private bool m_Enable3DUI;

	[SerializeField]
	private bool m_AutoGenerateKey;

	[SerializeField]
	private bool m_IsNoShareTransKey;

	private float m_Number;

	private bool inited;

	protected bool isSetText;

	private static string[] s_RichTextList = new string[8] { "<color=[^>]*>", "</color>", "<size=[^>]*>", "</size>", "<b>", "</b>", "<i>", "</i>" };

	[SerializeField]
	public LTextStyle m_Style;

	private static List<Line> s_tempLines = new List<Line>();

	private Material m_NewMaterial;

	private static LTextColorStyleHelper m_colorStyleHelper = new LTextColorStyleHelper();

	private FormatLangString m_FormatLangString;

	public string staticTextKey
	{
		get
		{
			return m_StaticTextKey;
		}
		set
		{
			m_StaticTextKey = value;
			RefreshStaticText();
		}
	}

	public bool autoGenerateKey
	{
		get
		{
			return m_AutoGenerateKey;
		}
		set
		{
			m_AutoGenerateKey = value;
		}
	}

	public bool isNoShareTransKey
	{
		get
		{
			return m_IsNoShareTransKey;
		}
		set
		{
			m_IsNoShareTransKey = value;
		}
	}

	public override string text
	{
		get
		{
			return base.text;
		}
		set
		{
			FreeFormatLangString();
			OnSetText();
			base.text = I18NManager.FinalizeLangText(value);
		}
	}

	public override float preferredWidth
	{
		get
		{
			TextGenerationSettings generationSettings = GetGenerationSettings(Vector2.zero);
			if (m_LetterSpacing != 0f)
			{
				string input = text;
				string[] array = s_RichTextList;
				foreach (string pattern in array)
				{
					input = Regex.Replace(input, pattern, "");
				}
				return GetLongestLineLength(input, generationSettings);
			}
			return cachedTextGeneratorForLayout.GetPreferredWidth(m_Text, generationSettings) / pixelsPerUnit;
		}
	}

	public string staticText
	{
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(m_Text))
				{
					m_Text = "";
					SetVerticesDirty();
				}
			}
			else if (m_Text != value)
			{
				m_Text = value;
				SetVerticesDirty();
				SetLayoutDirty();
			}
		}
	}

	public float letterSpacing
	{
		get
		{
			return m_LetterSpacing;
		}
		set
		{
			m_LetterSpacing = value;
		}
	}

	public bool numberMode
	{
		get
		{
			return m_NumberMode;
		}
		set
		{
			m_NumberMode = value;
		}
	}

	public string format
	{
		get
		{
			return m_Format;
		}
		set
		{
			m_Format = value;
		}
	}

	public float duration
	{
		get
		{
			return m_Duration;
		}
		set
		{
			m_Duration = value;
		}
	}

	public TweenCompleteEvent onTweenComplete
	{
		get
		{
			return m_OnTweenComplete;
		}
		set
		{
			m_OnTweenComplete = value;
		}
	}

	public float number
	{
		get
		{
			return m_Number;
		}
		set
		{
			Set(value);
		}
	}

	public LTextStyle style
	{
		get
		{
			return m_Style;
		}
		set
		{
			if (!(m_Style == value))
			{
				m_Style = value;
				m_Style?.Apply(this);
			}
		}
	}

	public bool fontOutline
	{
		get
		{
			return m_HasOutline;
		}
		set
		{
			if (m_HasOutline != value)
			{
				m_HasOutline = value;
				SetMat();
			}
		}
	}

	public Color fontOutlineColor
	{
		get
		{
			return m_OutlineColor;
		}
		set
		{
			if (!(m_OutlineColor == value))
			{
				m_OutlineColor = value;
				if (m_HasOutline)
				{
					SetMat();
				}
			}
		}
	}

	public float fontOutlineWidth
	{
		get
		{
			return m_OutlineWidth;
		}
		set
		{
			if (m_OutlineWidth != value)
			{
				m_OutlineWidth = value;
				if (m_HasOutline)
				{
					SetMat();
				}
			}
		}
	}

	public bool enable3DUI
	{
		get
		{
			return m_Enable3DUI;
		}
		set
		{
			if (m_Enable3DUI != value)
			{
				m_Enable3DUI = value;
				_Refresh();
			}
		}
	}

	private void OnSetText()
	{
		isSetText = true;
		m_StaticTextKey = "";
	}

	private float GetLongestLineLength(string text, TextGenerationSettings settings)
	{
		float num = 0f;
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			int num2 = text2.Count(StringSpaceCharComparer);
			float y = (float)(text2.Length - num2 - 1) * m_LetterSpacing + cachedTextGeneratorForLayout.GetPreferredWidth(text2, settings) / pixelsPerUnit + 2f;
			num = math.max(num, y);
		}
		return num;
	}

	private static bool StringSpaceCharComparer(char c)
	{
		return c == ' ';
	}

	protected virtual void Set(float value)
	{
		if (!inited)
		{
			inited = true;
			m_Number = value;
			text = string.Format(m_Format, value);
		}
		else
		{
			if (Mathf.Approximately(m_Number, value))
			{
				return;
			}
			if (numberMode)
			{
				YFloatTween info = default;
				info.startValue = m_Number;
				info.targetValue = value;
				info.duration = m_Duration;
				info.AddOnChangedCallback((float val, bool finish) =>
				{
					text = string.Format(m_Format, val);
					if (finish)
					{
						onTweenComplete?.Invoke();
					}
				});
				m_TweenRunner.StartTween(info);
			}
			else
			{
				text = string.Format(m_Format, value);
			}
			m_Number = value;
		}
	}

	protected LText()
	{
		if (m_TweenRunner == null)
		{
			m_TweenRunner = new YTweenRunner<YFloatTween>();
		}
		m_TweenRunner.Init(this);
	}

	protected override void Awake()
	{
		base.Awake();
		I18NManager.RegisterI18NEvent(this);
		UpdateLanguage();
	}

	private void HandleStaticText()
	{
		if (!isSetText && autoGenerateKey)
		{
			RefreshStaticText();
		}
	}

	private void CheckStaticTextTranslateKeyConfig()
	{
		if (Application.isPlaying && !isSetText && string.IsNullOrEmpty(staticTextKey) && LTextStaticTextHelper.TextNeedTrans(text) && !text.StartsWith("MI_"))
		{
			text = "MI_" + text;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		FreeFormatLangString();
		ClearBindings();
		I18NManager.UnregisterI18NEvent(this);
	}

	public void ClearBindings()
	{
		m_OnTweenComplete?.RemoveAllListeners();
		if (m_NewMaterial != null)
		{
			AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
		}
		styleHandle?.Release();
		styleHandle = null;
		if (m_colorStyleHelper != null)
		{
			m_colorStyleHelper.OnDestroy();
		}
		FreeFormatLangString();
	}

	public void LoadColorStyle(string name)
	{
		if (ColorUtility.TryParseHtmlString(name, out var color))
		{
			this.color = color;
		}
		else if (m_colorStyleHelper != null)
		{
			MJLog.LogError("Obsolete: LText {0} Unuseable ColorStyle {1}", gameObject.name, name, ELogModule.UIMgr);
			m_colorStyleHelper.GetTextColorStyle(name)?.Apply(this);
		}
	}

	public LTextStyle GetTextStyle()
	{
		return null;
	}

	protected void ProcessSpacingVertices(VertexHelper vh)
	{
		if ((bool)m_TextSpacing)
		{
			ProcessConfigSpacingVertices(vh);
			return;
		}
		HorizontalAligmentType horizontalAligmentType = ((alignment != TextAnchor.LowerLeft && alignment != TextAnchor.MiddleLeft && alignment != TextAnchor.UpperLeft) ? ((alignment == TextAnchor.LowerCenter || alignment == TextAnchor.MiddleCenter || alignment == TextAnchor.UpperCenter) ? HorizontalAligmentType.Center : HorizontalAligmentType.Right) : HorizontalAligmentType.Left);
		int num = 0;
		string[] array;
		if (IsSpaceOrReturnMeshExist(m_VetexList))
		{
			array = text.Split('\n');
			num = 1;
		}
		else
		{
			array = text.Replace(" ", "").Split('\n');
			num = 0;
		}
		s_tempLines.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				s_tempLines.Add(new Line(0, array[i].Length + num));
			}
			else if (i > 0 && i < array.Length - 1)
			{
				s_tempLines.Add(new Line(s_tempLines.get_Item(i - 1).EndVertexIndex + 1, array[i].Length + num));
			}
			else
			{
				s_tempLines.Add(new Line(s_tempLines.get_Item(i - 1).EndVertexIndex + 1, array[i].Length));
			}
		}
		for (int j = 0; j < s_tempLines.Count; j++)
		{
			Line line = s_tempLines.get_Item(j);
			float num2 = 0f;
			for (int k = line.StartVertexIndex; k <= line.EndVertexIndex; k++)
			{
				if (k < 0 || k >= m_VetexList.Count)
				{
					continue;
				}
				UIVertex uIVertex = m_VetexList.get_Item(k);
				int num3 = line.EndVertexIndex - line.StartVertexIndex;
				if (num == 1 && j == s_tempLines.Count - 1)
				{
					num3 += 6;
				}
				if (k > 5 && k % 6 == 0 && Mathf.Abs(m_VetexList.get_Item(k - 5).position.y - m_VetexList.get_Item(k).position.y) > (float)fontSize)
				{
					switch (horizontalAligmentType)
					{
					case HorizontalAligmentType.Left:
						num2 = m_LetterSpacing * (float)((k - line.StartVertexIndex) / 6);
						break;
					case HorizontalAligmentType.Center:
						num2 = m_LetterSpacing * ((float)((k - line.StartVertexIndex) / 6 - num3 / 12) + 1.5f);
						break;
					}
				}
				switch (horizontalAligmentType)
				{
				case HorizontalAligmentType.Left:
					uIVertex.position += new Vector3(m_LetterSpacing * (float)((k - line.StartVertexIndex) / 6) - num2, 0f, 0f);
					break;
				case HorizontalAligmentType.Right:
					uIVertex.position += new Vector3(m_LetterSpacing * ((float)(-(num3 - k + line.StartVertexIndex) / 6) - 0.5f), 0f, 0f);
					break;
				default:
				{
					float num4 = ((num3 / 6 % 2 == 0) ? 0.5f : 0f);
					uIVertex.position += new Vector3(m_LetterSpacing * ((float)((k - line.StartVertexIndex) / 6 - num3 / 12) + num4) - num2, 0f, 0f);
					break;
				}
				}
				m_VetexList.set_Item(k, uIVertex);
				if (k % 6 <= 2)
				{
					vh.SetUIVertex(uIVertex, k / 6 * 4 + k % 6);
				}
				if (k % 6 == 4)
				{
					vh.SetUIVertex(uIVertex, k / 6 * 4 + k % 6 - 1);
				}
			}
		}
	}

	protected void ProcessConfigSpacingVertices(VertexHelper vh)
	{
		Font font = base.font;
		HorizontalAligmentType horizontalAligmentType = ((alignment != TextAnchor.LowerLeft && alignment != TextAnchor.MiddleLeft && alignment != TextAnchor.UpperLeft) ? ((alignment == TextAnchor.LowerCenter || alignment == TextAnchor.MiddleCenter || alignment == TextAnchor.UpperCenter) ? HorizontalAligmentType.Center : HorizontalAligmentType.Right) : HorizontalAligmentType.Left);
		int num = 0;
		string[] array;
		if (IsSpaceOrReturnMeshExist(m_VetexList))
		{
			array = text.Split('\n');
			num = 1;
		}
		else
		{
			array = text.Replace(" ", "").Split('\n');
			num = 0;
		}
		s_tempLines.Clear();
		float[] array2 = new float[array.Length];
		List<float>[] array3 = new List<float>[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array3[i] = new List<float>();
			for (int j = 0; j < array[i].Length; j++)
			{
				if (font.GetCharacterInfo(array[i].get_Chars(j), out var info, fontSize, fontStyle))
				{
					float num2 = 1f;
					if (j + 1 < array[i].Length)
					{
						num2 = m_TextSpacing.GetValueByChars(array[i].get_Chars(j), array[i].get_Chars(j + 1));
					}
					if (j == 0 && horizontalAligmentType == HorizontalAligmentType.Left)
					{
						m_leftMargin = m_TextSpacing.GetAdditionalParams(array[i].get_Chars(j)).m_leftMargin;
					}
					else if (j + 1 == array[i].Length && horizontalAligmentType == HorizontalAligmentType.Right)
					{
						m_rightMargin = m_TextSpacing.GetAdditionalParams(array[i].get_Chars(j)).m_RightMargin;
					}
					float num3 = num2 + (float)info.advance + m_LetterSpacing;
					array3[i].Add(num3);
					array2[i] += num3;
				}
				else
				{
					float num4 = (float)fontSize * 0.5f + m_LetterSpacing;
					array3[i].Add(num4);
					array2[i] += num4;
				}
			}
			if (i == 0)
			{
				s_tempLines.Add(new Line(0, array[i].Length + num));
			}
			else if (i > 0 && i < array.Length - 1)
			{
				s_tempLines.Add(new Line(s_tempLines.get_Item(i - 1).EndVertexIndex + 1, array[i].Length + num));
			}
			else
			{
				s_tempLines.Add(new Line(s_tempLines.get_Item(i - 1).EndVertexIndex + 1, array[i].Length));
			}
		}
		for (int k = 0; k < s_tempLines.Count; k++)
		{
			Line line = s_tempLines.get_Item(k);
			float x = 0f;
			int num5 = 0;
			float num6 = 0f;
			for (int l = line.StartVertexIndex; l <= line.EndVertexIndex; l++)
			{
				if (l < 0 || l >= m_VetexList.Count)
				{
					continue;
				}
				UIVertex uIVertex = m_VetexList.get_Item(l);
				if (l % 6 == 0 && num5 < array3[k].Count)
				{
					float num7 = array3[k].get_Item(num5);
					switch (horizontalAligmentType)
					{
					case HorizontalAligmentType.Left:
						x = num6 + m_leftMargin;
						num6 += num7;
						break;
					case HorizontalAligmentType.Right:
						x = 0f - (array2[k] - num6) - m_rightMargin;
						num6 += num7;
						break;
					case HorizontalAligmentType.Center:
						x = num6 - array2[k] * 0.5f + (m_leftMargin - m_rightMargin) * 0.5f;
						num6 += num7;
						break;
					}
					num5++;
				}
				uIVertex.position += new Vector3(x, 0f, 0f);
				m_VetexList.set_Item(l, uIVertex);
				if (l % 6 <= 2)
				{
					vh.SetUIVertex(uIVertex, l / 6 * 4 + l % 6);
				}
				if (l % 6 == 4)
				{
					vh.SetUIVertex(uIVertex, l / 6 * 4 + l % 6 - 1);
				}
			}
		}
	}

	private bool IsSpaceOrReturnMeshExist(List<UIVertex> vertices)
	{
		for (int i = 0; i <= vertices.Count; i += 6)
		{
			if (i >= 0 && i < vertices.Count && i % 6 == 0 && vertices.get_Item(i).position == vertices.get_Item(i + 1).position)
			{
				return true;
			}
		}
		return false;
	}

	protected void ProcessOutlineVertices()
	{
		float num = (canvas ? (fontOutlineWidth * canvas.scaleFactor) : fontOutlineWidth);
		material.SetFloat("_OutlineWidth", num);
		int i = 0;
		for (int num2 = m_VetexList.Count - 3; i <= num2; i += 3)
		{
			UIVertex pVertex = m_VetexList.get_Item(i);
			UIVertex pVertex2 = m_VetexList.get_Item(i + 1);
			UIVertex pVertex3 = m_VetexList.get_Item(i + 2);
			float min = GetMin(pVertex.position.x, pVertex2.position.x, pVertex3.position.x);
			float min2 = GetMin(pVertex.position.y, pVertex2.position.y, pVertex3.position.y);
			float max = GetMax(pVertex.position.x, pVertex2.position.x, pVertex3.position.x);
			float max2 = GetMax(pVertex.position.y, pVertex2.position.y, pVertex3.position.y);
			Vector2 pPosCenter = new Vector2(min + max, min2 + max2) * 0.5f;
			Vector2 vector = pVertex.position;
			Vector2 vector2 = pVertex2.position;
			Vector2 vector3 = pVertex3.position;
			Vector2 pTriangleX;
			Vector2 pTriangleY;
			Vector2 pUVX;
			Vector2 pUVY;
			if (Mathf.Abs(Vector2.Dot((vector2 - vector).normalized, Vector2.right)) > Mathf.Abs(Vector2.Dot((vector3 - vector2).normalized, Vector2.right)))
			{
				pTriangleX = vector2 - vector;
				pTriangleY = vector3 - vector2;
				pUVX = pVertex2.uv0 - pVertex.uv0;
				pUVY = pVertex3.uv0 - pVertex2.uv0;
			}
			else
			{
				pTriangleX = vector3 - vector2;
				pTriangleY = vector2 - vector;
				pUVX = pVertex3.uv0 - pVertex2.uv0;
				pUVY = pVertex2.uv0 - pVertex.uv0;
			}
			Vector2 min3 = GetMin(pVertex.uv0, pVertex2.uv0, pVertex3.uv0);
			Vector2 max3 = GetMax(pVertex.uv0, pVertex2.uv0, pVertex3.uv0);
			Vector4 pUVOriginMax = new Vector4(0f, 0f, max3.x, max3.y);
			pVertex = SetNewPosAndUV(pVertex, num, pPosCenter, pTriangleX, pTriangleY, pUVX, pUVY, min3, pUVOriginMax);
			pVertex2 = SetNewPosAndUV(pVertex2, num, pPosCenter, pTriangleX, pTriangleY, pUVX, pUVY, min3, pUVOriginMax);
			pVertex3 = SetNewPosAndUV(pVertex3, num, pPosCenter, pTriangleX, pTriangleY, pUVX, pUVY, min3, pUVOriginMax);
			m_VetexList.set_Item(i, pVertex);
			m_VetexList.set_Item(i + 1, pVertex2);
			m_VetexList.set_Item(i + 2, pVertex3);
		}
	}

	private void SetMat()
	{
		if (m_HasOutline)
		{
			Material material = m_Style.outlineMaterial;
			if (material == null)
			{
				material = CreateOutlineMaterial();
				if (material == null)
				{
					return;
				}
			}
			this.material = material;
			m_usingOutlineMaterial = true;
			if ((bool)canvas)
			{
				AdditionalCanvasShaderChannels additionalShaderChannels = canvas.additionalShaderChannels;
				AdditionalCanvasShaderChannels additionalCanvasShaderChannels = AdditionalCanvasShaderChannels.Tangent;
				if ((additionalShaderChannels & additionalCanvasShaderChannels) != additionalCanvasShaderChannels)
				{
					canvas.additionalShaderChannels |= additionalCanvasShaderChannels;
				}
				additionalCanvasShaderChannels = AdditionalCanvasShaderChannels.TexCoord1;
				if ((additionalShaderChannels & additionalCanvasShaderChannels) != additionalCanvasShaderChannels)
				{
					canvas.additionalShaderChannels |= additionalCanvasShaderChannels;
				}
			}
			_Refresh();
		}
		else if (m_usingOutlineMaterial)
		{
			this.material = null;
			m_usingOutlineMaterial = false;
		}
	}

	public Material CreateOutlineMaterial()
	{
		AzurRendererData azurRendererData = UniversalRenderPipeline.asset?.sceneRendererData as AzurRendererData;
		if (azurRendererData != null && azurRendererData.shaders.newoutline != null)
		{
			if (m_NewMaterial != null)
			{
				AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
			}
			Shader newoutline = azurRendererData.shaders.newoutline;
			m_NewMaterial = AssetManager.Instance.NewMaterial("LText", newoutline);
			m_NewMaterial.EnableKeyword("FIX_TO_GAMMA");
			return m_NewMaterial;
		}
		return null;
	}

	private void _Refresh()
	{
		if (!(material == null))
		{
			material.SetColor("_OutlineColor", fontOutlineColor);
			material.SetFloat("_EnableScaleClamp", enable3DUI ? 1 : 0);
			SetAllDirty();
		}
	}

	private UIVertex SetNewPosAndUV(UIVertex pVertex, float pOutLineWidth, Vector2 pPosCenter, Vector2 pTriangleX, Vector2 pTriangleY, Vector2 pUVX, Vector2 pUVY, Vector2 pUVOriginMin, Vector4 pUVOriginMax)
	{
		Vector3 position = pVertex.position;
		float num = ((position.x > pPosCenter.x) ? pOutLineWidth : (0f - pOutLineWidth));
		float num2 = ((position.y > pPosCenter.y) ? pOutLineWidth : (0f - pOutLineWidth));
		position.x += num;
		position.y += num2;
		pVertex.position = position;
		Vector2 vector = pVertex.uv0;
		vector += pUVX / pTriangleX.magnitude * num * ((Vector2.Dot(pTriangleX, Vector2.right) > 0f) ? 1 : (-1));
		vector += pUVY / pTriangleY.magnitude * num2 * ((Vector2.Dot(pTriangleY, Vector2.up) > 0f) ? 1 : (-1));
		pVertex.uv0 = vector;
		pVertex.uv1 = pUVOriginMin;
		pVertex.tangent = pUVOriginMax;
		return pVertex;
	}

	private float GetMin(float pA, float pB, float pC)
	{
		return Mathf.Min(Mathf.Min(pA, pB), pC);
	}

	private float GetMax(float pA, float pB, float pC)
	{
		return Mathf.Max(Mathf.Max(pA, pB), pC);
	}

	private Vector2 GetMin(Vector2 pA, Vector2 pB, Vector2 pC)
	{
		return new Vector2(GetMin(pA.x, pB.x, pC.x), GetMin(pA.y, pB.y, pC.y));
	}

	private Vector2 GetMax(Vector2 pA, Vector2 pB, Vector2 pC)
	{
		return new Vector2(GetMax(pA.x, pB.x, pC.x), GetMax(pA.y, pB.y, pC.y));
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		base.OnPopulateMesh(vh);
		if (fontOutline || m_LetterSpacing != 0f)
		{
			vh.GetUIVertexStream(m_VetexList);
			if (m_LetterSpacing != 0f)
			{
				ProcessSpacingVertices(vh);
			}
			if (fontOutline)
			{
				ProcessOutlineVertices();
			}
			vh.Clear();
			vh.AddUIVertexTriangleStream(m_VetexList);
		}
	}

	public void SetLangString(LangString ls, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		SetLangString(ls.group, ls.langKey, param1, param2, param3, param4, param5, param6);
	}

	public void SetLangString(LangString ls, params object[] param)
	{
		SetLangString(ls.group, ls.langKey, param);
	}

	public void SetLangString(string group, long langKey, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		if (m_FormatLangString == null)
		{
			m_FormatLangString = FormatLangString.Get();
		}
		m_FormatLangString.SetLangString(group, langKey, param1, param2, param3, param4, param5, param6);
		RefreshLangString();
	}

	public void SetLangString(string group, long langKey, params object[] param)
	{
		if (m_FormatLangString == null)
		{
			m_FormatLangString = FormatLangString.Get();
		}
		m_FormatLangString.SetLangString(group, langKey, param);
		RefreshLangString();
	}

	public void SetLangString(FormatLangString formatLangString)
	{
		if (m_FormatLangString != formatLangString)
		{
			FreeFormatLangString();
			m_FormatLangString = formatLangString;
		}
		RefreshLangString();
	}

	private void RefreshLangString()
	{
		if (m_FormatLangString != null)
		{
			base.text = m_FormatLangString.Value;
			OnSetText();
		}
	}

	private void RefreshStaticText()
	{
		if (!string.IsNullOrEmpty(staticTextKey))
		{
			string value = LTextStaticTextHelper.Instance.GetStaticText(staticTextKey);
			if (!string.IsNullOrEmpty(value))
			{
				staticText = value;
			}
		}
	}

	public void FreeFormatLangString()
	{
		if (m_FormatLangString != null)
		{
			FormatLangString.Free(m_FormatLangString);
			m_FormatLangString = null;
		}
	}

	public object GetLanguageResource()
	{
		return style;
	}

	public string GetResourcePath()
	{
		return "UI/FontStyle/" + m_StyleName + ".asset";
	}

	public void SetResourcePath(string path)
	{
		font = null;
	}

	public bool ShouldCheckRegion()
	{
		return true;
	}

	public void OnLanguageChange(I18NConst.ELanguage language)
	{
		string language2 = I18NConst.LanguageEnum2Tag.get_Item(language);
		UpdateLanguage(language2);
	}

	private void UpdateLanguage(string language = null)
	{
		if (string.IsNullOrEmpty(language))
		{
			language = I18NManager.CurLanguageTag;
		}
		if (!m_regionCheck)
		{
			LTextStaticTextHelper.Instance.SetNeedsReloading();
			HandleStaticText();
			RefreshLangString();
			if (m_Style != null)
			{
				m_Style.Apply(this);
			}
			else if (font == null)
			{
				font = LTextAssetManager.Instance.GetLTextFont("a00.otf", this);
			}
		}
	}
}
