using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSMSDialog
{
	private string _SmallImage_fullPath;

	private string _BigImage_fullPath;

	public int Id { get; private set; }

	public int SMSId { get; private set; }

	public int CurrentPlayer { get; private set; }

	public string Contents { get; private set; }

	public string SmallImage { get; private set; }

	public string BigImage { get; private set; }

	public int AudioID { get; private set; }

	public IReadOnlyList<int> JumpID { get; private set; }

	public IReadOnlyList<string> OptionsContents { get; private set; }

	public IReadOnlyList<int> OptionsReward { get; private set; }

	public string SmallImage_fullPath => _SmallImage_fullPath ?? (_SmallImage_fullPath = "Res/05_Images/Sprite/" + SmallImage);

	public string BigImage_fullPath => _BigImage_fullPath ?? (_BigImage_fullPath = "Res/05_Images/Texture/" + BigImage);

	private CfgSMSDialog(ByteBuf _buf, _TbCommonSMSDialog _commonData)
	{
		Id = _buf.ReadInt();
		SMSId = _buf.ReadInt();
		CurrentPlayer = _buf.ReadInt();
		Contents = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		SmallImage = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		BigImage = _commonData._field1.get_Item(index2);
		AudioID = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		JumpID = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		OptionsContents = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		OptionsReward = _commonData._field4.get_Item(index5);
	}

	internal static CfgSMSDialog DeserializeCfgSMSDialog(ByteBuf _buf, _TbCommonSMSDialog _commonData)
	{
		return new CfgSMSDialog(_buf, _commonData);
	}
}
