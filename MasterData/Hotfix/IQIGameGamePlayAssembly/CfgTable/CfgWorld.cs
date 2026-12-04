using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgWorld
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public IReadOnlyList<int> Regions { get; private set; }

	public string Icon { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	private CfgWorld(ByteBuf _buf, _TbCommonWorld _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Regions = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Icon = _commonData._field1.get_Item(index2);
	}

	internal static CfgWorld DeserializeCfgWorld(ByteBuf _buf, _TbCommonWorld _commonData)
	{
		return new CfgWorld(_buf, _commonData);
	}
}
