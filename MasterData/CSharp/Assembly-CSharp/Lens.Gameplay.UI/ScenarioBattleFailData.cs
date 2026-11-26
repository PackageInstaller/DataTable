using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ScenarioBattleFailData : UIOptions
{
	public int Score;

	public Action QuitAction;

	public Action RestartAction;

	public int DungeonId;

	public int Star;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		Score = 0;
		QuitAction = null;
		RestartAction = null;
		Star = 0;
	}
}
