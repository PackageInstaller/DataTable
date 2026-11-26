using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.BigWorld.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LTextMeshProUGUI : TextMeshProUGUI, II18NTranslator, IUnbindable
{
	private LTextMeshProClicker m_linkClicker;

	private AssetOperation m_assetOperation;

	[SerializeField]
	protected LTMPStyle m_Style;

	private bool styleApply;

	private bool m_isRefreshingStyle;

	public string colorStyleName;

	public string fontStyleName;

	[SerializeField]
	private string m_WordsKey;

	[SerializeField]
	private bool m_EnableOverlay;

	[SerializeField]
	private string m_StaticTextKey;

	[SerializeField]
	private bool m_AutoGenerateKey;

	[SerializeField]
	private bool m_IsNoShareTransKey;

	[SerializeField]
	private bool m_FullStringGradient = true;

	[SerializeField]
	private string m_FontAssetPath;

	[SerializeField]
	private string m_FontMaterialName;

	[SerializeField]
	private ETMPFontType m_FontType;

	protected bool isSetText;

	private FormatLangString m_FormatLangString;

	private static LTextColorStyleHelper m_colorStyleHelper = new LTextColorStyleHelper();

	public string fontAssetPath
	{
		get
		{
			return m_FontAssetPath;
		}
		set
		{
			m_FontAssetPath = value;
		}
	}

	public LTMPStyle style => m_Style;

	public string fontMaterialName
	{
		get
		{
			return m_FontMaterialName;
		}
		set
		{
			m_FontMaterialName = value;
		}
	}

	public string wordsKey
	{
		get
		{
			return m_WordsKey;
		}
		set
		{
			m_WordsKey = value;
			RefreshLangString();
		}
	}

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

	public string staticText
	{
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(text))
				{
					base.text = "";
				}
			}
			else if (text != value)
			{
				base.text = value;
			}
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
			base.text = I18NManager.FinalizeLangText(value);
			OnSetText();
		}
	}

	public override float preferredHeight
	{
		get
		{
			if (!isAwake)
			{
				UpdateLanguage();
			}
			return base.preferredHeight;
		}
	}

	public bool isAwake { get; private set; }

	public void RefreshStyle()
	{
		if (m_isRefreshingStyle)
		{
			return;
		}
		m_isRefreshingStyle = true;
		try
		{
			if (m_Style != null)
			{
				if (styleApply)
				{
					styleApply = false;
					m_Style.Release(this);
				}
				if (m_Style.Apply(this) == ApplyResult.CreatedShared)
				{
					styleApply = true;
				}
			}
		}
		finally
		{
			m_isRefreshingStyle = false;
		}
	}

	public void StyleCopyFrom(LTMPStyle style)
	{
		if (m_Style == null)
		{
			m_Style = style.Clone();
		}
		else
		{
			m_Style.CopyFrom(style);
		}
		RefreshStyle();
	}

	protected override void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor)
	{
		base.SaveGlyphVertexInfo(padding, style_padding, vertexColor);
		if (m_enableVertexGradient && m_FullStringGradient)
		{
			TMP_CharacterInfo tMP_CharacterInfo = m_textInfo.characterInfo[m_characterCount];
			float num = (float)m_characterCount / (float)text.Length;
			float t = num + 1f / (float)text.Length;
			Color32 color = tMP_CharacterInfo.vertex_BL.color;
			Color32 color2 = tMP_CharacterInfo.vertex_BR.color;
			Color32 color3 = tMP_CharacterInfo.vertex_TL.color;
			Color32 color4 = tMP_CharacterInfo.vertex_TR.color;
			Color.Lerp(color, color4, num);
			tMP_CharacterInfo.vertex_BL.color = Color.Lerp(color, color2, num);
			tMP_CharacterInfo.vertex_BR.color = Color.Lerp(color, color2, t);
			tMP_CharacterInfo.vertex_TL.color = Color.Lerp(color3, color4, num);
			tMP_CharacterInfo.vertex_TR.color = Color.Lerp(color3, color4, t);
			m_textInfo.characterInfo[m_characterCount] = tMP_CharacterInfo;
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

	private void SetLangString(string group, long langKey, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		if (m_FormatLangString == null)
		{
			m_FormatLangString = FormatLangString.Get();
		}
		m_FormatLangString.SetLangString(group, langKey, param1, param2, param3, param4, param5, param6);
		RefreshLangString();
	}

	private void SetLangString(string group, long langKey, params object[] param)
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
		if (!string.IsNullOrEmpty(m_WordsKey))
		{
			text = TDWordsTable.Get(m_WordsKey);
		}
		else if (m_FormatLangString != null)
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

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_EnableOverlay)
		{
			isOverlay = true;
		}
	}

	public void LoadColorStyle(string name)
	{
		if (m_colorStyleHelper != null && !string.IsNullOrEmpty(name))
		{
			LTextColorStyle textColorStyle = m_colorStyleHelper.GetTextColorStyle(name);
			if ((bool)textColorStyle)
			{
				color = textColorStyle.Color;
			}
		}
	}

	protected virtual void OnSetText()
	{
		isSetText = true;
		staticTextKey = "";
		string text = this.text;
		if (!string.IsNullOrEmpty(text) && text.Contains("<link=") && text.Contains("</link>") && (object)m_linkClicker == null)
		{
			m_linkClicker = gameObject.AddComponent<LTextMeshProClicker>();
		}
	}

	public void SetColorGradient(Color color0, Color color1, Color color2, Color color3)
	{
		if (m_enableVertexGradient)
		{
			colorGradient = new VertexGradient(color0, color1, color2, color3);
		}
	}

	public void SetFontAsset(string fontName)
	{
		TMP_FontAsset tMPFont = LTextAssetManager.Instance.GetTMPFont("UI/FontAsset/" + fontName + ".asset", this);
		if (tMPFont != null && tMPFont != font)
		{
			font = tMPFont;
			RefreshStyle();
		}
	}

	public void SetFontAsset(ETMPFontType fontType, bool noCache = false)
	{
		TMP_FontAsset tMPFont = LTextAssetManager.Instance.GetTMPFont(fontType, this);
		if (tMPFont != null)
		{
			font = tMPFont;
			RefreshStyle();
		}
	}

	public void SetFontMaterial(string matName, string language = null)
	{
		if (string.IsNullOrEmpty(matName))
		{
			return;
		}
		string address = "UI/FontAsset/" + matName + ".mat";
		if (m_assetOperation.IsValid)
		{
			m_assetOperation.Dispose();
		}
		m_assetOperation = AssetManager.Instance.LoadAssetSync<Material>(address, EAssetOperationModule.UI);
		if (m_assetOperation.Success)
		{
			Material asset = m_assetOperation.GetAsset<Material>();
			if (asset != null)
			{
				fontMaterial = asset;
			}
		}
		else
		{
			m_assetOperation.Dispose();
		}
	}

	public void SetDecorateTxt(string key)
	{
		if (!string.IsNullOrEmpty(key))
		{
			string value = TDOriginTextTable.GetValue(key);
			text = value;
		}
	}

	protected override void OnDestroy()
	{
		isAwake = false;
		base.OnDestroy();
		ClearBindings();
		I18NManager.UnregisterI18NEvent(this);
	}

	public void ClearBindings()
	{
		m_assetOperation.Dispose();
		FreeFormatLangString();
		if (!isAwake && styleApply)
		{
			m_Style.Release(this);
			styleApply = false;
		}
	}

	public object GetLanguageResource()
	{
		return font;
	}

	public string GetResourcePath()
	{
		return fontAssetPath;
	}

	public void SetResourcePath(string path)
	{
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
		if (font == null)
		{
			font = LTextAssetManager.Instance.GetTMPFont(m_FontType, this);
		}
		LTMPStyle lTMPStyle = m_Style;
		if (lTMPStyle != null && lTMPStyle.enable)
		{
			RefreshStyle();
		}
		HandleStaticText();
		RefreshLangString();
	}

	private void HandleStaticText()
	{
		if (!isSetText && m_AutoGenerateKey)
		{
			RefreshStaticText();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		I18NManager.RegisterI18NEvent(this);
		UpdateLanguage();
		isAwake = true;
	}

	private void CheckStaticTextTranslateKeyConfig()
	{
		if (Application.isPlaying && (!(font != null) || !(font.name == "sdf_font_origin")) && !isSetText && string.IsNullOrEmpty(staticTextKey) && LTextStaticTextHelper.TextNeedTrans(text) && !text.StartsWith("MI_"))
		{
			text = "MI_" + text;
		}
	}

	public override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		m_havePropertiesChanged = true;
	}

	protected override void GenerateTextMesh()
	{
		base.GenerateTextMesh();
		List<IMeshModifier> list = ListPool2<IMeshModifier>.Get();
		GetComponents(list);
		if (list.Count == 0)
		{
			return;
		}
		if (m_canvasRenderer.GetMesh() != null)
		{
			ModifyTMPMesh(mesh, list);
			m_canvasRenderer.SetMesh(mesh);
		}
		for (int i = 1; i < m_textInfo.materialCount; i++)
		{
			if (m_subTextObjects[i].canvasRenderer.GetMesh() != null)
			{
				ModifyTMPMesh(m_subTextObjects[i].mesh, list);
				m_subTextObjects[i].canvasRenderer.SetMesh(m_subTextObjects[i].mesh);
			}
		}
		ListPool2<IMeshModifier>.Release(list);
	}

	private void ModifyTMPMesh(Mesh mesh, List<IMeshModifier> components)
	{
		using (VertexHelper vertexHelper = new VertexHelper(mesh))
		{
			for (int i = 0; i < vertexHelper.currentVertCount; i++)
			{
				UIVertex vertex = default;
				vertexHelper.PopulateUIVertex(ref vertex, i);
				vertex.uv3 = UnpackUV(vertex.uv1.x);
				vertexHelper.SetUIVertex(vertex, i);
			}
			for (int j = 0; j < components.Count; j++)
			{
				components.get_Item(j).ModifyMesh(vertexHelper);
			}
			for (int k = 0; k < vertexHelper.currentVertCount; k++)
			{
				UIVertex vertex2 = default;
				vertexHelper.PopulateUIVertex(ref vertex2, k);
				float x = PackUV(vertex2.uv3.z, vertex2.uv3.w);
				vertex2.uv1 = new Vector4(x, vertex2.uv1.y, 0f, 0f);
				vertexHelper.SetUIVertex(vertex2, k);
			}
			vertexHelper.FillMesh(mesh, 2);
		}
		mesh.RecalculateBounds();
	}
}
