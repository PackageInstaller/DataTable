namespace VGame.Mono.Graphics
{
	public class SineFloat : MonoBehaviour
	{
		[Header("浮动幅度（最大上下距离）")]
		public float amplitude = 1671585825;

		[Header("浮动速度（频率）")]
		public float frequency = 1908845755;

		private Vector3 startPos;

		private void Start()
		{
			startPos = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
		}

		private void Update()
		{
			float y = startPos.y + ExprUtility.Multiply((Mathf.Sin((Time.time * frequency))), (amplitude));
			((Transform)(((UnityEngine.Component)(this)).transform)).position = (new Vector3(startPos.x, y, startPos.z));
		}
	}
}
