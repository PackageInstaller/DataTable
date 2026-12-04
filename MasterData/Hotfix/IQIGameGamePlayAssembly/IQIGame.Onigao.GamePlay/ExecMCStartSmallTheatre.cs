using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCStartSmallTheatre : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int cid = cfgExecution.Params.get_Item(0);
		Singleton<SmallTheatreModule>.Instance.Play(cid);
	}

	protected override void OnPoolReset()
	{
	}
}
