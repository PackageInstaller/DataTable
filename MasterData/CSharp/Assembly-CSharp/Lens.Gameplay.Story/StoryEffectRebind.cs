using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

namespace Lens.Gameplay.Story;

[DisallowMultipleComponent]
public class StoryEffectRebind : MonoBehaviour, IStreamRefHolder
{
	public EStreamRefHolder HolderKind => EStreamRefHolder.StoryEffectRebind;

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		List<ParticleSystem> list = AzurCollectionPool<List<ParticleSystem>, ParticleSystem>.Get();
		GetComponentsInChildren(includeInactive: true, list);
		for (int i = 0; i < list.Count; i++)
		{
			Transform shapeRendererTransform = GetShapeRendererTransform(list.get_Item(i));
			if (!(shapeRendererTransform == null))
			{
				outSlots.Add(new StreamRefSlot
				{
					slot = i,
					target = shapeRendererTransform
				});
			}
		}
		AzurCollectionPool<List<ParticleSystem>, ParticleSystem>.Release(list);
	}

	public void RestoreStreamRef(int slot, Transform target)
	{
		if (!(target == null))
		{
			List<ParticleSystem> list = AzurCollectionPool<List<ParticleSystem>, ParticleSystem>.Get();
			GetComponentsInChildren(includeInactive: true, list);
			ParticleSystem particleSystem = ((slot >= 0 && slot < list.Count) ? list.get_Item(slot) : null);
			int count = list.Count;
			AzurCollectionPool<List<ParticleSystem>, ParticleSystem>.Release(list);
			if (particleSystem == null)
			{
				MJLog.LogError("[StoryProject][f{0}]:【特效重绑】粒子序号越界 slot={1} count={2} node={3}", Time.frameCount, slot, count, name, ELogModule.Story);
			}
			else
			{
				RestoreShapeRenderer(particleSystem, target);
			}
		}
	}

	private static Transform GetShapeRendererTransform(ParticleSystem ps)
	{
		ParticleSystem.ShapeModule shape = ps.shape;
		switch (shape.shapeType)
		{
		case ParticleSystemShapeType.SkinnedMeshRenderer:
			if (!(shape.skinnedMeshRenderer != null))
			{
				return null;
			}
			return shape.skinnedMeshRenderer.transform;
		case ParticleSystemShapeType.MeshRenderer:
			if (!(shape.meshRenderer != null))
			{
				return null;
			}
			return shape.meshRenderer.transform;
		default:
			return null;
		}
	}

	private static void RestoreShapeRenderer(ParticleSystem ps, Transform target)
	{
		ParticleSystem.ShapeModule shape = ps.shape;
		switch (shape.shapeType)
		{
		case ParticleSystemShapeType.SkinnedMeshRenderer:
		{
			SkinnedMeshRenderer component2 = target.GetComponent<SkinnedMeshRenderer>();
			if (component2 == null)
			{
				MJLog.LogError("[StoryProject][f{0}]:【特效重绑】目标节点上没有 SkinnedMeshRenderer target={1} node={2}", Time.frameCount, target.name, ps.name, ELogModule.Story);
			}
			else
			{
				shape.skinnedMeshRenderer = component2;
			}
			break;
		}
		case ParticleSystemShapeType.MeshRenderer:
		{
			MeshRenderer component = target.GetComponent<MeshRenderer>();
			if (component == null)
			{
				MJLog.LogError("[StoryProject][f{0}]:【特效重绑】目标节点上没有 MeshRenderer target={1} node={2}", Time.frameCount, target.name, ps.name, ELogModule.Story);
			}
			else
			{
				shape.meshRenderer = component;
			}
			break;
		}
		default:
			MJLog.LogError("[StoryProject][f{0}]:【特效重绑】shapeType 与采集时不一致 type={1} node={2}", Time.frameCount, shape.shapeType, ps.name, ELogModule.Story);
			break;
		}
	}
}
