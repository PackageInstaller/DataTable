using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillConfig : ISerializeByteBuf
{
	public string name;

	public List<SkillPartConfig> parts = new List<SkillPartConfig>();

	public List<TriggerConfig> triggers = new List<TriggerConfig>();

	public bool canIgnoreExecuteAspect;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteString(name);
		_buf.SerializeList(parts);
		_buf.SerializeList(triggers);
		_buf.WriteBool(canIgnoreExecuteAspect);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		name = _buf.ReadString();
		parts = _buf.DeSerializeList<SkillPartConfig>();
		triggers = _buf.DeSerializeList<TriggerConfig>();
		canIgnoreExecuteAspect = _buf.ReadBool();
	}
}
