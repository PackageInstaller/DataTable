using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgQuestChapter
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Description { get; private set; }

	public int Type { get; private set; }

	public int Order { get; private set; }

	public IReadOnlyList<int> Quest { get; private set; }

	public IReadOnlyList<int> Condition { get; private set; }

	public IReadOnlyList<int> PopupQuest { get; private set; }

	public IReadOnlyList<string> PopupPrefab { get; private set; }

	private CfgQuestChapter(ByteBuf _buf, _TbCommonQuestChapter _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Description = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		Order = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Quest = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Condition = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		PopupQuest = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		PopupPrefab = _commonData._field3.get_Item(index4);
	}

	internal static CfgQuestChapter DeserializeCfgQuestChapter(ByteBuf _buf, _TbCommonQuestChapter _commonData)
	{
		return new CfgQuestChapter(_buf, _commonData);
	}
}
