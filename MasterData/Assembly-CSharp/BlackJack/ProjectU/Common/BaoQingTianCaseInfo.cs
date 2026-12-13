using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BaoQingTianCaseInfo
{
	[CompilerGenerated]
	private int _0024cz;

	public List<int> CaseDescriptIds = new List<int>();

	public List<int> NoteIds = new List<int>();

	public List<int> QuestionClueIds = new List<int>();

	public List<BaoQingTianQuestionInfo> QuestionInfos = new List<BaoQingTianQuestionInfo>();

	[CompilerGenerated]
	private bool _0024Cz;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024cz;
		}
		[CompilerGenerated]
		set
		{
			_0024cz = value;
		}
	}

	public bool IsCompletedCourtBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024Cz;
		}
		[CompilerGenerated]
		set
		{
			_0024Cz = value;
		}
	}

	public ConfigDataBaoQingTianCaseInfo Config => ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(Id);

	public BaoQingTianCaseInfo()
	{
	}

	public BaoQingTianCaseInfo(int _1)
	{
		Id = _1;
		IsCompletedCourtBattle = false;
	}

	public BaoQingTianQuestionInfo _0024WDb(int _1)
	{
		return QuestionInfos.Find((BaoQingTianQuestionInfo baoQingTianQuestionInfo) => baoQingTianQuestionInfo.Id == _1);
	}
}
