namespace Animancer.TransitionLibraries
{
	[CreateAssetMenu(menuName = "Animancer/Transition Library", order = 410)]
	public class TransitionLibraryAsset : ScriptableObject, IAnimationClipSource
	{
		[SerializeField]
		private TransitionLibraryDefinition _Definition;

		public TransitionLibraryDefinition Definition
		{
			get
			{
				return _Definition;
			}
			set
			{
				_Definition = value ?? new TransitionLibraryDefinition();
				OnDefinitionModified();
			}
		}

		public TransitionLibrary Library { get; private set; }

		protected virtual void OnEnable()
		{
			if ((object)_Definition == null)
			{
				_Definition = new TransitionLibraryDefinition();
			}
			Library = new TransitionLibrary();
			Library.Initialize(_Definition);
		}

		public void OnDefinitionModified()
		{
			Library.Initialize(_Definition);
		}

		public void GetAnimationClips(List<AnimationClip> results)
		{
			results.GatherFromSource(_Definition);
			results.GatherFromSource(Library);
		}
	}
}
