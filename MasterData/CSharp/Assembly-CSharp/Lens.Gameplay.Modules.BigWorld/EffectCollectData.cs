using System;
using System.Collections.Generic;
using GPUSkinInstancing;
using Lens.RenderPipeline;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class EffectCollectData
{
	public List<Animator> animator = new List<Animator>();

	public List<GPUSkinInstancingPreview> gpuSkinPreviews = new List<GPUSkinInstancingPreview>();

	public List<ParticleSystem> particleSystemArr = new List<ParticleSystem>();

	public List<float> particleSystemSimulationSpeeds = new List<float>();

	public List<MeshRenderer> meshRendererArr = new List<MeshRenderer>();

	public List<MonoBehaviour> subEffectsMono = new List<MonoBehaviour>();

	public List<EffectFXPostProcessManagerPs> effectFXPostProcessManagerPs = new List<EffectFXPostProcessManagerPs>();

	public List<Light> lights = new List<Light>();

	public List<GameObject> bulletHeadNodes = new List<GameObject>();

	public List<ParticleSystemRenderer> endDissolveSystemRenderers = new List<ParticleSystemRenderer>();

	public List<GameObject> hidenFx = new List<GameObject>();
}
