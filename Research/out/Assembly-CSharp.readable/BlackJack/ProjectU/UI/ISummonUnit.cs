using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface ISummonUnit
{
	SummonUnitType UnitType { get; }

	Transform DummyTransform { get; }
}
