using System;
using System.Collections.Generic;

[Serializable]
internal sealed class ESEndgameSeasonLocalState
{
	public int Version;

	public uint SeasonId;

	public List<ESEndgameDifficultyLocalState> DifficultyStates = new List<ESEndgameDifficultyLocalState>();

	public List<ESEndgameActionLocalState> ActionStates = new List<ESEndgameActionLocalState>();
}
