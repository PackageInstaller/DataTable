using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelEntityViewTriggerAction
{
	public int Id { get; private set; }

	public IReadOnlyList<int> BoxCenter { get; private set; }

	public IReadOnlyList<int> BoxSize { get; private set; }

	public SceneObjectTriggerActionType ActionType { get; private set; }

	public bool RestoreOnFarAway { get; private set; }

	public IReadOnlyList<float> DynamicParam { get; private set; }

	private CfgLevelEntityViewTriggerAction(ByteBuf _buf, _TbCommonLevelEntityViewTriggerAction _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		BoxCenter = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		BoxSize = _commonData._field1.get_Item(index2);
		ActionType = (SceneObjectTriggerActionType)_buf.ReadInt();
		RestoreOnFarAway = _buf.ReadBool();
		int index3 = _buf.ReadInt() - 1;
		DynamicParam = _commonData._field2.get_Item(index3);
	}

	internal static CfgLevelEntityViewTriggerAction DeserializeCfgLevelEntityViewTriggerAction(ByteBuf _buf, _TbCommonLevelEntityViewTriggerAction _commonData)
	{
		return new CfgLevelEntityViewTriggerAction(_buf, _commonData);
	}
}
