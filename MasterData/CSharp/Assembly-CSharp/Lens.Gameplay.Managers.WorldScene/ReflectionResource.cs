using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ReflectionResource : ScriptableObject
{
	[HideInInspector]
	public Shader shader;

	[HideInInspector]
	public ComputeShader computeShader;
}
