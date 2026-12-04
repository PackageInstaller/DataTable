using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgRole
{
	private string _HeadImage_fullPath;

	private string _BustImage_fullPath;

	public int Id { get; private set; }

	public RoleGender Gender { get; private set; }

	public string Name { get; private set; }

	public string BustImage { get; private set; }

	public string HeadImage { get; private set; }

	public string HeadImage_fullPath => _HeadImage_fullPath ?? (_HeadImage_fullPath = "Res/05_Images/Sprite/" + HeadImage);

	public string BustImage_fullPath => _BustImage_fullPath ?? (_BustImage_fullPath = "Res/05_Images/Texture/" + BustImage);

	private CfgRole(ByteBuf _buf, _TbCommonRole _commonData)
	{
		Id = _buf.ReadInt();
		Gender = (RoleGender)_buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		BustImage = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		HeadImage = _commonData._field1.get_Item(index2);
	}

	internal static CfgRole DeserializeCfgRole(ByteBuf _buf, _TbCommonRole _commonData)
	{
		return new CfgRole(_buf, _commonData);
	}
}
