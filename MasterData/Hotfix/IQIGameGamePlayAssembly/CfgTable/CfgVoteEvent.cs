using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgVoteEvent
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string BackGround { get; private set; }

	public IReadOnlyList<int> VoteNeeds { get; private set; }

	private CfgVoteEvent(ByteBuf _buf, _TbCommonVoteEvent _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		BackGround = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		VoteNeeds = _commonData._field1.get_Item(index2);
	}

	internal static CfgVoteEvent DeserializeCfgVoteEvent(ByteBuf _buf, _TbCommonVoteEvent _commonData)
	{
		return new CfgVoteEvent(_buf, _commonData);
	}
}
