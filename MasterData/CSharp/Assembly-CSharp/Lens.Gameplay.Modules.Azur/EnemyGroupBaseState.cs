using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur.SimpleFSM;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupBaseState : SimpleBaseState
{
	public EWorldEnemyState StateType => (EWorldEnemyState)StateID;

	public EnemyGroupUnit BelongGroup { get; private set; }

	public EnemyGroupBattleContext BattleContext => BelongGroup.BattleContext;

	protected override void OnInit(VarList varList = null)
	{
		base.OnInit(varList);
		BelongGroup = (EnemyGroupUnit)varList.GetObject(0);
	}

	protected override void OnEnter()
	{
		base.OnEnter();
		SendStateChangeEvent();
		if (BelongGroup.IsObjectControled)
		{
			AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(BelongGroup.UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupState, StateID);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		BelongGroup = null;
	}

	protected void SendStateChangeEvent()
	{
		VarList varList = VarList.Get();
		varList.AddInt(BelongGroup.ObjID);
		varList.AddInt(StateID);
		varList.AddInt(BattleContext.LastDeadMonsterEntityID);
		varList.AddInt((int)BelongGroup.ObjType);
		varList.AddBool(BattleContext.NeedShowLastDeadAnim);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldEnemyGroupStateChange, varList);
	}
}
