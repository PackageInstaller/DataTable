using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class XiyouDataSectionBase : DataSection
{
	[CompilerGenerated]
	private XiyouGameInfo _0024LTb;

	public Dictionary<int, XiyouGameRecordInfo> GameRecordInfos = new Dictionary<int, XiyouGameRecordInfo>();

	public XiyouBossInfo BossInfo = new XiyouBossInfo();

	public List<int> FacultyIds = new List<int>();

	public Dictionary<int, XiyouGlobalInfo> GameConfId2GlobalInfo = new Dictionary<int, XiyouGlobalInfo>();

	public XiyouGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LTb;
		}
		[CompilerGenerated]
		set
		{
			_0024LTb = value;
		}
	}

	public override DataSectionId _0024WpD()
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
