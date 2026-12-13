using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExLevelInfo
{
	[CompilerGenerated]
	private int _0024QaA;

	[CompilerGenerated]
	private int _0024raA;

	[CompilerGenerated]
	private BossChallengeExLevelSate _0024RaA;

	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024QaA;
		}
		[CompilerGenerated]
		set
		{
			_0024QaA = value;
		}
	}

	public int RoundNum
	{
		[CompilerGenerated]
		get
		{
			return _0024raA;
		}
		[CompilerGenerated]
		set
		{
			_0024raA = value;
		}
	}

	public BossChallengeExLevelSate State
	{
		[CompilerGenerated]
		get
		{
			return _0024RaA;
		}
		[CompilerGenerated]
		set
		{
			_0024RaA = value;
		}
	}

	public ConfigDataBossChallengeExLevelInfo ConfExLevelInfo => ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(Id);

	public void _0024jfb()
	{
		RoundNum = 0;
		State = BossChallengeExLevelSate.Reset;
		UsedCharSimpleInfos.Clear();
	}
}
