using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class XiyouDataSectionBase : DataSection
{
	[CompilerGenerated]
	private XiyouGameInfo _0024OQb;

	public Dictionary<int, XiyouGameRecordInfo> GameRecordInfos = new Dictionary<int, XiyouGameRecordInfo>();

	public XiyouBossInfo BossInfo = new XiyouBossInfo();

	public List<int> FacultyIds = new List<int>();

	public Dictionary<int, XiyouGlobalInfo> GameConfId2GlobalInfo = new Dictionary<int, XiyouGlobalInfo>();

	public XiyouGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OQb;
		}
		[CompilerGenerated]
		set
		{
			_0024OQb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Xiyou;
	}

	public override void ClearInitedData()
	{
		BossInfo = null;
		FacultyIds.Clear();
		GameRecordInfos.Clear();
		GameConfId2GlobalInfo.Clear();
	}
}
