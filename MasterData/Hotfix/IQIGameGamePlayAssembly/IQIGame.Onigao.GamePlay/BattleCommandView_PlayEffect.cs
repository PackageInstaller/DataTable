using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_PlayEffect : BaseBattleCommandView<BattleCommand_PlayEffect>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.PlayEffect;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		BattleCommand_PlayEffect battleCommand_PlayEffect = command;
		if (unit != null)
		{
			BattleViewBindPointComponent component = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
			EffectComponent component2 = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
			Transform transform = component?.GetBindPoint(battleCommand_PlayEffect.dummyID);
			if (transform != null && component2 != null)
			{
				EffectInitParam rInitParam = new EffectInitParam(battleCommand_PlayEffect.effectPath, transform, Vector3.zero, Quaternion.identity);
				component2.AddEffect(rInitParam);
			}
		}
		if (battleCommand_PlayEffect.delay > 0f)
		{
			await DelayTime(battleCommand_PlayEffect.delay);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
