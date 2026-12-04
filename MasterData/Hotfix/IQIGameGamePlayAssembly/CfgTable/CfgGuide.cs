using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGuide
{
	public int Id { get; private set; }

	public int Order { get; private set; }

	public string Content { get; private set; }

	public bool Enable { get; private set; }

	public bool Record { get; private set; }

	public bool Unlimited { get; private set; }

	public IReadOnlyList<int> SubIDList { get; private set; }

	public GuideTriggerType TriggerType { get; private set; }

	public string TriggerValues { get; private set; }

	public int KeyID { get; private set; }

	public int Condition { get; private set; }

	public int NextGuide { get; private set; }

	public int NextGuideStep { get; private set; }

	public IReadOnlyList<int> Items { get; private set; }

	public int ReturnScene { get; private set; }

	public string ReturnUI { get; private set; }

	public bool IsSkip { get; private set; }

	public int GuideGroupId { get; private set; }

	private CfgGuide(ByteBuf _buf, _TbCommonGuide _commonData)
	{
		Id = _buf.ReadInt();
		Order = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Content = _commonData._field0.get_Item(index);
		Enable = _buf.ReadBool();
		Record = _buf.ReadBool();
		Unlimited = _buf.ReadBool();
		int index2 = _buf.ReadInt() - 1;
		SubIDList = _commonData._field1.get_Item(index2);
		TriggerType = (GuideTriggerType)_buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		TriggerValues = _commonData._field2.get_Item(index3);
		KeyID = _buf.ReadInt();
		Condition = _buf.ReadInt();
		NextGuide = _buf.ReadInt();
		NextGuideStep = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		Items = _commonData._field3.get_Item(index4);
		ReturnScene = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		ReturnUI = _commonData._field4.get_Item(index5);
		IsSkip = _buf.ReadBool();
		GuideGroupId = _buf.ReadInt();
	}

	internal static CfgGuide DeserializeCfgGuide(ByteBuf _buf, _TbCommonGuide _commonData)
	{
		return new CfgGuide(_buf, _commonData);
	}
}
