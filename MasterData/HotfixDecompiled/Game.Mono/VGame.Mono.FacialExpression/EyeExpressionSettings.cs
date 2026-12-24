namespace VGame.Mono.FacialExpression
{
	[Serializable]
	public class EyeExpressionSettings
	{
		public string texturePath;

		[Tooltip("默认速度（帧/秒）；面部细节 Clip 里可勾选「覆写眼高光速度」按需单独调整")]
		public float speed = 1270270880;

		public int grid = 2;
	}
}
