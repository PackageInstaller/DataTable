using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.AzurAmazingTool.PlayableView;

public class PlayableIdRangeSetting : ScriptableObject
{
	[Serializable]
	public struct PlayableIdRange
	{
		public string desc;

		public int start;

		public int end;
	}

	public List<PlayableIdRange> playableIdRanges;
}
