using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgTerminology
{
	private string _Image_fullPath;

	public int Id { get; private set; }

	public int Group { get; private set; }

	public int Sort { get; private set; }

	public string Image { get; private set; }

	public bool IsLock { get; private set; }

	public IReadOnlyList<int> StoryDialogId { get; private set; }

	public bool IsHide { get; private set; }

	public string Name { get; private set; }

	public string Describe { get; private set; }

	public string Image_fullPath => _Image_fullPath ?? (_Image_fullPath = "Res/05_Images/Texture/Translucent/UITerminology/" + Image + ".png");

	private CfgTerminology(ByteBuf _buf, _TbCommonTerminology _commonData)
	{
		Id = _buf.ReadInt();
		Group = _buf.ReadInt();
		Sort = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Image = _commonData._field0.get_Item(index);
		IsLock = _buf.ReadBool();
		int index2 = _buf.ReadInt() - 1;
		StoryDialogId = _commonData._field1.get_Item(index2);
		IsHide = _buf.ReadBool();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgTerminology DeserializeCfgTerminology(ByteBuf _buf, _TbCommonTerminology _commonData)
	{
		return new CfgTerminology(_buf, _commonData);
	}
}
