using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPortablePart
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public int ItemId { get; private set; }

	public int PartId { get; private set; }

	public IReadOnlyList<int> AddService { get; private set; }

	public IReadOnlyList<int> RemoveService { get; private set; }

	public IReadOnlyList<int> UseService { get; private set; }

	public string Name { get; private set; }

	public string Describe { get; private set; }

	public string Icon { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	private CfgPortablePart(ByteBuf _buf, _TbCommonPortablePart _commonData)
	{
		Id = _buf.ReadInt();
		ItemId = _buf.ReadInt();
		PartId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AddService = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		RemoveService = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		UseService = _commonData._field2.get_Item(index3);
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		int index4 = _buf.ReadInt() - 1;
		Icon = _commonData._field3.get_Item(index4);
	}

	internal static CfgPortablePart DeserializeCfgPortablePart(ByteBuf _buf, _TbCommonPortablePart _commonData)
	{
		return new CfgPortablePart(_buf, _commonData);
	}
}
