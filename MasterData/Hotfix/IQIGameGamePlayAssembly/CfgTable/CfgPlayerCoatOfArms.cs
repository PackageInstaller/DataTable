using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPlayerCoatOfArms
{
	private string _Prefab_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string Prefab { get; private set; }

	public bool IsLock { get; private set; }

	public int LimitiedDuration { get; private set; }

	public int Sort { get; private set; }

	public string Prefab_fullPath => _Prefab_fullPath ?? (_Prefab_fullPath = "Res/05_Images/Sprite/Icon_PlayerCoatOfArms/" + Prefab);

	private CfgPlayerCoatOfArms(ByteBuf _buf, _TbCommonPlayerCoatOfArms _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Prefab = _commonData._field0.get_Item(index);
		IsLock = _buf.ReadBool();
		LimitiedDuration = _buf.ReadInt();
		Sort = _buf.ReadInt();
	}

	internal static CfgPlayerCoatOfArms DeserializeCfgPlayerCoatOfArms(ByteBuf _buf, _TbCommonPlayerCoatOfArms _commonData)
	{
		return new CfgPlayerCoatOfArms(_buf, _commonData);
	}
}
