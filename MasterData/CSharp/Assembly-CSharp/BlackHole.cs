using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class BlackHole : MonoBehaviour
{
	public Camera camera;

	public Material material;

	public Cubemap cubemap;

	public List<BlackHoleCube> cubemapList = new List<BlackHoleCube>();

	private Vector2 pos;

	private float animTime;

	private int index;

	private void OnEnable()
	{
		if (null == camera)
		{
			camera = Camera.main;
		}
		if ((bool)material)
		{
			material.SetVector("_Center", transform.position);
		}
	}

	private void Update()
	{
	}

	[ContextMenu("UpdateCubemap")]
	private void UpdateCubemap()
	{
		if ((bool)camera && (bool)cubemap)
		{
			ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
			foreach (ParticleSystem obj in array)
			{
				obj.Stop();
				obj.Clear();
			}
			camera.RenderToCubemap(cubemap);
			if ((bool)material)
			{
				material.SetTexture("_CubeMap", cubemap);
				material.SetFloat("_CubeMapLerp", 0f);
			}
		}
	}

	public void UpdateAnimTime(float value)
	{
		if (animTime != value)
		{
			animTime = value;
			UpdateMaterialCube();
		}
	}

	public void UpdateWeatherIndex(int value)
	{
		if (index != value)
		{
			index = value;
			UpdateMaterialCube();
		}
	}

	private void UpdateMaterialCube()
	{
		for (int num = cubemapList.Count - 1; num >= 0; num--)
		{
			if (index == cubemapList.get_Item(num).index && animTime > cubemapList.get_Item(num).time)
			{
				if ((bool)material)
				{
					material.SetTexture("_CubeMap", cubemapList.get_Item(num).cube);
					material.SetTexture("_CubeMap2", cubemapList.get_Item(num + 1).cube);
					material.SetFloat("_CubeMapLerp", (animTime - cubemapList.get_Item(num).time) / (cubemapList.get_Item(num + 1).time - cubemapList.get_Item(num).time));
				}
				break;
			}
		}
	}
}
