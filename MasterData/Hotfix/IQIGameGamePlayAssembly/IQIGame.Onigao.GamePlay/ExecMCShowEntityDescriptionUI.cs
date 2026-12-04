using CfgTable;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCShowEntityDescriptionUI : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int cid = cfgExecution.Params.get_Item(0);
		ManagerCenter.UI.ShowWindow<UIEntityDescription>(UD_EntityDescription.Create(cid));
	}

	protected override void OnPoolReset()
	{
	}
}
