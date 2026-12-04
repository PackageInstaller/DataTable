using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgOperateEvents
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int FunctionButton { get; private set; }

	public int FunctionType { get; private set; }

	public int Type { get; private set; }

	public int jumpFunction { get; private set; }

	public IReadOnlyList<int> OpenWeekTime { get; private set; }

	public int OpenDelayTime { get; private set; }

	public int EndDuration { get; private set; }

	public int CloseDuration { get; private set; }

	private CfgOperateEvents(ByteBuf _buf, _TbCommonOperateEvents _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		FunctionButton = _buf.ReadInt();
		FunctionType = _buf.ReadInt();
		Type = _buf.ReadInt();
		jumpFunction = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		OpenWeekTime = _commonData._field0.get_Item(index);
		OpenDelayTime = _buf.ReadInt();
		EndDuration = _buf.ReadInt();
		CloseDuration = _buf.ReadInt();
	}

	internal static CfgOperateEvents DeserializeCfgOperateEvents(ByteBuf _buf, _TbCommonOperateEvents _commonData)
	{
		return new CfgOperateEvents(_buf, _commonData);
	}
}
