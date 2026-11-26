using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("等待奇波npc并添加技能(demo版不需要)")]
[Name("等待奇波npc并添加技能", 0)]
public class KiBoNpcSkillCreate : ActionTask
{
	private EntityHandle m_kiBoPveFieldEntity;

	[Name("奇波NpcWorldMapId", 0)]
	public BBParameter<int> worldMapId;

	[Name("几波关卡数据", 0)]
	public BBParameter<object> jiBoMapData;

	private KiboDuelSceneData joboData;

	protected override string info => "等待奇波npc并添加技能";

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
		joboData = jiBoMapData.value as KiboDuelSceneData;
		if (AzurWorld.WorldMapMgr.TryGetEntity(worldMapId.value).entity is NpcEntity npc)
		{
			OnInsterSkill(npc);
			EndAction();
		}
	}

	private void OnInsterSkill(NpcEntity npc)
	{
	}

	protected override void OnStop()
	{
	}
}
