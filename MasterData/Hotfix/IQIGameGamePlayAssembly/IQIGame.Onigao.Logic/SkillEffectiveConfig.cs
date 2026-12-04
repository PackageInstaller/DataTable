using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveConfig : ISerializeByteBuf
{
	public SkillCustomConfig customConfig;

	public int index;

	public TargetSelectConfig target;

	public int type;

	public int lv;

	public virtual void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(type);
		_buf.WriteInt(index);
		_buf.WriteInt(lv);
		_buf.SerializeObject(customConfig);
		_buf.SerializeObject(target);
	}

	public virtual void DeSerialize(ByteBuf _buf)
	{
		type = _buf.ReadInt();
		index = _buf.ReadInt();
		lv = _buf.ReadInt();
		customConfig = SkillFactory.CreateEffectiveConfig(type, _buf);
		_buf.DeSerializeObject(ref target);
	}
}
