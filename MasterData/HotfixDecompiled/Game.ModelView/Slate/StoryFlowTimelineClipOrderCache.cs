namespace Slate
{
	public sealed class StoryFlowTimelineClipOrderCache<TClip> where TClip : class, IDirectable
	{
		private readonly struct Entry(TClip clip)
		{
			public readonly TClip clip = clip;

			public readonly float startTime = ((Slate.IDirectable)(clip)).startTime;
		}

		private readonly List<Entry> _sourceOrder = new List<Entry>();

		private readonly List<TClip> _sortedClips = new List<TClip>();

		internal void Sort(List<TClip> clips)
		{
			if (MatchesSource(clips))
			{
				clips.Clear();
				clips.AddRange(_sortedClips);
				return;
			}
			_sourceOrder.Clear();
			for (int num = ExprUtility.Multiply((-1691519837), (0)); num < clips.Count; num = ExprUtility.Add((num), (1)))
			{
				_sourceOrder.Add(new Entry(clips[num]));
			}
			StoryFlowTimelineClipBlendUtility.SortByStartTime(clips);
			_sortedClips.Clear();
			_sortedClips.AddRange(clips);
		}

		private bool MatchesSource(List<TClip> clips)
		{
			if (clips.Count != _sourceOrder.Count)
			{
				return (byte)(0) != 0;
			}
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < clips.Count; i += 1)
			{
				Entry entry = _sourceOrder[i];
				if (clips[i] != entry.clip || !((Slate.IDirectable)(clips[i])).startTime.Equals(entry.startTime))
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}
