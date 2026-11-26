using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("生防御塔节点")]
[Name("生成防御塔节点", 0)]
public class KiBoTowerCreate : ActionTask
{
	private EntityHandle m_kiBoPveFieldEntity;

	public BBParameter<object> jiBoMapData;

	private KiboDuelSceneData jiboScenedata;

	protected override string info => "生成防御塔节点";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
	}

	protected override void OnStop()
	{
	}
}
