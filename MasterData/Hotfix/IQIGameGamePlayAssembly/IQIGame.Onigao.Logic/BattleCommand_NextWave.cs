using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_NextWave : BaseBattleCommand
{
	public BattleTeamViewPOD team;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		SerializeCustomPODUtil.SerializePOD(_buf, team);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		SerializeCustomPODUtil.DeSerializePOD(_buf, ref team);
		OnDeSerialize(_buf);
	}
}
