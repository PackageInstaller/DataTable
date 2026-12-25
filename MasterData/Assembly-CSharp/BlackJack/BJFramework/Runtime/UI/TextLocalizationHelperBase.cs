using System.Diagnostics;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

[DisallowMultipleComponent]
public abstract class TextLocalizationHelperBase : MonoBehaviour
{
	public string m_textLocalizationKey;

	[Conditional("DEBUG_LOC")]
	public static void LogToFilter(string p1, string p2, bool p3 = true)
	{
		if (p3)
		{
			UnityEngine.Debug.LogFormat("#{0}# {1}", p2, p1);
		}
		else
		{
			ConsoleProDebug.LogToFilter(p1, p2);
		}
	}
}
