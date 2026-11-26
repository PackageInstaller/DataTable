using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Tools;

public class FaceTextureConfig : ScriptableObject, ISerializationCallbackReceiver
{
	public const string Path = "Assets/ResourcesAssets/Character/Expression/ast_face_texture_config.asset";

	public const string RuntimePath = "Character/Expression/ast_face_texture_config.asset";

	[NonReorderable]
	public List<FaceTextureInfo> infoList = new List<FaceTextureInfo>();

	[NonSerialized]
	public HashSet<FaceTextureInfo> infoSet = new HashSet<FaceTextureInfo>();

	private static FaceTextureConfig instance;

	private static AssetHandle m_loadHandle;

	private static AssetOperation m_loadOperation;

	public int Count => infoList.Count;

	public static FaceTextureConfig Instance
	{
		get
		{
			if (!instance && Application.isPlaying)
			{
				m_loadOperation = AssetManager.Instance.LoadAssetSync<FaceTextureConfig>("Character/Expression/ast_face_texture_config.asset", EAssetOperationModule.Unit);
				instance = m_loadOperation.GetAsset<FaceTextureConfig>();
			}
			return instance;
		}
	}

	public void AddInfo(string body, string character, string part, int index, Vector4 st)
	{
		AddInfo(new FaceTextureInfo
		{
			body = body,
			character = character,
			part = part,
			index = index,
			st = st
		});
	}

	public void AddInfo(FaceTextureInfo faceTextureInfo)
	{
		FaceTextureInfo info = GetInfo(faceTextureInfo);
		if (info.IsValid())
		{
			infoSet.Remove(info);
			infoSet.Add(faceTextureInfo);
		}
		else
		{
			infoSet.Add(faceTextureInfo);
		}
	}

	public FaceTextureInfo GetInfo(string body = "Common", string character = "Common", string part = "Eye", int index = 0)
	{
		FaceTextureInfo info = new FaceTextureInfo
		{
			body = body,
			character = character,
			part = part,
			index = index
		};
		return GetInfo(info);
	}

	public FaceTextureInfo GetInfo(FaceTextureInfo info)
	{
		if (infoSet.TryGetValue(info, out var actualValue))
		{
			return info = actualValue;
		}
		return default;
	}

	public void OnBeforeSerialize()
	{
		infoList.Clear();
		infoList.AddRange(infoSet);
		infoList.Sort();
	}

	public void OnAfterDeserialize()
	{
		infoSet.Clear();
		for (int i = 0; i < infoList.Count; i++)
		{
			infoSet.Add(infoList.get_Item(i));
		}
	}
}
