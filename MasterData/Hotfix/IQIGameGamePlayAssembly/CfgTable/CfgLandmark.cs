using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgLandmark
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	private CfgLandmark(ByteBuf _buf, _TbCommonLandmark _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgLandmark DeserializeCfgLandmark(ByteBuf _buf, _TbCommonLandmark _commonData)
	{
		return new CfgLandmark(_buf, _commonData);
	}
}
