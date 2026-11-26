using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class UMARenderTextureMover : MonoBehaviour
{
	public struct DestinationTextureHolder
	{
		public int mipCount;

		public NativeArray<uint> CompleteArray;

		public bool[] MipConverted;

		public bool isDisposed;
	}

	public struct RenderTextureSource
	{
		public int atlasIndex;

		public int textureIndex;

		public RenderTexture renderTexture;

		public Material smm;

		public SkinnedMeshRenderer skinnedMeshRenderer;

		public int materialIndex;
	}

	public struct ReadBackTracker
	{
		public AsyncGPUReadbackRequest request;

		public RenderTextureSource texSource;

		public AvatarData AvatarData;

		public DestinationTextureHolder texAccumulator;

		public int mipNumber;
	}

	private DynamicCharacterAvatar avatar;

	public bool TriggerNow;

	private Dictionary<AsyncGPUReadbackRequest, ReadBackTracker> trackedItems = new Dictionary<AsyncGPUReadbackRequest, ReadBackTracker>();

	private void Start()
	{
		if (!TryGetComponent<DynamicCharacterAvatar>(out avatar))
		{
			Debug.LogError("This component requires a DynamicCharacterAvatar with an AvatarData");
		}
		else
		{
			avatar.CharacterUpdated.AddListener(TextureMover);
		}
	}

	private void Update()
	{
		if (TriggerNow)
		{
			TriggerNow = false;
			TextureMover(avatar.avatarData);
		}
	}

	public List<RenderTextureSource> GetRenderTextures(AvatarData uMAData)
	{
		uMAData.GetRenderers();
		List<RenderTextureSource> list = new List<RenderTextureSource>();
		for (int i = 0; i < uMAData.generatedMaterials.materials.Count; i++)
		{
			uMAData.generatedMaterials.materials.get_Item(i);
			if (uMAData.generatedMaterials.materials.get_Item(i) == null || uMAData.generatedMaterials.materials.get_Item(i).resultingAtlasList == null)
			{
				continue;
			}
			SkinnedMeshRenderer skinnedMeshRenderer = uMAData.generatedMaterials.materials.get_Item(i).skinnedMeshRenderer;
			for (int j = 0; j < uMAData.generatedMaterials.materials.get_Item(i).resultingAtlasList.Length; j++)
			{
				if (uMAData.generatedMaterials.materials.get_Item(i).resultingAtlasList[j] != null)
				{
					Texture texture = uMAData.generatedMaterials.materials.get_Item(i).resultingAtlasList[j];
					if (texture is RenderTexture)
					{
						list.Add(new RenderTextureSource
						{
							atlasIndex = i,
							textureIndex = j,
							renderTexture = (texture as RenderTexture),
							skinnedMeshRenderer = skinnedMeshRenderer,
							materialIndex = uMAData.generatedMaterials.materials.get_Item(i).materialIndex
						});
					}
				}
			}
		}
		return list;
	}

	private void TextureMover(AvatarData avatarData)
	{
		trackedItems.Clear();
		foreach (RenderTextureSource renderTexture in GetRenderTextures(avatarData))
		{
			MoveRenderTexture(avatarData, renderTexture);
		}
	}

	public void MoveRenderTexture(AvatarData avatarData, RenderTextureSource rts)
	{
		int length = 0;
		_ = rts.renderTexture.width;
		_ = rts.renderTexture.height;
		DestinationTextureHolder texAccumulator = default;
		texAccumulator.CompleteArray = NativeTagFactory.CreateArray<uint>(length, Allocator.Persistent, "UMARenderTextureMover");
		texAccumulator.MipConverted = new bool[texAccumulator.mipCount + 1];
		texAccumulator.isDisposed = false;
		for (int i = 0; i < rts.renderTexture.mipmapCount; i++)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request(rts.renderTexture, i, TextureFormat.ARGB32, OnCompleteReadback);
			ReadBackTracker value = new ReadBackTracker
			{
				request = asyncGPUReadbackRequest,
				texSource = rts,
				AvatarData = avatarData,
				texAccumulator = texAccumulator
			};
			trackedItems.Add(asyncGPUReadbackRequest, value);
		}
	}

	private void Cleanup(ReadBackTracker rbt)
	{
		if (!rbt.texAccumulator.isDisposed && rbt.texAccumulator.CompleteArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref rbt.texAccumulator.CompleteArray);
			rbt.texAccumulator.isDisposed = true;
		}
		trackedItems.Remove(rbt.request);
	}

	private void OnCompleteReadback(AsyncGPUReadbackRequest request)
	{
	}
}
