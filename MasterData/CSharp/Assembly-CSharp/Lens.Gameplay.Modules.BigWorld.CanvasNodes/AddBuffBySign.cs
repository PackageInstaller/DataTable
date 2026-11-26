using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("根据标识添加Buff元素")]
[Name("根据标识添加Buff元素", 0)]
public class AddBuffBySign : ActionTask
{
	[Name("识别标识", 0)]
	public BBParameter<string> sign;

	[Name("buffId", 0)]
	public BBParameter<int> buffId;

	protected override string info => "根据标识添加Buff元素";

	protected override void OnExecute()
	{
		if (blackboard.variables.TryGetValue(sign.name, out var value))
		{
			if (!(EntityManager.GetAliveEntity((int)value.value)?.entity is AliveEntity))
			{
				MJLog.LogError("Entity不存在 {0}", value.value);
				EndAction(success: true);
				return;
			}
			AddElement(EntityManager.GetAliveEntity((int)value.value), buffId.value);
		}
		else
		{
			MJLog.LogError("添加Buff元素 Entity不存在识别标记 {0}", sign.name);
		}
		EndAction(success: true);
	}

	public IElement AddElement(EntityHandle handle, int elementId)
	{
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
		{
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
			source_id = 9L,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
		element2.SetExecutor(handle, entity, entity);
		element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
		entity.entity.Execute(element2);
		return element2;
	}
}
