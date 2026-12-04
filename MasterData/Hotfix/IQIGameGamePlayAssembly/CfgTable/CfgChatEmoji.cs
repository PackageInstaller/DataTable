using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgChatEmoji
{
	private string _Url_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public int Group { get; private set; }

	public string Url { get; private set; }

	public bool IsLock { get; private set; }

	public bool IsLockShow { get; private set; }

	public int Sort { get; private set; }

	public string LockDescribtion { get; private set; }

	public int Label { get; private set; }

	public string Url_fullPath => _Url_fullPath ?? (_Url_fullPath = "Res/03_Prefabs/Emoji/" + Url + ".prefab");

	private CfgChatEmoji(ByteBuf _buf, _TbCommonChatEmoji _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		Group = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Url = _commonData._field0.get_Item(index);
		IsLock = _buf.ReadBool();
		IsLockShow = _buf.ReadBool();
		Sort = _buf.ReadInt();
		LockDescribtion = TableCenter.GetI18NText(_buf.ReadInt());
		Label = _buf.ReadInt();
	}

	internal static CfgChatEmoji DeserializeCfgChatEmoji(ByteBuf _buf, _TbCommonChatEmoji _commonData)
	{
		return new CfgChatEmoji(_buf, _commonData);
	}
}
