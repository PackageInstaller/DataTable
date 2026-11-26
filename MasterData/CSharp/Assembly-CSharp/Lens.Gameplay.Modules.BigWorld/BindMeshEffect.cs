using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class BindMeshEffect : MonoBehaviour, ISubEffect
{
	public string targetObjName = "cloth";

	[Header("需要替换Mesh的粒子节点")]
	public List<ParticleSystem> particleSystems = new List<ParticleSystem>();

	private List<SkinnedMeshRenderer> sourceSkinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	private void OnEnable()
	{
	}

	public void BindMeshBody(GameObject obj)
	{
		SkinnedMeshRenderer[] componentsInChildren = obj.transform.GetComponentsInChildren<SkinnedMeshRenderer>();
		if (componentsInChildren == null)
		{
			return;
		}
		SkinnedMeshRenderer skinnedMeshRenderer = null;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.name.Contains(targetObjName))
			{
				skinnedMeshRenderer = componentsInChildren[i];
				break;
			}
		}
		if (skinnedMeshRenderer == null)
		{
			return;
		}
		for (int j = 0; j < particleSystems.Count; j++)
		{
			if ((bool)particleSystems.get_Item(j))
			{
				ParticleSystem.ShapeModule shape = particleSystems.get_Item(j).shape;
				shape.skinnedMeshRenderer = skinnedMeshRenderer;
			}
		}
	}

	void ISubEffect.SetModel(IModel model)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = null;
		string value = targetObjName;
		if (sourceSkinnedMeshRenderers == null)
		{
			sourceSkinnedMeshRenderers = new List<SkinnedMeshRenderer>();
		}
		sourceSkinnedMeshRenderers.Clear();
		model.Gets(ref sourceSkinnedMeshRenderers);
		for (int i = 0; i < sourceSkinnedMeshRenderers.Count; i++)
		{
			if (sourceSkinnedMeshRenderers.get_Item(i).gameObject.name.Contains(value))
			{
				skinnedMeshRenderer = sourceSkinnedMeshRenderers.get_Item(i);
				break;
			}
		}
		if (skinnedMeshRenderer == null && sourceSkinnedMeshRenderers.Count > 0)
		{
			skinnedMeshRenderer = sourceSkinnedMeshRenderers.get_Item(0);
		}
		for (int j = 0; j < particleSystems.Count; j++)
		{
			if ((bool)particleSystems.get_Item(j))
			{
				ParticleSystem.ShapeModule shape = particleSystems.get_Item(j).shape;
				shape.skinnedMeshRenderer = skinnedMeshRenderer;
			}
		}
	}

	void ISubEffect.SetTarget(Transform target)
	{
	}

	void ISubEffect.SetTime(float time)
	{
	}

	void ISubEffect.OnCreate()
	{
	}

	void ISubEffect.ChangePlaySpeed(float speed)
	{
	}

	public void ToFree()
	{
	}

	void ISubEffect.OnFree()
	{
		sourceSkinnedMeshRenderers.Clear();
	}

	void ISubEffect.OnUpdate(float deltaTime)
	{
	}

	void ISubEffect.OnLateUpdate()
	{
	}

	void ISubEffect.Play()
	{
	}

	void ISubEffect.Pause()
	{
	}

	void ISubEffect.Resume()
	{
	}

	void ISubEffect.Stop()
	{
	}

	void ISubEffect.StarLinkFxShow()
	{
	}

	void ISubEffect.StarLinkFxHidden()
	{
	}
}
