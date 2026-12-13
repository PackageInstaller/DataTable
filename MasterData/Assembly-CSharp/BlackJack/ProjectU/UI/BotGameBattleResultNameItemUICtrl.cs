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

	public void UpdateView(CharSimplestInfo _1, string _1)
	{
		m_hasData = _1 != null;
		if (m_hasData)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
			if (configDataCharacterInfo == null)
			{
				m_hasData = false;
				return;
			}
			string text = configDataCharacterInfo.Name;
			m_nameText1.SetTextSafely(string.IsNullOrEmpty(text) ? string.Empty : text.Substring(0, 1));
			m_nameText2.SetTextSafely((!string.IsNullOrEmpty(text) && text.Length > 1) ? text.Substring(1) : string.Empty);
			m_tagText.SetTextSafely(_1);
			m_tagText.SetActiveSafely(!string.IsNullOrEmpty(_1));
			m_powerLabel.SetActiveSafely(_1: false);
		}
	}

	public void SetVisible(bool _1)
	{
		gameObject.SetActiveSafely(_1 && m_hasData);
	}
}
