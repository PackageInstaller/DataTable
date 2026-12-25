using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameDetailDataActorItemUICtrl : UIControllerBase
{
	[AutoBind("./HeroGroup/HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityState;

	[AutoBind("./HeroGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_careerDummy;

	[AutoBind("./HeroGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./HeroGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./HeroGroup/StarGroup/Star", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_starGroup;

	[AutoBind("./ValueGroup/Damage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageText;

	[AutoBind("./ValueGroup/Treatment/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_healText;

	[AutoBind("./ValueGroup/DamageTaken/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beDamagedText;

	[AutoBind("./ValueGroup/Damage/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_damageProgress;

	[AutoBind("./ValueGroup/Treatment/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_healProgress;

	[AutoBind("./ValueGroup/DamageTaken/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_beDamagedProgress;

	public void UpdateView(BotGameBattleResultRow p1, int p2, int p3, int p4)
	{
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_nameText.SetTextSafely(configDataCharacterInfo.Name);
		m_levelText.SetTextSafely(ConfigDataCharacterLevelInfo.CharLevelMax);
		m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo(p1.CharInfo.SkinId).EyesImage);
		ActorSignCareerCtrl.SetInfo(p1.CharInfo.CharId, m_careerDummy);
		m_rarityState.SetToUIStateExtra(UIUtility.GetRarityStateName(p1.CharInfo._0024iGb()));
		SetStar(p1.CharInfo.Star);
		m_damageText.SetTextSafely(p1.DisplayInfo.Damage);
		m_beDamagedText.SetTextSafely(p1.DisplayInfo.BeDamaged);
		m_healText.SetTextSafely(p1.DisplayInfo.Heal);
		SetProgressBar(m_damageProgress, p1.DisplayInfo.Damage, p2);
		SetProgressBar(m_beDamagedProgress, p1.DisplayInfo.BeDamaged, p3);
		SetProgressBar(m_healProgress, p1.DisplayInfo.Heal, p4);
	}

	private void SetStar(int p1)
	{
		for (int i = 0; i < m_starGroup.childCount; i++)
		{
			m_starGroup.GetChild(i).SetActiveSafely(i < p1);
		}
	}

	private static void SetProgressBar(Image p1, int p2, int p3)
	{
		p1.fillAmount = ((p3 > 0) ? Mathf.Clamp01((float)p2 / (float)p3) : 0f);
	}
}
