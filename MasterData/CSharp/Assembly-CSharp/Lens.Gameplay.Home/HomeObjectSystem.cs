using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeObjectSystem : ISystem, IClass
{
	private EntityHandle m_entityHandle;

	private SimpleOutline outline;

	private CollectGPUSkinObjects outlineCrop;

	private Renderer[] fadeRenderers;

	private bool fadeState;

	private List<GameObject> colliderNodes;

	private HashSet<string> excludeNodeNames = new HashSet<string> { "effects" };

	public string className { get; set; } = "HomeObjectSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		_ = m_entityHandle.GetEntity<HomeObjectEntity>().homeObjectData.homeObjectConfig.ObjResourceName;
		outline = m_entityHandle.entity.transform.GetRawTransform().gameObject.GetComponentOrAdd<SimpleOutline>();
		outline.Release();
		ColorUtility.TryParseHtmlString("#fffead", out var color);
		outline.Color = color;
	}

	private static void CollectNodesByName(Transform root, string targetName, List<GameObject> results)
	{
		if (root == null)
		{
			return;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child.name == targetName)
			{
				results.Add(child.gameObject);
			}
			else
			{
				CollectNodesByName(child, targetName, results);
			}
		}
	}

	public void SetOutlineState(bool state)
	{
		state = state && !AzurWorld.HomeMgr.isLockEffect;
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_entityHandle.GetEntity<HomeObjectEntity>().homeObjectData.buildGuid);
		if (buildData != null && buildData.IsFieldBuild())
		{
			SetCropOutlineState(state);
		}
		else if (state && !outline.IsInitialized)
		{
			outline.Initialize();
		}
		else if (!state)
		{
			outline.Release();
		}
	}

	public void SetCropOutlineState(bool state)
	{
		if (outlineCrop == null)
		{
			outlineCrop = m_entityHandle.entity.transform.GetRawTransform().GetChild(0).gameObject.GetComponent<CollectGPUSkinObjects>();
		}
		outlineCrop?.SetRenderersEnabled(state);
	}

	private Renderer[] CollectFadeRenderers()
	{
		bool flag = false;
		Entity entity = m_entityHandle.entity;
		if (entity is HomeObjectEntity homeObjectEntity && homeObjectEntity.homeObjectData.homeObjectConfig.id == 10264)
		{
			flag = true;
		}
		if (flag)
		{
			List<Renderer> list = new List<Renderer>();
			Transform parent = entity.data.transform.gameObject.transform.parent;
			TraverseChildren(parent, list, excludeNodeNames);
			return list.ToArray();
		}
		return entity.data.transform.parent?.gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
	}

	public void SetFade(bool state)
	{
		if (fadeState == state)
		{
			return;
		}
		fadeState = state;
		if (colliderNodes == null)
		{
			colliderNodes = new List<GameObject>();
			CollectNodesByName(m_entityHandle.entity.transform.GetRawTransform()?.parent, "colliders", colliderNodes);
		}
		if (fadeRenderers == null)
		{
			fadeRenderers = CollectFadeRenderers();
		}
		foreach (GameObject colliderNode in colliderNodes)
		{
			colliderNode?.SetActive(!state);
		}
		Renderer[] array;
		if (state)
		{
			array = fadeRenderers;
			for (int i = 0; i < array.Length; i++)
			{
				Material[] array2 = array[i].MaterialsGet("HomeObjectSystem");
				if (array2 != null)
				{
					Material[] array3 = array2;
					foreach (Material mat in array3)
					{
						EffectUtility.EnableFadeOnKeyword(mat, enable: true);
						EffectUtility.SetFadeClip(mat, 0.65f, withFadeOn: false);
					}
				}
			}
			return;
		}
		array = fadeRenderers;
		for (int i = 0; i < array.Length; i++)
		{
			Material[] array4 = array[i].MaterialsGet("HomeObjectSystem");
			if (array4 != null)
			{
				Material[] array3 = array4;
				for (int j = 0; j < array3.Length; j++)
				{
					EffectUtility.EnableFadeOnKeyword(array3[j], enable: false);
				}
			}
		}
	}

	private void TraverseChildren(Transform node, List<Renderer> renderers, HashSet<string> excludeNodeNames)
	{
		if (!(node == null) && (excludeNodeNames == null || !excludeNodeNames.Contains(node.name)))
		{
			Renderer component = node.GetComponent<Renderer>();
			if (component != null)
			{
				renderers.Add(component);
			}
			for (int i = 0; i < node.childCount; i++)
			{
				TraverseChildren(node.GetChild(i), renderers, excludeNodeNames);
			}
		}
	}

	public void OnReset()
	{
		SetFade(state: false);
		SetOutlineState(state: false);
		m_entityHandle = null;
		outline = null;
		outlineCrop = null;
		colliderNodes = null;
		fadeRenderers = null;
	}
}
