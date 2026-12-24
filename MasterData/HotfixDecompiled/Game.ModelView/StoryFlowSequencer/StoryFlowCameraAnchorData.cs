namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowCameraAnchorData
	{
		[InspectorName("挂点来源")]
		public StoryFlowCameraAnchorSource source;

		[InspectorName("目标 Transform")]
		public Transform target;

		[InspectorName("站位ID")]
		public int slotId;

		[InspectorName("相机挂点名")]
		public string anchorName;

		[InspectorName("局部偏移")]
		public Vector3 localOffset;

		[InspectorName("解析模式")]
		public StoryFlowCameraAnchorResolveMode resolveMode;

		public void NormalizeForSource()
		{
						goto __obf_state_209_default;
			__obf_state_209_3:
				target = null;
				goto IL_0037;
			__obf_state_209_default:
				if (source != (StoryFlowCameraAnchorSource)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_209_3;
				}
				goto IL_0037;
			__obf_state_209_5:
				if (source == StoryFlowCameraAnchorSource.None)
				{
					goto __obf_state_209_2;
				}
				return;
			__obf_state_209_1:
				if (source != (StoryFlowCameraAnchorSource)2)
				{
					goto __obf_state_209_4;
				}
				goto IL_007e;
			__obf_state_209_4:
				slotId = ExprUtility.Multiply((-1691519837), (0));
				anchorName = null;
				goto IL_007e;
			__obf_state_209_2:
				{
					localOffset = Vector3.zero;
					return;
				}
			IL_0037:
				goto __obf_state_209_1;
			IL_007e:
				goto __obf_state_209_5;


		}
	}
}
