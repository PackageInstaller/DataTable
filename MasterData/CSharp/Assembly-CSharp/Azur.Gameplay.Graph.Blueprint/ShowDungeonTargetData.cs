using Azur.Gameplay.Dungeon;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示目标内容", 0)]
[Category("世界/副本")]
[Description("副本内目标显示内容")]
public class ShowDungeonTargetData : WorldFlowNode
{
	[Name("语言包Key", 0)]
	public BBParameter<string> languageKey;

	[Name("条件内容", 0)]
	public BBParameter<string> conditionStr;

	[Name("目标类型", 0)]
	public BBParameter<EChallengeType> targetType;

	[Name("目标索引", 0)]
	public BBParameter<int> index;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (languageKey == null)
			{
				o.Call(f);
			}
			else if (conditionStr == null)
			{
				o.Call(f);
			}
			else
			{
				IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr.GetDungeonPlayingManager();
				if (dungeonPlayingManager == null)
				{
					o.Call(f);
				}
				else
				{
					IDungeonComponent component = dungeonPlayingManager.GetComponent(EDungeonComponentType.DungeonTarget);
					if (component == null)
					{
						o.Call(f);
					}
					else
					{
						DungeonTargetSetData dungeonTargetSetData = ClassManager.Get<DungeonTargetSetData>();
						dungeonTargetSetData.groupType = targetType.GetValue();
						dungeonTargetSetData.index = index.GetValue();
						dungeonTargetSetData.languageKey = languageKey.GetValue();
						dungeonTargetSetData.condition = conditionStr.GetValue();
						component.Refresh(dungeonTargetSetData);
						ClassManager.Free(dungeonTargetSetData);
						o.Call(f);
					}
				}
			}
		});
	}
}
