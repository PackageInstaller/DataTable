using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("整理大世界应拉入战场的怪物数据")]
[Name("整理大世界怪物数据(原地)", 0)]
public class WorldMonsterDataGenerator : ActionTask
{
	[Name("波次怪物数据", 0)]
	public BBParameter<List<object>> boradMonsterGroupIdist;

	private int mainMonsterEntityId;

	protected override string info => "整理大世界应拉入战场数据";

	protected override void OnExecute()
	{
		base.OnExecute();
		if (boradMonsterGroupIdist.value != null)
		{
			boradMonsterGroupIdist.value.Clear();
		}
		else
		{
			boradMonsterGroupIdist.value = new List<object>();
		}
		EndAction(success: true);
	}
}
