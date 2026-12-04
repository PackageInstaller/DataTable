using CfgTable;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCEnterLevel : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int levelCid = cfgExecution.Params.get_Item(0);
		int regionCid = ((cfgExecution.Params.Count > 1) ? cfgExecution.Params.get_Item(1) : 0);
		int portalMcid = ((cfgExecution.Params.Count > 2) ? cfgExecution.Params.get_Item(2) : 0);
		GameScenePlayUtil.EnterLevel(levelCid, regionCid, portalMcid).Forget();
	}

	protected override void OnPoolReset()
	{
	}
}
