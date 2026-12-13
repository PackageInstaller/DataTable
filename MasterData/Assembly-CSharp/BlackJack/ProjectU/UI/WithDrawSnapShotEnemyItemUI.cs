using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WithDrawSnapShotEnemyItemUI : UIControllerBase
{
	public WithDrawSnapShotActorData m_actorData;

	[AutoBind("./MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./ProgreeBar/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hpProgressBar;

	[AutoBind("./ProgreeBar/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipsButton;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nametext;

	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_symboltext;

	public void RefreshUI(WithDrawSnapShotActorData _1)
	{
		m_actorData = _1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharacterId);
		if (configDataCharacterInfo != null)
		{
			int iD = configDataCharacterInfo.GetCharacterShowInfo(_1.CharacterShowConfigId).ID;
			string text = configDataCharacterInfo.GetCharacterCircleHeadIconPath(iD);
			string text2 = ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_RegretSelectDefault);
			if (string.IsNullOrEmpty(text))
			{
				text = text2;
			}
			Sprite sprite = AssetUtility.GetSprite(text);
			if (!sprite)
			{
				sprite = AssetUtility.GetSprite(text2);
			}
			m_monsterImage.sprite = sprite;
		}
		m_hpProgressBar.fillAmount = 1f * (float)_1.CurrentHp / (float)_1.MaxHp;
		m_hpText.text = $"{(int)(m_hpProgressBar.fillAmount * 100f)}%";
		m_tipsButton.SetActiveSafely(_1.IsBoss);
		if (configDataCharacterInfo.Name.Length <= 5)
		{
			m_nametext.text = configDataCharacterInfo.Name;
			m_symboltext.SetActiveSafely(_1: false);
		}
		else
		{
			m_nametext.text = configDataCharacterInfo.Name.Substring(0, 5);
			m_symboltext.SetActiveSafely(_1: true);
		}
	}
}
