using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BaoQingTianCaseInfo
{
	[CompilerGenerated]
	private int _0024Sz;

	public List<int> CaseDescriptIds = new List<int>();

	public List<int> NoteIds = new List<int>();

	public List<int> QuestionClueIds = new List<int>();

	public List<BaoQingTianQuestionInfo> QuestionInfos = new List<BaoQingTianQuestionInfo>();

	[CompilerGenerated]
	private bool _0024tz;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024Sz;
		}
		[CompilerGenerated]
		set
		{
			_0024Sz = value;
		}
	}

	public bool IsCompletedCourtBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024tz;
		}
		[CompilerGenerated]
		set
		{
			_0024tz = value;
		}
	}

	public ConfigDataBaoQingTianCaseInfo Config => ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(Id);

	public BaoQingTianCaseInfo()
	{
	}

	public BaoQingTianCaseInfo(int p1)
	{
		Id = p1;
		IsCompletedCourtBattle = false;
	}

	public BaoQingTianQuestionInfo _0024cEb(int p1)
	{
		return QuestionInfos.Find((BaoQingTianQuestionInfo baoQingTianQuestionInfo) => baoQingTianQuestionInfo.Id == p1);
	}
}
