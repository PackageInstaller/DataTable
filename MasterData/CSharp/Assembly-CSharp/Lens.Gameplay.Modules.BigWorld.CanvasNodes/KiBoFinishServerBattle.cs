using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("奇波战场结算数据发送")]
[Name("奇波战场结算数据发送", 0)]
public class KiBoFinishServerBattle : ActionTask
{
	[Name("结束方式", 0)]
	public EBattlerServerFinishType finishType;

	public BBParameter<int> boardFinishType;

	protected override string info => "奇波战场结算数据发送 并停止计时";

	protected override void OnExecute()
	{
		(entity.entity as KiBoFieldEntity).data.kiBoPveProperty.isTimeUpdate = false;
		uint time = (uint)(entity.entity as KiBoFieldEntity).data.kiBoPveProperty.battleTimeStamp;
		StoreManager.GetStore<BattleStore>().SendKiBoBattleFinish(finishType, time, Finishcallback);
	}

	private void Finishcallback(int arg1, object arg2)
	{
		boardFinishType.value = (int)finishType;
		EndAction();
	}

	protected override void OnStop()
	{
	}
}
