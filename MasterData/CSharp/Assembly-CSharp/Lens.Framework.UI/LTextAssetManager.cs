using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTextAssetManager
{
	private static readonly Dictionary<string, string> s_lowMemoryRule = new Dictionary<string, string>
	{
		["b00.otf"] = "a00.otf",
		["UI/FontAsset/sdf_b00.asset"] = "UI/FontAsset/sdf_a00.asset"
	};

	private static readonly Dictionary<string, string> s_extremelylowMemoryRule = new Dictionary<string, string>
	{
		["b00.otf"] = "a00.otf",
		["c00.otf"] = "a00.otf",
		["UI/FontAsset/sdf_b00.asset"] = "UI/FontAsset/sdf_a00.asset",
		["UI/FontAsset/sdf_c00.asset"] = "UI/FontAsset/sdf_a00.asset"
	};

	private static LTextAssetManager _instance;

	private readonly LTextAssetNoUnload<TMP_FontAsset> m_tmpFontHelper;

	private readonly LTextAssetNoUnload<Font> m_textFontHelper;

	public static bool UseCommonLanguage => false;

	public static LTextAssetManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LTextAssetManager();
			}
			return _instance;
		}
	}

	public static ETMPFontType GetFontTypeFromAsset(TMP_FontAsset font)
	{
		return ETMPFontType.Unknown;
	}

	public LTextAssetManager()
	{
		m_tmpFontHelper = new LTextAssetNoUnload<TMP_FontAsset>("{0}");
		m_textFontHelper = new LTextAssetNoUnload<Font>("UI/Font/{0}");
	}

	public Font GetLTextFont(string name, LText text)
	{
		return m_textFontHelper.GetAsset(name);
	}

	public TMP_FontAsset GetTMPFont(string name, LTextMeshProUGUI tmp = null)
	{
		return m_tmpFontHelper.GetAsset(name);
	}

	public TMP_FontAsset GetTMPFont(ETMPFontType font, LTextMeshProUGUI tmp = null)
	{
		string tMPFontAssetPath = GetTMPFontAssetPath(font);
		if (string.IsNullOrEmpty(tMPFontAssetPath))
		{
			return null;
		}
		return GetTMPFont(tMPFontAssetPath, tmp);
	}

	public string GetTMPFontAssetPath(ETMPFontType font)
	{
		return font switch
		{
			ETMPFontType.A00 => "UI/FontAsset/sdf_a00.asset", 
			ETMPFontType.B00 => "UI/FontAsset/sdf_b00.asset", 
			ETMPFontType.C00 => "UI/FontAsset/sdf_c00.asset", 
			ETMPFontType.Origin => "UI/FontAsset/sdf_font_origin.asset", 
			ETMPFontType.FallbackA00 => "UI/FontAsset/sdf_a00.asset", 
			ETMPFontType.FallbackB00 => "UI/FontAsset/sdf_b00.asset", 
			ETMPFontType.FallbackC00 => "UI/FontAsset/sdf_c00.asset", 
			_ => "UI/FontAsset/sdf_a00.asset", 
		};
	}
}
