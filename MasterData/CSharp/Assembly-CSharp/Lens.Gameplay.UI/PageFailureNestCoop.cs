using AK.Wwise;
using Azur.Gameplay;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureNestCoop")]
public class PageFailureNestCoop : PageFailureSettlement
{
	private PageFailureNestCoopParams m_params;

	protected override int m_configId => 70001;

	protected override bool m_showStatBtn => true;

	protected override bool m_showExitBtn => true;

	protected override bool m_showReportBtn
	{
		get
		{
			if (options is PageFailureNestCoopParams pageFailureNestCoopParams)
			{
				return ReportStore.GetStore().IsNestCoopReportEnabled(pageFailureNestCoopParams.PlayerData);
			}
			return false;
		}
	}

	protected override void InitPage()
	{
		if (options is PageFailureNestCoopParams pageFailureNestCoopParams)
		{
			m_params = pageFailureNestCoopParams;
		}
		base.InitPage();
		AudioManager.Play("Play_SFX_System_Dungeon_Info_Loose");
		AudioManager.Play("Set_State_GamePlay_Nest_Battle_Lose");
		ExternalManager.DispatchEvent(EExternalEventType.PetFightEnd);
	}

	public override void OnClose()
	{
		base.OnClose();
		AudioManager.StopBackground();
	}

	protected override void OnClickStat()
	{
		m_params.OnStatButtonClicked();
	}

	protected override void OnClickExit()
	{
		SetCloseUI();
		m_params.OnQuitButtonClicked();
	}

	protected override void OnClickReportPlayer()
	{
		ReportStore.GetStore().TryOpenNestCoopReportBox(m_params.PlayerData);
	}
}
