using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillPartConfig : ISerializeByteBuf
{
	public int aiMoveType;

	public SkillConditionConfig condition;

	public List<SkillEffectiveConfig> effectives = new List<SkillEffectiveConfig>();

	public long guid;

	public string name;

	public long nextGUID;

	public int partType;

	public string timeline;

	public bool triggerCombo;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteLong(guid);
		_buf.WriteString(name);
		_buf.WriteString(timeline);
		_buf.WriteInt(partType);
		_buf.WriteLong(nextGUID);
		_buf.WriteInt(aiMoveType);
		_buf.SerializeList(effectives);
		_buf.SerializeObject(condition);
		_buf.WriteBool(triggerCombo);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		guid = _buf.ReadLong();
		name = _buf.ReadString();
		timeline = _buf.ReadString();
		partType = _buf.ReadInt();
		nextGUID = _buf.ReadLong();
		aiMoveType = _buf.ReadInt();
		effectives = _buf.DeSerializeList<SkillEffectiveConfig>();
		condition = _buf.DeSerializeObject<SkillConditionConfig>();
		triggerCombo = _buf.ReadBool();
	}
}
