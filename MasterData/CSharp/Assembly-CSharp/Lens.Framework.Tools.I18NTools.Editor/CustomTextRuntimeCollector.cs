using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Tools.I18NTools.Editor;

public class CustomTextRuntimeCollector : MonoBehaviour
{
	private class CollectedTextInfo
	{
		public string hierarchyPath;

		public string text;

		public string componentType;

		public string screenshotPath;

		public Vector2 screenPosition;

		public Vector2 size;

		public DateTime collectedTime;
	}

	private static CustomTextRuntimeCollector s_instance;

	private static bool s_isCollecting;

	private Dictionary<int, CollectedTextInfo> m_collectedTexts = new Dictionary<int, CollectedTextInfo>();

	private HashSet<int> m_screenshotTaken = new HashSet<int>();

	private Dictionary<string, int> m_textDuplicateMap = new Dictionary<string, int>();

	private string m_screenshotFolder;

	private bool m_useExtendedScreenshot = true;

	private readonly int m_screenshotPadding = 20;

	private readonly Color m_circleColor = Color.red;

	private readonly int m_circleThickness = 3;

	private readonly int m_minExtendedSize = 300;

	private EScreenshotMode m_screenshotMode;

	private int m_manualClickCount;

	private Dictionary<int, List<CollectedTextInfo>> m_manualClickResults = new Dictionary<int, List<CollectedTextInfo>>();
}
