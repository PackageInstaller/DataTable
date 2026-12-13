using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonReinforceItemUICtrl : UIControllerBase
{
	private PlayerTeamBattleFormationInfo.ReInforceItem m_reinforceItem;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_icon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void InitInfo(PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		m_reinforceItem = _1;
		if (m_reinforceItem != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(m_reinforceItem.m_charId, m_reinforceItem.m_skinId));
		}
	}

	public void UpdateInfo()
	{
	}

	private void OnClick()
	{
		if (m_reinforceItem != null)
		{
			CommonReinforceSkillDescUITask.StartUITask(m_reinforceItem.m_skillId, m_reinforceItem.m_charId, m_reinforceItem.m_skinId, m_reinforceItem.m_star);
		}
	}
}
