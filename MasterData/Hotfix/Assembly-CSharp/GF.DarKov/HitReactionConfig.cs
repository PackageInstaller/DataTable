using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

[CreateAssetMenu(fileName = "HitReactionConfig", menuName = "新暗区/生成受击配置模板")]
public class HitReactionConfig : ScriptableObject
{
	[Tooltip("受击类型标签（按体型划分），仅做分类标记，不影响运算")]
	[Header("【基础标识】")]
	public BIEJIAMENII hitType;

	[Header("【全局衰减】")]
	[Range(0f, 1f)]
	[Tooltip("模板级整体衰减系数\n0 = 不衰减（全力输出）  1 = 完全衰减（无输出）\n──────────────────────\n公式: globalFactor = 1 - damping\n最终强度 = curve(t) × (1-damping) × (1-localDamping)")]
	public float damping;

	[Tooltip("受击方向在 Y 轴上的最大随机偏移角度（度）\n0 = 完全沿 hurtDir 方向，无随机\n──────────────────────\n公式: randAngle = (Random.value-0.5) × 2 × randomAngle\n最终方向 = Quaternion.AngleAxis(randAngle, Up) × hurtDir")]
	[Header("【方向随机】")]
	[Min(0f)]
	public float randomAngle;

	[Tooltip("该模板作用的骨骼列表\n每根骨骼拥有独立的 localDamping / duration / curve\n运行时通过 BoneType → Transform 映射找到实际骨骼节点")]
	[Header("【骨骼列表】")]
	public List<BoneShakeData> bones = new List<BoneShakeData>();
}
