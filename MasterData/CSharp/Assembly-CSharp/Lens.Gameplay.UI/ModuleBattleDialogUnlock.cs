using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleBattleDialogUnlock : BaseUIModulesUnlock
{
	public ModuleBattleDialogUnlock()
	{
		m_moduleName = "moduleBattleDialog";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			AliveVoiceManager.AddVoiceUnitRuleListener(ShowDialog);
			AliveVoiceManager.AddVoiceListener(ShowSpDialog);
			AliveVoiceManager.AddVoiceAllStopListener(StopAllListener);
		}
		else
		{
			AliveVoiceManager.RemoveVoiceUnitRuleListener(ShowDialog);
			AliveVoiceManager.RemoveVoiceListener(ShowSpDialog);
			AliveVoiceManager.RemoveVoiceAllStopListener(StopAllListener);
		}
	}

	public override bool IsUnlock()
	{
		return false;
	}

	private void ShowDialog(ulong UUId, int type, int tagID, string dynamicText)
	{
	}

	private void ShowSpDialog(int id)
	{
	}

	private void StopAllListener()
	{
	}

	public void SystemFeatureUnlocked(int systemId)
	{
	}
}
