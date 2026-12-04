using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSoulPlotChapter
{
	public int Id { get; private set; }

	public string ChapterName { get; private set; }

	public string Name { get; private set; }

	public int SoulPlotGroupId { get; private set; }

	public IReadOnlyList<int> NeedHeroLevel { get; private set; }

	public int UnlockFavorDegreeLevel { get; private set; }

	public int StoryDialog { get; private set; }

	public int QuestId { get; private set; }

	public IReadOnlyList<int> PlotReward { get; private set; }

	public IReadOnlyList<int> StoryDialogGroup { get; private set; }

	private CfgSoulPlotChapter(ByteBuf _buf, _TbCommonSoulPlotChapter _commonData)
	{
		Id = _buf.ReadInt();
		ChapterName = TableCenter.GetI18NText(_buf.ReadInt());
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		SoulPlotGroupId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		NeedHeroLevel = _commonData._field0.get_Item(index);
		UnlockFavorDegreeLevel = _buf.ReadInt();
		StoryDialog = _buf.ReadInt();
		QuestId = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		PlotReward = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		StoryDialogGroup = _commonData._field2.get_Item(index3);
	}

	internal static CfgSoulPlotChapter DeserializeCfgSoulPlotChapter(ByteBuf _buf, _TbCommonSoulPlotChapter _commonData)
	{
		return new CfgSoulPlotChapter(_buf, _commonData);
	}
}
