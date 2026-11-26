using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Gameplay.World.Units.World.RenderersEffect;

public abstract class ExecuteData : IClass
{
	public int uid;

	public float showTime;

	public List<Renderer> rendererMeshes = new List<Renderer>();

	public Action<int, bool> finishCallback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		showTime = 0f;
		rendererMeshes.Clear();
		finishCallback = null;
		OnClear();
	}

	protected abstract void OnClear();
}
