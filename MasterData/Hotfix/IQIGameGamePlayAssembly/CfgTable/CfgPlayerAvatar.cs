using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPlayerAvatar
{
	private string _Url_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string Url { get; private set; }

	public bool IsLock { get; private set; }

	public bool IsLockShow { get; private set; }

	public int LimitiedDuration { get; private set; }

	public int Affiliated { get; private set; }

	public int Sort { get; private set; }

	public string LockDescribtion { get; private set; }

	public string Url_fullPath => _Url_fullPath ?? (_Url_fullPath = "Res/05_Images/Sprite/Icon_PlayerAvatar/" + Url);

	private CfgPlayerAvatar(ByteBuf _buf, _TbCommonPlayerAvatar _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Url = _commonData._field0.get_Item(index);
		IsLock = _buf.ReadBool();
		IsLockShow = _buf.ReadBool();
		LimitiedDuration = _buf.ReadInt();
		Affiliated = _buf.ReadInt();
		Sort = _buf.ReadInt();
		LockDescribtion = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgPlayerAvatar DeserializeCfgPlayerAvatar(ByteBuf _buf, _TbCommonPlayerAvatar _commonData)
	{
		return new CfgPlayerAvatar(_buf, _commonData);
	}
}
