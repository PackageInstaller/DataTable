using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgEntityBubble
{
	private string _ImageContent_fullPath;

	private string _AnimatedIcon_fullPath;

	public int Id { get; private set; }

	public int DisplayCondition { get; private set; }

	public int ActionID { get; private set; }

	public string Desc { get; private set; }

	public string ImageContent { get; private set; }

	public string AnimatedIcon { get; private set; }

	public int JumpId { get; private set; }

	public float DisplaySpeed { get; private set; }

	public int BubbleLifeTime { get; private set; }

	public IReadOnlyList<float> PositionOffset { get; private set; }

	public string ImageContent_fullPath => _ImageContent_fullPath ?? (_ImageContent_fullPath = "Res/05_Images/Sprite/BubbleImage/" + ImageContent);

	public string AnimatedIcon_fullPath => _AnimatedIcon_fullPath ?? (_AnimatedIcon_fullPath = "Res/03_Prefabs/BubbleEmote/" + AnimatedIcon + ".prefab");

	private CfgEntityBubble(ByteBuf _buf, _TbCommonEntityBubble _commonData)
	{
		Id = _buf.ReadInt();
		DisplayCondition = _buf.ReadInt();
		ActionID = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		ImageContent = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AnimatedIcon = _commonData._field1.get_Item(index2);
		JumpId = _buf.ReadInt();
		DisplaySpeed = _buf.ReadFloat();
		BubbleLifeTime = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		PositionOffset = _commonData._field2.get_Item(index3);
	}

	internal static CfgEntityBubble DeserializeCfgEntityBubble(ByteBuf _buf, _TbCommonEntityBubble _commonData)
	{
		return new CfgEntityBubble(_buf, _commonData);
	}
}
