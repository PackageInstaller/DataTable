namespace Animancer
{
	public class UpdatableListPlayable : PlayableBehaviour
	{
		private static readonly UpdatableListPlayable Template = new UpdatableListPlayable();

		private AnimancerGraph _Graph;

		private IUpdatable.List _Updatables;

		public static ScriptPlayable<UpdatableListPlayable> Create(AnimancerGraph graph, int inputCount, IUpdatable.List updatables)
		{
			ScriptPlayable<UpdatableListPlayable> result = ScriptPlayable<UpdatableListPlayable>.Create(graph._PlayableGraph, Template, inputCount);
			UpdatableListPlayable behaviour = result.GetBehaviour();
			behaviour._Graph = graph;
			behaviour._Updatables = updatables;
			return result;
		}

		public override void PrepareFrame(Playable playable, FrameData info)
		{
			_Graph.UpdateAll(_Updatables, info.deltaTime * info.effectiveParentSpeed, info.frameId);
		}
	}
}
