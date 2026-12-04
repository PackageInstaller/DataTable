using System.Collections.Generic;
using Entitas;

namespace CustomGamePlay;

public class IAluxSequences : IResetable
{
	public AluxSequenceData Bb;

	public List<IAluxTrack> tracks = new List<IAluxTrack>();

	public void Reset()
	{
	}
}
