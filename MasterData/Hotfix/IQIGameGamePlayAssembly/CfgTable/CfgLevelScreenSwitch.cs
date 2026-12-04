using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelScreenSwitch
{
	public int Id { get; private set; }

	private string Name { get; set; }

	public IReadOnlyList<int> TargetPosition { get; private set; }

	public int TargetEntity { get; private set; }

	public LevelCameraSwitchType SwitchType { get; private set; }

	public int PreDelay { get; private set; }

	public int MoveTime { get; private set; }

	public int JumpId { get; private set; }

	public IReadOnlyList<int> EndService { get; private set; }

	private CfgLevelScreenSwitch(ByteBuf _buf, _TbCommonLevelScreenSwitch _commonData)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		TargetPosition = _commonData._field0.get_Item(index);
		TargetEntity = _buf.ReadInt();
		SwitchType = (LevelCameraSwitchType)_buf.ReadInt();
		PreDelay = _buf.ReadInt();
		MoveTime = _buf.ReadInt();
		JumpId = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		EndService = _commonData._field1.get_Item(index2);
	}

	internal static CfgLevelScreenSwitch DeserializeCfgLevelScreenSwitch(ByteBuf _buf, _TbCommonLevelScreenSwitch _commonData)
	{
		return new CfgLevelScreenSwitch(_buf, _commonData);
	}
}
