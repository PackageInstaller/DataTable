using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("优势武器劣势武器血量选择", 0)]
[Category("世界/世界物体")]
[Description("选择单位的优势与劣势武器类型，获取当前可以打出来的伤害值")]
public class EntityBreakWeaponSelect : WorldFlowNode
{
	[Name("优势武器列表", 0)]
	public BBParameter<string> advantageWeapon;

	[Name("劣势武器列表", 0)]
	public BBParameter<string> disadvantageWeapon;

	[Name("伤害组列表", 0)]
	public BBParameter<string> attackList;

	private ValueInput<int> m_weaponType;

	protected override void RegisterPorts()
	{
		m_weaponType = AddValueInput<int>("武器类型");
		AddValueOutput("伤害血量", GetDamageHp);
	}

	private int GetDamageHp()
	{
		List<int> spiteDictionaryData = GraphHelper.GetSpiteDictionaryData(advantageWeapon.value);
		List<int> spiteDictionaryData2 = GraphHelper.GetSpiteDictionaryData(disadvantageWeapon.value);
		List<int> spiteDictionaryData3 = GraphHelper.GetSpiteDictionaryData(attackList.value);
		if (spiteDictionaryData3.Count <= 2)
		{
			return spiteDictionaryData3.SafeGetData(0);
		}
		if (spiteDictionaryData.Contains(m_weaponType.value))
		{
			return spiteDictionaryData3.SafeGetData(0);
		}
		if (spiteDictionaryData2.Contains(m_weaponType.value))
		{
			return spiteDictionaryData3.SafeGetData(2);
		}
		return spiteDictionaryData3.SafeGetData(1);
	}
}
