using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("战场静态数据收集(槽位数据)")]
[Name("战场静态数据收集(槽位数据)", 0)]
public class StaticFieldSlotDataGenerator : ActionTask
{
	[Name("波次槽位设置参数", 0)]
	public BBParameter<List<object>> boradMonsterSlotList;

	private List<MonsterSlotData> _monsterSlotDatas = new List<MonsterSlotData>();

	private int pointCount;

	protected override string info => "战场静态数据收集(槽位数据)";

	protected override void OnExecute()
	{
		base.OnExecute();
		EndAction();
	}

	private void OnCallPointEnd(FindPointManager.FindPointResult result)
	{
		Vector3 position = EntityManager.ControllingEntity.entity.data.transform.position;
		MonsterSlotData monsterSlotData = new MonsterSlotData();
		pointCount++;
		if (result.status == FindPointManager.FindPointStatus.Succeed)
		{
			monsterSlotData.pos = result.point;
		}
		else
		{
			Vector3 initMainPos = StoreManager.GetStore<BattleStore>().GetInitMainPos();
			monsterSlotData.pos = initMainPos;
		}
		Vector3 forward = position - monsterSlotData.pos;
		monsterSlotData.rot = Quaternion.LookRotation(forward, Vector3.up).eulerAngles;
		_monsterSlotDatas.Add(monsterSlotData);
		if (pointCount == StoreManager.GetStore<BattleStore>().GetStaticConfigInfo().posList.Count)
		{
			Output();
		}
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
