using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ScenarioBattleSuccessDataEndless : UIOptions
{
	public int Score;

	public int RaisingScore;

	public int FightScore;

	public int SaveId;

	public int Rank;

	public bool IsMaxScore;

	public int HeroId;

	public int DungeonId;

	public Action QuitAction;

	public Action RestartAction;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		Score = 0;
		QuitAction = null;
	}
}
