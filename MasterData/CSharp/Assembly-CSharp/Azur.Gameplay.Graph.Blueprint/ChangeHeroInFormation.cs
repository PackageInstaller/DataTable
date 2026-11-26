using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切换主控至编队中的指定角色", 0)]
[Category("世界/通用")]
[Description("切换至编队中的指定角色,此功能不自带临时编队功能,如果角色不在编队中则不生效")]
public class ChangeHeroInFormation : WorldFlowNode
{
	[Name("切换角色ID", 0)]
	public BBParameter<int> heroConfigId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("切换", OnInput);
		m_Out = AddFlowOutput("切换后");
	}

	private void OnInput(Flow f)
	{
		int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
		int num = FindTargetHeroIndex();
		if (num < 0)
		{
			m_Out?.Call(f);
			return;
		}
		if (num != formationMainControlIndex)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(num, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Playable);
		}
		m_Out?.Call(f);
	}

	private int FindTargetHeroIndex()
	{
		if (heroConfigId == null || heroConfigId.value == 0)
		{
			return -1;
		}
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (formationHero.Value != null && formationHero.Value.createData != null && formationHero.Value.createData.heroConfigId != 0 && heroConfigId.value == formationHero.Value.createData.heroConfigId)
			{
				return formationHero.Key;
			}
		}
		return -1;
	}
}
