using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Charge : BaseBattleCommandView<BattleCommand_Charge>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Charge;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(64);
		byteBuf.Replace(command.targetSelectConfig);
		TargetSelectConfig rObject = new TargetSelectConfig();
		byteBuf.DeSerializeObject(ref rObject);
		unit.GetComponent<ChargeViewComponent>(ETComponentType.ChargeViewComponent)?.StartCharge(command.chargePrefab, rObject, command.curSkill, command.pos.ToLVector().ToVector3XZ(), command.aspect.ToLVector().ToVector3XZ());
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
