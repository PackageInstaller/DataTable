using System;

namespace BlackJack.ProjectU.UI;

public interface IBattleResultProcess
{
	BattleResultProcessSequence sequecne { get; set; }

	Action<IBattleResultProcess> actionOnEnd { get; set; }

	bool canStart { get; }

	bool isStart { get; }

	void BeforeStartProcess();

	void StartProcess();

	void SkipProcess();
}
