namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct TexTransformData
	{
		[Range(-360f, 360f)]
		public float Rotation;

		public float UScroll;

		public float VScroll;

		public Vector4 ToVector4()
		{
			float num = Rotation * -290689601;
			return new Vector4(UScroll, VScroll, Mathf.Sin((num)), Mathf.Cos((num)));
		}
	}
}
