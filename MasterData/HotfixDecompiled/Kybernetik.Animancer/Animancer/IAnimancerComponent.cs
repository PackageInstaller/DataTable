namespace Animancer
{
	public interface IAnimancerComponent
	{
		bool enabled { get; }

		GameObject gameObject { get; }

		Animator Animator { get; set; }

		AnimancerGraph Graph { get; }

		bool IsGraphInitialized { get; }

		bool ResetOnDisable { get; }

		AnimatorUpdateMode UpdateMode { get; set; }

		object GetKey(AnimationClip clip);
	}
}
