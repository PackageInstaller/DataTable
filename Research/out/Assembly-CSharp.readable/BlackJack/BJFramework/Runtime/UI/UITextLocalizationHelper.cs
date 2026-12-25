using System.Diagnostics;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UI/BlackJack/TextLocalizationHelper")]
[RequireComponent(typeof(Text))]
[DisallowMultipleComponent]
public class UITextLocalizationHelper : TextLocalizationHelperBase
{
	private void Awake()
	{
	}

	[Conditional("USE_LOC")]
	public void LoadLocalizedString()
	{
		if (GameManager.Instance != null && GameManager.Instance.StringTableManager != null)
		{
			string stringInDefaultStringTable = GameManager.Instance.StringTableManager.GetStringInDefaultStringTable(m_textLocalizationKey);
			GetComponent<Text>().text = stringInDefaultStringTable;
		}
	}

	[Conditional("DEBUG_LOC")]
	[UsedImplicitly]
	private void ShowDebugInfo(Text p1, string p2)
	{
		if (string.IsNullOrEmpty(p1.text.Trim()))
		{
			p1.text = "[None]";
			p1.color = Color.red;
			UnityEngine.Debug.LogError("UITextLocalizationHelper cannot be used for empty text.", this);
		}
		else if (!string.IsNullOrEmpty(p2.Trim()))
		{
			p1.text = p2;
		}
	}
}
