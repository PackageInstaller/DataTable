using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgEntityInteractType
{
	private string _Icon_fullPath;

	private string _OptionIcon_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string Icon { get; private set; }

	public string OptionIcon { get; private set; }

	public string Name { get; private set; }

	public int EntityIndicatorRes { get; private set; }

	public int ActionID { get; private set; }

	public int Delay { get; private set; }

	public bool IsHeroRotate { get; private set; }

	public bool IsExtendRange { get; private set; }

	public bool IsPlayHit { get; private set; }

	public float TypeWeight { get; private set; }

	public IntFloatKvList Weight { get; private set; }

	public int GameArea { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/UILevelInput/" + Icon + ".png");

	public string OptionIcon_fullPath => _OptionIcon_fullPath ?? (_OptionIcon_fullPath = "Res/05_Images/Sprite/UIInteractOption/" + OptionIcon + ".png");

	private CfgEntityInteractType(ByteBuf _buf, _TbCommonEntityInteractType _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		OptionIcon = _commonData._field1.get_Item(index2);
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		EntityIndicatorRes = _buf.ReadInt();
		ActionID = _buf.ReadInt();
		Delay = _buf.ReadInt();
		IsHeroRotate = _buf.ReadBool();
		IsExtendRange = _buf.ReadBool();
		IsPlayHit = _buf.ReadBool();
		TypeWeight = _buf.ReadFloat();
		int index3 = _buf.ReadInt() - 1;
		Weight = _commonData._field2.get_Item(index3);
		GameArea = _buf.ReadInt();
	}

	internal static CfgEntityInteractType DeserializeCfgEntityInteractType(ByteBuf _buf, _TbCommonEntityInteractType _commonData)
	{
		return new CfgEntityInteractType(_buf, _commonData);
	}
}
