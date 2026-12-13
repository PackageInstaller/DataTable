using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteResultItemUICtrl : UIControllerBase
{
	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progressBar;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText;

	public void UpdateInfo(int _1, int _1, int _1)
	{
		float num = ((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1));
		m_numText.SetTextSafely($"{num * 100f:F2}%");
		m_progressBar.fillAmount = num;
		ConfigDataVoteItemInfo configDataVoteItemInfo = ConfigDataLoader.Instance.GetConfigDataVoteItemInfo(_1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataVoteItemInfo.CharacterID);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCharacterShowInfo.OwnerCharId);
		m_nameText.SetTextSafely(configDataCharacterInfo.Name);
		m_charImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.CircleHead);
		uint num2 = Convert.ToUInt32(configDataVoteItemInfo.Color, 16);
		m_progressBar.color = UIUtility.HexToColor(num2);
	}
}
