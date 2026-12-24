namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/眨眼闭眼资产配置", fileName = "StoryFlowProceduralEyesAssetProfile")]
	public sealed class StoryFlowProceduralEyesAssetProfile : ScriptableObject
	{
		[UnityEngine.Header("闭眼姿态（覆写层）")]
		[Tooltip("全闭姿态动画：闭眼轨道（完全闭眼）与眨眼全闭动作共用。曲线只应含眼部 BS——含眉毛曲线会覆盖情绪 BS")]
		[InspectorName("闭眼动画(全闭姿态)")]
		public AnimationClip closeEyeClip;

		[Tooltip("闭眼姿态动画的固定采样时间点（秒）——覆写层取该帧姿态")]
		[InspectorName("闭眼姿态采样时间")]
		[Range(0f, 60f)]
		public float closeEyeClipFrameTime;

		[UnityEngine.Header("半闭 BS 写出表（直写路径）")]
		[Tooltip("半闭 BS 条目：主张强度 × 目标值动态写出；新角色 1:N 绑定配多条")]
		[InspectorName("半闭BS条目")]
		public StoryFlowProceduralEyesHalfCloseBsEntry[] halfCloseBsEntries = Array.Empty<StoryFlowProceduralEyesHalfCloseBsEntry>();

		[UnityEngine.Header("眼睑闭合度模型（检测输入）")]
		[Tooltip("闭合度 = Σ 系数 × BS 当前值 / 100，左右眼分别求值；用于眨眼抑制与半闭防打架因子。由下方标定工具生成")]
		[InspectorName("闭合度系数")]
		public StoryFlowEyeClosureCoefficient[] eyeClosureCoefficients = Array.Empty<StoryFlowEyeClosureCoefficient>();

		[UnityEngine.Header("闭合度标定输入（编辑期）")]
		[Tooltip("完全闭眼的参考 BS：标定时取其闭合姿态下与上眼睑测量点重合的顶点作为下眼睑测量点")]
		[InspectorName("闭眼参考BS")]
		public string closureReferenceShapeName;

		[Tooltip("左眼上眼睑下移 BS：其位移最大的顶点作为左眼上眼睑测量点")]
		[InspectorName("左眼上眼睑探针BS")]
		public string closureLeftProbeShapeName;

		[Tooltip("右眼上眼睑下移 BS：其位移最大的顶点作为右眼上眼睑测量点")]
		[InspectorName("右眼上眼睑探针BS")]
		public string closureRightProbeShapeName;

		[UnityEngine.Header("头部运动检测（常驻行为输入）")]
		[Tooltip("头部骨骼名（转头眨眼的检测骨骼），相对角色根递归查找")]
		[InspectorName("头部骨骼名")]
		public string headBoneName = "Bip01_Head";
	}
}
