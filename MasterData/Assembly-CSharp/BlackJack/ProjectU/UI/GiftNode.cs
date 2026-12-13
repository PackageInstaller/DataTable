using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GiftNode : ISummonUnit
{
	public SummonUnitType UnitType => SummonUnitType.Gift;

	public Transform DummyTransform { get; private set; }

	public bool IsBigGiftNode { get; private set; }

	public GiftNode(Transform _1)
	{
		DummyTransform = _1;
		IsBigGiftNode = _1.name.StartsWith("DummyBig");
	}
}
