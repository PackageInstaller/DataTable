using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 副本内挑战条目", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 副本内挑战条目")]
public class ChallengeTargetDungeonNode : WorldFlowNode
{
	[Name("words配表Key", 0)]
	public BBParameter<string> StringKey;

	[Name("挑战下标", 0)]
	public BBParameter<int> indexInput;

	[Name("世界地图ID列表", 0)]
	public BBParameter<List<int>> worldMapIdInput;

	[Name("关联ID", 0)]
	public BBParameter<int> spawnerIdInput;

	protected override void RegisterPorts()
	{
		AddValueOutput("挑战目标条目", GetData);
	}

	private IChallengeItemInitData GetData()
	{
		return new ChallengeItemDungeonInitData
		{
			itemType = EChallengeTargetItemType.Dungeon,
			Content = (TDWordsTable.GetData(StringKey.value).words?.value ?? StringKey.value),
			index = indexInput.value,
			worldMapIdList = worldMapIdInput.value,
			spawnerId = spawnerIdInput.value
		};
	}
}
