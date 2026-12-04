using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgJump
{
	public int Id { get; private set; }

	public string Des { get; private set; }

	public JumpType JumpType { get; private set; }

	public IReadOnlyList<int> Params { get; private set; }

	public int ParentJump { get; private set; }

	public int FunctionOpen { get; private set; }

	private CfgJump(ByteBuf _buf, _TbCommonJump _commonData)
	{
		Id = _buf.ReadInt();
		Des = TableCenter.GetI18NText(_buf.ReadInt());
		JumpType = (JumpType)_buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Params = _commonData._field0.get_Item(index);
		ParentJump = _buf.ReadInt();
		FunctionOpen = _buf.ReadInt();
	}

	internal static CfgJump DeserializeCfgJump(ByteBuf _buf, _TbCommonJump _commonData)
	{
		return new CfgJump(_buf, _commonData);
	}
}
