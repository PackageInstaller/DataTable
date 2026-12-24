namespace VGame.Mono.Graphics
{
	[Serializable]
	public class MatIDParamsDataSub
	{
		public string uniformName;

		public int index;

		public Vector4 data;

		public MatIDParamsDataSub(int index, string uniformName, Vector4 data)
		{
			this.index = index;
			this.uniformName = uniformName;
			this.data = data;
		}
	}
}
