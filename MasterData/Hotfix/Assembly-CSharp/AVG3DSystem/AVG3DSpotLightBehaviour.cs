using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

[Serializable]
public class AVG3DSpotLightBehaviour : PlayableBehaviour
{
	public string LightNamePC = "";

	public string LightNameMB = "";

	public Vector3 Position;

	public Vector3 Rotation;

	public Vector3 Scale = Vector3.one;

	public Color Color = Color.white;

	public float Range;

	public float InnerSpotAngle;

	public float SpotAngle;

	public float Intensity;

	public float IndirectMultiplier = 1f;

	public bool ChangeRenderMode;

	public LightRenderMode RenderMode;

	public bool ChangeCullingMask;

	[SerializeField]
	public List<string> CullingMask = new List<string>();

	public bool ChangeShadows;

	public LightShadows Shadows;

	public float ShadowStrength;

	public float ShadowBias;

	public float ShadowNearPlane;

	private ValueDropdownList<string> ECMAHEAHDEE()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
		foreach (string key in DHEOCPONLHG.NMFACFJGJIF.Keys)
		{
			valueDropdownList.Add(key);
		}
		return valueDropdownList;
	}

	private bool OBHOCKHEIBL()
	{
		return ChangeCullingMask;
	}

	private bool FLIBHDENLIK()
	{
		return ChangeShadows;
	}

	private bool NLGHDAJLCOE()
	{
		return ChangeRenderMode;
	}
}
