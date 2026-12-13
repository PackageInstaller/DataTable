using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaMvpResultUICtrl : UIControllerBase
{
	public Action OnShowEnd;

	private const float DefaultDuration = 3f;

	private float m_leftTime;

	private bool m_playing;

	private BattleResultDataCollection m_collection;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Detail/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImage;

	[AutoBind("./Detail/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./Detail/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_headFrameDummy;

	[AutoBind("./Detail/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Detail/CourseNameCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_nameplateDummy;

	[AutoBind("./Detail/CourseNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_teamNameText;

	[AutoBind("./Detail/CharNameGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_starGroup;

	[AutoBind("./Detail/CharNameGroup/JobDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_jobDummy;

	[AutoBind("./Detail/CharNameGroup/NameTextDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_nameTextParent;

	[AutoBind("./Detail/CharNameGroup/HeadGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_heroIconBg;

	[AutoBind("./Detail/CharNameGroup/HeadGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_heroIcon;

	[AutoBind("./Detail/CharNameGroup/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityState;

	[AutoBind("./Detail/HarmNumGroup/Harm/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_damageText;

	[AutoBind("./Detail/HarmNumGroup/Damage/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hurtText;

	[AutoBind("./Detail/Numkills", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_killGroup;

	[AutoBind("./Detail/Numkills/Num/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_killText;

	[AutoBind("./Detail/Numkills/Head_01/Head_01", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_killPrefab;

	[AutoBind("./MVPState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mvpState;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_collection = _1;
		RefreshMvpInfo();
	}

	private void RefreshMvpInfo()
	{
		if (m_collection == null)
		{
			return;
		}
		PeakArenaMvpInfo peakArenaMvpInfo = m_collection.peakArenaResultFeatureData.peakArenaMvpInfo;
		if (peakArenaMvpInfo == null)
		{
			return;
		}
		int mvpCharId = peakArenaMvpInfo.MvpCharId;
		if (mvpCharId <= 0)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(mvpCharId);
		string characterNameImgPath = configDataCharacterInfo.GetCharacterNameImgPath();
		if (!string.IsNullOrEmpty(characterNameImgPath))
		{
			m_nameTextParent.SetActiveSafely(_1: true);
			GameObject asset = AssetUtility.GetAsset<GameObject>(characterNameImgPath);
			if ((bool)asset)
			{
				GameObjectInstanteUtil.Instantiate(asset).transform.SetParent(m_nameTextParent, worldPositionStays: false);
			}
		}
		for (int i = 0; i < m_starGroup.childCount; i++)
		{
			m_starGroup.GetChild(i).SetActiveSafely(i < peakArenaMvpInfo.Star);
		}
		UIUtility.SetSmallHeadIcon(m_heroIcon, m_heroIconBg, mvpCharId, _1: false, peakArenaMvpInfo.Star, peakArenaMvpInfo.MvpSkinId);
		ActorSignCareerCtrl.SetInfo(mvpCharId, m_jobDummy);
		m_damageText.SetTextSafely($"{peakArenaMvpInfo.DamageRatio}%");
		m_hurtText.SetTextSafely($"{peakArenaMvpInfo.DefendRatio}%");
		m_mvpState.SetToUIStateExtra((peakArenaMvpInfo.MvpType == PeakArenaMvpType.DamageMvp) ? "KanWangGroup" : "BiLeiGroup");
		m_qualityState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataCharacterInfo.GetRarity(peakArenaMvpInfo.Star)));
		m_killGroup.SetActiveSafely(peakArenaMvpInfo.KillNum > 0);
		if (peakArenaMvpInfo.KillNum > 0)
		{
			m_killText.SetTextSafely(peakArenaMvpInfo.KillNum);
			foreach (int killedCharId in peakArenaMvpInfo.KilledCharIds)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_killPrefab, m_killPrefab.transform.parent);
				gameObject.SetActiveSafely(_1: true);
				Image component = gameObject.transform.Find("BG").GetComponent<Image>();
				UIUtility.SetSmallHeadIconWithoutSkin(gameObject.transform.Find("Icon").GetComponent<Image>(), component, killedCharId);
			}
		}
		RefreshPlayerInfo(peakArenaMvpInfo);
	}

	private void RefreshPlayerInfo(PeakArenaMvpInfo _1)
	{
		UIUtility.SetPlayerHeadIcon(_1.HeadIcon, m_charImage, m_rarityImage, m_headFrameDummy);
		UIUtility.SetPlayerNameplate(m_nameplateDummy, _1.Nameplate);
		m_teamNameText.SetTextSafely(_1.UserName);
		m_levelText.SetTextSafely(_1.Level);
	}

	public void StartCountdown()
	{
		m_leftTime = 3f;
		m_playing = true;
	}

	private void Update()
	{
		if (m_playing)
		{
			m_leftTime -= Time.deltaTime;
			if (m_leftTime <= 0f)
			{
				m_playing = false;
				OnShowEnd?.Invoke();
			}
		}
	}
}
