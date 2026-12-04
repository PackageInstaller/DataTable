using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelEntityState
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public IReadOnlyList<int> AnimAction { get; private set; }

	public IReadOnlyList<int> ActionDuration { get; private set; }

	public int InitialState { get; private set; }

	public int ElapsedTimeOnInit { get; private set; }

	private CfgLevelEntityState(ByteBuf _buf, _TbCommonLevelEntityState _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		AnimAction = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		ActionDuration = _commonData._field1.get_Item(index2);
		InitialState = _buf.ReadInt();
		ElapsedTimeOnInit = _buf.ReadInt();
	}

	internal static CfgLevelEntityState DeserializeCfgLevelEntityState(ByteBuf _buf, _TbCommonLevelEntityState _commonData)
	{
		return new CfgLevelEntityState(_buf, _commonData);
	}
}
