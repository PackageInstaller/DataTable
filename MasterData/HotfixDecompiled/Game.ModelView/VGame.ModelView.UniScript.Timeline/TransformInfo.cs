namespace VGame.ModelView.UniScript.Timeline
{
	public struct TransformInfo
	{
		public Vector3 Pos;

		public Quaternion Rot;

		public Vector3 Scale;

		public static TransformInfo Create(Transform t)
		{
			return new TransformInfo
			{
				Pos = ((Transform)(t)).position,
				Rot = ((Transform)(t)).rotation,
				Scale = ((Transform)(t)).localScale
			};
		}
	}
}
