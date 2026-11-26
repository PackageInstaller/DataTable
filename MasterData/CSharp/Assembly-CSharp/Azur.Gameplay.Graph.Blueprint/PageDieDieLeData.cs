using System;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.Graph.Blueprint;

public class PageDieDieLeData : UIOptions
{
	public int CurValue;

	public int MaxValue;

	public int TotalScore;

	public uint ScoreResultData;

	public uint[] ScoreRuleList;

	public Action OnClose;

	public Action OnRestart;

	public bool IsUnlimitedMode;

	public int CurrentScore;

	public int HighestScore;

	public int SuccessfulCount;

	public int TargetCount;

	public bool ShowRewardBox = true;
}
