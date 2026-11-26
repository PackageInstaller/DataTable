using System.Collections.Generic;
using Lens.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public interface IInteractModel
{
	float3 center { get; }

	Transform transform { get; }

	List<Renderer> GetInteractRenderers();

	void Dispose()
	{
		if (this is IClass obj)
		{
			ClassManager.Free(obj);
		}
	}
}
