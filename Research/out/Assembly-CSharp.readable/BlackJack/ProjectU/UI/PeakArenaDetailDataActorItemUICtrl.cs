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

	public void UpdateView(PeakArenaSideCharInfo p1, int p2, int p3, int p4)
	{
		if (p1 == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		if (configDataCharacterInfo != null)
		{
			m_nameText.SetTextSafely(configDataCharacterInfo.Name);
			m_levelText.SetTextSafely((p1.Level > 0) ? p1.Level.ToString() : string.Empty);
			m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo(p1.SkinId).EyesImage);
			ActorSignCareerCtrl.SetInfo(p1.CharId, m_careerDummy);
			m_rarityState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataCharacterInfo.Rarity));
			SetStar(p1.Star);
			m_damageText.SetTextSafely(p1.Damage);
			m_hurtText.SetTextSafely(p1.DefendDamage);
			m_healText.SetTextSafely(p1.Heal);
			bool flag = p1.KillNum > 0;
			m_killValueText.SetTextSafely(p1.KillNum);
			m_killState.SetToUIStateExtra(flag ? "Count" : "None");
			SetProgressBar(m_damageProgress, p1.Damage, p2);
			SetProgressBar(m_healProgress, p1.Heal, p4);
			SetProgressBar(m_hurtProgress, p1.DefendDamage, p3);
		}
	}

	private void SetStar(int p1)
	{
		int childCount = m_starGroup.childCount;
		for (int i = 0; i < childCount; i++)
		{
			m_starGroup.GetChild(i).SetActiveSafely(i < p1);
		}
	}

	private static void SetProgressBar(Image p1, int p2, int p3)
	{
		if (!(p1 == null))
		{
			if (p3 <= 0)
			{
				p1.fillAmount = 0f;
			}
			else
			{
				p1.fillAmount = Mathf.Clamp01((float)p2 / (float)p3);
			}
		}
	}
}
