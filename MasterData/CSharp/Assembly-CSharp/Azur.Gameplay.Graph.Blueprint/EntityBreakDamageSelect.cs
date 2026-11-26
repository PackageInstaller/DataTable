using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("武器元素伤害选择", 0)]
[Category("世界/世界物体")]
[Description("根据武器和元素类型，获取当前可以打出来的伤害值")]
public class EntityBreakDamageSelect : WorldFlowNode
{
	[Name("优势武器列表", 0)]
	public BBParameter<string> advantageWeapon;

	[Name("劣势武器列表", 0)]
	public BBParameter<string> disadvantageWeapon;

	[Name("优势元素列表", 0)]
	public BBParameter<string> advantageElemental;

	[Name("劣势元素列表", 0)]
	public BBParameter<string> disadvantageElemental;

	[Name("伤害组列表", 0)]
	public BBParameter<string> damageList;

	[Name("武器类型", 0)]
	private ValueInput<int> m_weaponType;

	[Name("元素类型", 0)]
	private ValueInput<int> m_ElementalType;

	private FlowOutput m_outRight;

	private FlowOutput m_outWrong;

	private FlowOutput m_outInvalid;

	private int m_damageHp;

	protected override void RegisterPorts()
	{
		AddFlowInput("攻击", OnInput);
		m_weaponType = AddValueInput<int>("武器类型");
		m_ElementalType = AddValueInput<int>("元素类型");
		AddValueOutput("伤害血量", () => m_damageHp);
		m_outRight = AddFlowOutput("正确的攻击");
		m_outWrong = AddFlowOutput("错误的攻击");
		m_outInvalid = AddFlowOutput("无效的攻击");
	}

	private void OnInput(Flow f)
	{
		m_damageHp = 0;
		List<int> spiteDictionaryData = GraphHelper.GetSpiteDictionaryData(damageList.value);
		int value = m_weaponType.value;
		if (GraphHelper.GetSpiteDictionaryData(advantageWeapon.value).Contains(value))
		{
			m_damageHp = spiteDictionaryData.SafeGetData(0);
			m_outRight.Call(f);
			return;
		}
		if (GraphHelper.GetSpiteDictionaryData(disadvantageWeapon.value).Contains(value))
		{
			m_outWrong.Call(f);
			return;
		}
		if (value != 0)
		{
			m_outInvalid.Call(f);
			return;
		}
		int value2 = m_ElementalType.value;
		if (GraphHelper.GetSpiteDictionaryData(advantageElemental.value).Contains(value2))
		{
			m_damageHp = spiteDictionaryData.SafeGetData(0);
			m_outRight.Call(f);
		}
		else if (GraphHelper.GetSpiteDictionaryData(disadvantageElemental.value).Contains(value2))
		{
			m_outWrong.Call(f);
		}
		else
		{
			m_outInvalid.Call(f);
		}
	}
}
