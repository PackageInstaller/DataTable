using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Condition;

public interface IConditionManager
{
	bool CheckCond(List<int> cond);

	bool CheckCond(List<List<int>> condList);

	bool CheckCond(int condId);

	int CreateCond(List<int> cond, Action<int> changeCallback);

	int CreateCond(List<int> cond, string languageKey, Action<int> changeCallback);

	IWorldCond GetCond(int condId);

	void Free(int condId);
}
