using System;

namespace Azur.Gameplay.Condition;

public interface IBaseCond
{
	int GetId();

	void Init(int id, ConditionData conditionData, Action<int> changeCallback);

	bool CheckCond();

	void Clear();

	void Update(float deltaTime);

	void SetVariable<T>(string key, T value);

	bool NeedUpdate();
}
