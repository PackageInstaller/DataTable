using System;
using System.Linq;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class SerializableLOD
{
	public float screenRelativeTransitionHeight;

	public float fadeTransitionWidth;

	public GameObject[] renderers;

	public SerializableLOD(LOD lod)
	{
		screenRelativeTransitionHeight = lod.screenRelativeTransitionHeight;
		fadeTransitionWidth = lod.fadeTransitionWidth;
		renderers = Enumerable.Select(lod.renderers, (Renderer r) => r.gameObject).ToArray();
	}

	public LOD ToLOD()
	{
		LOD result = new LOD(screenRelativeTransitionHeight, Enumerable.Select(renderers, (GameObject go) => go.GetComponent<Renderer>()).ToArray());
		result.fadeTransitionWidth = fadeTransitionWidth;
		return result;
	}
}
