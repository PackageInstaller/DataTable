using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("整理波次怪物数据(收集战场配置数据)")]
[Name("整理波次怪物数据(收集战场配置数据)", 0)]
public class WaveMonsterDataGenerator : ActionTask
{
	[Name("波次怪物数据设置黑板参数", 0)]
	public BBParameter<List<object>> boradMonsterSlotList;

	private List<MonsterSlotData> _monsterSlotDatas = new List<MonsterSlotData>();

	private List<EntityManager.CreateMonsterData> _createMonsterDatas = new List<EntityManager.CreateMonsterData>();

	private EntityHandle m_battleFieldEntity;

	protected override string info => "整理波次怪物数据";

	protected override void OnExecute()
	{
		base.OnExecute();
		EndAction(success: true);
	}

	public void Output()
	{
		if (!boradMonsterSlotList.isNull)
		{
			boradMonsterSlotList.value.Clear();
		}
		else
		{
			boradMonsterSlotList.value = new List<object>();
		}
		for (int i = 0; i < _monsterSlotDatas.Count; i++)
		{
			boradMonsterSlotList.value.Add(_monsterSlotDatas.get_Item(i));
		}
		EndAction(success: true);
	}
}
