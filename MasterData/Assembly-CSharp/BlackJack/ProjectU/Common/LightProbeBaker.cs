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

	public void _0024pob()
	{
		if (LightmapSettings.lightProbes != mLightProbes)
		{
			LightmapSettings.lightProbes = mLightProbes;
		}
		_0024Pob(LightmapSettings.lightProbes != null);
	}

	public static void _0024Pob(bool _1)
	{
		if (_1)
		{
			Shader.EnableKeyword("_SHADERSH_ON");
		}
		else
		{
			Shader.DisableKeyword("_SHADERSH_ON");
		}
		Debug.Log("[LightProbe] Toogle Shader SH: " + _1);
	}

	private void OnEnable()
	{
		if (mbAutoActive && mLightProbes != null)
		{
			_0024pob();
		}
	}

	private void OnDisable()
	{
		if (mbAutoActive && mLightProbes != null)
		{
			_0024qob();
		}
	}

	public static void _0024qob()
	{
		LightmapSettings.lightProbes = null;
		_0024Pob(_1: false);
	}
}
