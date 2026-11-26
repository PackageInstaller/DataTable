using System;
using UnityEngine;

namespace Lens.Framework.Utility;

public interface ICaptureData : IEquatable<ICaptureData>
{
	void TryApplyTo(Transform transform);
}
