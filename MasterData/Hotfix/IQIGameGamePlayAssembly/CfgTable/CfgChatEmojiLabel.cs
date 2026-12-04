using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgChatEmojiLabel
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Sort { get; private set; }

	public string Icon { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	private CfgChatEmojiLabel(ByteBuf _buf, _TbCommonChatEmojiLabel _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Sort = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
	}

	internal static CfgChatEmojiLabel DeserializeCfgChatEmojiLabel(ByteBuf _buf, _TbCommonChatEmojiLabel _commonData)
	{
		return new CfgChatEmojiLabel(_buf, _commonData);
	}
}
