using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class SetInvincibleBuffAction : EntityAction
{
	public EntityHandle heroEntity;

	public EntityHandle petEntity;

	public bool isFloatingGun;

	public override void OnEnter()
	{
		base.OnEnter();
		ulong uniqueId = AddElement(heroEntity, 10099).uniqueId;
		ulong uniqueId2 = AddElement(heroEntity, 10098).uniqueId;
		ulong uniqueId3 = AddElement(heroEntity, 10097).uniqueId;
		p_blackBoard.SetULongParameter("heroTemp10099Id", uniqueId);
		p_blackBoard.SetULongParameter("heroTemp10098Id", uniqueId2);
		p_blackBoard.SetULongParameter("heroTemp10097Id", uniqueId3);
		if (!isFloatingGun)
		{
			ulong uniqueId4 = AddElement(petEntity, 10099).uniqueId;
			ulong uniqueId5 = AddElement(petEntity, 10098).uniqueId;
			ulong uniqueId6 = AddElement(petEntity, 10097).uniqueId;
			p_blackBoard.SetULongParameter("petTemp10099Id", uniqueId4);
			p_blackBoard.SetULongParameter("petTemp10098Id", uniqueId5);
			p_blackBoard.SetULongParameter("petTemp10097Id", uniqueId6);
		}
	}

	public IElement AddElement(EntityHandle entity, int elementId)
	{
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
		{
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
			source_id = 7L,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
		element2.SetExecutor(entity, entity, entity);
		element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
		entity.entity.Execute(element2);
		return element2;
	}

	public override bool IsFinished()
	{
		return true;
	}
}
