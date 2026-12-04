using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

internal struct UniAnimTimerRequest
{
	public int formId;

	public IReadOnlyList<int> actionIds;

	public int startServerTimeSec;
}
