using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("临时编队开启or关闭", 0)]
[Category("世界/通用/战斗")]
[Description("使用临时编队数据修改当前编队数据")]
public class ReplaceTeamEvent : WorldFlowNode
{
	public enum ReplaceType
	{
		[InspectorName("无")]
		None = 0,
		[InspectorName("全量替换(暂无)")]
		AllReplace = 1,
		[InspectorName("补位添加")]
		Add = 2,
		[InspectorName("单个替换(暂无)")]
		SingleReplace = 4
	}

	private const ReplaceType HAS_VALUE = (ReplaceType)7;

	[Name("试用编队开关", 0)]
	public bool isOn;

	[Name("试用编队表ID", 0)]
	public int trialsId;

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnInput);
	}

	private void OnInput(Flow f)
	{
		MJLog.LogError("OnInput [{0}]", isOn);
		if (isOn)
		{
			if (trialsId > 0)
			{
				AzurWorld.formationMgr.AddNewFormation(trialsId);
			}
		}
		else
		{
			AzurWorld.formationMgr.ClearAllTemporaryFormations();
		}
	}
}
