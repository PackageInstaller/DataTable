using Lens.Framework.Managers;
using UnityEngine;

namespace Framework.Utility;

public static class UISafeAreaUtility
{
	private static bool m_isSafeAreaOverride;

	private static Rect m_safeArea;

	public static Rect safeArea
	{
		get
		{
			if (RuntimeConfigurationManager.TryGetSafeAreaOverride(out var result))
			{
				return result;
			}
			if (m_isSafeAreaOverride)
			{
				return m_safeArea;
			}
			return Screen.safeArea;
		}
	}

	public static void SetSafeArea(Rect safeAreaOverride)
	{
		m_isSafeAreaOverride = true;
		m_safeArea = safeAreaOverride;
	}

	public static void ClearSafeArea()
	{
		m_isSafeAreaOverride = false;
	}
}
