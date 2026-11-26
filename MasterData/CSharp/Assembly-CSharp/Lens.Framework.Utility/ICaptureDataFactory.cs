using System;
using UnityEngine;

namespace Lens.Framework.Utility;

public interface ICaptureDataFactory
{
	Type DataType { get; }

	Type ComponentType { get; }

	ICaptureData TryCapture(Transform transform);
}
