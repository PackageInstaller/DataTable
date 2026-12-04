using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_End : BaseBattleCommandView<BaseBattleCommand>
{
	public BattleEndPOD battleEndPod;

	protected override EBattleUpdateType commandType => EBattleUpdateType.Min;

	public override bool localCommand => true;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		LogGame.LogWarning("战斗结束");
		LogGame.LogWarning("战斗结束表现结束");
		if (battleEndPod.battleType == BattleType.Level)
		{
			await Singleton<BattleManager>.Instance.ShowLoadingEffect(ctrl.data.enterPod.strikeTeam);
		}
		await Singleton<BattleManager>.Instance.RequestLeaveBattle();
	}

	public override void OnReset()
	{
		base.OnReset();
		battleEndPod = null;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
