using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillActionNode : ISerializeByteBuf
{
	public long guid;

	public int actionType;

	public SkillCustomConfig customConfig;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteLong(guid);
		_buf.WriteInt(actionType);
		_buf.SerializeObject(customConfig);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		guid = _buf.ReadLong();
		actionType = _buf.ReadInt();
		customConfig = SkillFactory.CreateActionConfig(actionType, _buf);
	}
}
