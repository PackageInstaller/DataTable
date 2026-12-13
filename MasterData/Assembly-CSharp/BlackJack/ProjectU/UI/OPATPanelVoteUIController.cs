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

	public override void OpenInfo(ILBOperationalActivityBase _1)
	{
		m_voteUICtrl.OpenInfo(_1);
		base.OpenInfo(_1);
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		m_voteUICtrl.UpdateInfo(_1);
	}
}
