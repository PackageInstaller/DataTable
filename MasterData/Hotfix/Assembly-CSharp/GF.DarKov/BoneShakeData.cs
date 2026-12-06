using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public class BoneShakeData
{
	[Header("【骨骼绑定】")]
	[Tooltip("目标骨骼类型\n运行时通过 RagdollMonitor 做 BoneType → Transform 映射\n找不到时该骨骼会被跳过并打印警告")]
	public GBNCEDLEFGF boneType;

	[Header("【局部衰减】")]
	[Tooltip("骨骼级局部衰减系数\n0 = 不衰减（全力输出）  1 = 完全衰减（无输出）\n──────────────────────\n公式: localFactor = 1 - localDamping\n最终强度 = curve(t) × (1-config.damping) × (1-localDamping)\n──────────────────────\n用途: 越靠近末梢的骨骼可设更高衰减，使受击从躯干向四肢递减")]
	[Range(0f, 1f)]
	public float localDamping;

	[Header("【时间控制】")]
	[Tooltip("该骨骼的受击持续时长（秒）\n每根骨骼独立计时，不受模板级统一控制\n──────────────────────\n公式: t = elapsed / duration  (归一化时间 0→1)\n──────────────────────\n建议: 0.1~0.5 较常用，过长会显得拖沓")]
	[Min(0.001f)]
	public float duration = 0.2f;

	[Tooltip("受击强度随时间变化的曲线\nX 轴 [0,1] 对应 [0, duration]  Y 轴 = 强度系数\n──────────────────────\n公式: curveValue = curve.Evaluate(t)\n最终强度 = curveValue × (1-damping) × (1-localDamping)\n──────────────────────\n典型曲线: 起始=1 快速衰减到 0 → 急促受击\n          起始=0 先升后降 → 延迟受击感")]
	public AnimationCurve curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
}
