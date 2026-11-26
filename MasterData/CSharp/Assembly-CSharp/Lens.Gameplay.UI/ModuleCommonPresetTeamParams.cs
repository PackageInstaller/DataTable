using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleCommonPresetTeamParams : UIOptions
{
	public Action closeAction;

	public Func<PresetTeam, bool> checkIsCurSelectedTeam;

	public Action<PresetTeam> usePresetTeam;

	public Func<PresetTeam, int> getPresetTeamIndex;

	public Func<ulong, int> getTeamIndexByGuid;

	public ETeamEditGroupType editType;

	public bool enableEmptyTeamSet;

	public override void OnReset()
	{
		base.OnReset();
		closeAction = null;
		checkIsCurSelectedTeam = null;
		usePresetTeam = null;
		getPresetTeamIndex = null;
		enableEmptyTeamSet = false;
		editType = ETeamEditGroupType.None;
	}
}
