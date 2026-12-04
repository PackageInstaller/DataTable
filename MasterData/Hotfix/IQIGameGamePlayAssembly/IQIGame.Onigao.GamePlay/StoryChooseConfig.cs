using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryChooseConfig : SerializeCustomConfig
{
	public string contents;

	public List<int> service;

	public int conditionShow;

	public int conditionSelect;

	public int jumpID;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(contents);
		_buf.SerializeListInt(service);
		_buf.WriteInt(conditionShow);
		_buf.WriteInt(conditionSelect);
		_buf.WriteInt(jumpID);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		contents = _buf.ReadString();
		service = _buf.DeSerializeListInt();
		conditionShow = _buf.ReadInt();
		conditionSelect = _buf.ReadInt();
		jumpID = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
