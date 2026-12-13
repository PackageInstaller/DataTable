using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaDetailDataActorItemUICtrl : UIControllerBase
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
	public Text m_hurtText;

	[AutoBind("./ValueGroup/Kill/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killValueText;

	[AutoBind("./ValueGroup/Kill", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_killState;

	[AutoBind("./ValueGroup/Damage/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_damageProgress;

	[AutoBind("./ValueGroup/Treatment/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_healProgress;

	[AutoBind("./ValueGroup/DamageTaken/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hurtProgress;

	public void UpdateView(PeakArenaSideCharInfo _1, int _1, int _1, int _1)
	{
		if (_1 == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		if (configDataCharacterInfo != null)
		{
			m_nameText.SetTextSafely(configDataCharacterInfo.Name);
			m_levelText.SetTextSafely((_1.Level > 0) ? _1.Level.ToString() : string.Empty);
			m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo(_1.SkinId).EyesImage);
			ActorSignCareerCtrl.SetInfo(_1.CharId, m_careerDummy);
			m_rarityState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataCharacterInfo.Rarity));
			SetStar(_1.Star);
			m_damageText.SetTextSafely(_1.Damage);
			m_hurtText.SetTextSafely(_1.DefendDamage);
			m_healText.SetTextSafely(_1.Heal);
			bool flag = _1.KillNum > 0;
			m_killValueText.SetTextSafely(_1.KillNum);
			m_killState.SetToUIStateExtra(flag ? "Count" : "None");
			SetProgressBar(m_damageProgress, _1.Damage, _1);
			SetProgressBar(m_healProgress, _1.Heal, _1);
			SetProgressBar(m_hurtProgress, _1.DefendDamage, _1);
		}
	}

	private void SetStar(int _1)
	{
		int childCount = m_starGroup.childCount;
		for (int i = 0; i < childCount; i++)
		{
			m_starGroup.GetChild(i).SetActiveSafely(i < _1);
		}
	}

	private static void SetProgressBar(Image _1, int _1, int _1)
	{
		if (!(_1 == null))
		{
			if (_1 <= 0)
			{
				_1.fillAmount = 0f;
			}
			else
			{
				_1.fillAmount = Mathf.Clamp01((float)_1 / (float)_1);
			}
		}
	}
}
