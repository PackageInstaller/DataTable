using System;
using UnityEngine;

public class HairTransController : MonoBehaviour
{
	public SkinnedMeshRenderer face;

	[Range(0f, 180f)]
	public float angle = 60f;

	private Transform NOBOLIFIBCB;

	private Transform BOMGADEKBIJ;

	private int IPPPGIOEHLK = -1;

	private int BCADFDHMPBM = -1;

	private void OnEnable()
	{
		if (face == null)
		{
			enabled = false;
			return;
		}
		NOBOLIFIBCB = Camera.main.transform;
		BOMGADEKBIJ = face.rootBone;
		Material[] sharedMaterials = face.sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material obj = sharedMaterials[i];
			if (obj.name.Contains("eyelash"))
			{
				IPPPGIOEHLK = i;
			}
			if (obj.name.Contains("eyenew"))
			{
				BCADFDHMPBM = i;
			}
		}
	}

	private void Update()
	{
		if (!(face == null) && !(NOBOLIFIBCB == null) && !(BOMGADEKBIJ == null) && IPPPGIOEHLK != -1 && BCADFDHMPBM != -1)
		{
			if (Vector3.Dot((BOMGADEKBIJ.position - NOBOLIFIBCB.position).normalized, BOMGADEKBIJ.forward) < 0f - Mathf.Cos((float)Math.PI / 180f * angle))
			{
				face.sharedMaterials[IPPPGIOEHLK].SetFloat("_StencilRefC", 204f);
				face.sharedMaterials[BCADFDHMPBM].SetFloat("_StencilRefE", 204f);
			}
			else
			{
				face.sharedMaterials[IPPPGIOEHLK].SetFloat("_StencilRefC", 200f);
				face.sharedMaterials[BCADFDHMPBM].SetFloat("_StencilRefE", 200f);
			}
		}
	}
}
