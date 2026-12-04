using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_RemoveBuff_ConfigData : SkillCustomConfig
{
	public int buffID;

	public int tag;

	public ETargetRelation makerRelation;

	public ETargetRelation targetRelation;

	public bool selectMaker;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(buffID);
		_buf.WriteInt(tag);
		_buf.WriteInt((int)makerRelation);
		_buf.WriteInt((int)targetRelation);
		_buf.WriteBool(selectMaker);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.ReadInt();
		tag = _buf.ReadInt();
		makerRelation = (ETargetRelation)_buf.ReadInt();
		targetRelation = (ETargetRelation)_buf.ReadInt();
		selectMaker = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
