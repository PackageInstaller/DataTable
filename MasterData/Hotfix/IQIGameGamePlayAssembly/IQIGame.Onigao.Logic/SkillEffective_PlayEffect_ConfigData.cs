using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_PlayEffect_ConfigData : SkillCustomConfig
{
	public string effectPath;

	public int dummyID;

	public float delay;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(effectPath);
		_buf.WriteInt(dummyID);
		_buf.WriteFloat(delay);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		effectPath = _buf.ReadString();
		dummyID = _buf.ReadInt();
		delay = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}
