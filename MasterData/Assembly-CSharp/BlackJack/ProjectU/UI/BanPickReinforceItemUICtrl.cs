using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BanPickReinforceItemUICtrl : UIControllerBase
{
	private PlayerTeamBattleFormationInfo.ReInforceItem m_reinforceItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./LevelBGGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_icon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnClick);
		m_mainState.SetToUIStateExtra("Empty");
	}

	public void UpdateInfo(PlayerTeamBattleFormationInfo.ReInforceItem p1)
	{
		if (p1 == null)
		{
			m_mainState.SetToUIStateExtra("Empty", p2: true, p3: false);
			return;
		}
		m_reinforceItem = p1;
		m_icon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(m_reinforceItem.m_charId, m_reinforceItem.m_skinId));
		m_mainState.SetToUIStateExtra("Normal");
	}

	private void OnClick()
	{
		if (m_reinforceItem != null)
		{
			CommonReinforceSkillDescUITask.StartUITask(m_reinforceItem.m_skillId, m_reinforceItem.m_charId, m_reinforceItem.m_skinId, m_reinforceItem.m_star);
		}
	}
}
