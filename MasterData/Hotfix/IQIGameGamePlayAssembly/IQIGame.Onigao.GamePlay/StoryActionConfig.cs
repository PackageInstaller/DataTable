using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class StoryActionConfig : SerializeCustomConfig
{
	public int id;

	public string remark;

	public EStoryAction actionType;

	public StoryActionData data;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(id);
		_buf.WriteString(remark);
		_buf.WriteInt((int)actionType);
		_buf.SerializeObject(data);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		id = _buf.ReadInt();
		remark = _buf.ReadString();
		actionType = (EStoryAction)_buf.ReadInt();
		data = actionType.CreateActionData();
		_buf.DeSerializeObject(ref data);
	}
}
