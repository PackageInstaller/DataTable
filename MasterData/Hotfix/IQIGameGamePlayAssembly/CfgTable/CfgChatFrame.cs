using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgChatFrame
{
	private string _Icon_fullPath;

	private string _LeftPrefabName_fullPath;

	private string _RightPrefabName_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string Icon { get; private set; }

	public string LeftPrefabName { get; private set; }

	public string RightPrefabName { get; private set; }

	public bool IsLock { get; private set; }

	public bool IsLockShow { get; private set; }

	public int Sort { get; private set; }

	public string LockDescribtion { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_ChatBubbleFrame/" + Icon);

	public string LeftPrefabName_fullPath => _LeftPrefabName_fullPath ?? (_LeftPrefabName_fullPath = "Res/03_Prefabs/UI/UIChat/ChatBubble/" + LeftPrefabName + ".prefab");

	public string RightPrefabName_fullPath => _RightPrefabName_fullPath ?? (_RightPrefabName_fullPath = "Res/03_Prefabs/UI/UIChat/ChatBubble/" + RightPrefabName + ".prefab");

	private CfgChatFrame(ByteBuf _buf, _TbCommonChatFrame _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		LeftPrefabName = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		RightPrefabName = _commonData._field2.get_Item(index3);
		IsLock = _buf.ReadBool();
		IsLockShow = _buf.ReadBool();
		Sort = _buf.ReadInt();
		LockDescribtion = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgChatFrame DeserializeCfgChatFrame(ByteBuf _buf, _TbCommonChatFrame _commonData)
	{
		return new CfgChatFrame(_buf, _commonData);
	}
}
