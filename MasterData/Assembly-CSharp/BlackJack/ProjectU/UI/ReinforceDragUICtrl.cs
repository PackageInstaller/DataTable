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

	public void UpdateInfo(PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		ReinforceItem.m_charId = _1.m_charId;
		ReinforceItem.m_skinId = _1.m_skinId;
		ReinforceItem.m_skillId = _1.m_skillId;
		ReinforceItem.m_star = _1.m_star;
		Image headIcon = m_headIcon;
		Image headBgIcon = m_headBgIcon;
		int charId = _1.m_charId;
		int skinId = _1.m_skinId;
		UIUtility.SetSmallHeadIcon(headIcon, headBgIcon, charId, _1: true, _1.m_star, skinId);
	}
}
