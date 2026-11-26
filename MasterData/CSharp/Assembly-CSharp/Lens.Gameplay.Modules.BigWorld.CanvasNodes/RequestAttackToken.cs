using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Description("尝试申请进攻Token，永久持续，停止时中断申请")]
[Name("申请进攻Token", 0)]
public class RequestAttackToken : ActionTask
{
	private AttackTokenManager.OnRequestToken m_OnRequestToken;

	protected override string OnInit()
	{
		m_OnRequestToken = OnRequestToken;
		return base.OnInit();
	}

	protected override void OnExecute()
	{
		AttackTokenManager.RequestToken(entity, ETokenType.Attack, Mathf.FloorToInt(entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue(114)), m_OnRequestToken);
	}

	private void OnRequestToken(TokenResponse response)
	{
		entity.GetEntity<AliveEntity>().data.aiProperty.SetHasAttackToken(response.result);
	}

	protected override void OnStop()
	{
		entity.GetEntity<AliveEntity>().data.aiProperty.SetHasAttackToken(v: false);
		AttackTokenManager.CancelRequest(entity, ETokenType.Attack);
	}
}
