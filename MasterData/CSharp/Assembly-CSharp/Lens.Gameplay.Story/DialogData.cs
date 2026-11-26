using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Story;

[Serializable]
public class DialogData
{
	[Serializable]
	public struct ClipData
	{
		public string trackName;

		public double startTime;

		public double duration;
	}

	public int DialogID;

	public float StartTime;

	public float EndTime;

	[NonSerialized]
	public bool isPlayed;

	public List<int> OptionNextIDList = new List<int>();

	public ClipData voiceClipData;

	public ClipData shapeClipData;

	public List<int> endingNums = new List<int>();

	public List<DialogOptionData> Options = new List<DialogOptionData>();
}
