using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouGameRecordInfo
{
	[CompilerGenerated]
	private int _0024EWA;

	[CompilerGenerated]
	private int _0024fWA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024FWA;

	[CompilerGenerated]
	private List<XiyouRelicInfo> _0024gWA;

	public int RecordId
	{
		get
		{
			return CardGroupInfo.GroupId;
		}
		set
		{
			CardGroupInfo.GroupId = value;
		}
	}

	public int DifficultyConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024EWA;
		}
		[CompilerGenerated]
		set
		{
			_0024EWA = value;
		}
	}

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024fWA;
		}
		[CompilerGenerated]
		set
		{
			_0024fWA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FWA;
		}
		[CompilerGenerated]
		private set
		{
			_0024FWA = value;
		}
	}

	public List<XiyouRelicInfo> RelicInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024gWA;
		}
		[CompilerGenerated]
		private set
		{
			_0024gWA = value;
		}
	}

	public XiyouGameRecordInfo(SouShenCardGroupInfo _1)
	{
		CardGroupInfo = _1;
		RelicInfos = new List<XiyouRelicInfo>();
	}

	public bool _0024onb()
	{
		if (CardGroupInfo == null)
		{
			return false;
		}
		return true;
	}

	public List<XiyouRelicInfo> _0024Onb()
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			if (XiyouGameInfo._0024nnb(relicInfo) && relicInfo._0024snb() != XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp && relicInfo._0024snb() != XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin)
			{
				list.Add(relicInfo);
			}
		}
		return list;
	}
}
