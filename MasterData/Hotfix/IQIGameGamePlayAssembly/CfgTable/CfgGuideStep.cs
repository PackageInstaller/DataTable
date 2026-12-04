using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGuideStep
{
	private string _ShowPrefab_fullPath;

	public int Id { get; private set; }

	public int Order { get; private set; }

	public string GuideSubShow { get; private set; }

	public IReadOnlyList<string> NpcTalk { get; private set; }

	public string ClickArea { get; private set; }

	public string PlayEffect { get; private set; }

	public string ShowPicture { get; private set; }

	public string DragTarget { get; private set; }

	public string ShowPrefab { get; private set; }

	public int FunctionID { get; private set; }

	public int GuideEndStory { get; private set; }

	public int GuideStartStory { get; private set; }

	public string ShowPrefab_fullPath => _ShowPrefab_fullPath ?? (_ShowPrefab_fullPath = "Res/03_Prefabs/UI/Guide/" + ShowPrefab);

	private CfgGuideStep(ByteBuf _buf, _TbCommonGuideStep _commonData)
	{
		Id = _buf.ReadInt();
		Order = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		GuideSubShow = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		NpcTalk = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		ClickArea = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		PlayEffect = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		ShowPicture = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		DragTarget = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		ShowPrefab = _commonData._field6.get_Item(index7);
		FunctionID = _buf.ReadInt();
		GuideEndStory = _buf.ReadInt();
		GuideStartStory = _buf.ReadInt();
	}

	internal static CfgGuideStep DeserializeCfgGuideStep(ByteBuf _buf, _TbCommonGuideStep _commonData)
	{
		return new CfgGuideStep(_buf, _commonData);
	}
}
