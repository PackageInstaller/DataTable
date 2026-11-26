using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ScenarioBattleSuccessData : UIOptions
{
	public int Score;

	public int HeroId;

	public int DungeonId;

	public List<ScenarioBattleSuccessAttrData> AttrList;

	public int CurrencyChanged;

	public Action QuitAction;

	public Action RestartAction;

	public bool ShowRestart;

	public int Star;

	public float TestScoureDelay = 825f;

	public float TestScoureDuration = 1500f;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		Score = 0;
		HeroId = 0;
		DungeonId = 0;
		CurrencyChanged = 0;
		AttrList?.Clear();
		RestartAction = null;
		QuitAction = null;
		ShowRestart = false;
		Star = 0;
	}
}
