namespace VGame.Mono
{
	public class DontDestroyOnLoad : MonoBehaviour
	{
		private void Start()
		{
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
		}
	}
}
