using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("执行行为树", 0)]
[Description("执行对应路径的行为树")]
public class ExecuteBehaviorTreeAction : OneBaseActionTask
{
	[Name("行为树配置id", 0)]
	public BBParameter<int> behaviorTreeConfigId;

	[Name("首次成功切换后添加GameplayTag", 0)]
	[GameplayTag("")]
	public GameplayTag firstSwitchBtAddTag;

	protected override bool OnPlay()
	{
		return InitBehaviorTree();
	}

	private bool InitBehaviorTree()
	{
		string value = string.Empty;
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(behaviorTreeConfigId.value);
		if (data != null)
		{
			value = data.GetPath();
		}
		if (string.IsNullOrEmpty(value) || entity == null)
		{
			return false;
		}
		if (entity.GetEntity<AliveEntity>().data is WorldEntityData worldEntityData && worldEntityData.CurrentBevTreeID == behaviorTreeConfigId.value)
		{
			return true;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("BevTreeId", behaviorTreeConfigId.value);
		entity.entity.Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
		commonArgs.Free();
		if (!firstSwitchBtAddTag.IsEmpty())
		{
			entity.entity.data.gameplayTagContainer.AddTag(firstSwitchBtAddTag);
		}
		return true;
	}
}
