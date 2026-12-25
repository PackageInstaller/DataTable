using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StorySummaryItemOfClientInfo
{
	[CompilerGenerated]
	private readonly Dictionary<int, StorySummarySpecialItemInfo> _0024jtA;

	[CompilerGenerated]
	private int _0024JtA;

	[CompilerGenerated]
	private int _0024ktA;

	[CompilerGenerated]
	private readonly ConfigDataStorySumItemInfo _0024KtA;

	public int ItemId => Conf.ID;

	public Dictionary<int, StorySummarySpecialItemInfo> SpecialItemInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024jtA;
		}
	}

	public int LevelTotals
	{
		[CompilerGenerated]
		get
		{
			return _0024JtA;
		}
		[CompilerGenerated]
		set
		{
			_0024JtA = value;
		}
	}

	public int CompleteLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024ktA;
		}
		[CompilerGenerated]
		set
		{
			_0024ktA = value;
		}
	}

	public ConfigDataStorySumItemInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024KtA;
		}
	}

	public StorySummaryItemOfClientInfo(int p1)
	{
		_0024jtA = new Dictionary<int, StorySummarySpecialItemInfo>();
		_0024KtA = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo(p1);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("id={0} level={1}/{2} sp={3} [", ItemId, CompleteLevels, LevelTotals, SpecialItemInfos.Count);
		foreach (StorySummarySpecialItemInfo value in SpecialItemInfos.Values)
		{
			if (value.TotalNums > 0)
			{
				stringBuilder.AppendFormat("itemId={0} {1}/{2},", value.ItemId, value.GotNums, value.TotalNums);
			}
		}
		stringBuilder.Append("] ");
		return stringBuilder.ToString();
	}
}
