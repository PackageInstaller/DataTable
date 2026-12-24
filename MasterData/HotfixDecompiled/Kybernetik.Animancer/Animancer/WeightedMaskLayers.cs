namespace Animancer
{
	[DefaultExecutionOrder(-10000)]
	[AddComponentMenu("Animancer/Weighted Mask Layers")]
	public class WeightedMaskLayers : MonoBehaviour
	{
		public class Fade : Updatable
		{
			private NativeArray<float> _CurrentWeights;

			private float[] _OriginalWeights;

			private WeightedMaskLayers _Layers;

			private int _TargetWeightIndex;

			private Func<float, float> _Easing;

			public float ElapsedTime { get; set; }

			public float Duration { get; set; }

			public void Start(WeightedMaskLayers layers, int groupIndex, float duration, Func<float, float> easing = null)
			{
				_CurrentWeights = layers.Layers.BoneWeights;
				_Easing = easing;
				_Layers = layers;
				_TargetWeightIndex = layers.Definition.IndexOf(groupIndex, 0);
				Duration = duration;
				int[] indices = _Layers.Indices;
				AnimancerUtilities.SetLength(ref _OriginalWeights, indices.Length);
				for (int i = 0; i < _OriginalWeights.Length; i++)
				{
					int index = indices[i];
					_OriginalWeights[i] = _CurrentWeights[index];
				}
				ElapsedTime = 0f;
				layers.Layers.Graph.RequirePreUpdate(this);
			}

			public override void Update()
			{
				ElapsedTime += AnimancerGraph.DeltaTime;
				if (ElapsedTime < Duration)
				{
					ApplyFade(ElapsedTime / Duration);
					return;
				}
				ApplyTargetWeights();
				AnimancerGraph.Current.CancelPreUpdate(this);
			}

			private void ApplyFade(float t)
			{
				if (_Easing != null)
				{
					t = _Easing(t);
				}
				float[] weights = _Layers.Definition.Weights;
				int[] indices = _Layers.Indices;
				NativeArray<float> currentWeights = _CurrentWeights;
				for (int i = 0; i < indices.Length; i++)
				{
					int index = indices[i];
					float a = _OriginalWeights[i];
					float b = weights[_TargetWeightIndex + i];
					currentWeights[index] = Mathf.LerpUnclamped(a, b, t);
				}
			}

			private void ApplyTargetWeights()
			{
				float[] weights = _Layers.Definition.Weights;
				int[] indices = _Layers.Indices;
				NativeArray<float> currentWeights = _CurrentWeights;
				for (int i = 0; i < indices.Length; i++)
				{
					int index = indices[i];
					float value = weights[_TargetWeightIndex + i];
					currentWeights[index] = value;
				}
			}
		}

		[SerializeField]
		private AnimancerComponent _Animancer;

		[SerializeField]
		private WeightedMaskLayersDefinition _Definition;

		private Fade _Fade;

		public AnimancerComponent Animancer => _Animancer;

		public ref WeightedMaskLayersDefinition Definition => ref _Definition;

		public WeightedMaskLayerList Layers { get; protected set; }

		public int[] Indices { get; protected set; }

		protected virtual void OnValidate()
		{
			gameObject.GetComponentInParentOrChildren(ref _Animancer);
		}

		protected virtual void Awake()
		{
			if (!(Definition == null) && Definition.IsValid)
			{
				if (_Animancer == null)
				{
					TryGetComponent<AnimancerComponent>(out _Animancer);
				}
				Layers = WeightedMaskLayerList.Create(_Animancer.Animator);
				_Animancer.InitializePlayable(Layers.Graph);
				Indices = Definition.CalculateIndices(Layers);
				SetWeights(0);
			}
		}

		public void SetWeights(int groupIndex)
		{
			NativeArray<float> boneWeights = Layers.BoneWeights;
			float[] weights = Definition.Weights;
			int num = groupIndex * Indices.Length;
			for (int i = 0; i < Indices.Length; i++)
			{
				int index = Indices[i];
				float value = weights[num + i];
				boneWeights[index] = value;
			}
		}

		public void FadeWeights(int groupIndex, float fadeDuration, Func<float, float> easing = null)
		{
			if (fadeDuration > 0f)
			{
				if (_Fade == null)
				{
					_Fade = new Fade();
				}
				_Fade.Start(this, groupIndex, fadeDuration, easing);
			}
			else
			{
				SetWeights(groupIndex);
			}
		}
	}
}
