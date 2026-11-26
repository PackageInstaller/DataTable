using System;

namespace Azur.Gameplay.EEP;

public abstract class StartEEPProcessData
{
	public int processIndex;

	public Action<int, bool> OnInitFinished;

	public Action<int, bool> OnEndFinished;
}
