using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleResultNameItemUICtrl : UIControllerBase
{
	private bool m_hasData;

	[AutoBind("./Name", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./Name1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	[AutoBind("./ShuZi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagText;

	[AutoBind("./Zhanli", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_powerLabel;

	public void UpdateView(CharSimplestInfo p1, string p2)
	{
		m_hasData = p1 != null;
		if (m_hasData)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
			if (configDataCharacterInfo == null)
			{
				m_hasData = false;
				return;
			}
			string text = configDataCharacterInfo.Name;
			m_nameText1.SetTextSafely(string.IsNullOrEmpty(text) ? string.Empty : text.Substring(0, 1));
			m_nameText2.SetTextSafely((!string.IsNullOrEmpty(text) && text.Length > 1) ? text.Substring(1) : string.Empty);
			m_tagText.SetTextSafely(p2);
			m_tagText.SetActiveSafely(!string.IsNullOrEmpty(p2));
			m_powerLabel.SetActiveSafely(p2: false);
		}
	}

	public void SetVisible(bool p1)
	{
		gameObject.SetActiveSafely(p1 && m_hasData);
	}
}
