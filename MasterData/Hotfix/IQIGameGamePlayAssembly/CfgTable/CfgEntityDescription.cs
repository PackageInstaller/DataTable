using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgEntityDescription
{
	private string _Picture_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string Name { get; private set; }

	public string Description { get; private set; }

	public string Picture { get; private set; }

	public string Picture_fullPath => _Picture_fullPath ?? (_Picture_fullPath = "Res/05_Images/Texture/EntityDescription/" + Picture);

	private CfgEntityDescription(ByteBuf _buf, _TbCommonEntityDescription _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Description = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Picture = _commonData._field0.get_Item(index);
	}

	internal static CfgEntityDescription DeserializeCfgEntityDescription(ByteBuf _buf, _TbCommonEntityDescription _commonData)
	{
		return new CfgEntityDescription(_buf, _commonData);
	}
}
