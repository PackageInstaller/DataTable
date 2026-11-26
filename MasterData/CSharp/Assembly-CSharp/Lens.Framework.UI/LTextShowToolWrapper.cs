using Azur.Gameplay.Log;

namespace Lens.Framework.UI;

public class LTextShowToolWrapper
{
	public static void SwitchOpen(bool isIsOpen)
	{
		LTextStaticTextHelper.Instance.m_showTextKeyTool.SwitchOpen(isIsOpen);
	}

	public static bool IsSHowText()
	{
		MJLog.LogError("多人测试", ELogModule.MultiTeam);
		return LTextStaticTextHelper.Instance.m_showTextKeyTool.IsOpen();
	}

	public static void AddTmpString(string text, string key)
	{
		LTextStaticTextHelper.Instance.m_showTextKeyTool.AddTmpList(text, key);
	}

	public static string GetShowText(string key)
	{
		return LTextStaticTextHelper.Instance.m_showTextKeyTool.TryGetTmpText(key);
	}
}
