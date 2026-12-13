using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouGameRecordInfo
{
	[CompilerGenerated]
	private int _0024NUA;

	[CompilerGenerated]
	private int _0024oUA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024OUA;

	[CompilerGenerated]
	private List<XiyouRelicInfo> _0024pUA;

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
			return _0024NUA;
		}
		[CompilerGenerated]
		set
		{
			_0024NUA = value;
		}
	}

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024oUA;
		}
		[CompilerGenerated]
		set
		{
			_0024oUA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OUA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OUA = value;
		}
	}

	public List<XiyouRelicInfo> RelicInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024pUA;
		}
		[CompilerGenerated]
		private set
		{
			_0024pUA = value;
		}
	}

	public XiyouGameRecordInfo(SouShenCardGroupInfo _1)
	{
		CardGroupInfo = _1;
		RelicInfos = new List<XiyouRelicInfo>();
	}

	public bool _0024Knb()
	{
		if (CardGroupInfo == null)
		{
			return false;
		}
		return true;
	}

	public List<XiyouRelicInfo> _0024lnb()
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			if (XiyouGameInfo._0024Jnb(relicInfo) && relicInfo._0024Onb() != XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp && relicInfo._0024Onb() != XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin)
			{
				list.Add(relicInfo);
			}
		}
		return list;
	}
}
