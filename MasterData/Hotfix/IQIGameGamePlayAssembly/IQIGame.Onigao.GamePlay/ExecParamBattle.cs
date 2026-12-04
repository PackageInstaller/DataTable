using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamBattle : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey monsterTeam;

	public int strikeTeam;

	public override ServiceExecutionType execType => ServiceExecutionType.Battle;

	public void Serialize(ByteBuf _buf)
	{
		monsterTeam.Serialize(_buf);
		_buf.WriteInt(strikeTeam);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		monsterTeam = default;
		monsterTeam = monsterTeam.Deserialize(_buf);
		strikeTeam = _buf.ReadInt();
	}
}
