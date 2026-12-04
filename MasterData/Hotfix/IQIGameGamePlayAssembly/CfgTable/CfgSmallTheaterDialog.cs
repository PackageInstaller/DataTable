using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSmallTheaterDialog
{
	private string _Character_fullPath;

	public int Id { get; private set; }

	public int EventID { get; private set; }

	public string Desc { get; private set; }

	public string Character { get; private set; }

	public int NextDialog { get; private set; }

	public float TimeDelay { get; private set; }

	public string Character_fullPath => _Character_fullPath ?? (_Character_fullPath = "Res/05_Images/Sprite/Icon_LittleStoryHeroHead/" + Character + ".png");

	private CfgSmallTheaterDialog(ByteBuf _buf, _TbCommonSmallTheaterDialog _commonData)
	{
		Id = _buf.ReadInt();
		EventID = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Character = _commonData._field0.get_Item(index);
		NextDialog = _buf.ReadInt();
		TimeDelay = _buf.ReadFloat();
	}

	internal static CfgSmallTheaterDialog DeserializeCfgSmallTheaterDialog(ByteBuf _buf, _TbCommonSmallTheaterDialog _commonData)
	{
		return new CfgSmallTheaterDialog(_buf, _commonData);
	}
}
