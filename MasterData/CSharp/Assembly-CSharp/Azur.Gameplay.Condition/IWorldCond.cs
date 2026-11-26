using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Condition;

public interface IWorldCond : IBaseCond
{
	ECondType GetCondType();

	void Init(int id, List<int> cond, Action<int> changeCallback);

	void Init(int id, List<int> cond, string languageKey, Action<int> changeCallback);

	string GetLanguageKey();

	List<int> GetCondList();

	void SetVariable<T>(T value);

	string ShowMsg();
}
