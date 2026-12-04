using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgTailingBubble
{
	public int Id { get; private set; }

	public string Desc { get; private set; }

	public float DisplaySpeed { get; private set; }

	public IReadOnlyList<float> PositionOffset { get; private set; }

	private CfgTailingBubble(ByteBuf _buf, _TbCommonTailingBubble _commonData)
	{
		Id = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		DisplaySpeed = _buf.ReadFloat();
		int index = _buf.ReadInt() - 1;
		PositionOffset = _commonData._field0.get_Item(index);
	}

	internal static CfgTailingBubble DeserializeCfgTailingBubble(ByteBuf _buf, _TbCommonTailingBubble _commonData)
	{
		return new CfgTailingBubble(_buf, _commonData);
	}
}
