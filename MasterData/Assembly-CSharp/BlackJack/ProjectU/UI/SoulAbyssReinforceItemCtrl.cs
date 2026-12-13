using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssReinforceItemCtrl : UIControllerBase
{
	private PlayerTeamBattleFormationInfo.ReInforceItem m_reinforceItem;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImage;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void UpdateInfo(PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		m_reinforceItem = _1;
		m_charImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(m_reinforceItem.m_charId, m_reinforceItem.m_skinId));
		UIUtility.SetCircleRarityImg((int)UIUtility.GetItemRarity(_1.m_charId, ItemType.ItemType_Character), m_rarityImage);
	}

	private void OnClick()
	{
		CommonReinforceSkillDescUITask.StartUITask(m_reinforceItem.m_skillId, m_reinforceItem.m_charId, m_reinforceItem.m_skinId, m_reinforceItem.m_star);
	}
}
