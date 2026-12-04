using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgHomeLandEntity
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public int EntityType { get; private set; }

	public string EntityAsset { get; private set; }

	public IReadOnlyList<int> EntitySize { get; private set; }

	public int EntityDirection { get; private set; }

	private CfgHomeLandEntity(ByteBuf _buf, _TbCommonHomeLandEntity _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		EntityType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		EntityAsset = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		EntitySize = _commonData._field1.get_Item(index2);
		EntityDirection = _buf.ReadInt();
	}

	internal static CfgHomeLandEntity DeserializeCfgHomeLandEntity(ByteBuf _buf, _TbCommonHomeLandEntity _commonData)
	{
		return new CfgHomeLandEntity(_buf, _commonData);
	}
}
