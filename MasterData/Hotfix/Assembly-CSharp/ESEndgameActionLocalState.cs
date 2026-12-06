using System;
using System.Collections.Generic;

[Serializable]
internal sealed class ESEndgameActionLocalState
{
	public uint ActionId;

	public List<ESEndgameProtocolSelectionData> ProtocolSelections = new List<ESEndgameProtocolSelectionData>();
}
