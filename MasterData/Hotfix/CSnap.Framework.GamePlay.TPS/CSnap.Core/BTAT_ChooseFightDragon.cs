using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 是否去支援打龙", 0)]
[Category("行为树/Bot")]
public class BTAT_ChooseFightDragon : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		return RandomUtil.worldRandomFloat(0f, 1f) < iConfigData.GetAIDragonProbability(component.AiId);
	}
}
