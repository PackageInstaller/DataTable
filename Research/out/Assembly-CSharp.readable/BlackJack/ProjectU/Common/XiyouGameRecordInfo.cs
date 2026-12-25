using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouGameRecordInfo
{
	[CompilerGenerated]
	private int _0024axA;

	[CompilerGenerated]
	private int _0024AxA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024bxA;

	[CompilerGenerated]
	private List<XiyouRelicInfo> _0024BxA;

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
			return _0024axA;
		}
		[CompilerGenerated]
		set
		{
			_0024axA = value;
		}
	}

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024AxA;
		}
		[CompilerGenerated]
		set
		{
			_0024AxA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bxA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bxA = value;
		}
	}

	public List<XiyouRelicInfo> RelicInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024BxA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BxA = value;
		}
	}

	public XiyouGameRecordInfo(SouShenCardGroupInfo p1)
	{
		CardGroupInfo = p1;
		RelicInfos = new List<XiyouRelicInfo>();
	}

	public bool _0024uNb()
	{
		if (CardGroupInfo == null)
		{
			return false;
		}
		return true;
	}

	public List<XiyouRelicInfo> _0024UNb()
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			if (XiyouGameInfo._0024tNb(relicInfo) && relicInfo._0024yNb() != XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp && relicInfo._0024yNb() != XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin)
			{
				list.Add(relicInfo);
			}
		}
		return list;
	}
}
