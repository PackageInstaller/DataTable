using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OPATPanelVoteUIController : OPATPanelBaseUIController
{
	private ActivityVoteUICtrl m_voteUICtrl;

	protected override void OnInit()
	{
		base.OnInit();
		m_voteUICtrl = gameObject.AddPrefabController<ActivityVoteUICtrl>();
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		m_voteUICtrl.CloseInfo();
	}

	public override void OpenInfo(ILBOperationalActivityBase p1)
	{
		m_voteUICtrl.OpenInfo(p1);
		base.OpenInfo(p1);
	}

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		m_voteUICtrl.UpdateInfo(p1);
	}
}
