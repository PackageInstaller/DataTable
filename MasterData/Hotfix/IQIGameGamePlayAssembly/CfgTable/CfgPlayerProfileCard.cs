using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPlayerProfileCard
{
	private string _Prefab_fullPath;

	private string _Image_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Sort { get; private set; }

	public string Prefab { get; private set; }

	public string Image { get; private set; }

	public bool IsLock { get; private set; }

	public string LockDesc { get; private set; }

	public bool IsShow { get; private set; }

	public string Prefab_fullPath => _Prefab_fullPath ?? (_Prefab_fullPath = "Res/03_Prefabs/UI/PlayerBusinessCard/" + Prefab);

	public string Image_fullPath => _Image_fullPath ?? (_Image_fullPath = "Res/05_Images/Sprite/Icon_PlayerBusinessCard/" + Image);

	private CfgPlayerProfileCard(ByteBuf _buf, _TbCommonPlayerProfileCard _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Sort = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Prefab = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Image = _commonData._field1.get_Item(index2);
		IsLock = _buf.ReadBool();
		LockDesc = TableCenter.GetI18NText(_buf.ReadInt());
		IsShow = _buf.ReadBool();
	}

	internal static CfgPlayerProfileCard DeserializeCfgPlayerProfileCard(ByteBuf _buf, _TbCommonPlayerProfileCard _commonData)
	{
		return new CfgPlayerProfileCard(_buf, _commonData);
	}
}
