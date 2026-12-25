using System.Diagnostics;
using JetBrains.Annotations;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UI/BlackJack/TextMeshLocalizationHelper")]
[RequireComponent(typeof(TextMesh))]
[DisallowMultipleComponent]
public class TextMeshLocalizationHelper : TextLocalizationHelperBase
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
			GetComponent<TextMesh>().text = stringInDefaultStringTable;
		}
	}

	[Conditional("DEBUG_LOC")]
	[UsedImplicitly]
	private void ShowDebugInfo(TextMesh p1, string p2)
	{
		if (string.IsNullOrEmpty(p1.text.Trim()))
		{
			p1.text = "[None]";
			p1.color = Color.red;
			UnityEngine.Debug.LogError("TextMeshLocalizationHelper cannot be used for empty text.", this);
		}
		else if (!string.IsNullOrEmpty(p2.Trim()))
		{
			p1.text = p2;
		}
	}
}
