using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal;

public sealed class ScreenSpaceOutlineMaskRequest
{
	internal static readonly List<ScreenSpaceOutlineMaskRequest> Active = new List<ScreenSpaceOutlineMaskRequest>();

	public readonly Component owner;

	public Renderer consumer;

	public Renderer[] targets = new Renderer[0];

	public Material maskMaterial;

	public float width = 3f;

	public bool showInSceneView = true;

	private readonly Action<ScreenSpaceOutlineMaskData> onMaskReady;

	public bool isRegistered { get; private set; }

	public ScreenSpaceOutlineMaskRequest(Component owner, Action<ScreenSpaceOutlineMaskData> onMaskReady = null)
	{
		if (!owner)
		{
			throw new ArgumentNullException("owner");
		}
		this.owner = owner;
		this.onMaskReady = onMaskReady;
	}

	public void Register()
	{
		if (!isRegistered)
		{
			isRegistered = true;
			Active.Add(this);
		}
	}

	public void Unregister()
	{
		Active.Remove(this);
		isRegistered = false;
		Publish(default);
		ScreenSpaceOutlinePass.ReleaseIfIdle();
	}

	internal void Publish(ScreenSpaceOutlineMaskData data)
	{
		try
		{
			onMaskReady?.Invoke(data);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception, owner);
		}
	}
}
