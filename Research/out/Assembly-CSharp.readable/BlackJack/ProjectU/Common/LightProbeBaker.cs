using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Common;

public class LightProbeBaker : MonoBehaviour
{
	public bool mbAutoActive;

	public LightProbes mLightProbes;

	public List<SphericalHarmonicsL2> mBakedSH;

	public int miCount;

	public void _0024YOb()
	{
		if (LightmapSettings.lightProbes != mLightProbes)
		{
			LightmapSettings.lightProbes = mLightProbes;
		}
		_0024zOb(LightmapSettings.lightProbes != null);
	}

	public static void _0024zOb(bool p1)
	{
		if (p1)
		{
			Shader.EnableKeyword("_SHADERSH_ON");
		}
		else
		{
			Shader.DisableKeyword("_SHADERSH_ON");
		}
		Debug.Log("[LightProbe] Toogle Shader SH: " + p1);
	}

	private void OnEnable()
	{
		if (mbAutoActive && mLightProbes != null)
		{
			_0024YOb();
		}
	}

	private void OnDisable()
	{
		if (mbAutoActive && mLightProbes != null)
		{
			_0024ZOb();
		}
	}

	public static void _0024ZOb()
	{
		LightmapSettings.lightProbes = null;
		_0024zOb(p1: false);
	}
}
