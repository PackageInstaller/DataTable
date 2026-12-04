using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using cfg.AI;

namespace CSnap.Server;

[Name("配置警戒值参数", 0)]
[Description("GodDamn!")]
[Category("行为树/设置参数和状态")]
public class BTAT_SetGaugeConfig : BT_ActionTask
{
	[Name("警戒值配置", 0)]
	public FAIGaugeConfig GaugeConfig = new FAIGaugeConfig();

	protected override void OnExecute()
	{
		base.OnExecute();
		AICombatComponent component = Context.OwnerEntity.GetComponent<AICombatComponent, Game>();
		component.GaugeConfig = GaugeConfig;
		if (Context.OwnerEntity.GetComponent<MonsterInfoComponent>().InstanceInfo.EQSLimitDis)
		{
			MonsterProperty baseProperty = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>().BaseProperty;
			GaugeConfig.EnterCombatGuardDistance = baseProperty.DisengagementDistance;
		}
		component.ApplyGaugeConfigToFields();
		EndAction(success: true);
	}
}
