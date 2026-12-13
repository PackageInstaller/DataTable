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

	public void UpdateView(BotGameBattleResultRow _1, int _1, int _1, int _1)
	{
		if (_1 == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		m_nameText.SetTextSafely(configDataCharacterInfo.Name);
		m_levelText.SetTextSafely(ConfigDataCharacterLevelInfo.CharLevelMax);
		m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo(_1.CharInfo.SkinId).EyesImage);
		ActorSignCareerCtrl.SetInfo(_1.CharInfo.CharId, m_careerDummy);
		m_rarityState.SetToUIStateExtra(UIUtility.GetRarityStateName(_1.CharInfo._0024cgb()));
		SetStar(_1.CharInfo.Star);
		m_damageText.SetTextSafely(_1.DisplayInfo.Damage);
		m_beDamagedText.SetTextSafely(_1.DisplayInfo.BeDamaged);
		m_healText.SetTextSafely(_1.DisplayInfo.Heal);
		SetProgressBar(m_damageProgress, _1.DisplayInfo.Damage, _1);
		SetProgressBar(m_beDamagedProgress, _1.DisplayInfo.BeDamaged, _1);
		SetProgressBar(m_healProgress, _1.DisplayInfo.Heal, _1);
	}

	private void SetStar(int _1)
	{
		for (int i = 0; i < m_starGroup.childCount; i++)
		{
			m_starGroup.GetChild(i).SetActiveSafely(i < _1);
		}
	}

	private static void SetProgressBar(Image _1, int _1, int _1)
	{
		_1.fillAmount = ((_1 > 0) ? Mathf.Clamp01((float)_1 / (float)_1) : 0f);
	}
}
