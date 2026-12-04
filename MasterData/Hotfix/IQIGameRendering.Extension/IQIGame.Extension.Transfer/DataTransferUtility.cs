using System.Collections.Generic;
using System.Linq;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

public static class DataTransferUtility
{
	internal static List<TransferMixValue> GetClipTrackValues(IEnumerable<TimelineClip> clips, out float lastEnd)
	{
		lastEnd = 0f;
		List<TransferMixValue> list = new List<TransferMixValue>();
		if (clips == null)
		{
			return list;
		}
		foreach (TimelineClip clip in clips)
		{
			TransferMixValue mixerValue = (clip.asset as DataTransferClipBase).GetMixerValue();
			mixerValue.start = (float)clip.start;
			mixerValue.end = (float)clip.end;
			mixerValue.duration = (float)clip.duration;
			list.Add(mixerValue);
			lastEnd = Mathf.Max(lastEnd, mixerValue.end);
		}
		return list;
	}

	private static bool IsGroupTrack(TrackAsset track)
	{
		if (track != null)
		{
			return track is GroupTrack;
		}
		return false;
	}

	internal static List<TransferPlayableGroup> GetPlayableGroupList(TimelineAsset asset)
	{
		if (asset == null)
		{
			return null;
		}
		IEnumerable<TrackAsset> rootTracks = asset.GetRootTracks();
		if (rootTracks == null)
		{
			Debug.LogError("所有Transfer Timeline必须依赖Group : " + asset.name);
			return null;
		}
		List<TransferPlayableGroup> list = new List<TransferPlayableGroup>();
		foreach (TrackAsset item in rootTracks)
		{
			if (!item.muted && IsGroupTrack(item))
			{
				list.Add(GetPlayableGroup(item));
			}
		}
		return list;
	}

	internal static TransferPlayableGroup GetPlayableGroup(TrackAsset group)
	{
		TransferPlayableGroup transferPlayableGroup = new TransferPlayableGroup(group.name);
		foreach (TrackAsset item in from c in @group.GetChildTracks()
			where c is DataTransferTrackBase && !c.muted
			select c)
		{
			IEnumerable<TimelineClip> clips = item.GetClips();
			transferPlayableGroup.SetTrackLine(item as DataTransferTrackBase, clips);
		}
		return transferPlayableGroup;
	}

	public static TransferMixValue GetMaterialTrackValue(Material mat, TransferMixKey key)
	{
		if (mat == null)
		{
			return default;
		}
		if (string.IsNullOrWhiteSpace(key.propertyKey))
		{
			return default;
		}
		return key.valueType switch
		{
			GameRender.PropertyType.Float => new TransferMixValue
			{
				fValue = (mat.HasFloat(key.propertyKey) ? mat.GetFloat(key.propertyKey) : 0f)
			}, 
			GameRender.PropertyType.Int => new TransferMixValue
			{
				iValue = (mat.HasInt(key.propertyKey) ? mat.GetInt(key.propertyKey) : 0)
			}, 
			GameRender.PropertyType.Color => new TransferMixValue
			{
				cValue = (mat.HasColor(key.propertyKey) ? mat.GetColor(key.propertyKey) : default(Color))
			}, 
			GameRender.PropertyType.Vector => new TransferMixValue
			{
				vValue = (mat.HasVector(key.propertyKey) ? mat.GetVector(key.propertyKey) : default(Vector4))
			}, 
			GameRender.PropertyType.Texture => new TransferMixValue
			{
				tValue = (mat.HasTexture(key.propertyKey) ? mat.GetTexture(key.propertyKey) : null)
			}, 
			GameRender.PropertyType.Bool => new TransferMixValue
			{
				bValue = mat.IsKeywordEnabled(key.propertyKey)
			}, 
			_ => default, 
		};
	}

	public static Material GetSameMaterialFromCached(Material src, Dictionary<int, Material> cachedMap)
	{
		if (src == null)
		{
			return null;
		}
		if (cachedMap == null || cachedMap.Count < 1)
		{
			return src;
		}
		int instanceID = src.GetInstanceID();
		if (cachedMap.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		return src;
	}

	public static TransferMixValue GetMaterialProps(TransferMixKey key)
	{
		if (key.usingMaterial == null || key.materialProperties == null || key.materialProperties.Count < 1)
		{
			return default;
		}
		TransferMixValue result = new TransferMixValue
		{
			usingMaterial = key.usingMaterial,
			materialProperties = key.materialProperties.ToList()
		};
		for (int i = 0; i < result.materialProperties.Count; i++)
		{
			result.materialProperties.set_Item(i, GetMaterialProps(key.usingMaterial, key.materialProperties.get_Item(i)));
		}
		return result;
	}

	public static MaterialProps GetMaterialProps(Material mat, MaterialProps prop)
	{
		if (mat == null)
		{
			return default;
		}
		MaterialProps result = prop;
		switch (prop.valueType)
		{
		case GameRender.PropertyType.Float:
			result.fValue = (mat.HasFloat(prop.propertyKey) ? mat.GetFloat(prop.propertyKey) : 0f);
			break;
		case GameRender.PropertyType.Int:
			result.iValue = (mat.HasInt(prop.propertyKey) ? mat.GetInt(prop.propertyKey) : 0);
			break;
		case GameRender.PropertyType.Color:
			result.cValue = (mat.HasColor(prop.propertyKey) ? mat.GetColor(prop.propertyKey) : default(Color));
			break;
		case GameRender.PropertyType.Vector:
			result.vValue = (mat.HasVector(prop.propertyKey) ? mat.GetVector(prop.propertyKey) : default(Vector4));
			break;
		case GameRender.PropertyType.Texture:
			result.tValue = (mat.HasTexture(prop.propertyKey) ? mat.GetTexture(prop.propertyKey) : null);
			break;
		case GameRender.PropertyType.Bool:
			result.bValue = mat.IsKeywordEnabled(prop.propertyKey);
			break;
		}
		return result;
	}

	public static void SetMaterialProps(Material mat, List<MaterialProps> values)
	{
		if (!(mat == null) && values != null)
		{
			for (int i = 0; i < values.Count; i++)
			{
				SetMaterialProps(mat, values.get_Item(i));
			}
		}
	}

	public static void SetMaterialProps(Material mat, MaterialProps prop)
	{
		switch (prop.valueType)
		{
		case GameRender.PropertyType.Float:
			if (mat.HasFloat(prop.propertyKey))
			{
				mat.SetFloat(prop.propertyKey, prop.fValue);
			}
			break;
		case GameRender.PropertyType.Int:
			if (mat.HasInt(prop.propertyKey))
			{
				mat.SetInt(prop.propertyKey, prop.iValue);
			}
			break;
		case GameRender.PropertyType.Color:
			if (mat.HasColor(prop.propertyKey))
			{
				mat.SetColor(prop.propertyKey, prop.cValue);
			}
			break;
		case GameRender.PropertyType.Vector:
			if (mat.HasVector(prop.propertyKey))
			{
				mat.SetVector(prop.propertyKey, prop.vValue);
			}
			break;
		case GameRender.PropertyType.Bool:
			if (prop.bValue)
			{
				mat.EnableKeyword(prop.propertyKey);
			}
			else
			{
				mat.DisableKeyword(prop.propertyKey);
			}
			break;
		case GameRender.PropertyType.Texture:
			if (mat.HasTexture(prop.propertyKey))
			{
				mat.SetTexture(prop.propertyKey, prop.tValue);
			}
			break;
		case GameRender.PropertyType.VectorInt:
			break;
		}
	}

	public static void SetMaterialTrackValue(Material mat, TransferMixKey key, TransferMixValue value)
	{
		if (mat == null)
		{
			return;
		}
		switch (key.valueType)
		{
		case GameRender.PropertyType.Float:
			if (mat.HasFloat(key.propertyKey))
			{
				mat.SetFloat(key.propertyKey, value.fValue);
			}
			break;
		case GameRender.PropertyType.Int:
			if (mat.HasInt(key.propertyKey))
			{
				mat.SetInt(key.propertyKey, value.iValue);
			}
			break;
		case GameRender.PropertyType.Color:
			if (mat.HasColor(key.propertyKey))
			{
				mat.SetColor(key.propertyKey, value.cValue);
			}
			break;
		case GameRender.PropertyType.Vector:
			if (mat.HasVector(key.propertyKey))
			{
				mat.SetVector(key.propertyKey, value.vValue);
			}
			break;
		case GameRender.PropertyType.Bool:
			if (value.bValue)
			{
				mat.EnableKeyword(key.propertyKey);
			}
			else
			{
				mat.DisableKeyword(key.propertyKey);
			}
			break;
		case GameRender.PropertyType.Texture:
			if (mat.HasTexture(key.propertyKey))
			{
				mat.SetTexture(key.propertyKey, value.tValue);
			}
			break;
		case GameRender.PropertyType.VectorInt:
			break;
		}
	}

	public static TransferMixValue GetVolumeTrackValue(BaseVolume v, TransferMixKey key)
	{
		if (v == null)
		{
			return default;
		}
		if (string.IsNullOrWhiteSpace(key.propertyKey))
		{
			return default;
		}
		return key.valueType switch
		{
			GameRender.PropertyType.Float => new TransferMixValue
			{
				fValue = v.GetFloat(key.propertyKey)
			}, 
			GameRender.PropertyType.Int => new TransferMixValue
			{
				iValue = v.GetInt(key.propertyKey)
			}, 
			GameRender.PropertyType.Color => new TransferMixValue
			{
				cValue = v.GetColor(key.propertyKey)
			}, 
			GameRender.PropertyType.Vector => new TransferMixValue
			{
				vValue = v.GetVector(key.propertyKey)
			}, 
			GameRender.PropertyType.Texture => new TransferMixValue
			{
				tValue = v.GetTexture(key.propertyKey)
			}, 
			GameRender.PropertyType.Bool => new TransferMixValue
			{
				bValue = v.GetBool(key.propertyKey)
			}, 
			_ => default, 
		};
	}

	public static void SetVolumeTrackValue(BaseVolume v, TransferMixKey key, TransferMixValue value)
	{
		if (!(v == null))
		{
			switch (key.valueType)
			{
			case GameRender.PropertyType.Float:
				v.SetFloat(key.propertyKey, value.fValue);
				break;
			case GameRender.PropertyType.Int:
				v.SetInt(key.propertyKey, value.iValue);
				break;
			case GameRender.PropertyType.Color:
				v.SetColor(key.propertyKey, value.cValue);
				break;
			case GameRender.PropertyType.Vector:
				v.SetVector(key.propertyKey, value.vValue);
				break;
			case GameRender.PropertyType.Bool:
				v.SetBool(key.propertyKey, value.bValue);
				break;
			case GameRender.PropertyType.Texture:
				v.SetTexture(key.propertyKey, value.tValue);
				break;
			case GameRender.PropertyType.VectorInt:
				break;
			}
		}
	}

	public static TransferMixValue GetGlobalFeatureTrackValue(TransferMixKey key)
	{
		if (string.IsNullOrWhiteSpace(key.propertyKey))
		{
			return default;
		}
		return GetShaderGlobalTrackValue(key.valueType, key.propertyKey);
	}

	public static void GetGlobalFeatureTrackValue(TransferMixKey key, TransferMixValue value)
	{
		SetShaderGlobalTrackValue(key, value);
	}

	public static TransferMixValue GetShaderGlobalTrackValue(GameRender.PropertyType valueType, string propertyKey)
	{
		return valueType switch
		{
			GameRender.PropertyType.Float => new TransferMixValue
			{
				fValue = Shader.GetGlobalFloat(propertyKey)
			}, 
			GameRender.PropertyType.Int => new TransferMixValue
			{
				iValue = Shader.GetGlobalInt(propertyKey)
			}, 
			GameRender.PropertyType.Color => new TransferMixValue
			{
				cValue = Shader.GetGlobalColor(propertyKey)
			}, 
			GameRender.PropertyType.Vector => new TransferMixValue
			{
				vValue = Shader.GetGlobalVector(propertyKey)
			}, 
			GameRender.PropertyType.Texture => new TransferMixValue
			{
				tValue = Shader.GetGlobalTexture(propertyKey)
			}, 
			GameRender.PropertyType.Bool => new TransferMixValue
			{
				bValue = Shader.IsKeywordEnabled(propertyKey)
			}, 
			_ => default, 
		};
	}

	public static void SetShaderGlobalTrackValue(TransferMixKey key, TransferMixValue value)
	{
		switch (key.valueType)
		{
		case GameRender.PropertyType.Float:
			Shader.SetGlobalFloat(key.propertyKey, value.fValue);
			break;
		case GameRender.PropertyType.Int:
			Shader.SetGlobalInt(key.propertyKey, value.iValue);
			break;
		case GameRender.PropertyType.Color:
			Shader.SetGlobalColor(key.propertyKey, value.cValue);
			break;
		case GameRender.PropertyType.Vector:
			Shader.SetGlobalVector(key.propertyKey, value.vValue);
			break;
		case GameRender.PropertyType.Bool:
			if (value.bValue)
			{
				Shader.EnableKeyword(key.propertyKey);
			}
			else
			{
				Shader.DisableKeyword(key.propertyKey);
			}
			break;
		case GameRender.PropertyType.Texture:
			Shader.SetGlobalTexture(key.propertyKey, value.tValue);
			break;
		case GameRender.PropertyType.VectorInt:
			break;
		}
	}

	public static void GetTimelineGroups(TimelineAsset asset, ref Dictionary<string, TrackAsset> map)
	{
		if (asset == null)
		{
			return;
		}
		IEnumerable<TrackAsset> rootTracks = asset.GetRootTracks();
		if (rootTracks == null)
		{
			return;
		}
		if (map == null)
		{
			map = new Dictionary<string, TrackAsset>();
		}
		else
		{
			map.Clear();
		}
		foreach (TrackAsset item in rootTracks)
		{
			map.Add(item.name, item);
		}
	}

	public static void GetTransferTracksList(TimelineAsset asset, ref List<DataTransferTrackBase> list)
	{
		if (asset == null)
		{
			return;
		}
		IEnumerable<TrackAsset> enumerable = asset?.GetOutputTracks();
		if (enumerable == null)
		{
			return;
		}
		if (list == null)
		{
			list = new List<DataTransferTrackBase>();
		}
		else
		{
			list.Clear();
		}
		foreach (TrackAsset item in enumerable)
		{
			DataTransferTrackBase dataTransferTrackBase = item as DataTransferTrackBase;
			if (dataTransferTrackBase != null)
			{
				list.Add(dataTransferTrackBase);
			}
		}
	}
}
