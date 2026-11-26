using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.Avatar;

public static class AvatarUtils
{
	public enum PipelineType
	{
		Unsupported,
		BuiltInPipeline,
		UniversalPipeline,
		HDPipeline,
		NotSet
	}

	public static Dictionary<string, string> URPTextureTranslation = new Dictionary<string, string>
	{
		{ "_MainTex", "_BaseMap" },
		{ "_MetallicMap", "_MaskMap" }
	};

	public static Dictionary<string, string> HDRPTextureTranslation = new Dictionary<string, string>
	{
		{ "_MainTex", "_BaseMap" },
		{ "_MetallicMap", "_MaskMap" }
	};

	public static Dictionary<PipelineType, Dictionary<string, string>> PipelineTranslations = new Dictionary<PipelineType, Dictionary<string, string>>
	{
		{
			PipelineType.HDPipeline,
			HDRPTextureTranslation
		},
		{
			PipelineType.UniversalPipeline,
			URPTextureTranslation
		}
	};

	public static PipelineType CurrentPipeline = PipelineType.NotSet;

	public static int StringToHash(string name)
	{
		return Animator.StringToHash(name);
	}

	public static float GaussianRandom(float mean, float dev)
	{
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		float num = Mathf.Sqrt(-2f * Mathf.Log(value)) * Mathf.Sin(MathF.PI * 2f * value2);
		return mean + dev * num;
	}

	public static PipelineType DetectPipeline()
	{
		if (GraphicsSettings.renderPipelineAsset != null)
		{
			string text = GraphicsSettings.renderPipelineAsset.GetType().ToString();
			if (text.Contains("HDRenderPipelineAsset"))
			{
				return PipelineType.HDPipeline;
			}
			if (text.Contains("UniversalRenderPipelineAsset"))
			{
				return PipelineType.UniversalPipeline;
			}
			return PipelineType.Unsupported;
		}
		return PipelineType.BuiltInPipeline;
	}

	public static string TranslatedSRPTextureName(string BuiltinName)
	{
		if (CurrentPipeline == PipelineType.NotSet)
		{
			CurrentPipeline = DetectPipeline();
		}
		if (PipelineTranslations.ContainsKey(CurrentPipeline))
		{
			Dictionary<string, string> dictionary = PipelineTranslations.get_Item(CurrentPipeline);
			if (dictionary.ContainsKey(BuiltinName))
			{
				return dictionary.get_Item(BuiltinName);
			}
		}
		return BuiltinName;
	}

	public static int GetCardinality(BitArray bitArray)
	{
		int[] array = new int[(bitArray.Count >> 5) + 1];
		bitArray.CopyTo(array, 0);
		int num = 0;
		array[^1] &= ~(-1 << bitArray.Count % 32);
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = array[i];
			num2 -= (num2 >> 1) & 0x55555555;
			num2 = (num2 & 0x33333333) + ((num2 >> 2) & 0x33333333);
			num2 = ((num2 + (num2 >> 4)) & 0xF0F0F0F) * 16843009 >> 24;
			num += num2;
		}
		return num;
	}

	public static string GetAssetFolder(string path)
	{
		int num = path.LastIndexOf('/');
		if (num > 0)
		{
			return path.Substring(0, num);
		}
		return "";
	}

	public static void DestroyAvatar(UnityEngine.Avatar obj)
	{
		if (!(obj == null))
		{
			int instanceID = obj.GetInstanceID();
			if ((object)obj == null || GeneratorBase.CreatedAvatars.Contains(instanceID))
			{
				GeneratorBase.CreatedAvatars.Remove(instanceID);
				ExternalManager.Destroy(obj);
			}
		}
	}

	public static void DestroySceneObject(UnityEngine.Object obj)
	{
		ExternalManager.Destroy(obj);
	}
}
