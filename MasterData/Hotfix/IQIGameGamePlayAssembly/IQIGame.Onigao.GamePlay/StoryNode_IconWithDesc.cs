using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_IconWithDesc : SerializeCustomConfig
{
	public string icon;

	public string title;

	public string desc;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(icon);
		_buf.WriteString(title);
		_buf.WriteString(desc);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		icon = _buf.ReadString();
		title = _buf.ReadString();
		desc = _buf.ReadString();
		OnDeSerialize(_buf);
	}
}
