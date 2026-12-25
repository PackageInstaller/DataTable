using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class XiyouDataSectionBase : DataSection
{
	[CompilerGenerated]
	private XiyouGameInfo _0024iub;

	public Dictionary<int, XiyouGameRecordInfo> GameRecordInfos = new Dictionary<int, XiyouGameRecordInfo>();

	public XiyouBossInfo BossInfo = new XiyouBossInfo();

	public List<int> FacultyIds = new List<int>();

	public Dictionary<int, XiyouGlobalInfo> GameConfId2GlobalInfo = new Dictionary<int, XiyouGlobalInfo>();

	public XiyouGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024iub;
		}
		[CompilerGenerated]
		set
		{
			_0024iub = value;
		}
	}

	public override DataSectionId _0024YqD()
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
