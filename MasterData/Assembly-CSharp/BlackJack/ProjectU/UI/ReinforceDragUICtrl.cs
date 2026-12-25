using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReinforceDragUICtrl : UIControllerBase
{
	[AutoBind("./HeadBgIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headBgIcon;

	[AutoBind("./HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIcon;

	public PlayerTeamBattleFormationInfo.ReInforceItem ReinforceItem { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ReinforceItem = new PlayerTeamBattleFormationInfo.ReInforceItem();
	}

	public void UpdateInfo(PlayerTeamBattleFormationInfo.ReInforceItem p1)
	{
		ReinforceItem.m_charId = p1.m_charId;
		ReinforceItem.m_skinId = p1.m_skinId;
		ReinforceItem.m_skillId = p1.m_skillId;
		ReinforceItem.m_star = p1.m_star;
		UIUtility.SetSmallHeadIcon(m_headIcon, m_headBgIcon, p1.m_charId, p4: true, p6: p1.m_skinId, p5: p1.m_star);
	}
}
