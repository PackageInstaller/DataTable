using UnityEngine;

namespace VLB;

public static class Noise3D
{
	private static bool NLBHEBAOODO;

	private static bool OLICKALOKJP;

	private static Texture3D GADMBAABNIM;

	private const HideFlags LNBDFPOOCJL = HideFlags.HideAndDontSave;

	private const int OHDKCCGGOFI = 35;

	public static bool OMBNAKNOKJP
	{
		get
		{
			if (!NLBHEBAOODO)
			{
				OLICKALOKJP = SystemInfo.graphicsShaderLevel >= 35;
				_ = OLICKALOKJP;
				NLBHEBAOODO = true;
			}
			return OLICKALOKJP;
		}
	}

	public static bool MOOAODICOGJ => GADMBAABNIM != null;

	public static string IGCACIKFJOD => $"3D Noise requires higher shader capabilities (Shader Model 3.5 / OpenGL ES 3.0), which are not available on the current platform: graphicsShaderLevel (current/required) = {SystemInfo.graphicsShaderLevel} / {35}";

	public static void GPENLKNBGCB()
	{
		if (!OMBNAKNOKJP)
		{
			return;
		}
		if (GADMBAABNIM == null)
		{
			GADMBAABNIM = NOLOHMDJHAA(Config.Instance.noise3DData, Config.Instance.noise3DSize);
			if ((bool)GADMBAABNIM)
			{
				GADMBAABNIM.hideFlags = HideFlags.HideAndDontSave;
			}
		}
		Shader.SetGlobalTexture("_VLB_NoiseTex3D", GADMBAABNIM);
		Shader.SetGlobalVector("_VLB_NoiseGlobal", Config.Instance.globalNoiseParam);
	}

	[RuntimeInitializeOnLoadMethod]
	private static void OnStartUp()
	{
		GPENLKNBGCB();
	}

	private static Texture3D NOLOHMDJHAA(TextAsset NGCKICMLPFI, int MICLJJNHJEA)
	{
		if (NGCKICMLPFI == null)
		{
			Debug.LogErrorFormat("Fail to open Noise 3D Data");
			return null;
		}
		byte[] bytes = NGCKICMLPFI.bytes;
		int num = Mathf.Max(0, MICLJJNHJEA * MICLJJNHJEA * MICLJJNHJEA);
		if (bytes.Length != num)
		{
			Debug.LogErrorFormat("Noise 3D Data file has not the proper size {0}x{0}x{0}", MICLJJNHJEA);
			return null;
		}
		Texture3D texture3D = new Texture3D(MICLJJNHJEA, MICLJJNHJEA, MICLJJNHJEA, TextureFormat.Alpha8, mipChain: false);
		Color[] array = new Color[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new Color32(0, 0, 0, bytes[i]);
		}
		texture3D.SetPixels(array);
		texture3D.Apply();
		return texture3D;
	}
}
