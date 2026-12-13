using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasHeroListItemUIController : ScrollItemBaseUIController
{
	private ConfigDataCharacterInfo m_heroInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityBgImage;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./HeroMask/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./PropertyFrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_3cSkillImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssistIconImage;

	public ConfigDataCharacterInfo HeroInfo => m_heroInfo;

	protected override void OnBindFiledsCompleted()
	{
	}

	public void RefreshView(ConfigDataCharacterInfo _1)
	{
		IGamePlayer gamePlayer = ControllerUtility.PlayerContext.GamePlayer;
		m_heroInfo = _1;
		IStaticActor staticActor = gamePlayer._0024qmD(_1.ID);
		m_stateCtrl.SetToUIStateExtra((staticActor != null) ? "Normal" : "Unavailable");
		m_heroImage.sprite = AssetUtility.GetSprite(_1.GetCharacterHeadIconPath());
		m_heroName.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		UIUtility.SetCharacterRareBg(m_qualityBgImage, _1.GetRarity(6), _1.ID);
		if (staticActor != null)
		{
			ActorSignCareerCtrl.SetInfo(staticActor as StaticActor, m_propertyDummy);
		}
		else
		{
			ActorSignCareerCtrl.SetInfo(_1.ID, m_propertyDummy);
		}
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(_1.ID);
		bool flag = battleAssistByCharId != 0;
		m_battleAssistIconImage.SetActiveSafely(flag);
		if (flag)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(battleAssistByCharId);
			if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
			{
				m_battleAssistIconImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			}
		}
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1.ID);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			m_3cSkillImage.SetActiveSafely(_1: false);
			return;
		}
		m_3cSkillImage.SetActiveSafely(_1: true);
		AtlasUtils.SetAtlas3cSkillFrame(m_3cSkillImage, _1.ActorSign);
	}

	public void SetSelect(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}
}
