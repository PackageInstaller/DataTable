using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySkyboxBehaviour : PlayableBehaviour
{
	public ExposedReference<GameObject> skybox;

	[Range(0f, 360f)]
	public float rotateY;

	public bool hideScene;

	public bool useCustomAnim;
}
