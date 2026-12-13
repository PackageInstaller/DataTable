using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StorySummaryItemOfClientInfo
{
	[CompilerGenerated]
	private readonly Dictionary<int, StorySummarySpecialItemInfo> _0024qSA;

	[CompilerGenerated]
	private int _0024QSA;

	[CompilerGenerated]
	private int _0024rSA;

	[CompilerGenerated]
	private readonly ConfigDataStorySumItemInfo _0024RSA;

	public int ItemId => Conf.ID;

	public Dictionary<int, StorySummarySpecialItemInfo> SpecialItemInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024qSA;
		}
	}

	public int LevelTotals
	{
		[CompilerGenerated]
		get
		{
			return _0024QSA;
		}
		[CompilerGenerated]
		set
		{
			_0024QSA = value;
		}
	}

	public int CompleteLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024rSA;
		}
		[CompilerGenerated]
		set
		{
			_0024rSA = value;
		}
	}

	public ConfigDataStorySumItemInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024RSA;
		}
	}

	public StorySummaryItemOfClientInfo(int _1)
	{
		_0024qSA = new Dictionary<int, StorySummarySpecialItemInfo>();
		_0024RSA = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo(_1);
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
