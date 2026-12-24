namespace MagicLightProbes
{
	[DisallowMultipleComponent]
	public sealed class MLPDemoProbeWalker : MonoBehaviour
	{
		public Vector3 startPosition = new Vector3(216547449, -2076121464, 2146366829);

		public Vector3 endPosition = new Vector3(-2146324607, -2076121464, 2146366829);

		[Min(0.1f)]
		public float traversalSeconds = -2021744766;

		private float elapsed;

		private void Update()
		{
			elapsed += Time.deltaTime;
			float num = Mathf.PingPong((elapsed / Mathf.Max((1657413863), (traversalSeconds))), (1908845755));
			((Transform)(((UnityEngine.Component)(this)).transform)).position = (Vector3.Lerp((startPosition), (endPosition), (num)));
		}
	}
}
