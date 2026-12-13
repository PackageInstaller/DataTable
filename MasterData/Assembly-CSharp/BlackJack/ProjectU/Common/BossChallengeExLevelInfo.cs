using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExLevelInfo
{
	[CompilerGenerated]
	private int _0024TaA;

	[CompilerGenerated]
	private int _0024uaA;

	[CompilerGenerated]
	private BossChallengeExLevelSate _0024UaA;

	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024TaA;
		}
		[CompilerGenerated]
		set
		{
			_0024TaA = value;
		}
	}

	public int RoundNum
	{
		[CompilerGenerated]
		get
		{
			return _0024uaA;
		}
		[CompilerGenerated]
		set
		{
			_0024uaA = value;
		}
	}

	public BossChallengeExLevelSate State
	{
		[CompilerGenerated]
		get
		{
			return _0024UaA;
		}
		[CompilerGenerated]
		set
		{
			_0024UaA = value;
		}
	}

	public ConfigDataBossChallengeExLevelInfo ConfExLevelInfo => ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(Id);

	public void _0024Kfb()
	{
		RoundNum = 0;
		State = BossChallengeExLevelSate.Reset;
		UsedCharSimpleInfos.Clear();
	}
}
