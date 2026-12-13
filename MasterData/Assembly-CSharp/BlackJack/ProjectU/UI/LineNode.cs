using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LineNode : ISummonUnit
{
	public SummonUnitType UnitType => SummonUnitType.Line;

	public Transform DummyTransform { get; private set; }

	public LineNode(Transform _1)
	{
		DummyTransform = _1;
	}
}
