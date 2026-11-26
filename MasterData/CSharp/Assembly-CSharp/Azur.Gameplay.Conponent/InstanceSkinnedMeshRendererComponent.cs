using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Conponent;

public class InstanceSkinnedMeshRendererComponent : MonoBehaviour
{
	public List<SkinnedMeshRenderer> skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	public void Awake()
	{
		for (int i = 0; i < skinnedMeshRenderers.Count; i++)
		{
		}
	}
}
