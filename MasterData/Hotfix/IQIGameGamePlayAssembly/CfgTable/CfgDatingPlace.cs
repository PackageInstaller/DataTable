using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgDatingPlace
{
	private string _SmallImage_fullPath;

	private string _BigImage_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string SmallImage { get; private set; }

	public string BigImage { get; private set; }

	public string SmallImage_fullPath => _SmallImage_fullPath ?? (_SmallImage_fullPath = "Res/05_Images/Sprite/Icon_Dating/" + SmallImage);

	public string BigImage_fullPath => _BigImage_fullPath ?? (_BigImage_fullPath = "Res/05_Images/Texture/" + BigImage);

	private CfgDatingPlace(ByteBuf _buf, _TbCommonDatingPlace _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		SmallImage = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		BigImage = _commonData._field1.get_Item(index2);
	}

	internal static CfgDatingPlace DeserializeCfgDatingPlace(ByteBuf _buf, _TbCommonDatingPlace _commonData)
	{
		return new CfgDatingPlace(_buf, _commonData);
	}
}
