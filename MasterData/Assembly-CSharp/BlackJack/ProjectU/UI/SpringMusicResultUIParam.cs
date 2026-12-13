using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SpringMusicResultUIParam
{
	public ConfigDataMusicalSongInfo SongInfo;

	public int ExcellentCount;

	public int PerfectCount;

	public int GoodCount;

	public int MissCount;

	public int ComboMaxCount;

	public int Score;

	public int BestScore;

	public MusicalEvaluateType SongEvaluate;

	public Action OnQuit;

	public Action OnRetry;

	public Action OnContinue;

	public bool IsBestScore => Score > BestScore;
}
