using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

public class EffectData : ScriptableObject
{
	public bool isPart = true;

	[NonReorderable]
	public List<BoneEffectDataDic> effectList = new List<BoneEffectDataDic>();

	[NonReorderable]
	public List<RendererEffectMaterial> effectMaterialList = new List<RendererEffectMaterial>();
}
