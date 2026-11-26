using System;
using System.Collections.Generic;
using System.Diagnostics;
using Gameplay.Manager.AvatarManager.Runtime.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class GeneratorBuiltin : GeneratorBase
{
	[NonSerialized]
	protected AvatarData AvatarData;

	[NonSerialized]
	protected List<AvatarData> umaDirtyList = new List<AvatarData>();

	private LinkedList<AvatarData> cleanUmas = new LinkedList<AvatarData>();

	private LinkedList<AvatarData> dirtyUmas = new LinkedList<AvatarData>();

	private GeneratorCoroutine activeGeneratorCoroutine;

	public MeshCombiner meshCombiner;

	[Range(1f, 16f)]
	[Tooltip("Increase scale factor to decrease texture usage. A value of 1 means the textures will not be downsampled. Values greater than 1 will result in texture savings. The size of the texture is divided by this value.")]
	public int InitialScaleFactor = 1;

	[Range(1f, 16f)]
	[Tooltip("Scale factor for edit-time builds. Increase scale factor to decrease texture usage. A value of 1 means the textures will not be downsampled. Values greater than 1 will result in texture savings. The size of the texture is divided by this value.")]
	public int editorInitialScaleFactor = 4;

	[Tooltip("Number of iterations to process each frame")]
	public int IterationCount = 1;

	[Tooltip("Set Fast Generation to true to have the UMA Avatar generated in a single update. Otherwise, generation can span multiple frames.")]
	public bool fastGeneration = true;

	[Tooltip("Enable Process All Pending to force the generate to process all pending UMA during the next frame")]
	public bool processAllPending;

	private int forceGarbageCollect;

	[Tooltip("Number of character updates before triggering garbage collection.")]
	[Range(0f, 128f)]
	public int garbageCollectionRate = 8;

	public bool collectGarbage = true;

	private Stopwatch stopWatch = new Stopwatch();

	[Tooltip("Generates a single UMA immediately with no coroutines. This is the fastest possible path.")]
	public bool NoCoroutines = true;

	[NonSerialized]
	public long ElapsedTicks;

	[NonSerialized]
	public long DnaChanged;

	[NonSerialized]
	public long TextureChanged;

	[NonSerialized]
	public long SlotsChanged;

	public virtual void OnEnable()
	{
		activeGeneratorCoroutine = null;
	}

	public virtual void Awake()
	{
		activeGeneratorCoroutine = null;
		if (atlasResolution == 0)
		{
			atlasResolution = 256;
		}
		if (defaultOverlayAsset != null)
		{
			_defaultOverlayData = new OverlayData(defaultOverlayAsset);
		}
		if (!textureMerge && UnityEngine.Debug.isDebugBuild)
		{
			UnityEngine.Debug.LogError("No TextureMerge set!");
		}
		if (GC.GetTotalMemory(forceFullCollection: false) / 1048576 < 10)
		{
			byte[] array = new byte[10485760];
			array[0] = 0;
			array[10485759] = 0;
		}
	}

	public virtual void Update()
	{
		if (CheckRenderTextures())
		{
			return;
		}
		if (collectGarbage && forceGarbageCollect > garbageCollectionRate)
		{
			GC.Collect();
			forceGarbageCollect = 0;
			if (garbageCollectionRate < 1)
			{
				garbageCollectionRate = 1;
			}
		}
		else
		{
			Work();
		}
	}

	private bool CheckRenderTextures()
	{
		RenderTexture renderTexture = FindRenderTexture();
		if (renderTexture != null && !renderTexture.IsCreated())
		{
			RebuildAllRenderTextures();
			return true;
		}
		return false;
	}

	private RenderTexture FindRenderTexture()
	{
		for (LinkedListNode<AvatarData> linkedListNode = cleanUmas.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			RenderTexture firstRenderTexture = linkedListNode.Value.GetFirstRenderTexture();
			if (firstRenderTexture != null)
			{
				return firstRenderTexture;
			}
		}
		return null;
	}

	public override void Work()
	{
		ContextBase.IgnoreTag = ignoreTag;
		if (IsIdle())
		{
			return;
		}
		stopWatch.Reset();
		stopWatch.Start();
		int num = IterationCount;
		if (processAllPending)
		{
			num = umaDirtyList.Count;
			if (!fastGeneration)
			{
				num *= 2;
			}
		}
		for (int i = 0; i < num; i++)
		{
			OnDirtyUpdate();
			if (IsIdle())
			{
				break;
			}
		}
		ElapsedTicks += stopWatch.ElapsedTicks;
		stopWatch.Stop();
		AvatarTime.ReportTimeSpendtThisFrameTicks(stopWatch.ElapsedTicks);
	}

	public void RebuildAllRenderTextures()
	{
		AvatarData avatarData = AvatarData;
		GeneratorCoroutine generatorCoroutine = activeGeneratorCoroutine;
		for (LinkedListNode<AvatarData> linkedListNode = cleanUmas.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			RebuildRenderTexture(linkedListNode.Value);
		}
		AvatarData = avatarData;
		activeGeneratorCoroutine = generatorCoroutine;
	}

	private void RebuildRenderTexture(AvatarData data)
	{
		RenderTexture firstRenderTexture = data.GetFirstRenderTexture();
		if (!(firstRenderTexture != null) || firstRenderTexture.IsCreated())
		{
			return;
		}
		if (NoCoroutines)
		{
			new GeneratorPro().ProcessTexture(this, AvatarData, updateMaterialList: true, InitialScaleFactor);
			TextureChanged++;
		}
		else
		{
			AvatarData = data;
			TextureProcessBaseCoroutine textureProcessBaseCoroutine = new TextureProcessPRO2Coroutine();
			textureProcessBaseCoroutine.Prepare(data, this);
			CustomColorProcessCoroutine customColorProcessCoroutine = new CustomColorProcessCoroutine();
			customColorProcessCoroutine.Prepare(data);
			activeGeneratorCoroutine = new GeneratorCoroutine();
			activeGeneratorCoroutine.Prepare(this, AvatarData, textureProcessBaseCoroutine, customColorProcessCoroutine, updateMaterialList: true, InitialScaleFactor);
			while (!activeGeneratorCoroutine.Work())
			{
			}
			activeGeneratorCoroutine = null;
		}
		TextureChanged++;
	}

	public void SaveMountedItems(AvatarData avatarData)
	{
		if (!SaveAndRestoreIgnoredItems)
		{
			return;
		}
		GameObject gameObject = null;
		foreach (Transform item in avatarData.gameObject.transform)
		{
			if (item.name == "Holder")
			{
				gameObject = item.gameObject;
			}
		}
		if (gameObject == null)
		{
			gameObject = new GameObject("Holder");
			gameObject.tag = ContextBase.IgnoreTag;
			gameObject.SetActive(value: false);
			gameObject.transform.parent = avatarData.gameObject.transform;
		}
		SaveBonesRecursively(avatarData.umaRoot.transform, gameObject.transform);
	}

	public void SaveBonesRecursively(Transform bone, Transform holder)
	{
		if (bone.CompareTag(ContextBase.IgnoreTag))
		{
			if (bone.parent != null)
			{
				AvatarData.AddSavedItem(bone);
				bone.SetParent(holder, worldPositionStays: false);
			}
		}
		else
		{
			for (int i = 0; i < bone.childCount; i++)
			{
				SaveBonesRecursively(bone.GetChild(i), holder);
			}
		}
	}

	public bool GenerateSingle(AvatarData data, bool fireEvents)
	{
		ContextBase.IgnoreTag = ignoreTag;
		if (data == null)
		{
			return true;
		}
		data.generator = this;
		FreezeTime = true;
		AvatarData = data;
		if (AvatarData.RebuildSkeleton)
		{
			if (AvatarData.umaRoot != null)
			{
				SaveMountedItems(AvatarData);
			}
			UnityEngine.Object.DestroyImmediate(AvatarData.umaRoot, allowDestroyingAssets: false);
			AvatarData.umaRoot = null;
			AvatarData.RebuildSkeleton = false;
			AvatarData.isShapeDirty = true;
		}
		if (!AvatarData.Validate())
		{
			return true;
		}
		if (meshCombiner != null)
		{
			meshCombiner.Preprocess(AvatarData);
		}
		AvatarData.FireCharacterBegunEvents();
		PreApply(AvatarData);
		if (AvatarData.isTextureDirty)
		{
			new GeneratorPro().ProcessTexture(this, AvatarData, !AvatarData.isMeshDirty, InitialScaleFactor);
			AvatarData.isTextureDirty = false;
			AvatarData.isAtlasDirty |= AvatarData.isMeshDirty;
			TextureChanged++;
		}
		if (AvatarData.isMeshDirty)
		{
			UpdateUMAMesh(AvatarData.isAtlasDirty);
			AvatarData.isAtlasDirty = false;
			AvatarData.isMeshDirty = false;
			SlotsChanged++;
			forceGarbageCollect++;
		}
		if (AvatarData.isAdditionalSkeletonDirty)
		{
			UpdateUMAAdditionalSkeleton(AvatarData.isAdditionalSkeletonDirty);
			AvatarData.isAdditionalSkeletonDirty = false;
		}
		if (AvatarData.isShapeDirty)
		{
			if (!AvatarData.skeleton.isUpdating)
			{
				AvatarData.skeleton.BeginSkeletonUpdate();
			}
			UpdateUMABody(AvatarData);
			AvatarData.isShapeDirty = false;
			DnaChanged++;
		}
		else if (AvatarData.skeleton.isUpdating)
		{
			AvatarData.skeleton.EndSkeletonUpdate();
		}
		AvatarData.dirty = false;
		if (fireEvents)
		{
			UMAReady();
		}
		else
		{
			AvatarData.Show();
		}
		FreezeTime = false;
		return true;
	}

	public virtual bool HandleDirtyUpdate(AvatarData data)
	{
		ContextBase.IgnoreTag = ignoreTag;
		if (data == null)
		{
			return true;
		}
		if (AvatarData != data)
		{
			AvatarData = data;
			if (!AvatarData.Validate())
			{
				return true;
			}
			if (meshCombiner != null)
			{
				meshCombiner.Preprocess(AvatarData);
			}
			AvatarData.FireCharacterBegunEvents();
			PreApply(AvatarData);
		}
		if (AvatarData.RebuildSkeleton)
		{
			SaveMountedItems(AvatarData);
			UnityEngine.Object.DestroyImmediate(AvatarData.umaRoot, allowDestroyingAssets: false);
			AvatarData.umaRoot = null;
			AvatarData.RebuildSkeleton = false;
			AvatarData.isShapeDirty = true;
		}
		if (AvatarData.isTextureDirty)
		{
			bool isMeshDirty = AvatarData.isMeshDirty;
			if (activeGeneratorCoroutine == null)
			{
				TextureProcessBaseCoroutine textureProcessBaseCoroutine = new TextureProcessPRO2Coroutine();
				textureProcessBaseCoroutine.Prepare(data, this);
				CustomColorProcessCoroutine customColorProcessCoroutine = new CustomColorProcessCoroutine();
				customColorProcessCoroutine.Prepare(data);
				activeGeneratorCoroutine = new GeneratorCoroutine();
				activeGeneratorCoroutine.Prepare(this, AvatarData, textureProcessBaseCoroutine, customColorProcessCoroutine, !AvatarData.isMeshDirty, InitialScaleFactor);
			}
			bool flag = activeGeneratorCoroutine.Work();
			if (flag)
			{
				activeGeneratorCoroutine = null;
				AvatarData.isTextureDirty = false;
				AvatarData.isAtlasDirty |= AvatarData.isMeshDirty;
				TextureChanged++;
			}
			if (!flag || !fastGeneration || (!isMeshDirty && AvatarData.isMeshDirty))
			{
				return false;
			}
		}
		if (AvatarData.isMeshDirty)
		{
			UpdateUMAMesh(AvatarData.isAtlasDirty);
			AvatarData.isAtlasDirty = false;
			AvatarData.isMeshDirty = false;
			SlotsChanged++;
			forceGarbageCollect++;
			if (!fastGeneration)
			{
				return false;
			}
		}
		if (AvatarData.isAdditionalSkeletonDirty)
		{
			UpdateUMAAdditionalSkeleton(AvatarData.isAdditionalSkeletonDirty);
			AvatarData.isAdditionalSkeletonDirty = false;
		}
		if (AvatarData.isShapeDirty)
		{
			if (!AvatarData.skeleton.isUpdating)
			{
				AvatarData.skeleton.BeginSkeletonUpdate();
			}
			UpdateUMABody(AvatarData);
			AvatarData.isShapeDirty = false;
			DnaChanged++;
		}
		else if (AvatarData.skeleton.isUpdating)
		{
			AvatarData.skeleton.EndSkeletonUpdate();
		}
		UMAReady();
		return true;
	}

	public virtual void OnDirtyUpdate()
	{
		try
		{
			if (NoCoroutines)
			{
				AvatarData avatarData = umaDirtyList.get_Item(0);
				if (avatarData.RebuildSkeleton)
				{
					UnityEngine.Object.DestroyImmediate(avatarData.umaRoot, allowDestroyingAssets: false);
					avatarData.umaRoot = null;
					avatarData.RebuildSkeleton = false;
					avatarData.isShapeDirty = true;
				}
				GenerateSingle(umaDirtyList.get_Item(0), fireEvents: true);
				umaDirtyList.RemoveAt(0);
				avatarData.MoveToList(cleanUmas);
				avatarData = null;
			}
			else if (HandleDirtyUpdate(umaDirtyList.get_Item(0)))
			{
				umaDirtyList.RemoveAt(0);
				AvatarData.MoveToList(cleanUmas);
				AvatarData = null;
			}
			else if (fastGeneration && HandleDirtyUpdate(umaDirtyList.get_Item(0)))
			{
				umaDirtyList.RemoveAt(0);
				AvatarData.MoveToList(cleanUmas);
				AvatarData = null;
			}
		}
		catch (Exception exception)
		{
			if (UnityEngine.Debug.isDebugBuild)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
	}

	private void UpdateUMAMesh(bool updatedAtlas)
	{
		if (meshCombiner != null)
		{
			meshCombiner.UpdateUMAMesh(updatedAtlas, AvatarData, atlasResolution);
		}
		else if (UnityEngine.Debug.isDebugBuild)
		{
			UnityEngine.Debug.LogError("UMAGenerator.UpdateUMAMesh, no MeshCombiner specified", gameObject);
		}
	}

	private void UpdateUMAAdditionalSkeleton(bool updatedSkeleton)
	{
		if (!updatedSkeleton || AvatarData.umaRecipe.additionalSkeletonDatas == null)
		{
			return;
		}
		for (int i = 0; i < AvatarData.umaRecipe.additionalSkeletonDatas.Length; i++)
		{
			AdditionalSkeletonData additionalSkeletonData = AvatarData.umaRecipe.additionalSkeletonDatas[i];
			int nameHash = AvatarUtils.StringToHash(additionalSkeletonData.boneName);
			if (!AvatarData.skeleton.HasBone(nameHash))
			{
				AvatarData.skeleton.AddCustomBone(additionalSkeletonData.parentBoneName, additionalSkeletonData.boneName);
			}
		}
	}

	public override bool updatePending(AvatarData avatarToCheck)
	{
		if (umaDirtyList.Count < 2)
		{
			return false;
		}
		return umaDirtyList.IndexOf(avatarToCheck, 1) != -1;
	}

	public override bool updateProcessing(AvatarData avatarToCheck)
	{
		if (umaDirtyList.Count > 0 && umaDirtyList.get_Item(0) == avatarToCheck)
		{
			return true;
		}
		return false;
	}

	public override void remove(AvatarData avatarToRemove)
	{
		umaDirtyList.Remove(avatarToRemove);
		cleanUmas.Remove(avatarToRemove);
		dirtyUmas.Remove(avatarToRemove);
	}

	public override void addDirty(AvatarData avatarToAdd)
	{
		if ((bool)avatarToAdd && !updatePending(avatarToAdd))
		{
			umaDirtyList.Add(avatarToAdd);
			avatarToAdd.MoveToList(dirtyUmas);
		}
	}

	public void Clear()
	{
		umaDirtyList.Clear();
	}

	public override bool IsIdle()
	{
		return umaDirtyList.Count == 0;
	}

	public override int QueueSize()
	{
		return umaDirtyList.Count;
	}

	public virtual void UMAReady()
	{
		if ((bool)AvatarData)
		{
			AvatarData.Show();
			AvatarData.FireUpdatedEvent(cancelled: false);
			AvatarData.FireCharacterCompletedEvents();
			if (AvatarData.skeleton.boneCount > 500)
			{
				_ = UnityEngine.Debug.isDebugBuild;
			}
		}
	}

	public virtual void PreApply(AvatarData avatarData)
	{
		if ((bool)avatarData)
		{
			avatarData.PreApplyDNA();
		}
	}

	public virtual void UpdateUMABody(AvatarData avatarData)
	{
		if ((bool)avatarData)
		{
			avatarData.FirePreUpdateUMABody();
			avatarData.skeleton.ResetAll();
			avatarData.GotoTPose();
			avatarData.ApplyDNA();
			avatarData.FireDNAAppliedEvents();
			avatarData.RestoreSavedItems();
			avatarData.skeleton.EndSkeletonUpdate();
			UpdateAvatar(avatarData);
		}
	}
}
