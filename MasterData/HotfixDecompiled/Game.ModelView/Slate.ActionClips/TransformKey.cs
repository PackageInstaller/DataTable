namespace Slate.ActionClips
{
	[Serializable]
	public class TransformKey
	{
		[Tooltip("关键帧相对于 Clip 起点的时间（秒）。")]
		public float time;

		public Vector3 position;

		public Vector3 eulerAngles;

		public Vector3 scale = Vector3.one;

		public TransformKey()
		{
		}

		public TransformKey(float time, Vector3 position, Vector3 eulerAngles, Vector3 scale)
		{
			this.time = time;
			this.position = position;
			this.eulerAngles = eulerAngles;
			this.scale = scale;
		}

		public TransformKey Clone()
		{
			return new TransformKey(time, position, eulerAngles, scale);
		}
	}
}
