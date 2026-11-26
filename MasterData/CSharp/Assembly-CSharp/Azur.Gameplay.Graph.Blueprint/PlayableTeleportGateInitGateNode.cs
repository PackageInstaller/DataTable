using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TeleportGate;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("传送石门 设置透视效果", 0)]
[Category("世界/玩法")]
[Description("透视效果贴图要等Effect创建完才能设置，故新增此节点")]
public class PlayableTeleportGateInitGateNode : BasePlayableFlowNode
{
	[Name("目标Object Tag", 0)]
	public BBParameter<string> m_ObjectTag;

	private PlayableTeleportGate m_Module;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowIn);
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module = null;
	}

	private void OnFlowIn(Flow f)
	{
		PlayableGraphHelper.TryGetPlayableUnit(graphTarget, out var playableUnit, out var playableObject);
		if (playableUnit == null)
		{
			MJLog.LogError("[PlayableTeleportGate] 找不到所属的玩法unit! graph:{0}", graph.name, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = playableUnit.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("[PlayableTeleportGate] 获取不到PlayableModuleComponent! graph:{0}", graph.name, ELogModule.Playable);
			return;
		}
		component.TryGetPlayableModule<PlayableTeleportGate>(out m_Module);
		if (m_Module != null)
		{
			if (m_ObjectTag?.value != null)
			{
				List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
				playableUnit.TryGetPlayableObjects(m_ObjectTag.value, ref resultList);
				if (resultList.Count > 0)
				{
					m_Module.LoadCubemapAndApply(resultList.get_Item(0));
				}
				AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
			}
			else if (playableObject is PlayableObjectBase playableObject2)
			{
				m_Module.LoadCubemapAndApply(playableObject2);
			}
		}
		m_Out.Call(f);
	}
}
