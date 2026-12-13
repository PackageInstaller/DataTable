using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TestUIController : UIControllerBase
{
	private string m_debugValue = "TestUIDebugValue";

	private string m_souShenBattleIDValue = "SouShenGMBattleID";

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./MainRoot/InputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_inputField;

	[AutoBind("./MainRoot/TestPvpButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_testPVPButton;

	[AutoBind("./MainRoot/PeakArenaBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_peakPVPButton;

	[AutoBind("./MainRoot/SouShenBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_souShenButton;

	[AutoBind("./MainRoot/SouShenGMInputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_souShenGMInputField;

	[AutoBind("./MainRoot/SouShenGMBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_souShenGMButton;

	[AutoBind("./MainRoot/AttackEquipSeparator", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_attackEquipSeparatorButton;

	[AutoBind("./MainRoot/DefendEquipSeparator", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_defendEquipSeparatorButton;

	public void UpdateInfo()
	{
		m_inputField.text = PlayerPrefs.GetString(m_debugValue);
		m_souShenGMInputField.text = PlayerPrefs.GetString(m_souShenBattleIDValue, "24530608");
	}

	public string GetInputFieldValue()
	{
		PlayerPrefs.SetString(m_debugValue, m_inputField.text);
		return m_inputField.text;
	}

	public int GetSouShenSceneId()
	{
		string text = m_souShenGMInputField.text;
		if (string.IsNullOrEmpty(text))
		{
			TipWindowUITask.ShowTipWindow("输入框为空");
			return 0;
		}
		PlayerPrefs.SetString(m_souShenBattleIDValue, text);
		return int.Parse(text);
	}
}
