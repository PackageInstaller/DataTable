using System;
using Runtime;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public sealed class HUDDispatchContext
{
	public HUDDispatchSettings m_Settings = HUDDispatchSettings.kDefault;

	public Transform Root { get; private set; }

	public HUDResources Resources { get; private set; }

	public Camera Camera { get; private set; }

	[field: SerializeField]
	[field: Readonly]
	public float3 m_CameraPosition { get; private set; }

	public bool Valid
	{
		get
		{
			if (Root != null && Resources != null)
			{
				return Camera != null;
			}
			return false;
		}
	}

	public void Initialize(Transform root, HUDResources resources)
	{
		Root = root;
		Resources = resources;
	}

	public void SetCamera(Camera camera)
	{
		Camera = camera;
		m_CameraPosition = ((camera != null) ? camera.transform.position : default(Vector3));
	}

	public void Clear()
	{
		Resources?.Dispose();
		Resources = null;
		Camera = null;
		m_CameraPosition = default;
		Root = null;
	}
}
