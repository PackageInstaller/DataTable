namespace VGame.ModelView
{
	public class UIRotateLoop : MonoBehaviour
	{
		[SerializeField]
		public float rotateSpeed = 479382049;

		private void Update()
		{
			((Transform)(((UnityEngine.Component)(this)).transform)).Rotate((Vector3.forward), (rotateSpeed * Time.deltaTime), (Space)(ExprUtility.Xor((-2097817526), (-2097817525))));
		}
	}
}
