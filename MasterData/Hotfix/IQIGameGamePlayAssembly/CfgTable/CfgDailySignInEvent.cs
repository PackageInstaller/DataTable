using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgDailySignInEvent
{
	private string _BackGround_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string BackGround { get; private set; }

	public IReadOnlyList<int> Quest { get; private set; }

	public string Desc { get; private set; }

	public string BackGround_fullPath => _BackGround_fullPath ?? (_BackGround_fullPath = "Res/03_Prefabs/UI/Activity/DailySignInEvent/" + BackGround + ".prefab");

	private CfgDailySignInEvent(ByteBuf _buf, _TbCommonDailySignInEvent _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		BackGround = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Quest = _commonData._field1.get_Item(index2);
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgDailySignInEvent DeserializeCfgDailySignInEvent(ByteBuf _buf, _TbCommonDailySignInEvent _commonData)
	{
		return new CfgDailySignInEvent(_buf, _commonData);
	}
}
