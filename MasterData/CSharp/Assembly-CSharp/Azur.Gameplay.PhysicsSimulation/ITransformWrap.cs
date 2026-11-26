using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public interface ITransformWrap : IClass
{
	bool isValid { get; }

	Transform transform { get; }
}
