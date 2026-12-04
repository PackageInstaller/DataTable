using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 防御塔正在被攻击", 0)]
[Category("行为树/Bot")]
public class BTAT_IsTurretBeAttacked : BT_ConditionTask
{
	public BBParameter<float> Time;

	private int teamIndex;

	protected override string OnInit()
	{
		string result = base.OnInit();
		uint teamGroupID = (PawnUtil.GetCombatActor(Context.OwnerEntity) as ITeamAgentGetter).GetTeamGroupID();
		teamIndex = (int)(teamGroupID - 1);
		return result;
	}

	protected override bool OnCheck()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		ARAMGameModeComponent singletonComponent = attachedEntityWorld.GetSingletonComponent<ARAMGameModeComponent>();
		if (singletonComponent == null || singletonComponent.TurretBeAtackedFrame.Count < teamIndex)
		{
			return false;
		}
		if (singletonComponent.TurretBeAtackedFrame.get_Item(teamIndex) == 0)
		{
			return false;
		}
		if ((float)(attachedEntityWorld.CommandFrame - singletonComponent.TurretBeAtackedFrame.get_Item(teamIndex)) * attachedEntityWorld.ConstantCommandFrameInterval < Time.value)
		{
			return true;
		}
		return false;
	}
}
