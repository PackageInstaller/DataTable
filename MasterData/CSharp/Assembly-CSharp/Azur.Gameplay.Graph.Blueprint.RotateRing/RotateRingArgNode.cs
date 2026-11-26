using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable.RotateRing;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.RotateRing;

[Color("007979")]
[Name("旋转石环机关 参数处理", 0)]
[Category("世界/玩法")]
[Description("旋转石环机关 蓝图内参数与配置表参数相互转换")]
public class RotateRingArgNode : BasePlayableFlowNode
{
	[Name("石环参数", 0)]
	public List<RingConvertArg> ringArgs;

	[Name("控制参数,两两一组:控制开关ID/Index,石环ID/Index", 0)]
	public List<int> ctrlArgs;

	[Name("黑板变量字符串", 0)]
	private string m_blackboardParamStr;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_Out = AddFlowOutput("Out");
		AddFlowInput("初始化参数", InitArgs);
	}

	private void InitArgs(Flow f)
	{
		InitBlackboardParams(out var list, out var list2);
		if (list == null || list.Count == 0)
		{
			list = ringArgs;
		}
		if (list2 == null || list2.Count == 0)
		{
			list2 = ctrlArgs;
		}
		GetOrAddModule<RotateRingModule>()?.InitArgs(list, list2);
		m_Out?.Call(f);
	}

	private void InitBlackboardParams(out List<RingConvertArg> ringArgs, out List<int> ctrlArgs)
	{
		ringArgs = new List<RingConvertArg>();
		ctrlArgs = null;
		new HashSet<int>();
		foreach (KeyValuePair<string, Variable> variable in graph.blackboard.variables)
		{
			if (variable.Key.StartsWith("ringConfig_"))
			{
				if (!(variable.Value.value is string ringCfg))
				{
					MJLog.LogError("旋转石环机关玩法，石环参数类型错误，请检查。");
				}
				else
				{
					ringArgs.Add(RingConvertArg.Parse(ringCfg));
				}
			}
			else
			{
				if (!variable.Key.StartsWith("ringCtrl_"))
				{
					continue;
				}
				if (ctrlArgs != null)
				{
					MJLog.LogError("旋转石环机关玩法，控制参数重复，请检查。");
				}
				if (!(variable.Value.value is string text))
				{
					MJLog.LogError("旋转石环机关玩法，控制参数类型错误，请检查。");
					continue;
				}
				string[] array = text.Substring("ctrlConfig_".Length).Split(',');
				ctrlArgs = new List<int>(array.Length);
				string[] array2 = array;
				foreach (string s in array2)
				{
					ctrlArgs.Add(int.Parse(s));
				}
			}
		}
	}
}
