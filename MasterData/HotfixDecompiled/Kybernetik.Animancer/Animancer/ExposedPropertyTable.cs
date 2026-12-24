namespace Animancer
{
	[AddComponentMenu("Animancer/Exposed Property Table")]
	[DefaultExecutionOrder(-10000)]
	public class ExposedPropertyTable : MonoBehaviour
	{
		[SerializeField]
		private AnimancerComponent _Animancer;

		[SerializeField]
		private PlayableDirector _Director;

		protected virtual void Reset()
		{
			OnValidate();
			if (_Director == null)
			{
				_Director = gameObject.AddComponent<PlayableDirector>();
			}
			_Director.enabled = false;
			_Director.playOnAwake = false;
		}

		protected virtual void OnValidate()
		{
			gameObject.GetComponentInParentOrChildren(ref _Animancer);
			gameObject.GetComponentInParentOrChildren(ref _Director);
		}

		protected virtual void Awake()
		{
			_Animancer.Graph.PlayableGraph.SetResolver(_Director);
		}
	}
}
