using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("奇波擂台添加元素")]
[Name("奇波擂台添加元素", 0)]
public class KiboArenaAddElement : ActionTask
{
	[Name("buffId", 0)]
	public BBParameter<int> buffId;

	[Name("阵营", 0)]
	public ECampTypeFilter campType;

	[Name("状态", 0)]
	public KiBoCardProperty.State kiBoCardPropertyState;

	private static List<EntityHandle> kibos = new List<EntityHandle>();

	protected override string info => "奇波擂台添加元素";

	protected override void OnExecute()
	{
		EntityManager.GetKiBoList(campType, kibos);
		foreach (EntityHandle kibo in kibos)
		{
			KiBoVersusBaseEntity kiBoVersusBaseEntity = kibo.GetEntity<KiBoVersusBaseEntity>();
			if (kiBoVersusBaseEntity != null && (kiBoCardPropertyState == KiBoCardProperty.State.None || kiBoCardPropertyState == kiBoVersusBaseEntity.data.kiBoCardProperty.state))
			{
				AddElement(kibo, buffId.value);
			}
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
		element2.SetExecutor(handle, handle, handle);
		element2.Parse(element, SkillSourceStruct.s_default, verifyInfo);
		handle.entity.Execute(element2);
		return element2;
	}
}
