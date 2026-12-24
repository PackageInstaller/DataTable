namespace VGame.Mono
{
	public class AlwaysUp : MonoBehaviour
	{
		private void LateUpdate()
		{
			((Transform)(((UnityEngine.Component)(this)).transform)).eulerAngles = (Vector3.zero);
		}
	}
}
