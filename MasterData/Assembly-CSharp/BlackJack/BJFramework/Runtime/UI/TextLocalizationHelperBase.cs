using System.Diagnostics;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

[DisallowMultipleComponent]
public abstract class TextLocalizationHelperBase : MonoBehaviour
{
	public string m_textLocalizationKey;

	[Conditional("DEBUG_LOC")]
	public static void LogToFilter(string _1, string _1, bool _1 = true)
	{
		if (_1)
		{
			UnityEngine.Debug.LogFormat("#{0}# {1}", _1, _1);
		}
		else
		{
			ConsoleProDebug.LogToFilter(_1, _1);
		}
	}
}
