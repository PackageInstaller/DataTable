using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Substitute : BaseBattleCommand
{
	public BattleUnitViewPOD subUnit;

	public int teamIndex;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		SerializeCustomPODUtil.SerializePOD(_buf, subUnit);
		_buf.Write_int(teamIndex);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		SerializeCustomPODUtil.DeSerializePOD(_buf, ref subUnit);
		teamIndex = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
