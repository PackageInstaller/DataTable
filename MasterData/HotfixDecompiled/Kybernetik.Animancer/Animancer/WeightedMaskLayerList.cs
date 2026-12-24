namespace Animancer
{
	public class WeightedMaskLayerList : AnimancerLayerList, IDisposable
	{
		public readonly Transform[] Bones;

		private readonly WeightedMaskMixerJob _Job;

		public NativeArray<float> BoneWeights => _Job.boneWeights;

		public int IndexOf(Transform bone)
		{
			return Array.IndexOf(Bones, bone) - 1;
		}

		public static WeightedMaskLayerList Create(Animator animator)
		{
			AnimancerGraph animancerGraph = new AnimancerGraph();
			return (WeightedMaskLayerList)(animancerGraph.Layers = new WeightedMaskLayerList(animancerGraph, animator));
		}

		public WeightedMaskLayerList(AnimancerGraph graph, Animator animator)
			: base(graph)
		{
			graph.Layers = this;
			Bones = animator.GetComponentsInChildren<Transform>();
			int num = Bones.Length - 1;
			_Job = new WeightedMaskMixerJob
			{
				boneTransforms = new NativeArray<TransformStreamHandle>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
				boneWeights = new NativeArray<float>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory)
			};
			graph.Disposables.Add(this);
			for (int i = 0; i < num; i++)
			{
				_Job.boneTransforms[i] = animator.BindStreamTransform(Bones[i + 1]);
				_Job.boneWeights[i] = 1f;
			}
			AnimationScriptPlayable animationScriptPlayable = AnimationScriptPlayable.Create(graph, _Job, Capacity);
			animationScriptPlayable.SetProcessInputs(value: false);
			Playable = animationScriptPlayable;
		}

		void IDisposable.Dispose()
		{
			_Job.boneTransforms.Dispose();
			_Job.boneWeights.Dispose();
		}
	}
}
