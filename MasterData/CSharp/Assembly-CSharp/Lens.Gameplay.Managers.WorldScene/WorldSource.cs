using System;
using Unity.Profiling;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public static class WorldSource
{
	private static SourceWrap<Mesh> m_meshDics = new SourceWrap<Mesh>();

	private static SourceWrap<Material> m_materialDics = new SourceWrap<Material>();

	private static SourceWrap<Texture2D> m_texture2DDics = new SourceWrap<Texture2D>();

	private static SourceWrap<Texture2DArray> m_texture2DArrayDics = new SourceWrap<Texture2DArray>();

	private static SourceWrap<Cubemap> m_cubemapDics = new SourceWrap<Cubemap>();

	private static SourceWrap<ScriptableObject> m_scriptObjectDics = new SourceWrap<ScriptableObject>();

	private static SourceWrap<GameObject> m_prefabDics = new SourceWrap<GameObject>();

	private static ProfilerMarker m_updateMarker = new ProfilerMarker("WorldSource.Update");

	public static bool isLoadReady = true;

	public static void Initialize(Action<string, EPriority, Action<AssetHandle, AssetHandle>> loadHandle)
	{
		isLoadReady = false;
		m_meshDics.Initialize(loadHandle, 1000);
		m_materialDics.Initialize(loadHandle, 500);
		m_texture2DDics.Initialize(loadHandle, 500);
		m_texture2DArrayDics.Initialize(loadHandle, 500);
		m_cubemapDics.Initialize(loadHandle, 500);
		m_scriptObjectDics.Initialize(loadHandle, 500);
		m_prefabDics.Initialize(loadHandle, 500);
	}

	public static void SuspendLowPriority()
	{
		isLoadReady = false;
	}

	public static void SetLoadReady()
	{
		isLoadReady = true;
		m_meshDics.SetLoadReady();
		m_materialDics.SetLoadReady();
		m_texture2DDics.SetLoadReady();
		m_texture2DArrayDics.SetLoadReady();
		m_cubemapDics.SetLoadReady();
		m_scriptObjectDics.SetLoadReady();
		m_prefabDics.SetLoadReady();
	}

	public static WrapData<Mesh> GetMesh(string filePath, int id, EPriority priority = EPriority.DontCare)
	{
		return m_meshDics.Get(filePath, id, priority);
	}

	public static bool TryGetMesh(int id, out WrapData<Mesh> mesWrapData)
	{
		return m_meshDics.TryGet(id, out mesWrapData);
	}

	public static WrapData<Material> GetMaterial(string filePath, int id, EPriority priority = EPriority.DontCare)
	{
		return m_materialDics.Get(filePath, id, priority);
	}

	public static WrapData<Texture2D> GetTexture2D(string filePath, int id, EPriority priority = EPriority.DontCare)
	{
		return m_texture2DDics.Get(filePath, id, priority);
	}

	public static WrapData<Texture2DArray> GetTexture2DArray(string filePath, int id, EPriority priority = EPriority.DontCare)
	{
		return m_texture2DArrayDics.Get(filePath, id, priority);
	}

	public static WrapData<Cubemap> GetCubemap(string filePath, int id, EPriority priority = EPriority.DontCare)
	{
		return m_cubemapDics.Get(filePath, id, priority);
	}

	public static WrapData<ScriptableObject> GetScriptObject(string filePath, EPriority priority = EPriority.DontCare)
	{
		return m_scriptObjectDics.Get(filePath, filePath.GetHashCode(), priority);
	}

	public static WrapData<GameObject> GetPrefab(string filePath, EPriority priority = EPriority.DontCare)
	{
		return m_prefabDics.Get(filePath, filePath.GetHashCode(), priority);
	}

	public static void Update()
	{
		using (m_updateMarker.Auto())
		{
			m_meshDics.Update();
			m_materialDics.Update();
			m_texture2DDics.Update();
			m_texture2DArrayDics.Update();
			m_cubemapDics.Update();
			m_scriptObjectDics.Update();
			m_prefabDics.Update();
		}
	}

	public static void Dispose()
	{
		m_meshDics.Dispose();
		m_materialDics.Dispose();
		m_texture2DDics.Dispose();
		m_texture2DArrayDics.Dispose();
		m_cubemapDics.Dispose();
		m_scriptObjectDics.Dispose();
		m_prefabDics.Dispose();
	}
}
