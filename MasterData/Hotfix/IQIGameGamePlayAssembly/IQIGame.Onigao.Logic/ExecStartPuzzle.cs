using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class ExecStartPuzzle : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		int cid = (_config as ExecParamStartPuzzle).cid;
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.StartPuzzle
		};
		dataSyncEventPOD.intParams.Add(cid);
		LogicDataSyncModule.Instance.Push(player.logicPlayer, dataSyncEventPOD);
	}
}
