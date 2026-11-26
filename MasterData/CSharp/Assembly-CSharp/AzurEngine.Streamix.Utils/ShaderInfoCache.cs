using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streamix.Utils;

public class ShaderInfoCache
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ShaderInfoCache");

	private readonly Dictionary<Shader, Dictionary<string, LocalKeyword>> m_LocalKeywordCache = new Dictionary<Shader, Dictionary<string, LocalKeyword>>();

	private readonly Dictionary<Shader, List<string>> m_PassNameCache = new Dictionary<Shader, List<string>>();

	private readonly ShaderTagId m_LightModeTag = new ShaderTagId("LightMode");

	public LocalKeyword GetLocalKeyword(Shader shader, string keywordName)
	{
		if (shader == null)
		{
			sLog.Warn("GetLocalKeyword shader == null, keywordName={0}", keywordName);
			return default;
		}
		if (!m_LocalKeywordCache.TryGetValue(shader, out var value))
		{
			value = new Dictionary<string, LocalKeyword>();
			m_LocalKeywordCache.set_Item(shader, value);
		}
		if (!value.TryGetValue(keywordName, out var value2))
		{
			value2 = shader.keywordSpace.FindKeyword(keywordName);
			value.set_Item(keywordName, value2);
		}
		return value2;
	}

	public List<string> GetPassNames(Shader shader)
	{
		if (shader == null)
		{
			sLog.Warn("GetPassNames shader == null");
			return null;
		}
		if (!m_PassNameCache.TryGetValue(shader, out var value))
		{
			value = new List<string>();
			int passCount = shader.passCount;
			for (int i = 0; i < passCount; i++)
			{
				string text = shader.FindPassTagValue(i, m_LightModeTag).name;
				if (string.IsNullOrEmpty(text))
				{
					text = $"Unknown-{i}";
					sLog.Warn("GetPassNames shader {0}, pass {1}, LightMode Missing", shader.name, i);
				}
				value.Add(text);
			}
			m_PassNameCache.set_Item(shader, value);
		}
		return value;
	}

	public void Clear()
	{
		m_LocalKeywordCache.Clear();
		m_PassNameCache.Clear();
	}

	public void Dispose()
	{
		m_LocalKeywordCache.Clear();
		m_PassNameCache.Clear();
	}
}
