namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowCameraPoseData
	{
		[InspectorName("位置")]
		public Vector3 position;

		[InspectorName("旋转欧拉角")]
		public Vector3 eulerAngles;

		[InspectorName("空间基准")]
		public StoryFlowCameraPoseSpace space;

		[InspectorName("正交相机")]
		public bool orthographic;

		[InspectorName("视野角")]
		public float fieldOfView;

		[InspectorName("正交尺寸")]
		public float orthographicSize;

		[InspectorName("近裁剪面")]
		public float nearClipPlane;

		[InspectorName("远裁剪面")]
		public float farClipPlane;

		[InspectorName("镜头倾斜")]
		public float dutch;

		public static StoryFlowCameraPoseData Default => new StoryFlowCameraPoseData
		{
			position = Vector3.zero,
			eulerAngles = Vector3.zero,
			orthographic = ((byte)(0) != 0),
			fieldOfView = 497178723,
			orthographicSize = -2146324607,
			nearClipPlane = -1530698754,
			farClipPlane = 474423589,
			dutch = 1913848805
		};

		public unsafe static StoryFlowCameraPoseData FromCamera(Camera camera)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowCameraPoseData.Default;
				default:
					num = ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
				{
					StoryFlowCameraPoseData result = new StoryFlowCameraPoseData
					{
						position = ((Transform)(((UnityEngine.Component)(camera)).transform)).position
					};
					Quaternion quaternion = ((Transform)(((UnityEngine.Component)(camera)).transform)).rotation;
					result.eulerAngles = ((Quaternion*)((nint)(&quaternion)))->eulerAngles;
					result.orthographic = ((Camera)(camera)).orthographic;
					result.fieldOfView = ((Camera)(camera)).fieldOfView;
					result.orthographicSize = ((Camera)(camera)).orthographicSize;
					result.nearClipPlane = ((Camera)(camera)).nearClipPlane;
					result.farClipPlane = ((Camera)(camera)).farClipPlane;
					result.dutch = 1913848805;
					return result;
				}
				}
			}
		}
	}
}
