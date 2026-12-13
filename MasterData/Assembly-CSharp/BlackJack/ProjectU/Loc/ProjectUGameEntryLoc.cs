using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using GameProject.Script.Runtime.Static.GameEntry;
using UnityEngine;

namespace BlackJack.ProjectU.Loc;

public class ProjectUGameEntryLoc
{
	private Dictionary<int, string> m_gameLangTextDict = new Dictionary<int, string>();

	private const string GameEntryLangTextResPrefix = "GameEntryLang";

	private readonly string m_curLoc;

	private const string FallbackLoc = "CN";

	public string this[ProjectUGameEntryLoc_EText _1]
	{
		get
		{
			if (m_gameLangTextDict.ContainsKey((int)_1))
			{
				return m_gameLangTextDict.get_Item((int)_1);
			}
			Debug.LogError("index 找不到对应的loc key");
			return string.Empty;
		}
	}

	private static string GameEntryLangFallbackTextResPath => GetGameEntryLangTextResPath("CN");

	private string GameEntryLangTextResPath => GetGameEntryLangTextResPath(m_curLoc);

	public ProjectUGameEntryLoc(string _1)
	{
		m_curLoc = _1;
		Debug.Log($"ProjectUGameEntryLoc:{_1}");
	}

	public void ReadGameEntryLang()
	{
		foreach (string item in LoadGameEntryLang())
		{
			string pattern = ",=";
			string[] array = Regex.Split(item, pattern, RegexOptions.IgnoreCase);
			int key = int.Parse(array[0]);
			string value = array[1];
			m_gameLangTextDict.Add(key, value);
		}
	}

	private IEnumerable<string> LoadGameEntryLang()
	{
		TextAsset textAsset = Resources.Load<TextAsset>(GameEntryLangTextResPath);
		if (textAsset == null)
		{
			textAsset = Resources.Load<TextAsset>(GameEntryLangFallbackTextResPath);
		}
		using TextReader reader = new StringReader(textAsset.text);
		string text;
		while ((text = reader.ReadLine()) != null)
		{
			yield return text;
		}
	}

	private static string GetGameEntryLangTextResPath(string _1)
	{
		return string.Format("{0}/{1}/{2}_{3}", "UI", "GameEntryLocalization", "GameEntryLang", _1);
	}
}
