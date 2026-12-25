using UnityEngine;

public class UIMarginTestTool : ScriptableObject
{
	private static UIMarginTestTool m_instance;

	public int m_xOffset;

	private static readonly string path = "Assets/GameProject/Test/UI/UIMarginTestSetting.asset";

	private static UIMarginTestTool m_asset;

	public static int XOffset => 0;
}
