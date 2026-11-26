using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public interface IRangeItem : IClass
{
	bool isValid { get; }

	bool isActive { get; }

	bool isStatic { get; }

	string typeName { get; }

	ITransformWrap transform { get; }

	ERangeType rangeType { get; }

	EDetectorType availableDetectors { get; }

	float gridSize { get; }

	IEnumerable<int> inRangeDetectorSids { get; }

	void SetActive(bool value);

	int GetSid();

	bool CheckInRange(Vector3 point, float checkRadius);

	bool IsInRange(RangeDetectorBase detector);

	bool MarkInRange(RangeDetectorBase detector, bool invokeCb = true);

	bool MarkOutOfRange(RangeDetectorBase detector, bool invokeCb = true);

	void MarkStayInRange(RangeDetectorBase detector);

	new string ToString();
}
