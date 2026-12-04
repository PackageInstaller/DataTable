using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_NextStage : BaseBattleCommand
{
	public BattleTeamViewPOD team;

	public int transitionCid;

	public bool reBornPoint;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		SerializeCustomPODUtil.SerializePOD(_buf, team);
		_buf.Write_int(transitionCid);
		_buf.Write_boolean(reBornPoint);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		SerializeCustomPODUtil.DeSerializePOD(_buf, ref team);
		transitionCid = _buf.Read_int();
		reBornPoint = _buf.Read_boolean();
		OnDeSerialize(_buf);
	}
}
