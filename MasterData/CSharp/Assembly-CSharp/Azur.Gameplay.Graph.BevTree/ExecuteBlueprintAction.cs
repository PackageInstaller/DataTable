using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("执行蓝图", 0)]
[Description("执行对应路径的蓝图")]
public class ExecuteBlueprintAction : OneBaseActionTask
{
	[Name("蓝图配置id", 0)]
	public BBParameter<int> blueprintConfigId;

	protected override bool OnPlay()
	{
		return InitBlueprint();
	}

	private bool InitBlueprint()
	{
		string value = string.Empty;
		TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(blueprintConfigId.value);
		if (data != null)
		{
			value = data.path[0];
		}
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("BlueprintId", blueprintConfigId.value);
		entity.entity.Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
		commonArgs.Free();
		EndAction();
		return true;
	}
}
