using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

public class RailQTEConfig : RailConfigBase
{
	public int id;

	public int leavePointId;

	public int playTimes;

	[Tooltip("不用于播放,仅用于预加载")]
	public List<int> subQteStoryIds;

	public RailQTEConfig()
	{
		Type = ERailConfigType.QTE;
		leavePointId = -1;
		playTimes = -1;
		subQteStoryIds = new List<int>();
	}
}
