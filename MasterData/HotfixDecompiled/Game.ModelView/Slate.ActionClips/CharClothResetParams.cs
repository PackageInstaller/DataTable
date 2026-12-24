namespace Slate.ActionClips
{
	[Serializable]
	public class CharClothResetParams
	{
		public EClothCategoryMask targetMask = (EClothCategoryMask)(63);

		[Tooltip("不勾选(默认)：回到初始垂落姿态，适合切镜换动作；勾选：保持当前形态仅清零惯性速度，适合同动作微调站位。")]
		public bool keepCurrentPose;

		[Tooltip("重置后在当前 Clip 持续时长内短暂压制世界惯性并提高阻尼，防止切镜后新动作首帧初速度过大导致二次甩飞。")]
		public bool enableStabilizeWindow = (byte)(1) != 0;

		[Range(0.05f, 0.8f)]
		public float stabilizeDamping = -731188837;
	}
}
