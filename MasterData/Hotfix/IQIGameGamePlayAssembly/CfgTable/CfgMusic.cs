using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMusic
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public int AudioID { get; private set; }

	public bool IsUnlock { get; private set; }

	public string Access { get; private set; }

	public string Name { get; private set; }

	public int Duration { get; private set; }

	public string Icon { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_Music/" + Icon);

	private CfgMusic(ByteBuf _buf, _TbCommonMusic _commonData)
	{
		Id = _buf.ReadInt();
		AudioID = _buf.ReadInt();
		IsUnlock = _buf.ReadBool();
		Access = TableCenter.GetI18NText(_buf.ReadInt());
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Duration = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
	}

	internal static CfgMusic DeserializeCfgMusic(ByteBuf _buf, _TbCommonMusic _commonData)
	{
		return new CfgMusic(_buf, _commonData);
	}
}
