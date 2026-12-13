using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramInBattleItemUI : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./BattleAssistIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssistIcon;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public void RefreshUI(int _1)
	{
		if (_1 == 0)
		{
			m_mainUIState.SetToUIStateExtra("Empty", true);
			return;
		}
		try
		{
			m_mainUIState.SetToUIStateExtra("Normal", true);
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBattleAssistInfo.EyeCharacter);
			m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
			m_battleAssistIcon.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			m_nameText.text = configDataBattleAssistInfo.AssistName;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
