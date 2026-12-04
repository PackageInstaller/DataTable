using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("释放技能(Ability)", 0)]
[Category("行为树/技能(Ability)")]
public class BTAT_Ability : BT_ActionTask
{
	[Name("技能名称", 0)]
	public BBParameter<int> abilityID = 0;

	private bool HasReceiveResult;

	private bool Result;

	protected override void OnExecute()
	{
		base.OnExecute();
		HasReceiveResult = false;
		Result = false;
		if (abilityID.value == 0)
		{
			EndAction(success: false);
			return;
		}
		Context.Brain.OnEventReceived += OnAbilityResultReceived;
		IAIAbilityCaster abilityCaster = Context.AbilityCaster;
		if (abilityCaster == null || !abilityCaster.ReleaseAbility(abilityID.value))
		{
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (HasReceiveResult)
		{
			EndAction(Result);
		}
	}

	private void OnAbilityResultReceived(string name, object value, object sender)
	{
		if (name == BTAT_Ability_CheckData.BTAT_Ability_CheckDataKey)
		{
			BTAT_Ability_CheckData bTAT_Ability_CheckData = value as BTAT_Ability_CheckData;
			if (bTAT_Ability_CheckData.AbilityID == abilityID.value)
			{
				HasReceiveResult = true;
				Result = bTAT_Ability_CheckData.Result;
			}
		}
	}

	protected override void OnStop(bool interrupted)
	{
		if (interrupted)
		{
			Context.AbilityCaster?.CancelAbility(abilityID.value);
		}
		base.OnStop(interrupted);
	}

	protected override void OnStop()
	{
		Context.Brain.OnEventReceived -= OnAbilityResultReceived;
		HasReceiveResult = false;
		Result = false;
		base.OnStop();
	}
}
