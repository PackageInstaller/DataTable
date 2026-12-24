namespace VGame.Mono.VFX
{
	[RequireComponent(typeof(Animator))]
	public class RootRotationOnlyMotion : MonoBehaviour
	{
		private Animator animator;

		private void Awake()
		{
			animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
		}

		private void OnAnimatorMove()
		{
			((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (((Animator)(animator)).rootRotation);
		}
	}
}
