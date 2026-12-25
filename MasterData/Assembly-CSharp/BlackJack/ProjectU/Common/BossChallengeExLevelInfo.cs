using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExLevelInfo
{
	[CompilerGenerated]
	private int _0024LAA;

	[CompilerGenerated]
	private int _0024mAA;

	[CompilerGenerated]
	private BossChallengeExLevelSate _0024MAA;

	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024LAA;
		}
		[CompilerGenerated]
		set
		{
			_0024LAA = value;
		}
	}

	public int RoundNum
	{
		[CompilerGenerated]
		get
		{
			return _0024mAA;
		}
		[CompilerGenerated]
		set
		{
			_0024mAA = value;
		}
	}

	public BossChallengeExLevelSate State
	{
		[CompilerGenerated]
		get
		{
			return _0024MAA;
		}
		[CompilerGenerated]
		set
		{
			_0024MAA = value;
		}
	}

	public ConfigDataBossChallengeExLevelInfo ConfExLevelInfo => ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(Id);

	public void _0024QFb()
	{
		RoundNum = 0;
		State = BossChallengeExLevelSate.Reset;
		UsedCharSimpleInfos.Clear();
	}
}
