using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class OcclusionManager
{
	private static OcclusionCulling m_OcclusionCulling = null;

	private static Dictionary<BoxOccluder, Occluder> m_Occluders = new Dictionary<BoxOccluder, Occluder>();

	private static Dictionary<Renderer, Occludee> m_RendererOccludees = new Dictionary<Renderer, Occludee>();

	private static Dictionary<LODGroup, Occludee> m_LODGroupOccludees = new Dictionary<LODGroup, Occludee>();

	public static void InitializeCamera(GameObject cameraGameObject)
	{
		m_OcclusionCulling = cameraGameObject.AddComponent<OcclusionCulling>();
		m_OcclusionCulling.m_CullEvent = OcclusionCulling.CullEvent.LateUpdate;
	}

	public static void RegisterOccluder(BoxOccluder boxOccluder, bool isStatic)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
		}
		else if (!m_Occluders.ContainsKey(boxOccluder))
		{
			Occluder occluder = new Occluder();
			occluder.SetBoxVolume(new Bounds(boxOccluder.center, boxOccluder.size), boxOccluder.transform.localToWorldMatrix);
			if (!isStatic)
			{
				occluder.SetTransform(boxOccluder.transform);
			}
			occluder.Enable();
			m_Occluders.Add(boxOccluder, occluder);
		}
		else
		{
			Debug.LogError("OcclusionManager RegisterOccluder boxOccluder has Registed:" + boxOccluder.gameObject.name);
		}
	}

	public static void RegisterOccluder(List<BoxOccluder> boxOccluders, bool isStatic)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (BoxOccluder boxOccluder in boxOccluders)
		{
			if (!m_Occluders.ContainsKey(boxOccluder))
			{
				Occluder occluder = new Occluder();
				occluder.SetBoxVolume(new Bounds(boxOccluder.center, boxOccluder.size), boxOccluder.transform.localToWorldMatrix);
				if (!isStatic)
				{
					occluder.SetTransform(boxOccluder.transform);
				}
				occluder.Enable();
				m_Occluders.Add(boxOccluder, occluder);
			}
			else
			{
				Debug.LogError("OcclusionManager RegisterOccluder boxOccluder has Registed:" + boxOccluder.gameObject.name);
			}
		}
	}

	public static void UnRegisterOccluder(BoxOccluder boxOccluder)
	{
		Occluder value;
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
		}
		else if (m_Occluders.TryGetValue(boxOccluder, out value))
		{
			value.Disable();
			m_Occluders.Remove(boxOccluder);
		}
		else
		{
			Debug.LogError("OcclusionManager UnRegisterOccluder boxOccluder has not Registed:" + boxOccluder.gameObject.name);
		}
	}

	public static void UnRegisterOccluder(List<BoxOccluder> boxOccluders)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (BoxOccluder boxOccluder in boxOccluders)
		{
			if (m_Occluders.TryGetValue(boxOccluder, out var value))
			{
				value.Disable();
				m_Occluders.Remove(boxOccluder);
			}
			else
			{
				Debug.LogError("OcclusionManager UnRegisterOccluder boxOccluder has not Registed:" + boxOccluder.gameObject.name);
			}
		}
	}

	public static void RegisterOccludee(Renderer renderer, bool isStatic)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
		}
		else if (!m_RendererOccludees.ContainsKey(renderer))
		{
			Occludee occludee = new Occludee();
			occludee.SetMeshRenderer(new Renderer[1] { renderer }, renderer.transform, hideall: true, 0, staticbatch: false, isStatic, updatebounds: false);
			occludee.Enable();
			m_RendererOccludees.Add(renderer, occludee);
		}
		else
		{
			Debug.LogError("OcclusionManager RegisterOccludee renderer has Registed:" + renderer.gameObject.name);
		}
	}

	public static void RegisterOccludee(List<Renderer> renderers, bool isStatic)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (Renderer renderer in renderers)
		{
			if (!m_RendererOccludees.ContainsKey(renderer))
			{
				Occludee occludee = new Occludee();
				occludee.SetMeshRenderer(new Renderer[1] { renderer }, renderer.transform, hideall: true, 0, staticbatch: false, isStatic, updatebounds: false);
				occludee.Enable();
				m_RendererOccludees.Add(renderer, occludee);
			}
			else
			{
				Debug.LogError("OcclusionManager RegisterOccludee renderer has Registed:" + renderer.gameObject.name);
			}
		}
	}

	public static void RegisterOccludee(LODGroup lodGroup, bool isStatic)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
		}
		else if (!m_LODGroupOccludees.ContainsKey(lodGroup))
		{
			Occludee occludee = new Occludee();
			occludee.SetGameObject(GetLODGroupLocalBounds(lodGroup), lodGroup.transform, new GameObject[1] { lodGroup.gameObject }, isStatic);
			occludee.Enable();
			m_LODGroupOccludees.Add(lodGroup, occludee);
		}
		else
		{
			Debug.LogError("OcclusionManager RegisterOccludee lodGroup has Registed:" + lodGroup.gameObject.name);
		}
	}

	public static void RegisterOccludee(List<LODGroup> lodGroups, bool isStatic)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (LODGroup lodGroup in lodGroups)
		{
			if (!m_LODGroupOccludees.ContainsKey(lodGroup))
			{
				Occludee occludee = new Occludee();
				occludee.SetGameObject(GetLODGroupLocalBounds(lodGroup), lodGroup.transform, new GameObject[1] { lodGroup.gameObject }, isStatic);
				occludee.Enable();
				m_LODGroupOccludees.Add(lodGroup, occludee);
			}
			else
			{
				Debug.LogError("OcclusionManager RegisterOccludee lodGroup has Registed:" + lodGroup.gameObject.name);
			}
		}
	}

	public static void UnRegisterOccludee(Renderer renderer)
	{
		Occludee value;
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
		}
		else if (m_RendererOccludees.TryGetValue(renderer, out value))
		{
			value.Disable();
			m_RendererOccludees.Remove(renderer);
		}
		else
		{
			Debug.LogError("OcclusionManager UnRegisterOccludee renderer has not Registed:" + renderer.gameObject.name);
		}
	}

	public static void UnRegisterOccludee(List<Renderer> renderers)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (Renderer renderer in renderers)
		{
			if (m_RendererOccludees.TryGetValue(renderer, out var value))
			{
				value.Disable();
				m_RendererOccludees.Remove(renderer);
			}
			else
			{
				Debug.LogError("OcclusionManager UnRegisterOccludee renderer has not Registed:" + renderer.gameObject.name);
			}
		}
	}

	public static void UnRegisterOccludee(LODGroup lodGroup)
	{
		Occludee value;
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
		}
		else if (m_LODGroupOccludees.TryGetValue(lodGroup, out value))
		{
			value.Disable();
			m_LODGroupOccludees.Remove(lodGroup);
		}
		else
		{
			Debug.LogError("OcclusionManager UnRegisterOccludee lodGroup has not Registed:" + lodGroup.gameObject.name);
		}
	}

	public static void UnRegisterOccludee(List<LODGroup> lodGroups)
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (LODGroup lodGroup in lodGroups)
		{
			if (m_LODGroupOccludees.TryGetValue(lodGroup, out var value))
			{
				value.Disable();
				m_LODGroupOccludees.Remove(lodGroup);
			}
			else
			{
				Debug.LogError("OcclusionManager UnRegisterOccludee lodGroup has not Registed:" + lodGroup.gameObject.name);
			}
		}
	}

	public static void Refresh()
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (KeyValuePair<BoxOccluder, Occluder> occluder in m_Occluders)
		{
			occluder.Value.UpdateVolume(occluder.Key.transform.localToWorldMatrix);
		}
		foreach (KeyValuePair<Renderer, Occludee> rendererOccludee in m_RendererOccludees)
		{
			rendererOccludee.Value.ForceUpdateBounds();
		}
		foreach (KeyValuePair<LODGroup, Occludee> lODGroupOccludee in m_LODGroupOccludees)
		{
			lODGroupOccludee.Value.ForceUpdateBounds();
		}
		m_OcclusionCulling.Reset();
	}

	public static void ClearOccluder()
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (KeyValuePair<BoxOccluder, Occluder> occluder in m_Occluders)
		{
			occluder.Value.Disable();
		}
		m_Occluders.Clear();
	}

	public static void ClearOccludee()
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		foreach (KeyValuePair<Renderer, Occludee> rendererOccludee in m_RendererOccludees)
		{
			rendererOccludee.Value.Disable();
		}
		foreach (KeyValuePair<LODGroup, Occludee> lODGroupOccludee in m_LODGroupOccludees)
		{
			lODGroupOccludee.Value.Disable();
		}
		m_RendererOccludees.Clear();
		m_LODGroupOccludees.Clear();
	}

	public static void ClearOccluderAndOccludee()
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		ClearOccluder();
		ClearOccludee();
	}

	public static void Destroy()
	{
		if (m_OcclusionCulling == null)
		{
			Debug.LogError("OcclusionManager camera not init");
			return;
		}
		ClearOccluderAndOccludee();
		Object.DestroyImmediate(m_OcclusionCulling);
		m_OcclusionCulling = null;
	}

	public static Bounds GetLODGroupLocalBounds(LODGroup lodGroup)
	{
		Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
		LOD[] lODs = lodGroup.GetLODs();
		if (lODs != null && lODs.Length != 0 && lODs[0].renderers != null && lODs[0].renderers.Length != 0)
		{
			Renderer[] renderers = lODs[0].renderers;
			foreach (Renderer renderer in renderers)
			{
				if (renderer != null)
				{
					if (bounds.size == Vector3.zero)
					{
						bounds = renderer.bounds;
					}
					else
					{
						bounds.Encapsulate(renderer.bounds);
					}
				}
			}
		}
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		Matrix4x4 inverse = lodGroup.transform.localToWorldMatrix.inverse;
		Vector3[] array = new Vector3[8];
		int num = 0;
		for (int j = 0; j < 2; j++)
		{
			for (int k = 0; k < 2; k++)
			{
				for (int l = 0; l < 2; l++)
				{
					array[num] = bounds.min + new Vector3((float)j * bounds.size.x, (float)k * bounds.size.y, (float)l * bounds.size.z);
					num++;
				}
			}
		}
		for (int m = 0; m < num; m++)
		{
			Vector3 point = array[m];
			Vector3 vector3 = inverse.MultiplyPoint3x4(point);
			if (m == 0)
			{
				vector = vector3;
				vector2 = vector3;
			}
			else
			{
				vector = Vector3.Min(vector, vector3);
				vector2 = Vector3.Max(vector2, vector3);
			}
		}
		Bounds result = default;
		result.SetMinMax(vector, vector2);
		return result;
	}
}
